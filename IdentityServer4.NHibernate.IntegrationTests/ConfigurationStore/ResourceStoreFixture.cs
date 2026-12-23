using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using IdentityModel;
using IdentityServer4.Models;
using IdentityServer4.NHibernate.Extensions;
using IdentityServer4.NHibernate.Stores;
using Microsoft.Extensions.Logging.Abstractions;
using FluentAssertions;
using Xunit;

namespace IdentityServer4.NHibernate.IntegrationTests.ConfigurationStore
{
    public abstract class ResourceStoreFixture : IntegrationTestFixture
    {
        protected ResourceStoreFixture(DatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }

        [Fact]
        public async Task Should_Retrieve_Existing_Api_Resources_By_Scope_Names()
        {
            var testApiResource1 = CreateTestApiResource("test_api_resource1", new [] { "ar1_userclaim1", "ar1_userclaim2" });
            var testApiScope1 = CreateTestApiScopeForResource("test_api_scope1", new[] { "as_user_scope1" });
            testApiResource1.Scopes.Add(testApiScope1.Name);

            using (var session = TestDb.OpenSession())
            {
                await session.SaveAsync(testApiResource1.ToEntity());
                await session.SaveAsync(testApiScope1.ToEntity());
                await session.FlushAsync();
            }

            IEnumerable<ApiResource> resources;
            using (var session = TestDb.OpenSession())
            {
                var store = new ResourceStore(session, NullLogger<ResourceStore>.Instance);
                resources = (await store.FindApiResourcesByScopeNameAsync(new[] { testApiScope1.Name })).ToList();
            }

            resources.Count().Should().Be(1);
            resources.First().Name.Should().Be("test_api_resource1");
            resources.First().Scopes.Count.Should().Be(1);
            resources.First().Scopes.First().Should().Be("test_api_scope1");
        }

        [Fact]
        public async Task Should_Retrieve_Requested_Api_Resources_By_Scope_Names()
        {
            const string testScope1 = "ar2_scope1";
            const string testScope2 = "ar2_scope2";
            const string testScope3 = "ar2_scope3";

            var testApiResource1 = CreateTestApiResource("test_api_resource2", new[] { testScope1, testScope2 });
            var testApiScope1 = CreateTestApiScopeForResource(testScope1, new[] { "u_scope3", "u_scope4" });
            var testApiScope2 = CreateTestApiScopeForResource(testScope2, new[] { "u_scope5", "u_scope6" });
            testApiResource1.Scopes.Add(testApiScope1.Name);
            testApiResource1.Scopes.Add(testApiScope2.Name);

            var testApiResource2 = CreateTestApiResource("test_api_resource3", new[] { testScope3 });
            var testApiScope3 = CreateTestApiScopeForResource(testScope3, new[] { "u_scope7", "u_scope8" });
            testApiResource2.Scopes.Add(testApiScope3.Name);

            using (var session = TestDb.OpenSession())
            {
                await session.SaveAsync(testApiResource1.ToEntity());
                await session.SaveAsync(testApiResource2.ToEntity());
                await session.SaveAsync(testApiScope1.ToEntity());
                await session.SaveAsync(testApiScope2.ToEntity());
                await session.SaveAsync(testApiScope3.ToEntity());
                await session.FlushAsync();
            }

            IEnumerable<ApiResource> resources;
            using (var session = TestDb.OpenSession())
            {
                var store = new ResourceStore(session, NullLogger<ResourceStore>.Instance);
                resources = (await store.FindApiResourcesByScopeNameAsync(new[] { testScope1, testScope2 })).ToList();
            }

            resources.Count().Should().Be(1);
            resources.First().Scopes.Count.Should().Be(2);
        }

        [Fact]
        public async Task Should_Retrieve_All_Api_Resources_By_Scope_Names()
        {
            var testScope1 = Guid.NewGuid().ToString();
            var testScope2 = Guid.NewGuid().ToString();
            var testScope3 = Guid.NewGuid().ToString();

            var testApiResource1 = CreateTestApiResource(Guid.NewGuid().ToString(), new[] { "user_claim1", "user_claim2" });
            var testApiScope1 = CreateTestApiScopeForResource(testScope1, new[] { "as1_user_claim1" });
            var testApiScope2 = CreateTestApiScopeForResource(testScope2, new[] { "as2_user_claim1" });
            testApiResource1.Scopes.Add(testApiScope1.Name);
            testApiResource1.Scopes.Add(testApiScope2.Name);
            var testApiResource2 = CreateTestApiResource(Guid.NewGuid().ToString(), new[] { "user_claim3" });
            var testApiScope3 = CreateTestApiScopeForResource(testScope3, new[] { "as3_user_claim1" });
            testApiResource2.Scopes.Add(testApiScope3.Name);

            using (var session = TestDb.OpenSession())
            {
                await session.SaveAsync(testApiResource1.ToEntity());
                await session.SaveAsync(testApiResource2.ToEntity());
                await session.SaveAsync(testApiScope1.ToEntity());
                await session.SaveAsync(testApiScope2.ToEntity());
                await session.SaveAsync(testApiScope3.ToEntity());
                await session.FlushAsync();
            }

            IEnumerable<ApiResource> resources;
            using (var session = TestDb.OpenSession())
            {
                var store = new ResourceStore(session, NullLogger<ResourceStore>.Instance);
                resources = await store.FindApiResourcesByScopeNameAsync(new[] { testScope1, testScope2, testScope3 });
            }

            resources.ToList().Count.Should().Be(2);
        }

        [Fact]
        public async Task Should_Not_Retrieve_Api_Resources_With_Unexisting_Scope_Name()
        {
            var testApiResource = CreateTestApiResource("test_api_resource", new[] { "ar_userclaim" });

            using (var session = TestDb.OpenSession())
            {
                await session.SaveAsync(testApiResource.ToEntity());
                await session.FlushAsync();
            }

            IEnumerable<ApiResource> resources;
            using (var session = TestDb.OpenSession())
            {
                var store = new ResourceStore(session, NullLogger<ResourceStore>.Instance);
                resources = await store.FindApiResourcesByScopeNameAsync(new[] {"non_existing_scope"});
            }

            resources.ToList().Should().BeEmpty();
        }

        [Fact]
        public async Task Should_Retrieve_Existing_Api_Resource_By_Name()
        {
            var testApiResource = CreateTestApiResource("test_api_resource4", new[] { "ar4_user_claim1" });
            var testApiScope = CreateTestApiScopeForResource("ar4_scope", new[] { "ar4scope_user_claim" });
            testApiResource.Scopes.Add(testApiScope.Name);

            using (var session = TestDb.OpenSession())
            {
                await session.SaveAsync(testApiResource.ToEntity());
                await session.SaveAsync(testApiScope.ToEntity());
                await session.FlushAsync();
            }

            ApiResource resource;
            using (var session = TestDb.OpenSession())
            {
                var store = new ResourceStore(session, NullLogger<ResourceStore>.Instance);
                resource = (await store.FindApiResourcesByNameAsync(new[] { testApiResource.Name })).SingleOrDefault();
            }

            resource.Should().NotBeNull();
            resource?.Name.Should().Be("test_api_resource4");
            resource?.ApiSecrets.Should().NotBeEmpty();
            resource?.Scopes.Should().NotBeEmpty();
            resource?.Scopes.Count.Should().Be(1);
        }

        [Fact]
        public async Task Should_Retrieve_Requested_Api_Resource_By_Name()
        {
            var testApiResource1 = CreateTestApiResource("test_api_resource5", new[] { "ar5_user_scope1" });
            var testApiResource2 = CreateTestApiResource("test_api_resource6", new[] { "ar6_user_scope1" });

            using (var session = TestDb.OpenSession())
            {
                await session.SaveAsync(testApiResource1.ToEntity());
                await session.SaveAsync(testApiResource2.ToEntity());
                await session.FlushAsync();
            }

            IEnumerable<ApiResource> resources;
            using (var session = TestDb.OpenSession())
            {
                var store = new ResourceStore(session, NullLogger<ResourceStore>.Instance);
                resources = (await store.FindApiResourcesByNameAsync(new[] { testApiResource1.Name })).ToList();
            }

            resources.Count().Should().Be(1);
            resources.First().Name.Should().Be("test_api_resource5");
        }

        [Fact]
        public async Task Should_Retrieve_Expired_Api_Resource_Secret_As_Expired()
        {
            var expiration = DateTime.UtcNow.AddMinutes(-30).TruncateToSeconds();
            var testApiResource = new ApiResource(Guid.NewGuid().ToString())
            {
                ApiSecrets = { new Secret("secret", expiration) }
            };

            using (var session = TestDb.OpenSession())
            {
                await session.SaveAsync(testApiResource.ToEntity());
                await session.FlushAsync();
            }

            IEnumerable<ApiResource> resources;
            using (var session = TestDb.OpenSession())
            {
                var store = new ResourceStore(session, NullLogger<ResourceStore>.Instance);
                resources = await store.FindApiResourcesByNameAsync(new[] { testApiResource.Name });
            }

            resources.Should().ContainSingle()
                .Which.ApiSecrets.Should().ContainSingle()
                .Which.Expiration.Should().Be(expiration).And.BeBefore(DateTime.UtcNow);
        }

        [Fact]
        public async Task Should_Not_Retrieve_Non_Existing_Api_Resource()
        {
            ApiResource resource;
            using (var session = TestDb.OpenSession())
            {
                var store = new ResourceStore(session, NullLogger<ResourceStore>.Instance);
                resource = (await store.FindApiResourcesByNameAsync(new [] { "non_existing_api_resource" })).SingleOrDefault();
            }

            resource.Should().BeNull();
        }

        [Fact]
        public async Task Should_Retrieve_All_Resources_Including_Hidden_Ones()
        {
            var visibleIdentityResource = CreateTestIdentityResource("identity_visible");
            var visibleApiResource = CreateTestApiResource("api_visible", new[] { Guid.NewGuid().ToString() });
            var visibleApiScope = CreateTestApiScopeForResource("api_visible_scope", new[] { Guid.NewGuid().ToString() });
            visibleApiResource.Scopes.Add(visibleApiScope.Name);
            var hiddenIdentityResource = new IdentityResource()
            {
                Name = "identity_hidden",
                ShowInDiscoveryDocument = false
            };
            var hiddenApiResource = new ApiResource()
            {
                Name = "api_hidden",
                Scopes = { Guid.NewGuid().ToString() },
                ShowInDiscoveryDocument = false
            };
            var hiddenApiScope = new ApiScope()
            {
                Name = "api_scope_hidden",
                ShowInDiscoveryDocument = false
            };

            using (var session = TestDb.OpenSession())
            {
                await session.SaveAsync(visibleIdentityResource.ToEntity());
                await session.SaveAsync(visibleApiResource.ToEntity());
                await session.SaveAsync(visibleApiScope.ToEntity());

                await session.SaveAsync(hiddenIdentityResource.ToEntity());
                await session.SaveAsync(hiddenApiResource.ToEntity());
                await session.SaveAsync(hiddenApiScope.ToEntity());

                await session.FlushAsync();
            }

            Resources resources;
            using (var session = TestDb.OpenSession())
            {
                var store = new ResourceStore(session, NullLogger<ResourceStore>.Instance);
                resources = await store.GetAllResourcesAsync();
            }

            resources.Should().NotBeNull();
            resources.IdentityResources.Should().NotBeEmpty();
            resources.IdentityResources.Count.Should().Be(2);
            resources.ApiResources.Should().NotBeEmpty();
            resources.ApiResources.Count.Should().Be(2);
            resources.ApiScopes.Should().NotBeEmpty();
            resources.ApiScopes.Count.Should().Be(2);

            resources.IdentityResources.Any(ir => ir.Name == visibleIdentityResource.Name).Should().BeTrue();
            resources.IdentityResources.Any(ir => ir.Name == hiddenIdentityResource.Name).Should().BeTrue();

            resources.ApiResources.Any(ar => ar.Name == visibleApiResource.Name).Should().BeTrue();
            resources.ApiResources.Any(ar => ar.Name == hiddenApiResource.Name).Should().BeTrue();

            resources.ApiScopes.Any(s => s.Name == visibleApiScope.Name).Should().BeTrue();
            resources.ApiScopes.Any(s => s.Name == hiddenApiScope.Name).Should().BeTrue();
        }

        [Fact]
        public async Task Should_Retrieve_All_Resources_With_More_Than_One_Api_Scope()
        {
            var testIdentityResource = CreateTestIdentityResource("identity_resource_1");
            var testApiResource = CreateTestApiResource("test_api_resource_1", new[] {"user_claim1", "user_claim2"});
            var testApiScope1 = CreateTestApiScopeForResource("user_scope1", new[] { "user_scope1_claim1", "user_scope1_claim2" });
            var testApiScope2 = CreateTestApiScopeForResource("user_scope2", new[] { "user_scope2_claim1" });
            testApiResource.Scopes.Add(testApiScope1.Name);
            testApiResource.Scopes.Add(testApiScope2.Name);

            using (var session = TestDb.OpenSession())
            {
                await session.SaveAsync(testIdentityResource.ToEntity());
                await session.SaveAsync(testApiResource.ToEntity());
                await session.SaveAsync(testApiScope1.ToEntity());
                await session.SaveAsync(testApiScope2.ToEntity());
                await session.FlushAsync();
            }

            Resources resources;
            using (var session = TestDb.OpenSession())
            {
                var store = new ResourceStore(session, NullLogger<ResourceStore>.Instance);
                resources = await store.GetAllResourcesAsync();
            }

            resources.Should().NotBeNull();
            resources.IdentityResources.Should().NotBeEmpty();
            resources.IdentityResources.Count.Should().Be(1);
            resources.ApiResources.Should().NotBeEmpty();
            resources.ApiResources.Count.Should().Be(1);
            resources.ApiResources.First().Scopes.Count.Should().Be(2);
        }

        [Fact]
        public async Task Should_Retrieve_Identity_Resource_And_Its_Claims_By_Scope()
        {
            const string testIdentityResourceName = "idres1";
            var testIdentityResource = CreateTestIdentityResource(testIdentityResourceName);

            using (var session = TestDb.OpenSession())
            {
                await session.SaveAsync(testIdentityResource.ToEntity());
                await session.FlushAsync();
            }

            IEnumerable<IdentityResource> resources;
            using (var session = TestDb.OpenSession())
            {
                var store = new ResourceStore(session, NullLogger<ResourceStore>.Instance);
                resources = (await store.FindIdentityResourcesByScopeNameAsync(new[] { testIdentityResourceName })).ToList();
            }

            resources.Should().NotBeEmpty();
            resources.Count().Should().Be(1);
            resources.First().Name.Should().Be(testIdentityResourceName);
            resources.First().UserClaims.Count.Should().Be(2);
        }

        [Fact]
        public async Task Should_Retrieve_Only_Requested_Identity_Resources()
        {
            var testIdentityResource1 = CreateTestIdentityResource(Guid.NewGuid().ToString());
            var testIdentityResource2 = CreateTestIdentityResource(Guid.NewGuid().ToString());

            using (var session = TestDb.OpenSession())
            {
                await session.SaveAsync(testIdentityResource1.ToEntity());
                await session.SaveAsync(testIdentityResource2.ToEntity());
                await session.FlushAsync();
            }

            IEnumerable<IdentityResource> resources;
            using (var session = TestDb.OpenSession())
            {
                var store = new ResourceStore(session, NullLogger<ResourceStore>.Instance);
                resources = (await store.FindIdentityResourcesByScopeNameAsync(new[] { testIdentityResource1.Name }))
                    .ToList();
            }

            resources.Should().NotBeEmpty();
            resources.Count().Should().Be(1);
        }

        [Fact]
        public async Task Should_Retrieve_Api_Scope_And_Its_Claims_By_Name()
        {
            var testApiScope = CreateTestApiScopeForResource(Guid.NewGuid().ToString(), new[] { Guid.NewGuid().ToString(), Guid.NewGuid().ToString() });

            using (var session = TestDb.OpenSession())
            {
                await session.SaveAsync(testApiScope.ToEntity());
                await session.FlushAsync();
            }

            IList<ApiScope> scopes;
            using (var session = TestDb.OpenSession())
            {
                var store = new ResourceStore(session, NullLogger<ResourceStore>.Instance);
                scopes = (await store.FindApiScopesByNameAsync(new[] { testApiScope.Name })).ToList();
            }

            scopes.Should().ContainSingle();
            scopes.Single().Name.Should().Be(testApiScope.Name);
            scopes.Single().UserClaims.Should().BeEquivalentTo(testApiScope.UserClaims);
        }

        [Fact]
        public async Task Should_Retrieve_Only_Requested_Api_Scopes()
        {
            var testApiScope = CreateTestApiScopeForResource(Guid.NewGuid().ToString(), new[] { Guid.NewGuid().ToString(), Guid.NewGuid().ToString() });
            var otherApiScope = CreateTestApiScopeForResource(Guid.NewGuid().ToString(), new[] { Guid.NewGuid().ToString(), Guid.NewGuid().ToString() });

            using (var session = TestDb.OpenSession())
            {
                await session.SaveAsync(testApiScope.ToEntity());
                await session.SaveAsync(otherApiScope.ToEntity());
                await session.FlushAsync();
            }

            IList<ApiScope> scopes;
            using (var session = TestDb.OpenSession())
            {
                var store = new ResourceStore(session, NullLogger<ResourceStore>.Instance);
                scopes = (await store.FindApiScopesByNameAsync(new[] { testApiScope.Name })).ToList();
            }

            scopes.Select(s => s.Name).Should().Equal(testApiScope.Name);
        }

        [Fact]
        public async Task Should_Throw_If_Api_Resource_Names_Are_Null()
        {
            using (var session = TestDb.OpenSession())
            {
                var store = new ResourceStore(session, NullLogger<ResourceStore>.Instance);
                await store.Invoking(s => s.FindApiResourcesByNameAsync(null))
                    .Should().ThrowAsync<ArgumentNullException>()
                    .WithParameterName("apiResourceNames");
            }
        }

        [Fact]
        public async Task Should_Not_Retrieve_Api_Resources_With_Different_Case()
        {
            var testApiResource = CreateTestApiResource(Guid.NewGuid().ToString(), new[] { "user_claim" });
            var testApiScope = CreateTestApiScopeForResource(Guid.NewGuid().ToString(), new[] { "scope_user_claim" });
            testApiResource.Scopes.Add(testApiScope.Name);

            using (var session = TestDb.OpenSession())
            {
                await session.SaveAsync(testApiResource.ToEntity());
                await session.SaveAsync(testApiScope.ToEntity());
                await session.FlushAsync();
            }

            IList<ApiResource> resourcesByName;
            IList<ApiResource> resourcesByScopeName;
            using (var session = TestDb.OpenSession())
            {
                var store = new ResourceStore(session, NullLogger<ResourceStore>.Instance);
                resourcesByName = (await store.FindApiResourcesByNameAsync(new[] { testApiResource.Name.ToUpperInvariant() })).ToList();
                resourcesByScopeName = (await store.FindApiResourcesByScopeNameAsync(new[] { testApiScope.Name.ToUpperInvariant() })).ToList();
            }

            resourcesByName.Should().BeEmpty();
            resourcesByScopeName.Should().BeEmpty();
        }

        [Fact]
        public async Task Should_Not_Retrieve_Identity_Resources_With_Different_Case()
        {
            var testIdentityResource = CreateTestIdentityResource(Guid.NewGuid().ToString());

            using (var session = TestDb.OpenSession())
            {
                await session.SaveAsync(testIdentityResource.ToEntity());
                await session.FlushAsync();
            }

            IList<IdentityResource> resources;
            using (var session = TestDb.OpenSession())
            {
                var store = new ResourceStore(session, NullLogger<ResourceStore>.Instance);
                resources = (await store.FindIdentityResourcesByScopeNameAsync(new[] { testIdentityResource.Name.ToUpperInvariant() })).ToList();
            }

            resources.Should().BeEmpty();
        }

        [Fact]
        public async Task Should_Not_Retrieve_Api_Scopes_With_Different_Case()
        {
            var testApiScope = CreateTestApiScopeForResource(Guid.NewGuid().ToString(), new[] { "scope_user_claim" });

            using (var session = TestDb.OpenSession())
            {
                await session.SaveAsync(testApiScope.ToEntity());
                await session.FlushAsync();
            }

            IList<ApiScope> scopes;
            using (var session = TestDb.OpenSession())
            {
                var store = new ResourceStore(session, NullLogger<ResourceStore>.Instance);
                scopes = (await store.FindApiScopesByNameAsync(new[] { testApiScope.Name.ToUpperInvariant() })).ToList();
            }

            scopes.Should().BeEmpty();
        }

        private static IdentityResource CreateTestIdentityResource(string name)
        {
            return new IdentityResource()
            {
                Name = name,
                DisplayName = "Test Identity Resource",
                Description = "Identity Resource used for testing",
                ShowInDiscoveryDocument = true,
                UserClaims =
                {
                    JwtClaimTypes.Subject,
                    JwtClaimTypes.Name,
                }
            };
        }

        private static ApiResource CreateTestApiResource(string name, ICollection<string> userClaims)
        {
            var testApiResource = new ApiResource()
            {
                Name = name,
                ApiSecrets = new List<Secret> { new Secret("secret".ToSha256()) },
                UserClaims = userClaims
            };

            return testApiResource;
        }

        private static ApiScope CreateTestApiScopeForResource(string apiScopeName, ICollection<string> userClaims)
        {
            return new ApiScope()
            {
                Name = apiScopeName,
                UserClaims = userClaims
            };
        }

        protected override async Task CleanupTestDataAsync()
        {
            using (var session = TestDb.OpenSession())
            {
                using (var tx = session.BeginTransaction())
                {
                    await session.DeleteAsync("from IdentityResource ir");
                    await session.DeleteAsync("from ApiResource ar");
                    await session.DeleteAsync("from ApiScope s");
                    await tx.CommitAsync();
                }
            }
        }
    }

    public class ResourceStoreSQLServerFixture : ResourceStoreFixture, IClassFixture<SQLServerDatabaseFixture>
    {
        public ResourceStoreSQLServerFixture(SQLServerDatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }
    }

    public class ResourceStoreSQLiteFixture : ResourceStoreFixture, IClassFixture<SQLiteDatabaseFixture>
    {
        public ResourceStoreSQLiteFixture(SQLiteDatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }
    }

    public class ResourceStoreSQLiteInMemoryFixture : ResourceStoreFixture, IClassFixture<SQLiteInMemoryDatabaseFixture>
    {
        public ResourceStoreSQLiteInMemoryFixture(SQLiteInMemoryDatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }
    }

    public class ResourceStorePostgreSQLFixture : ResourceStoreFixture, IClassFixture<PostgreSQLDatabaseFixture>
    {
        public ResourceStorePostgreSQLFixture(PostgreSQLDatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }
    }

    public class ResourceStoreMySqlFixture : ResourceStoreFixture, IClassFixture<MySqlDatabaseFixture>
    {
        public ResourceStoreMySqlFixture(MySqlDatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }
    }
}
