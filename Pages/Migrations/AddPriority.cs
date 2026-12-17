using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace SmartQueue.Migrations;

[DbContext(typeof(SmartQueue.Data.AppDbContext))]
[Migration("20261217120100_AddPriority")]
public class AddPriority : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            ALTER TABLE "Tickets"
            ADD COLUMN "Priority" text NOT NULL DEFAULT 'Обычный';
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            ALTER TABLE "Tickets" DROP COLUMN "Priority";
            """);
    }
}