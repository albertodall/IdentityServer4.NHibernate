using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using IdentityServer4.NHibernate.Entities;
using IdentityServer4.NHibernate.IntegrationTests.TestStorage;
using NHibernate;
using Xunit;

namespace IdentityServer4.NHibernate.IntegrationTests.ConfigurationStore
{
    public abstract class ClientSessionFixture : IntegrationTestFixture
    {
        protected ClientSessionFixture(DatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }

        [Fact]
        public async Task Should_Add_And_Delete_Client_Scopes()
        {
            var clientId = Guid.NewGuid().ToString();

            try
            {
                await SaveClientAsync(TestDb, clientId);

                await UpdateClientAsync(TestDb, clientId, client => client.AllowedScopes.Add(new ClientScope { Scope = "test" }));

                await UpdateClientAsync(TestDb, clientId, client => client.AllowedScopes.Remove(client.AllowedScopes.First()));

                using (var session = TestDb.OpenSession())
                {
                    var client = await FindClientAsync(session, clientId);
                    client.AllowedScopes.Should().BeEmpty();
                }
            }
            finally
            {
                await CleanupTestDataAsync(TestDb);
            }
        }

        [Fact]
        public async Task Should_Add_And_Delete_Client_Redirect_Uris()
        {
            var clientId = Guid.NewGuid().ToString();

            try
            {
                await SaveClientAsync(TestDb, clientId);

                await UpdateClientAsync(TestDb, clientId, client => client.RedirectUris.Add(new ClientRedirectUri { RedirectUri = "https://redirect-uri-1" }));

                await UpdateClientAsync(TestDb, clientId, client => client.RedirectUris.Remove(client.RedirectUris.First()));

                using (var session = TestDb.OpenSession())
                {
                    var client = await FindClientAsync(session, clientId);
                    client.RedirectUris.Should().BeEmpty();
                }
            }
            finally
            {
                await CleanupTestDataAsync(TestDb);
            }
        }

        private static async Task SaveClientAsync(TestDatabase testDb, string clientId)
        {
            using (var session = testDb.OpenSession())
            {
                using (var tx = session.BeginTransaction())
                {
                    await session.SaveAsync(new Client { ClientId = clientId, ClientName = "Test Client" });
                    await tx.CommitAsync();
                }
            }
        }

        private static async Task UpdateClientAsync(TestDatabase testDb, string clientId, Action<Client> update)
        {
            using (var session = testDb.OpenSession())
            {
                using (var tx = session.BeginTransaction())
                {
                    update(await FindClientAsync(session, clientId));
                    await tx.CommitAsync();
                }
            }
        }

        private static Task<Client> FindClientAsync(ISession session, string clientId)
        {
            return session.QueryOver<Client>()
                .Where(c => c.ClientId == clientId)
                .SingleOrDefaultAsync();
        }

        private static async Task CleanupTestDataAsync(TestDatabase db)
        {
            using (var session = db.OpenSession())
            {
                using (var tx = session.BeginTransaction())
                {
                    await session.DeleteAsync("from Client c");
                    await tx.CommitAsync();
                }
            }
        }
    }

    public class ClientSessionSQLServerFixture : ClientSessionFixture, IClassFixture<SQLServerDatabaseFixture>
    {
        public ClientSessionSQLServerFixture(SQLServerDatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }
    }

    public class ClientSessionSQLiteFixture : ClientSessionFixture, IClassFixture<SQLiteDatabaseFixture>
    {
        public ClientSessionSQLiteFixture(SQLiteDatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }
    }

    public class ClientSessionSQLiteInMemoryFixture : ClientSessionFixture, IClassFixture<SQLiteInMemoryDatabaseFixture>
    {
        public ClientSessionSQLiteInMemoryFixture(SQLiteInMemoryDatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }
    }

    public class ClientSessionPostgreSQLFixture : ClientSessionFixture, IClassFixture<PostgreSQLDatabaseFixture>
    {
        public ClientSessionPostgreSQLFixture(PostgreSQLDatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }
    }

    public class ClientSessionMySqlFixture : ClientSessionFixture, IClassFixture<MySqlDatabaseFixture>
    {
        public ClientSessionMySqlFixture(MySqlDatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }
    }
}
