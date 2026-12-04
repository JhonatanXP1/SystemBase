using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SystemBase.Migrations
{
    /// <inheritdoc />
    public partial class ModiftUsersSenders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "app", "imageUser", "password" },
                values: new object[] { "Welker", "/profile/lois.webp", "$argon2id$v=19$m=32768,t=3,p=2$n3I0Bqn/pOSKmNGgiNpsmQ$aDVkTg95zKbcTLPSVKBv4gmljjEcuXaz9iNSA0zH+JU" });

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "app", "imageUser", "password", "userName" },
                values: new object[] { "Wilkerson", "/profile/hall.webp", "$argon2id$v=19$m=32768,t=3,p=2$k+bD3t7ffDWHyoNx1S/eNQ$2GvuEQFhtVONcUh55GufxDjVEDj0bxy7KuwZbmiR85s", "hall@orbita360.com" });

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "password", "userName" },
                values: new object[] { "$argon2id$v=19$m=32768,t=3,p=2$gO9rDX/vneI6vhyBQkzeYQ$3yvHlU7IdteRrU6HXsode+pyFoIE6BpX/C6hxnAcBtU", "francis@orbita360.com" });

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "imageUser", "password" },
                values: new object[] { "/profile/craig.webp", "$argon2id$v=19$m=32768,t=3,p=2$5Dz1CHfjKTvcGBuEUzuVqQ$NuzGMl1zjgS93zTBT7s3lnrBcCSxH8M8qGupXxxzT1Q" });

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 5,
                column: "password",
                value: "$argon2id$v=19$m=32768,t=3,p=2$iO5IOaGIDT6NJLSHGVAhDw$mTc00Y0F4Ozbmo0jd/o4PHJxFFa8M7he7Hyh2IAE3oA");

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 6,
                columns: new[] { "imageUser", "password" },
                values: new object[] { "/profile/steve.webp", "$argon2id$v=19$m=32768,t=3,p=2$BYsTtqeucmHIBK0Bd+aJIQ$5ijJ9PM4ltDGctaJnbbTn7Qkl5g+okDbXBeyqDOGWCY" });

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 7,
                columns: new[] { "imageUser", "password" },
                values: new object[] { "/profile/reese.webp", "$argon2id$v=19$m=32768,t=3,p=2$JoBTsFe2fJ3XC1VQpVBeZg$Qnh9VdCJorihndKQE3Jum+mua5tqg0YHe+d3YvliGAo" });

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 8,
                column: "password",
                value: "$argon2id$v=19$m=32768,t=3,p=2$6KRe6UXkRMXjFbCNz+/Svw$c818lvm1jkPm6abZ4dvVdrH/cumcC2OrAS1wGJqf9Fo");

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 10,
                columns: new[] { "imageUser", "password" },
                values: new object[] { "/profile/lloyd.webp", "$argon2id$v=19$m=32768,t=3,p=2$aHF82zyatyLQf3ViZUJGmg$/WDjTZvgTwv/v4Sj3jaozGQ7IhmgOv7m9fLUMsTzYXQ" });

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 11,
                column: "password",
                value: "$argon2id$v=19$m=32768,t=3,p=2$eGlbaRvy8Zo9YYhLMpu56g$hxGFG/UlT3AJeYJKYwhJByVwhwP6m+ZujU8nlGqD9m0");

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 12,
                column: "password",
                value: "$argon2id$v=19$m=32768,t=3,p=2$R7THtMog9uqzFaOiKvn11w$2wQEAeNsTC5oxMhll7jXsWTHWZb7F1utZq4riFiR5xo");

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 13,
                columns: new[] { "imageUser", "password" },
                values: new object[] { "/profile/cynthia.webp", "$argon2id$v=19$m=32768,t=3,p=2$8K0INM+fKDpiCDld5h++Uw$vffb4Zhq5ANqVu9ypLBx4+yIKlQOLjdfnO8zXPzAqp0" });

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 14,
                column: "password",
                value: "$argon2id$v=19$m=32768,t=3,p=2$ebH2DmzVK0tJUSh/SU4DJQ$4rzMwrwfcSZjQtA8gQPwFgiB+R7IOhX88Jeuk3TuJbA");

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 15,
                column: "password",
                value: "$argon2id$v=19$m=32768,t=3,p=2$3Xkh63gxAx1sn6xlxWRePQ$A3FBbNF9VjVjW9edYUAPwpUHOCT6ifkWsE02EF890S8");

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 16,
                column: "password",
                value: "$argon2id$v=19$m=32768,t=3,p=2$oOSdc28HX9J5V5llR5koDg$kRKDa94V5+x+usBagWLjPGnD5Kw7uvUFyEdwkp90ZlI");

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 17,
                column: "password",
                value: "$argon2id$v=19$m=32768,t=3,p=2$R5WRWLGSKLAi2qJQ3xb8RQ$PDW1YN3y38kLQxc2urJPdb2JxpAmpkkomSS5rbX6QPM");

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 18,
                column: "password",
                value: "$argon2id$v=19$m=32768,t=3,p=2$SzgZLdShhgZluO59EPAFpA$AhwCz6I0TMqnI0FX7vtbXyH48bqK41Gu7APoox5UA1w");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "app", "imageUser", "password" },
                values: new object[] { null, "/profile/loise.png", "$argon2id$v=19$m=32768,t=3,p=2$jFoauMd2iyzmYVYR1yQC8w$KMom+RiC97S1me2l5U5pZO7QXPLWpVeH53q+73zGbbc" });

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "app", "imageUser", "password", "userName" },
                values: new object[] { null, null, "$argon2id$v=19$m=32768,t=3,p=2$M15qHjlWPTFjdgJYWzyZmg$0A23QPXTVCwpLyZA9L2gJQQzhQlHPfp4WdEiO9NsuSI", "@hal" });

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "password", "userName" },
                values: new object[] { "$argon2id$v=19$m=32768,t=3,p=2$AaJAzWnR/ARKgCDsx4cUbA$PWHt/nBuwALS6wDluuRSp7tODe54iMbI5WkePZfotmg", "@francis" });

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "imageUser", "password" },
                values: new object[] { "/profile/craig.png", "$argon2id$v=19$m=32768,t=3,p=2$irVbxPe3LVHpvkaWmTZOYg$r5XxgeJCGnzBdZtoiGwiocBaJG22spKKbfqyvduRQC0" });

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 5,
                column: "password",
                value: "$argon2id$v=19$m=32768,t=3,p=2$d+mEkp8CSO+u3CU3ee/wWw$TIswvT+LV5NAtf1XmX9TokpY5Gd3dUcQqLy8UyQKt2Q");

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 6,
                columns: new[] { "imageUser", "password" },
                values: new object[] { "/profile/steve.png", "$argon2id$v=19$m=32768,t=3,p=2$hQLHjkb5/+2atRhTramqHQ$uP0CxGQZETrg33ryKGe83uF9IEtBfMw6StDJGZi+zf4" });

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 7,
                columns: new[] { "imageUser", "password" },
                values: new object[] { "/profile/reese.png", "$argon2id$v=19$m=32768,t=3,p=2$gA9TEt+xSSCUD1Xmsub/PA$n3tF52M2pT4/GNFHBu0+zvZfv53DaOQXGJZfUBLbo9c" });

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 8,
                column: "password",
                value: "$argon2id$v=19$m=32768,t=3,p=2$pYidoMRHGfHZ+3KdvG7yZg$N8zm2Y/sLaRYwsWVsySGCGa6qQM6XU80e1rMs+yVpGU");

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 10,
                columns: new[] { "imageUser", "password" },
                values: new object[] { null, "$argon2id$v=19$m=32768,t=3,p=2$JGizOXk7Qh0QY+m42LhZbQ$Sr0P/Dlz4GihxeHJbpO+I8qjyYXain6CsqgnvnrbSeE" });

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 11,
                column: "password",
                value: "$argon2id$v=19$m=32768,t=3,p=2$KXhY+6UIP7dpFSyXVRdZtA$JV8+JbE6F54KwT+2O2y9QRD0fWwahbRkQFaJqQnJ7Cs");

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 12,
                column: "password",
                value: "$argon2id$v=19$m=32768,t=3,p=2$GWrRaFaLxJmccVMYfQ7wUA$mgiNR02Z3Tl0ktarOSs2IfAZVfgF1S+hJY0j2gn/+V8");

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 13,
                columns: new[] { "imageUser", "password" },
                values: new object[] { null, "$argon2id$v=19$m=32768,t=3,p=2$z9DxaKEgMicMtmqyaZ44vg$z3cjb0WN7ryRvUoLdlgpX2ut4NCPPvjji66eyGyKB3w" });

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 14,
                column: "password",
                value: "$argon2id$v=19$m=32768,t=3,p=2$4e5VBKvaB7XMivJGGrAxGw$e9NyHp4eT+Le1IUPDyveOMI1B+JlMddS704BqxCEJzI");

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 15,
                column: "password",
                value: "$argon2id$v=19$m=32768,t=3,p=2$f6YGp70U1OU8RcuKwfBCFQ$JD/BhjhWguU7YmRq8BRFtSpH7ohtVcu1NdjQ1yATIzk");

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 16,
                column: "password",
                value: "$argon2id$v=19$m=32768,t=3,p=2$JPzg8Gi8jaA8SGjLhvg7jw$IW/ju7XHIjlZwYcZTsFpYoWqvqXkJEMbAQU0e775r8o");

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 17,
                column: "password",
                value: "$argon2id$v=19$m=32768,t=3,p=2$P5BXyIA7dNaM2RiHCo6UZA$Fzi30u1fOIJ1JwPv3ekbkjE4BT/LlSyL/7U9aP56Jrs");

            migrationBuilder.UpdateData(
                table: "users",
                keyColumn: "id",
                keyValue: 18,
                column: "password",
                value: "$argon2id$v=19$m=32768,t=3,p=2$mI+T/1JbTFrWc9HZyD5YtQ$5BmyEI61rPSBU2w0mQpZxW759A2kJb+uMLv8+Ln8Fl4");
        }
    }
}
