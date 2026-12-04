# Optimización / Alternativa: acceso por rama de scope (ScopePath)

> Estado: **alternativa documentada, NO implementada.** La versión vigente en
> `UserRepositorio` usa el enfoque **genérico** (ScopePath completa). Este documento
> describe una optimización a aplicar **si el volumen de datos crece** y el rendimiento
> lo justifica.

---

## 1. El caso

`GetAllUsers` / `GetUsersCountAsync` filtran los usuarios "hacia abajo": un solicitante
solo debe ver a los usuarios cuyo **nodo de asignación** cuelga de su propio scope.

El árbol de scope está repartido en tablas puente:

```
company → campus → campus_area → campus_area_workdate → team
```

Cada `userAssignments` apunta a un nodo con `(scopeType, scopeId)`. El reto es, dado el
scope del solicitante, obtener **todos los nodos descendientes** para filtrar.

---

## 2. Enfoque vigente (genérico)

Se arma un **derived table `ScopePath`** que calcula la **ruta aplanada** (dirección
completa) de *cada* nodo del árbol:

```
nodeType | nodeId | companyId | campusId | campusAreaId | cawsId | teamNodeId
```

Luego el JOIN pega a cada asignación su ruta, y el `WHERE` filtra por la **columna del
nivel del solicitante**:

```sql
JOIN ( <UNION ALL de los 5 niveles, con la ruta completa> ) AS sp
     ON sp.nodeType = ua.scopeType AND sp.nodeId = ua.scopeId
WHERE ...
  AND sp.campusAreaId = @p1     -- la columna la elige ScopeColumn(scopeType)
```

**Ventaja:** un solo template de SQL sirve para cualquier nivel; lo único que cambia es
el nombre de columna en el `WHERE` (resuelto por `ScopeColumn()`). Simple y de un solo
lugar de mantenimiento.

**Costo:** el derived table calcula la ruta de **todos** los nodos de **todas** las tablas
y recién después filtra. A gran escala es trabajo de más.

---

## 3. Alternativa optimizada (derived table podado + predicate pushdown)

En vez de calcular la ruta de todo, se arma un derived table **específico por nivel del
solicitante**, que trae **solo los nodos de su rama** y **empuja el filtro dentro** de
cada rama.

### Ejemplo: solicitante en `campus_area` (`@p1` = idCampusArea)

```sql
SELECT u.id, u.imageUser, u.name, u.app, u.apm, u.userName, u.status,
       COUNT(ua.id) AS totalAsig
FROM users AS u
INNER JOIN userAssignments AS ua ON u.id = ua.idUser
LEFT  JOIN roles           AS r  ON ua.idRole = r.id
JOIN (
    -- company y campus se eliminan: son ancestros, nunca caen en la rama
    SELECT 'campus_area' AS nodeType, ca.id AS nodeId
    FROM campusAreas ca
    WHERE ca.id = @p1                      -- seek por PK (1 fila)

    UNION ALL

    SELECT 'campus_area_workdate', caws.id
    FROM campusAreaWorkShifts caws
    WHERE caws.idCampusArea = @p1          -- filtro empujado

    UNION ALL

    SELECT 'team', cawst.id
    FROM campusAreaWorkShiftTeams cawst
    INNER JOIN campusAreaWorkShifts caws ON caws.id = cawst.idCampusAreaWorkShift
    WHERE caws.idCampusArea = @p1          -- filtro empujado
) AS sp ON sp.nodeType = ua.scopeType AND sp.nodeId = ua.scopeId
WHERE r.id IS NOT NULL
  AND r.code > @p0
GROUP BY u.id, u.imageUser, u.name, u.app, u.apm, u.userName, u.status
ORDER BY u.id, u.name, u.app, u.apm;
```

Nota: ya **no** hace falta el `AND sp.campusAreaId = @p1` externo, porque el derived table
**ya viene pre-filtrado** a la rama.

### El derived table cambia según el nivel

- **`company`** (`@p1` = idCompany): las 5 ramas, cada una subiendo con JOINs hasta
  `companies` y filtrando `cp.idCompany = @p1`.
- **`campus`** (`@p1` = idCampus): ramas campus/area/workdate/team filtrando por campus.
- **`campus_area`**: el ejemplo de arriba (3 ramas).
- **`campus_area_workdate`**: 2 ramas (workdate + team).
- **`team`** (nivel hoja): **no necesita ScopePath**. Es directo:
  ```sql
  WHERE ua.scopeType = 'team' AND ua.scopeId = @p1
  ```

> Insight: **ScopePath solo aporta valor cuando el solicitante está en un nivel alto** y
> hay que expandir hacia abajo. En la hoja (`team`) sobra por completo.

---

## 4. Qué mejora

1. **Predicate pushdown:** el filtro entra en cada rama, convirtiéndolo en **seeks por
   PK/FK** en lugar de materializar la ruta de todos los nodos y filtrar al final.
2. **Poda de ramas:** para un nivel dado, las ramas de niveles superiores **nunca aportan
   filas** (son ancestros) y se eliminan del `UNION ALL`.
3. **Menos trabajo del motor:** solo se recorre el subárbol relevante, no el árbol completo.

Equivalencia verificada: el conjunto de usuarios resultante es **idéntico** al del enfoque
genérico. Un nodo tiene `campusAreaId = @p1` en la ruta aplanada **si y solo si** es el
`campus_area` @p1, un `campus_area_workdate` con `idCampusArea = @p1`, o un `team` cuyo
`caws.idCampusArea = @p1`. Mismos nodos, mismo resultado.

---

## 5. Contras (por qué NO se aplicó de entrada)

| | Genérico (vigente) | Optimizado (esta alternativa) |
|---|---|---|
| Cantidad de SQL | 1 template | 5 variantes (una por nivel) |
| Rendimiento | Peor (calcula todo, filtra después) | Mejor (pushdown + poda) |
| Código / mantenimiento | Simple, 1 lugar | Complejo, `switch(scopeType)` |
| Riesgo de bug | Bajo (lógica "hacia abajo" en 1 lugar) | Más alto (re-escrita 5 veces) |
| Sync GetAllUsers ↔ Count | Trivial | Hay que cuidar que no diverjan |

En datos chicos, la contra de rendimiento del genérico **no se nota** → gana la
simplicidad. La optimización paga cuando hay **miles** de nodos/asignaciones.

---

## 6. Sobre índices

Se propuso:

```sql
CREATE INDEX IX_UserAssignments_Scope
ON userAssignments (scopeType, scopeId, idRole, idUser);
```

**Ojo:** en `AplicationDbContext` ya existe un índice único:

```csharp
HasIndex(uax => new { uax.scopeId, uax.scopeType, uax.idUser, uax.idRole }).IsUnique();
// -> (scopeId, scopeType, idUser, idRole)
```

Como el JOIN filtra por **igualdad en scopeType Y scopeId**, ese índice único **ya permite
el seek** (el orden de esas dos columnas no importa con igualdad en ambas) y **cubre** los
JOINs a `roles` y `users`. El índice propuesto es **casi redundante**.

**Recomendación:** revisar el **plan de ejecución** antes de crear otro índice. Solo
agregarlo si el plan demuestra que NO aprovecha el único ya existente.

---

## 7. Notas de implementación

- Con `SqlQueryRaw`, el mismo placeholder (`{1}` → `@p1`) puede **reutilizarse** en varias
  ramas; EF lo liga al mismo parámetro. No hay que duplicar el valor.
- El SQL debe seguir siendo **una sola SELECT componible** (nada de `WITH`/CTE al inicio):
  el derived table en el JOIN cumple eso. Un `WITH` rompe `SqlQueryRaw` cuando EF envuelve
  el resultado (p. ej. el `COUNT` con `FirstAsync`) → *"non-composable SQL"*.
- Si se implementa, el builder necesita un `switch(scopeType)` que arme el derived table
  mínimo por nivel, y para `team` filtrar directo sobre `ua` sin derived table.
