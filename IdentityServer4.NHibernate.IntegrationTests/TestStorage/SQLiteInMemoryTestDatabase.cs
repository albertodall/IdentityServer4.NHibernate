using System.Data.Common;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using NHibernate;
using NHibernate.Engine;
using NHibernate.Tool.hbm2ddl;

namespace IdentityServer4.NHibernate.IntegrationTests.TestStorage
{
    /// <summary>
    /// In-memory SQLite test database, with no physical database to create or drop.
    /// </summary>
    internal class SQLiteInMemoryTestDatabase : TestDatabase
    {
        public SQLiteInMemoryTestDatabase(global::NHibernate.Cfg.Configuration config)
            : base(string.Empty, string.Empty, config)
        { }

        /// <summary>
        /// Connection that keeps the in-memory database alive; shared by all sessions.
        /// </summary>
        public DbConnection ActiveConnection { get; private set; }

        public override void DropIfExists() { }

        public override void CreateEmptyDatabase() { }

        /// <summary>
        /// Opens a session on <see cref="ActiveConnection"/>.
        /// </summary>
        public override ISession OpenSession()
        {
            return SessionFactory.WithOptions().Connection(ActiveConnection).OpenSession();
        }

        /// <summary>
        /// Opens a stateless session on <see cref="ActiveConnection"/>.
        /// </summary>
        public override IStatelessSession OpenStatelessSession()
        {
            return SessionFactory.OpenStatelessSession(ActiveConnection);
        }

        /// <summary>
        /// Opens <see cref="ActiveConnection"/> and creates the schema through it.
        /// </summary>
        protected override Task ExportSchemaAsync(CancellationToken cancellationToken)
        {
            ActiveConnection = ((ISessionFactoryImplementor)SessionFactory).ConnectionProvider.GetConnection();
            return new SchemaExport(DbConfig).ExecuteAsync(false, true, false, ActiveConnection, TextWriter.Null, cancellationToken);
        }
    }
}
