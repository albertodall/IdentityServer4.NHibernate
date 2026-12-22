using System;
using System.Threading;
using System.Threading.Tasks;
using NHibernate;
using NHibernate.Dialect;
using NHibernate.Tool.hbm2ddl;

namespace IdentityServer4.NHibernate.IntegrationTests.TestStorage
{
    /// <summary>
    /// Database used by integration tests, created and dropped around each test class.
    /// </summary>
    public abstract class TestDatabase
    {
        protected TestDatabase(string connectionString, string databaseName, global::NHibernate.Cfg.Configuration config)
        {
            ConnectionString = connectionString ?? throw new ArgumentException(nameof(connectionString));
            DatabaseName = databaseName ?? throw new ArgumentNullException(nameof(databaseName));
            DbConfig = config ?? throw new ArgumentNullException(nameof(config));
        }

        /// <summary>
        /// Session factory bound to the test database; available after <see cref="CreateAsync"/>.
        /// </summary>
        public ISessionFactory SessionFactory { get; private set; }

        protected string ConnectionString { get; }

        protected string DatabaseName { get; }

        protected global::NHibernate.Cfg.Configuration DbConfig { get; }

        /// <summary>
        /// Creates the physical database, without schema.
        /// </summary>
        public abstract void CreateEmptyDatabase();

        /// <summary>
        /// Drops the physical database, if it exists.
        /// </summary>
        public abstract void DropIfExists();

        /// <summary>
        /// Opens a session on the test database.
        /// </summary>
        public virtual ISession OpenSession()
        {
            return SessionFactory.OpenSession();
        }

        /// <summary>
        /// Opens a stateless session on the test database.
        /// </summary>
        public virtual IStatelessSession OpenStatelessSession()
        {
            return SessionFactory.OpenStatelessSession();
        }

        /// <summary>
        /// Recreates the database, builds the session factory and exports the schema.
        /// </summary>
        public async Task CreateAsync(CancellationToken cancellationToken)
        {
            try
            {
                DropIfExists();
                CreateEmptyDatabase();
                SchemaMetadataUpdater.QuoteTableAndColumns(DbConfig, Dialect.GetDialect(DbConfig.Properties));
                SessionFactory = DbConfig.BuildSessionFactory();
                await ExportSchemaAsync(cancellationToken);
            }
            catch
            {
                DropIfExists();
                throw;
            }
        }

        /// <summary>
        /// Closes the session factory and drops the database.
        /// </summary>
        public async Task DropAsync(CancellationToken cancellationToken)
        {
            if (SessionFactory != null)
            {
                // Database objects are dropped when the Session Factory is closed
                await SessionFactory.CloseAsync(cancellationToken);
            }
            DropIfExists();
        }

        /// <summary>
        /// Creates the schema objects in the test database.
        /// </summary>
        protected virtual Task ExportSchemaAsync(CancellationToken cancellationToken)
        {
            return new SchemaExport(DbConfig).ExecuteAsync(false, true, false, cancellationToken);
        }
    }
}
