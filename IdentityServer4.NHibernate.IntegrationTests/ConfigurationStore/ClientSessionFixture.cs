using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using FluentAssertions;
using IdentityServer4.NHibernate.Entities;
using IdentityServer4.NHibernate.IntegrationTests.TestStorage;
using NHibernate;
using Xunit;

namespace IdentityServer4.NHibernate.IntegrationTests.ConfigurationStore
{
    public class ClientSessionFixture : IntegrationTestFixture, IClassFixture<DatabaseFixture>
    {
        public static TheoryData<TestDatabase> TestDatabases;

        static ClientSessionFixture()
        {
            TestDatabases = new TheoryData<TestDatabase>()
            {
                TestDatabaseBuilder.SQLServer2012TestDatabase(SQLServerConnectionString, $"{MethodBase.GetCurrentMethod()?.DeclaringType?.Name}_NH_Test", TestConfigurationStoreOptions, TestOperationalStoreOptions),
                TestDatabaseBuilder.SQLiteTestDatabase($"{MethodBase.GetCurrentMethod()?.DeclaringType?.Name}_NH_Test.sqlite", TestConfigurationStoreOptions, TestOperationalStoreOptions),
                TestDatabaseBuilder.SQLiteInMemoryTestDatabase($"{MethodBase.GetCurrentMethod()?.DeclaringType?.Name}_NH_Test", TestConfigurationStoreOptions, TestOperationalStoreOptions),
                TestDatabaseBuilder.PostgreSQLTestDatabase(PostgreSQLConnectionString, $"{MethodBase.GetCurrentMethod()?.DeclaringType?.Name}_NH_Test", TestConfigurationStoreOptions, TestOperationalStoreOptions),
                TestDatabaseBuilder.MySQLTestDatabase(MySQLConnectionString, $"{MethodBase.GetCurrentMethod()?.DeclaringType?.Name}_NH_Test", TestConfigurationStoreOptions, TestOperationalStoreOptions)
            };
        }

        public ClientSessionFixture(DatabaseFixture fixture)
        {
            var testDatabases = TestDatabases.Select(row => row.Data).ToList();
            fixture.TestDatabases = testDatabases;
        }

        [Theory]
        [MemberData(nameof(TestDatabases))]
        public async Task Should_Add_And_Delete_Client_Scopes(TestDatabase testDb)
        {
            var clientId = Guid.NewGuid().ToString();

            try
            {
                await SaveClientAsync(testDb, clientId);

                await UpdateClientAsync(testDb, clientId, client => client.AllowedScopes.Add(new ClientScope { Scope = "test" }));

                await UpdateClientAsync(testDb, clientId, client => client.AllowedScopes.Remove(client.AllowedScopes.First()));

                using (var session = testDb.OpenSession())
                {
                    var client = await FindClientAsync(session, clientId);
                    client.AllowedScopes.Should().BeEmpty();
                }
            }
            finally
            {
                await CleanupTestDataAsync(testDb);
            }
        }

        [Theory]
        [MemberData(nameof(TestDatabases))]
        public async Task Should_Add_And_Delete_Client_Redirect_Uris(TestDatabase testDb)
        {
            var clientId = Guid.NewGuid().ToString();

            try
            {
                await SaveClientAsync(testDb, clientId);

                await UpdateClientAsync(testDb, clientId, client => client.RedirectUris.Add(new ClientRedirectUri { RedirectUri = "https://redirect-uri-1" }));

                await UpdateClientAsync(testDb, clientId, client => client.RedirectUris.Remove(client.RedirectUris.First()));

                using (var session = testDb.OpenSession())
                {
                    var client = await FindClientAsync(session, clientId);
                    client.RedirectUris.Should().BeEmpty();
                }
            }
            finally
            {
                await CleanupTestDataAsync(testDb);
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
}
