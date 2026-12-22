using IdentityServer4.NHibernate.Database;
using IdentityServer4.NHibernate.Extensions;
using IdentityServer4.NHibernate.Options;
using Environment = NHibernate.Cfg.Environment;

namespace IdentityServer4.NHibernate.IntegrationTests.TestStorage
{
    /// <summary>
    /// Methods for creating test databases and related session factories.
    /// </summary>
    internal static class TestDatabaseBuilder
    {
        internal static SQLServerTestDatabase SQLServer2012TestDatabase(string connectionString, string databaseName, ConfigurationStoreOptions configurationStoreOptions, OperationalStoreOptions operationalStoreOptions)
        {
            var dbConfig = Databases.SqlServer2012()
                .UsingConnectionString($"{connectionString};Initial Catalog={databaseName}")
                .EnableSqlStatementsLogging()
                .AddConfigurationStoreMappings(configurationStoreOptions)
                .AddOperationalStoreMappings(operationalStoreOptions)
                .SetProperty(Environment.Hbm2ddlAuto, "create-drop");
            return new SQLServerTestDatabase(connectionString, databaseName, dbConfig);
        }

        internal static SQLiteTestDatabase SQLiteTestDatabase(string fileName, ConfigurationStoreOptions configurationStoreOptions, OperationalStoreOptions operationalStoreOptions)
        {
            var connString = $"Data Source={fileName};Version=3;Pooling=True;Synchronous=Full;";
            var dbConfig = Databases.SQLite()
                .UsingConnectionString(connString)
                .EnableSqlStatementsLogging()
                .AddConfigurationStoreMappings(configurationStoreOptions)
                .AddOperationalStoreMappings(operationalStoreOptions)
                .SetProperty(Environment.Hbm2ddlAuto, "create-drop");
            return new SQLiteTestDatabase(fileName, dbConfig);
        }

        internal static SQLiteInMemoryTestDatabase SQLiteInMemoryTestDatabase(string databaseName, ConfigurationStoreOptions configurationStoreOptions, OperationalStoreOptions operationalStoreOptions)
        {
            var dbConfig = Databases.SQLiteInMemory()
                .UsingConnectionString($"FullUri=file:{databaseName}?mode=memory&cache=shared")
                .EnableSqlStatementsLogging()
                .AddConfigurationStoreMappings(configurationStoreOptions)
                .AddOperationalStoreMappings(operationalStoreOptions);
            return new SQLiteInMemoryTestDatabase(dbConfig);
        }

        internal static PostgreSQLTestDatabase PostgreSQLTestDatabase(string connectionString, string databaseName, ConfigurationStoreOptions configurationStoreOptions, OperationalStoreOptions operationalStoreOptions)
        {
            var dbConfig = Databases.PostgreSQL()
                .UsingConnectionString($"{connectionString};Database={databaseName}")
                .EnableSqlStatementsLogging()
                .AddConfigurationStoreMappings(configurationStoreOptions)
                .AddOperationalStoreMappings(operationalStoreOptions)
                .SetProperty(Environment.Hbm2ddlAuto, "create-drop");
            return new PostgreSQLTestDatabase(connectionString, databaseName, dbConfig);
        }

        internal static MySqlTestDatabase MySQLTestDatabase(string connectionString, string databaseName, ConfigurationStoreOptions configurationStoreOptions, OperationalStoreOptions operationalStoreOptions)
        {
            var dbConfig = Databases.MySql()
                .UsingConnectionString($"{connectionString};Database={databaseName}")
                .EnableSqlStatementsLogging()
                .AddConfigurationStoreMappings(configurationStoreOptions)
                .AddOperationalStoreMappings(operationalStoreOptions)
                .SetProperty(Environment.Hbm2ddlAuto, "create-drop");
            return new MySqlTestDatabase(connectionString, databaseName, dbConfig);
        }
    }
}
