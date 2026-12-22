using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using FluentAssertions;
using IdentityModel;
using IdentityServer4.Models;
using IdentityServer4.NHibernate.Entities;
using IdentityServer4.NHibernate.Stores;
using IdentityServer4.Stores.Serialization;
using Microsoft.Extensions.Logging.Abstractions;
using NHibernate;
using Xunit;

namespace IdentityServer4.NHibernate.IntegrationTests.OperationalStore
{
    public abstract class DeviceFlowStoreFixture : IntegrationTestFixture
    {
        protected DeviceFlowStoreFixture(DatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }

        [Fact]
        public async Task Should_Store_DeviceCode_And_UserCode_When_Authorization_Successful()
        {
            var deviceCode = Guid.NewGuid().ToString();
            var userCode = Guid.NewGuid().ToString();
            var data = new DeviceCode
            {
                ClientId = Guid.NewGuid().ToString(),
                CreationTime = DateTime.UtcNow,
                Lifetime = 42
            };

            using (var session = TestDb.SessionFactory.OpenSession())
            {
                var store = new DeviceFlowStore(session, new PersistentGrantSerializer(), NullLogger<DeviceFlowStore>.Instance);
                await store.StoreDeviceAuthorizationAsync(deviceCode, userCode, data);
            }

            using (var session = TestDb.SessionFactory.OpenSession())
            {
                var foundDeviceFlowCodes = await session.QueryOver<DeviceFlowCodes>()
                    .Where(c => c.DeviceCode == deviceCode)
                    .SingleOrDefaultAsync();

                foundDeviceFlowCodes.Should().NotBeNull();
                foundDeviceFlowCodes?.DeviceCode.Should().Be(deviceCode);
                foundDeviceFlowCodes?.ID.Should().Be(userCode);
            }
        }

        [Fact]
        public async Task Should_Find_Stored_Data()
        {
            var serializer = new PersistentGrantSerializer();

            var deviceCode = Guid.NewGuid().ToString();
            var userCode = Guid.NewGuid().ToString();
            var data = new DeviceCode()
            {
                ClientId = Guid.NewGuid().ToString(),
                CreationTime = DateTime.UtcNow,
                Lifetime = 300
            };

            using (var session = TestDb.SessionFactory.OpenSession())
            {
                var store = new DeviceFlowStore(session, new PersistentGrantSerializer(), NullLogger<DeviceFlowStore>.Instance);
                await store.StoreDeviceAuthorizationAsync(deviceCode, userCode, data);
            }

            using (var session = TestDb.SessionFactory.OpenSession())
            {
                var foundDeviceFlowCodes = await session.QueryOver<DeviceFlowCodes>()
                    .Where(c => c.DeviceCode == deviceCode)
                    .SingleOrDefaultAsync();

                foundDeviceFlowCodes.Should().NotBeNull();
                var deserializedData = serializer.Deserialize<DeviceCode>(foundDeviceFlowCodes?.Data);

                deserializedData.CreationTime.Should().Be(data.CreationTime);
                deserializedData.ClientId.Should().Be(data.ClientId);
                deserializedData.Lifetime.Should().Be(data.Lifetime);
            }
        }

        [Fact]
        public async Task Should_Throw_Exception_If_UserCode_Already_Exists()
        {
            var serializer = new PersistentGrantSerializer();

            var existingUserCode = $"user_{Guid.NewGuid()}";
            var deviceCodeData = new DeviceCode()
            {
                ClientId = "device_flow",
                RequestedScopes = new[] { "openid", "api1" },
                CreationTime = new DateTime(2018, 12, 07, 8, 00, 00),
                Lifetime = 300,
                IsOpenId = true,
                Subject = new ClaimsPrincipal(
                    new ClaimsIdentity(
                        new List<Claim> { new Claim(JwtClaimTypes.Subject, $"sub_{Guid.NewGuid()}") }
                    )
                )
            };

            using (var session = TestDb.SessionFactory.OpenSession())
            {
                using (var tx = session.BeginTransaction())
                {
                    await session.SaveAsync(new DeviceFlowCodes()
                    {
                        DeviceCode = $"device_{Guid.NewGuid()}",
                        ID = existingUserCode,
                        ClientId = deviceCodeData.ClientId,
                        SubjectId = deviceCodeData.Subject.FindFirst(JwtClaimTypes.Subject).Value,
                        CreationTime = deviceCodeData.CreationTime,
                        Expiration = deviceCodeData.CreationTime.AddSeconds(deviceCodeData.Lifetime),
                        Data = serializer.Serialize(deviceCodeData)
                    });
                    await tx.CommitAsync();
                }
            }

            using (var session = TestDb.SessionFactory.OpenSession())
            {
                var store = new DeviceFlowStore(session, new PersistentGrantSerializer(), NullLogger<DeviceFlowStore>.Instance);

                Func<Task> act = async () => await store.StoreDeviceAuthorizationAsync($"device_{Guid.NewGuid()}", existingUserCode, deviceCodeData);

                await act.Should().ThrowAsync<HibernateException>();
            }
        }

        [Fact]
        public async Task Should_Throw_Exception_If_DeviceCode_Already_Exists()
        {
            var serializer = new PersistentGrantSerializer();

            var existingDeviceCode = $"device_{Guid.NewGuid()}";
            var deviceCodeData = new DeviceCode()
            {
                ClientId = "device_flow",
                RequestedScopes = new[] { "openid", "api1" },
                CreationTime = new DateTime(2018, 12, 07, 8, 00, 00),
                Lifetime = 300,
                IsOpenId = true,
                Subject = new ClaimsPrincipal(
                    new ClaimsIdentity(
                        new List<Claim> { new Claim(JwtClaimTypes.Subject, $"sub_{Guid.NewGuid()}") }
                    )
                )
            };

            using (var session = TestDb.SessionFactory.OpenSession())
            {
                using (var tx = session.BeginTransaction())
                {
                    await session.SaveAsync(new DeviceFlowCodes()
                    {
                        DeviceCode = existingDeviceCode,
                        ID = $"user_{Guid.NewGuid()}",
                        ClientId = deviceCodeData.ClientId,
                        SubjectId = deviceCodeData.Subject.FindFirst(JwtClaimTypes.Subject).Value,
                        CreationTime = deviceCodeData.CreationTime,
                        Expiration = deviceCodeData.CreationTime.AddSeconds(deviceCodeData.Lifetime),
                        Data = serializer.Serialize(deviceCodeData)
                    });
                    await tx.CommitAsync();
                }
            }

            using (var session = TestDb.SessionFactory.OpenSession())
            {
                var store = new DeviceFlowStore(session, new PersistentGrantSerializer(), NullLogger<DeviceFlowStore>.Instance);

                Func<Task> act = async () => await store.StoreDeviceAuthorizationAsync(existingDeviceCode, $"user_{Guid.NewGuid()}", deviceCodeData);

                await act.Should().ThrowAsync<HibernateException>();
            }
        }

        [Fact]
        public async Task Should_Find_Existing_UserCode()
        {
            var serializer = new PersistentGrantSerializer();

            var testDeviceCode = $"device_{Guid.NewGuid()}";
            var testUserCode = $"user_{Guid.NewGuid()}";

            var expectedSubject = $"sub_{Guid.NewGuid()}";
            var expectedDeviceCodeData = new DeviceCode
            {
                ClientId = "device_flow",
                RequestedScopes = new[] { "openid", "api1" },
                CreationTime = new DateTime(2018, 12, 07, 14, 15, 16),
                Lifetime = 42,
                IsOpenId = true,
                Subject = new ClaimsPrincipal(
                    new ClaimsIdentity(
                        new List<Claim> { new Claim(JwtClaimTypes.Subject, expectedSubject) }
                    )
                )
            };

            using (var session = TestDb.SessionFactory.OpenSession())
            {
                using (var tx = session.BeginTransaction())
                {
                    await session.SaveAsync(new DeviceFlowCodes
                    {
                        DeviceCode = testDeviceCode,
                        ID = testUserCode,
                        ClientId = expectedDeviceCodeData.ClientId,
                        SubjectId = expectedDeviceCodeData.Subject.FindFirst(JwtClaimTypes.Subject).Value,
                        CreationTime = expectedDeviceCodeData.CreationTime,
                        Expiration = expectedDeviceCodeData.CreationTime.AddSeconds(expectedDeviceCodeData.Lifetime),
                        Data = serializer.Serialize(expectedDeviceCodeData)
                    });
                    await tx.CommitAsync();
                }
            }

            DeviceCode code;
            using (var session = TestDb.SessionFactory.OpenSession())
            {
                var store = new DeviceFlowStore(session, serializer, NullLogger<DeviceFlowStore>.Instance);
                code = await store.FindByUserCodeAsync(testUserCode);
            }

            code.Should().BeEquivalentTo(expectedDeviceCodeData, assertionOptions => assertionOptions.Excluding(x => x.Subject));
            code.Subject.Claims.FirstOrDefault(x => x.Type == JwtClaimTypes.Subject && x.Value == expectedSubject).Should().NotBeNull();
        }

        [Fact]
        public async Task Should_Return_Null_If_UserCode_Does_Not_Exist()
        {
            using (var session = TestDb.SessionFactory.OpenSession())
            {
                var store = new DeviceFlowStore(session, new PersistentGrantSerializer(), NullLogger<DeviceFlowStore>.Instance);
                var code = await store.FindByUserCodeAsync($"user_{Guid.NewGuid()}");
                code.Should().BeNull();
            }
        }

        [Fact]
        public async Task Should_Retrieve_Data_By_DeviceCode()
        {
            var serializer = new PersistentGrantSerializer();

            var testDeviceCode = $"device_{Guid.NewGuid()}";
            var testUserCode = $"user_{Guid.NewGuid()}";

            var expectedSubject = $"sub_{Guid.NewGuid()}";
            var expectedDeviceCodeData = new DeviceCode()
            {
                ClientId = "device_flow",
                RequestedScopes = new[] { "openid", "api1" },
                CreationTime = new DateTime(2018, 12, 7, 14, 15, 16),
                Lifetime = 300,
                IsOpenId = true,
                Subject = new ClaimsPrincipal(
                    new ClaimsIdentity(
                        new List<Claim> { new Claim(JwtClaimTypes.Subject, expectedSubject) }
                    )
                )
            };

            using (var session = TestDb.SessionFactory.OpenSession())
            {
                using (var tx = session.BeginTransaction())
                {
                    await session.SaveAsync(new DeviceFlowCodes
                    {
                        DeviceCode = testDeviceCode,
                        ID = testUserCode,
                        ClientId = expectedDeviceCodeData.ClientId,
                        SubjectId = expectedDeviceCodeData.Subject.FindFirst(JwtClaimTypes.Subject).Value,
                        CreationTime = expectedDeviceCodeData.CreationTime,
                        Expiration = expectedDeviceCodeData.CreationTime.AddSeconds(expectedDeviceCodeData.Lifetime),
                        Data = serializer.Serialize(expectedDeviceCodeData)
                    });
                    await tx.CommitAsync();
                }
            }

            DeviceCode code;
            using (var session = TestDb.SessionFactory.OpenSession())
            {
                var store = new DeviceFlowStore(session, serializer, NullLogger<DeviceFlowStore>.Instance);
                code = await store.FindByDeviceCodeAsync(testDeviceCode);
            }

            code.Should().BeEquivalentTo(expectedDeviceCodeData, assertionOptions => assertionOptions.Excluding(x => x.Subject));
            code.Subject.Claims.FirstOrDefault(x => x.Type == JwtClaimTypes.Subject && x.Value == expectedSubject).Should().NotBeNull();
        }

        [Fact]
        public async Task Should_Retrieve_Null_If_DeviceCode_Does_Not_Exist()
        {
            using (var session = TestDb.SessionFactory.OpenSession())
            {
                var store = new DeviceFlowStore(session, new PersistentGrantSerializer(), NullLogger<DeviceFlowStore>.Instance);
                var code = await store.FindByDeviceCodeAsync($"device_{Guid.NewGuid()}");
                code.Should().BeNull();
            }
        }

        [Fact]
        public async Task Should_Update_Authorized_Device_Code()
        {
            var serializer = new PersistentGrantSerializer();

            var testDeviceCode = $"device_{Guid.NewGuid()}";
            var testUserCode = $"user_{Guid.NewGuid()}";

            var expectedSubject = $"sub_{Guid.NewGuid()}";
            var unauthorizedDeviceCode = new DeviceCode()
            {
                ClientId = "device_flow",
                RequestedScopes = new[] { "openid", "api1" },
                CreationTime = new DateTime(2018, 12, 7, 14, 15, 16),
                Lifetime = 42,
                IsOpenId = true
            };

            using (var session = TestDb.SessionFactory.OpenSession())
            {
                using (var tx = session.BeginTransaction())
                {
                    await session.SaveAsync(new DeviceFlowCodes
                    {
                        DeviceCode = testDeviceCode,
                        ID = testUserCode,
                        ClientId = unauthorizedDeviceCode.ClientId,
                        CreationTime = unauthorizedDeviceCode.CreationTime,
                        Expiration = unauthorizedDeviceCode.CreationTime.AddSeconds(unauthorizedDeviceCode.Lifetime),
                        Data = serializer.Serialize(unauthorizedDeviceCode)
                    });
                    await tx.CommitAsync();
                }
            }

            var authorizedDeviceCode = new DeviceCode
            {
                ClientId = unauthorizedDeviceCode.ClientId,
                RequestedScopes = unauthorizedDeviceCode.RequestedScopes,
                AuthorizedScopes = unauthorizedDeviceCode.RequestedScopes,
                Subject = new ClaimsPrincipal(
                    new ClaimsIdentity(
                        new List<Claim> { new Claim(JwtClaimTypes.Subject, expectedSubject) }
                     )
                ),
                IsAuthorized = true,
                IsOpenId = true,
                CreationTime = new DateTime(2018, 12, 7, 14, 15, 16),
                Lifetime = 42
            };

            using (var session = TestDb.SessionFactory.OpenSession())
            {
                var store = new DeviceFlowStore(session, serializer, NullLogger<DeviceFlowStore>.Instance);
                await store.UpdateByUserCodeAsync(testUserCode, authorizedDeviceCode);
            }

            DeviceFlowCodes updatedCodes;
            using (var session = TestDb.SessionFactory.OpenSession())
            {
                updatedCodes = await session.GetAsync<DeviceFlowCodes>(testUserCode);
            }

            // Unchanged
            updatedCodes.DeviceCode.Should().Be(testDeviceCode);
            updatedCodes.ClientId.Should().Be(unauthorizedDeviceCode.ClientId);
            updatedCodes.CreationTime.Should().Be(unauthorizedDeviceCode.CreationTime);
            updatedCodes.Expiration.Should().Be(unauthorizedDeviceCode.CreationTime.AddSeconds(unauthorizedDeviceCode.Lifetime));

            // Updated
            var parsedCode = serializer.Deserialize<DeviceCode>(updatedCodes.Data);
            parsedCode.Should().BeEquivalentTo(authorizedDeviceCode, assertionOptions => assertionOptions.Excluding(x => x.Subject));
            parsedCode.Subject.Claims.FirstOrDefault(x => x.Type == JwtClaimTypes.Subject && x.Value == expectedSubject).Should().NotBeNull();
        }

        [Fact]
        public async Task Should_Remove_Existing_DeviceCode()
        {
            var serializer = new PersistentGrantSerializer();

            var testDeviceCode = $"device_{Guid.NewGuid()}";
            var testUserCode = $"user_{Guid.NewGuid()}";

            var existingDeviceCode = new DeviceCode
            {
                ClientId = "device_flow",
                RequestedScopes = new[] { "openid", "api1" },
                CreationTime = new DateTime(2018, 12, 7, 14, 15, 16),
                Lifetime = 42,
                IsOpenId = true
            };

            using (var session = TestDb.SessionFactory.OpenSession())
            {
                using (var tx = session.BeginTransaction())
                {
                    await session.SaveAsync(new DeviceFlowCodes
                    {
                        DeviceCode = testDeviceCode,
                        ID = testUserCode,
                        ClientId = existingDeviceCode.ClientId,
                        CreationTime = existingDeviceCode.CreationTime,
                        Expiration = existingDeviceCode.CreationTime.AddSeconds(existingDeviceCode.Lifetime),
                        Data = serializer.Serialize(existingDeviceCode)
                    });
                    await tx.CommitAsync();
                }
            }

            using (var session = TestDb.SessionFactory.OpenSession())
            {
                var store = new DeviceFlowStore(session, serializer, NullLogger<DeviceFlowStore>.Instance);
                await store.RemoveByDeviceCodeAsync(testDeviceCode);
            }

            using (var session = TestDb.SessionFactory.OpenSession())
            {
                (await session.GetAsync<DeviceFlowCodes>(testUserCode)).Should().BeNull();
            }
        }

        [Fact]
        public async Task Should_Not_Find_Update_Or_Remove_Codes_With_Different_Case()
        {
            var serializer = new PersistentGrantSerializer();
            var testDeviceCode = $"device_{Guid.NewGuid()}";
            var testUserCode = $"user_{Guid.NewGuid()}";
            var data = new DeviceCode
            {
                ClientId = "device_flow",
                CreationTime = DateTime.UtcNow,
                Lifetime = 300
            };

            using (var session = TestDb.SessionFactory.OpenSession())
            {
                var store = new DeviceFlowStore(session, serializer, NullLogger<DeviceFlowStore>.Instance);
                await store.StoreDeviceAuthorizationAsync(testDeviceCode, testUserCode, data);
            }

            using (var session = TestDb.SessionFactory.OpenSession())
            {
                var store = new DeviceFlowStore(session, serializer, NullLogger<DeviceFlowStore>.Instance);
                (await store.FindByDeviceCodeAsync(testDeviceCode.ToUpperInvariant())).Should().BeNull();
                (await store.FindByUserCodeAsync(testUserCode.ToUpperInvariant())).Should().BeNull();
                await store.Invoking(s => s.UpdateByUserCodeAsync(testUserCode.ToUpperInvariant(), data))
                    .Should().ThrowAsync<InvalidOperationException>();
                await store.RemoveByDeviceCodeAsync(testDeviceCode.ToUpperInvariant());
            }

            using (var session = TestDb.SessionFactory.OpenSession())
            {
                (await session.GetAsync<DeviceFlowCodes>(testUserCode)).Should().NotBeNull();
            }
        }

        [Fact]
        public async Task Removing_An_Unexisting_DeviceCode_Does_Not_Throw_Exception()
        {
            var serializer = new PersistentGrantSerializer();

            using (var session = TestDb.SessionFactory.OpenSession())
            {
                var store = new DeviceFlowStore(session, serializer, NullLogger<DeviceFlowStore>.Instance);

                Func<Task> act = async () => await store.RemoveByDeviceCodeAsync($"device_{Guid.NewGuid()}");

                await act.Should().NotThrowAsync();
            }
        }

        protected override async Task CleanupTestDataAsync()
        {
            using (var session = TestDb.OpenSession())
            {
                using (var tx = session.BeginTransaction())
                {
                    await session.DeleteAsync("from DeviceFlowCodes dfc");
                    await tx.CommitAsync();
                }
            }
        }
    }

    public class DeviceFlowStoreSQLServerFixture : DeviceFlowStoreFixture, IClassFixture<SQLServerDatabaseFixture>
    {
        public DeviceFlowStoreSQLServerFixture(SQLServerDatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }
    }

    public class DeviceFlowStoreSQLiteFixture : DeviceFlowStoreFixture, IClassFixture<SQLiteDatabaseFixture>
    {
        public DeviceFlowStoreSQLiteFixture(SQLiteDatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }
    }

    public class DeviceFlowStoreSQLiteInMemoryFixture : DeviceFlowStoreFixture, IClassFixture<SQLiteInMemoryDatabaseFixture>
    {
        public DeviceFlowStoreSQLiteInMemoryFixture(SQLiteInMemoryDatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }
    }

    public class DeviceFlowStorePostgreSQLFixture : DeviceFlowStoreFixture, IClassFixture<PostgreSQLDatabaseFixture>
    {
        public DeviceFlowStorePostgreSQLFixture(PostgreSQLDatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }
    }

    public class DeviceFlowStoreMySqlFixture : DeviceFlowStoreFixture, IClassFixture<MySqlDatabaseFixture>
    {
        public DeviceFlowStoreMySqlFixture(MySqlDatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }
    }
}
