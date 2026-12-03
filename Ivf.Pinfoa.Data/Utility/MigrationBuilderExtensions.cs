using Microsoft.EntityFrameworkCore.Migrations;

namespace Ivf.Pinfoa.Data.Utility;

/// <summary>
/// Varianti "se esiste" delle operazioni di migrazione.
/// Alcune migrazioni storiche eliminano vincoli e indici creati in passato a mano o da migrazioni poi rimosse:
/// su un database nuovo quegli oggetti non esistono e la migrazione fallirebbe.
/// Sui database già esistenti queste migrazioni risultano applicate e non vengono rieseguite.
/// </summary>
public static class MigrationBuilderExtensions
{
    public static void DropForeignKeyIfExists(this MigrationBuilder migrationBuilder, string name, string table)
    {
        migrationBuilder.Sql($"IF OBJECT_ID(N'[{name}]', N'F') IS NOT NULL ALTER TABLE [{table}] DROP CONSTRAINT [{name}];");
    }

    public static void DropIndexIfExists(this MigrationBuilder migrationBuilder, string name, string table)
    {
        migrationBuilder.Sql($"IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'{name}' AND object_id = OBJECT_ID(N'[{table}]')) DROP INDEX [{name}] ON [{table}];");
    }

    public static void RenameIndexIfExists(this MigrationBuilder migrationBuilder, string name, string table, string newName)
    {
        migrationBuilder.Sql($"IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'{name}' AND object_id = OBJECT_ID(N'[{table}]')) EXEC sp_rename N'[{table}].[{name}]', N'{newName}', N'INDEX';");
    }
}
