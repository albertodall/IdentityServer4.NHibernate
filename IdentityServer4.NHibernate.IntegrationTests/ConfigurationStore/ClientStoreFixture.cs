using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using IdentityServer4.NHibernate.Extensions;
using IdentityServer4.NHibernate.IntegrationTests.TestStorage;
using IdentityServer4.NHibernate.Stores;
using IdentityServer4.Models;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace IdentityServer4.NHibernate.IntegrationTests.ConfigurationStore
{
    public abstract class ClientStoreFixture : IntegrationTestFixture
    {
        protected ClientStoreFixture(DatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }

        [Fact]
        public async Task Should_Retrieve_Client_If_It_Exists()
        {
            var testClient = new Client()
            {
                ClientId = Guid.NewGuid().ToString(),
                ClientName = "Test Client"
            };

            using (var session = TestDb.OpenSession())
            {
                await session.SaveAsync(testClient.ToEntity());
                await session.FlushAsync();
            }

            Client requestedClient;
            using (var session = TestDb.OpenSession())
            {
                var store = new ClientStore(session, NullLogger<ClientStore>.Instance);
                requestedClient = await store.FindClientByIdAsync(testClient.ClientId);
            }

            requestedClient.Should().NotBeNull();
        }

        [Fact]
        public async Task Should_Not_Retrieve_Non_Existing_Client()
        {
            Client requestedClient;
            using (var session = TestDb.OpenSession())
            {
                var store = new ClientStore(session, NullLogger<ClientStore>.Instance);
                requestedClient = await store.FindClientByIdAsync("not_existing_client");
            }

            requestedClient.Should().BeNull();
        }

        [Fact]
        public async Task Should_Not_Retrieve_Client_With_Different_Case()
        {
            var testClient = new Client()
            {
                ClientId = Guid.NewGuid().ToString(),
                ClientName = "Test Client"
            };

            using (var session = TestDb.OpenSession())
            {
                await session.SaveAsync(testClient.ToEntity());
                await session.FlushAsync();
            }

            Client requestedClient;
            using (var session = TestDb.OpenSession())
            {
                var store = new ClientStore(session, NullLogger<ClientStore>.Instance);
                requestedClient = await store.FindClientByIdAsync(testClient.ClientId.ToUpperInvariant());
            }

            requestedClient.Should().BeNull();
        }

        [Fact]
        public async Task Should_Retrieve_Client_With_Grant_Types()
        {
            var testClient = new Client()
            {
                ClientId = Guid.NewGuid().ToString(),
                ClientName = "Test Client with Grant Types",
                AllowedGrantTypes =
                {
                    "grant_1",
                    "grant_2",
                    "grant_3",
                }
            };

            using (var session = TestDb.OpenSession())
            {
                var entityToSave = testClient.ToEntity();
                await session.SaveAsync(entityToSave);
                await session.FlushAsync();
            }

            Client requestedClient;
            using (var session = TestDb.OpenSession())
            {
                var store = new ClientStore(session, NullLogger<ClientStore>.Instance);
                requestedClient = await store.FindClientByIdAsync(testClient.ClientId);
            }

            requestedClient.Should().NotBeNull();
            requestedClient.AllowedGrantTypes.Count.Should().Be(3);
        }

        [Fact]
        public async Task Should_Retrieve_Client_With_Client_Secrets()
        {
            var testClient = new Client()
            {
                ClientId = Guid.NewGuid().ToString(),
                ClientName = "Test Client with Client Secrets",
                ClientSecrets = new List<Secret>()
                {
                    new Secret("secret1", "secret 1"),
                    new Secret("secret2", "secret 2"),
                    new Secret("secret3", "secret 3"),
                }
            };

            using (var session = TestDb.OpenSession())
            {
                var entityToSave = testClient.ToEntity();
                await session.SaveAsync(entityToSave);
                await session.FlushAsync();
            }

            Client requestedClient;
            using (var session = TestDb.OpenSession())
            {
                var store = new ClientStore(session, NullLogger<ClientStore>.Instance);
                requestedClient = await store.FindClientByIdAsync(testClient.ClientId);
            }

            requestedClient.Should().NotBeNull();
            requestedClient.ClientSecrets.Count.Should().Be(3);
        }

        [Fact]
        public async Task Should_Retrieve_Expired_Client_Secret_As_Expired()
        {
            var expiration = DateTime.UtcNow.AddMinutes(-30).TruncateToSeconds();
            var testClient = new Client()
            {
                ClientId = Guid.NewGuid().ToString(),
                ClientName = "Test Client with an expired secret",
                ClientSecrets = { new Secret("secret", expiration) }
            };

            using (var session = TestDb.OpenSession())
            {
                await session.SaveAsync(testClient.ToEntity());
                await session.FlushAsync();
            }

            Client requestedClient;
            using (var session = TestDb.OpenSession())
            {
                var store = new ClientStore(session, NullLogger<ClientStore>.Instance);
                requestedClient = await store.FindClientByIdAsync(testClient.ClientId);
            }

            requestedClient.ClientSecrets.Should().ContainSingle()
                .Which.Expiration.Should().Be(expiration).And.BeBefore(DateTime.UtcNow);
        }

        [Fact]
        public async Task Should_Retrieve_Client_With_Redirect_Uris()
        {
            var testClient = new Client()
            {
                ClientId = Guid.NewGuid().ToString(),
                ClientName = "Test Client with Redirect Uris",
                RedirectUris =
                {
                    @"http://redirect/uri/1",
                    @"http://redirect/uri/2",
                    @"http://redirect/uri/3"
                }
            };

            using (var session = TestDb.OpenSession())
            {
                var entityToSave = testClient.ToEntity();
                await session.SaveAsync(entityToSave);
                await session.FlushAsync();
            }

            Client requestedClient;
            using (var session = TestDb.OpenSession())
            {
                var store = new ClientStore(session, NullLogger<ClientStore>.Instance);
                requestedClient = await store.FindClientByIdAsync(testClient.ClientId);
            }

            requestedClient.Should().NotBeNull();
            requestedClient.RedirectUris.Count.Should().Be(3);
        }

        [Fact]
        public async Task Should_Retrieve_Client_With_PostLogout_Redirect_Uris()
        {
            var testClient = new Client()
            {
                ClientId = Guid.NewGuid().ToString(),
                ClientName = "Test Client with PostLogout Redirect Uris",
                PostLogoutRedirectUris =
                {
                    @"http://postlogout/redirect/uri/1",
                    @"http://postlogout/redirect/uri/2",
                    @"http://postlogout/redirect/uri/3"
                }
            };

            using (var session = TestDb.OpenSession())
            {
                var entityToSave = testClient.ToEntity();
                await session.SaveAsync(entityToSave);
                await session.FlushAsync();
            }

            Client requestedClient;
            using (var session = TestDb.OpenSession())
            {
                var store = new ClientStore(session, NullLogger<ClientStore>.Instance);
                requestedClient = await store.FindClientByIdAsync(testClient.ClientId);
            }

            requestedClient.Should().NotBeNull();
            requestedClient.PostLogoutRedirectUris.Count.Should().Be(3);
        }

        [Fact]
        public async Task Should_Retrieve_Client_With_Allowed_Scopes()
        {
            var testClient = new Client()
            {
                ClientId = Guid.NewGuid().ToString(),
                ClientName = "Test Client with Allowed Scopes",
                AllowedScopes =
                {
                    "scope1",
                    "scope2",
                    "scope3"
                }
            };

            using (var session = TestDb.OpenSession())
            {
                var entityToSave = testClient.ToEntity();
                await session.SaveAsync(entityToSave);
                await session.FlushAsync();
            }

            Client requestedClient;
            using (var session = TestDb.OpenSession())
            {
                var store = new ClientStore(session, NullLogger<ClientStore>.Instance);
                requestedClient = await store.FindClientByIdAsync(testClient.ClientId);
            }

            requestedClient.Should().NotBeNull();
            requestedClient.AllowedScopes.Count.Should().Be(3);
        }

        [Fact]
        public async Task Should_Retrieve_Client_With_Provider_Restrictions()
        {
            var testClient = new Client()
            {
                ClientId = Guid.NewGuid().ToString(),
                ClientName = "Test Client with Provider Restrictions",
                IdentityProviderRestrictions =
                {
                    "restriction_1",
                    "restriction_2",
                    "restriction_3"
                }
            };

            using (var session = TestDb.OpenSession())
            {
                var entityToSave = testClient.ToEntity();
                await session.SaveAsync(entityToSave);
                await session.FlushAsync();
            }

            Client requestedClient;
            using (var session = TestDb.OpenSession())
            {
                var store = new ClientStore(session, NullLogger<ClientStore>.Instance);
                requestedClient = await store.FindClientByIdAsync(testClient.ClientId);
            }

            requestedClient.Should().NotBeNull();
            requestedClient.IdentityProviderRestrictions.Count.Should().Be(3);
        }

        [Fact]
        public async Task Should_Retrieve_Client_With_Claims()
        {
            var testClient = new Client()
            {
                ClientId = Guid.NewGuid().ToString(),
                ClientName = "Test Client with Claims",
                Claims =
                {
                    new ClientClaim("type1", "value1"),
                    new ClientClaim("type2", "value2"),
                    new ClientClaim("type3", "value3")
                }
            };

            using (var session = TestDb.OpenSession())
            {
                var entityToSave = testClient.ToEntity();
                await session.SaveAsync(entityToSave);
                await session.FlushAsync();
            }

            Client requestedClient;
            using (var session = TestDb.OpenSession())
            {
                var store = new ClientStore(session, NullLogger<ClientStore>.Instance);
                requestedClient = await store.FindClientByIdAsync(testClient.ClientId);
            }

            requestedClient.Should().NotBeNull();
            requestedClient.Claims.Count.Should().Be(3);
        }

        [Fact]
        public async Task Should_Retrieve_Client_With_Allowed_Cors_Origins()
        {
            var testClient = new Client()
            {
                ClientId = Guid.NewGuid().ToString(),
                ClientName = "Test Client with CORS Origins",
                AllowedCorsOrigins =
                {
                    "*.tld1",
                    "*.tld2",
                    "*.tld3"
                }
            };

            using (var session = TestDb.OpenSession())
            {
                await session.SaveAsync(testClient.ToEntity());
                await session.FlushAsync();
            }

            Client requestedClient;
            using (var session = TestDb.OpenSession())
            {
                var store = new ClientStore(session, NullLogger<ClientStore>.Instance);
                requestedClient = await store.FindClientByIdAsync(testClient.ClientId);
            }

            requestedClient.Should().NotBeNull();
            requestedClient.AllowedCorsOrigins.Count.Should().Be(3);
        }

        [Fact]
        public async Task Should_Retrieve_Client_With_Properties()
        {
            var testClient = new Client()
            {
                ClientId = Guid.NewGuid().ToString(),
                ClientName = "Test Client with Properties",
                Properties =
                {
                    { "prop1", "val1" },
                    { "prop2", "val2" },
                    { "prop3", "val3" }
                }
            };

            using (var session = TestDb.OpenSession())
            {
                await session.SaveAsync(testClient.ToEntity());
                await session.FlushAsync();
            }

            Client requestedClient;
            using (var session = TestDb.OpenSession())
            {
                var store = new ClientStore(session, NullLogger<ClientStore>.Instance);
                requestedClient = await store.FindClientByIdAsync(testClient.ClientId);
            }

            requestedClient.Should().NotBeNull();
            requestedClient.Properties.Count.Should().Be(3);
        }

        [Fact]
        public async Task Should_Retrieve_Client_With_All_Its_Collections()
        {
            var testClient = new Client
            {
                ClientId = Guid.NewGuid().ToString(),
                ClientName = "Properties Test Client",
                AllowedCorsOrigins = { "https://localhost" },
                AllowedGrantTypes = GrantTypes.HybridAndClientCredentials,
                AllowedScopes = { "openid", "profile", "api1" },
                Claims = { new ClientClaim("test", "value") },
                ClientSecrets = { new Secret("secret".Sha256()) },
                IdentityProviderRestrictions = { "AD" },
                PostLogoutRedirectUris = { "https://locahost/signout-callback" },
                Properties = { { "foo1", "bar1" }, { "foo2", "bar2" } },
                RedirectUris = { "https://locahost/signin" }
            };

            var requestedClient = await SaveAndRetrieveClientAsync(TestDb, testClient);

            requestedClient.Should().BeEquivalentTo(testClient);
        }

        [Fact]
        public async Task Should_Retrieve_Client_With_Many_Collections_In_Under_Five_Seconds()
        {
            var testClient = new Client
            {
                ClientId = Guid.NewGuid().ToString(),
                ClientName = "Test client with URIs",
                AllowedScopes = { "openid", "profile", "api1" },
                AllowedGrantTypes = GrantTypes.CodeAndClientCredentials
            };

            for (var i = 0; i < 50; i++)
            {
                testClient.RedirectUris.Add($"https://localhost/{i}");
                testClient.PostLogoutRedirectUris.Add($"https://localhost/{i}");
                testClient.AllowedCorsOrigins.Add($"https://localhost:{i}");
            }

            using (var session = TestDb.OpenSession())
            using (var tx = session.BeginTransaction())
            {
                await session.SaveAsync(testClient.ToEntity());
                for (var i = 0; i < 50; i++)
                {
                    await session.SaveAsync(new Client
                    {
                        ClientId = testClient.ClientId + i,
                        ClientName = testClient.ClientName,
                        AllowedScopes = testClient.AllowedScopes,
                        AllowedGrantTypes = testClient.AllowedGrantTypes,
                        RedirectUris = testClient.RedirectUris,
                        PostLogoutRedirectUris = testClient.PostLogoutRedirectUris,
                        AllowedCorsOrigins = testClient.AllowedCorsOrigins
                    }.ToEntity());
                }
                await tx.CommitAsync();
            }

            using (var session = TestDb.OpenSession())
            {
                var store = new ClientStore(session, NullLogger<ClientStore>.Instance);
                var findClient = store.FindClientByIdAsync(testClient.ClientId);

                (await Task.WhenAny(findClient, Task.Delay(TimeSpan.FromSeconds(5)))).Should().BeSameAs(findClient);
                (await findClient).Should().BeEquivalentTo(testClient);
            }
        }

        private static async Task<Client> SaveAndRetrieveClientAsync(TestDatabase testDb, Client testClient)
        {
            using (var session = testDb.OpenSession())
            {
                await session.SaveAsync(testClient.ToEntity());
                await session.FlushAsync();
            }

            using (var session = testDb.OpenSession())
            {
                var store = new ClientStore(session, NullLogger<ClientStore>.Instance);
                return await store.FindClientByIdAsync(testClient.ClientId);
            }
        }

        protected override async Task CleanupTestDataAsync()
        {
            using (var session = TestDb.OpenSession())
            {
                using (var tx = session.BeginTransaction())
                {
                    await session.DeleteAsync("from Client c");
                    await tx.CommitAsync();
                }
            }
        }
    }

    public class ClientStoreSQLServerFixture : ClientStoreFixture, IClassFixture<SQLServerDatabaseFixture>
    {
        public ClientStoreSQLServerFixture(SQLServerDatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }
    }

    public class ClientStoreSQLiteFixture : ClientStoreFixture, IClassFixture<SQLiteDatabaseFixture>
    {
        public ClientStoreSQLiteFixture(SQLiteDatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }
    }

    public class ClientStoreSQLiteInMemoryFixture : ClientStoreFixture, IClassFixture<SQLiteInMemoryDatabaseFixture>
    {
        public ClientStoreSQLiteInMemoryFixture(SQLiteInMemoryDatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }
    }

    public class ClientStorePostgreSQLFixture : ClientStoreFixture, IClassFixture<PostgreSQLDatabaseFixture>
    {
        public ClientStorePostgreSQLFixture(PostgreSQLDatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }
    }

    public class ClientStoreMySqlFixture : ClientStoreFixture, IClassFixture<MySqlDatabaseFixture>
    {
        public ClientStoreMySqlFixture(MySqlDatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }
    }
}
