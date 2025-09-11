using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Razor9.Migrations
{
    /// <inheritdoc />
    public partial class SeedUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var passwordHasher = new PasswordHasher<IdentityUser>();

            for (int i = 1; i <= 150; i++)
            {
                var userName = $"User-{i:D3}";
                var email = $"email{i:D3}@example.com";

                migrationBuilder.InsertData(
                    table: "Users",
                    columns: new[]
                    {
                "Id",
                "HomeAdress",
                "UserName",
                "NormalizedUserName",
                "Email",
                "NormalizedEmail",
                "EmailConfirmed",
                "PasswordHash",
                "SecurityStamp",
                "ConcurrencyStamp",
                "PhoneNumber",
                "PhoneNumberConfirmed",
                "TwoFactorEnabled",
                "LockoutEnd",
                "LockoutEnabled",
                "AccessFailedCount",
                "BirthDate"
                    },
                    values: new object[]
                    {
                Guid.NewGuid().ToString(),
                null, // HomeAdress
                userName,
                userName.ToUpper(), // NormalizedUserName
                email,
                email.ToUpper(), // NormalizedEmail
                true, // EmailConfirmed
                passwordHasher.HashPassword(null, "sontmdt"), // PasswordHash
                Guid.NewGuid().ToString(), // SecurityStamp
                Guid.NewGuid().ToString(), // ConcurrencyStamp
                null, // PhoneNumber
                false, // PhoneNumberConfirmed
                false, // TwoFactorEnabled
                null, // LockoutEnd
                false, // LockoutEnabled
                0, // AccessFailedCount
                DateTime.UtcNow.AddYears(-20) // BirthDate
                    }
                );
            }
        }


        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
