using Npgsql;

namespace TasksManager.IntegrationTests
{
    /// <summary>
    /// Builds the schema the tests run against, inside the same database the app uses in development.
    /// The connection string has "Search Path=tests", so every unqualified table name resolves to that schema
    /// and the development data in "public" is never touched.
    /// </summary>
    internal static class TestDatabase
    {
        /// <summary>Drops and recreates the schema, then applies every migration in version order.</summary>
        public static void Recreate(string connectionString, string schema)
        {
            if (string.IsNullOrWhiteSpace(schema) || schema.Equals("public", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("The test schema must not be 'public': it is dropped on every run.");

            if (!new NpgsqlConnectionStringBuilder(connectionString).SearchPath?.Equals(schema, StringComparison.OrdinalIgnoreCase) ?? true)
                throw new InvalidOperationException($"The connection string must use \"Search Path={schema}\".");

            using var conn = new NpgsqlConnection(connectionString);
            conn.Open();

            Execute(conn, $"DROP SCHEMA IF EXISTS \"{schema}\" CASCADE; CREATE SCHEMA \"{schema}\";");

            foreach (var file in MigrationFiles())
                Execute(conn, File.ReadAllText(file));
        }

        private static IEnumerable<string> MigrationFiles()
        {
            var folder = Path.Combine(AppContext.BaseDirectory, "Migrations");
            if (!Directory.Exists(folder))
                throw new DirectoryNotFoundException($"The migrations were not copied to the test output: {folder}");

            return Directory.GetFiles(folder, "V*__*.sql").OrderBy(VersionOf);
        }

        // "V10__add_x.sql" -> 10, so V10 runs after V9 and not after V1.
        private static int VersionOf(string path)
        {
            var name = Path.GetFileName(path);
            return int.Parse(name[1..name.IndexOf("__", StringComparison.Ordinal)]);
        }

        private static void Execute(NpgsqlConnection conn, string sql)
        {
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.ExecuteNonQuery();
        }
    }
}
