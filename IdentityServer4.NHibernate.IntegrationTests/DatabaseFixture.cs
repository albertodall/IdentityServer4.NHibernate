using System.Threading.Tasks;
using IdentityServer4.NHibernate.IntegrationTests.TestStorage;
using IdentityServer4.NHibernate.Options;
using Xunit;

namespace IdentityServer4.NHibernate.IntegrationTests
{
    /// <summary>
    /// Creates a database for each test class, named after it, and drops it when the class has run.
    /// </summary>
    public abstract class DatabaseFixture : IAsyncLifetime
    {
        protected static readonly ConfigurationStoreOptions ConfigurationStoreOptions = new ConfigurationStoreOptions();
        protected static readonly OperationalStoreOptions OperationalStoreOptions = new OperationalStoreOptions();

        public TestDatabase TestDatabase { get; private set; }

        public async ValueTask InitializeAsync()
        {
            TestDatabase = CreateDatabase($"{TestContext.Current.TestClass.TestClassSimpleName}_NH_Test");
            await TestDatabase.CreateAsync(TestContext.Current.CancellationToken);
        }

        public async ValueTask DisposeAsync()
        {
            await TestDatabase.DropAsync(TestContext.Current.CancellationToken);
        }

        protected abstract TestDatabase CreateDatabase(string databaseName);
    }

    /// <summary>
    /// SQL Server database in the local test container.
    /// </summary>
    public class SQLServerDatabaseFixture : DatabaseFixture
    {
        private const string ConnectionString = "Data Source=localhost; User Id=sa; Password=Passw0rd1!; TrustServerCertificate=True";

        protected override TestDatabase CreateDatabase(string databaseName) =>
            TestDatabaseBuilder.SQLServer2012TestDatabase(ConnectionString, databaseName, ConfigurationStoreOptions, OperationalStoreOptions);
    }

    /// <summary>
    /// SQLite database in a local file.
    /// </summary>
    public class SQLiteDatabaseFixture : DatabaseFixture
    {
        protected override TestDatabase CreateDatabase(string databaseName) =>
            TestDatabaseBuilder.SQLiteTestDatabase($"{databaseName}.sqlite", ConfigurationStoreOptions, OperationalStoreOptions);
    }

    /// <summary>
    /// SQLite in-memory database.
    /// </summary>
    public class SQLiteInMemoryDatabaseFixture : DatabaseFixture
    {
        protected override TestDatabase CreateDatabase(string databaseName) =>
            TestDatabaseBuilder.SQLiteInMemoryTestDatabase(databaseName, ConfigurationStoreOptions, OperationalStoreOptions);
    }

    /// <summary>
    /// PostgreSQL database in the local test container.
    /// </summary>
    public class PostgreSQLDatabaseFixture : DatabaseFixture
    {
        private const string ConnectionString = "Host=localhost; Port=5432; User ID=postgres; Password=Passw0rd1!";

        protected override TestDatabase CreateDatabase(string databaseName) =>
            TestDatabaseBuilder.PostgreSQLTestDatabase(ConnectionString, databaseName, ConfigurationStoreOptions, OperationalStoreOptions);
    }

    /// <summary>
    /// MySQL database in the local test container.
    /// </summary>
    public class MySqlDatabaseFixture : DatabaseFixture
    {
        // TLS is disabled to avoid a race in the driver's SSL setup when test classes connect in parallel.
        private const string ConnectionString = "Data Source=localhost; User ID=root; Password=Passw0rd1!; SslMode=Disabled; AllowPublicKeyRetrieval=True";

        protected override TestDatabase CreateDatabase(string databaseName) =>
            TestDatabaseBuilder.MySQLTestDatabase(ConnectionString, databaseName, ConfigurationStoreOptions, OperationalStoreOptions);
    }
}
