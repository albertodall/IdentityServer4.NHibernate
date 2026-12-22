using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using IdentityServer4.NHibernate.Extensions;
using IdentityServer4.NHibernate.IntegrationTests.TestStorage;
using IdentityServer4.NHibernate.Stores;
using IdentityServer4.Models;
using FluentAssertions;
using IdentityServer4.Stores;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace IdentityServer4.NHibernate.IntegrationTests.OperationalStore
{
    public class PersistentGrantStoreFixture : IntegrationTestFixture, IClassFixture<DatabaseFixture>
    {
        public static TheoryData<TestDatabase> TestDatabases;

        static PersistentGrantStoreFixture()
        {
            TestDatabases = new TheoryData<TestDatabase>()
            {
                TestDatabaseBuilder.SQLServer2012TestDatabase(SQLServerConnectionString, $"{MethodBase.GetCurrentMethod()?.DeclaringType?.Name}_NH_Test", TestConfigurationStoreOptions, TestOperationalStoreOptions),
                TestDatabaseBuilder.SQLiteTestDatabase($"{MethodBase.GetCurrentMethod()?.DeclaringType?.Name}_NH_Test.sqlite", TestConfigurationStoreOptions, TestOperationalStoreOptions),
                TestDatabaseBuilder.SQLiteInMemoryTestDatabase(TestConfigurationStoreOptions, TestOperationalStoreOptions),
                TestDatabaseBuilder.PostgreSQLTestDatabase(PostgreSQLConnectionString, $"{MethodBase.GetCurrentMethod()?.DeclaringType?.Name}_NH_Test", TestConfigurationStoreOptions, TestOperationalStoreOptions),
                TestDatabaseBuilder.MySQLTestDatabase(MySQLConnectionString, $"{MethodBase.GetCurrentMethod()?.DeclaringType?.Name}_NH_Test", TestConfigurationStoreOptions, TestOperationalStoreOptions)
            };
        }

        public PersistentGrantStoreFixture(DatabaseFixture fixture)
        {
            var testDatabases = TestDatabases.SelectMany(t => t.Select(db => (TestDatabase)db)).ToList();
            fixture.TestDatabases = testDatabases;
        }

        [Theory]
        [MemberData(nameof(TestDatabases))]
        public async Task Should_Store_New_Grant(TestDatabase testDb)
        {
            var testGrant = CreateTestGrant();
            var loggerMock = new Mock<ILogger<PersistedGrantStore>>();

            using (var session = testDb.OpenSession())
            {
                var store = new PersistedGrantStore(session, loggerMock.Object);
                await store.StoreAsync(testGrant);
            }
           
            using (var session = testDb.OpenSession())
            {
                (await session.GetAsync<Entities.PersistedGrant>(testGrant.Key)).Should().NotBeNull();
            }

            await CleanupTestDataAsync(testDb);
        }

        [Theory]
        [MemberData(nameof(TestDatabases))]
        public async Task Should_Update_Grant(TestDatabase testDb)
        {
            var testGrant = CreateTestGrant();
            var loggerMock = new Mock<ILogger<PersistedGrantStore>>();

            using (var session = testDb.OpenSession())
            {
                await session.SaveAsync(testGrant.ToEntity());
                await session.FlushAsync();
            }

            var newExpirationDate = testGrant.Expiration?.AddHours(1);
            using (var session = testDb.OpenSession())
            {
                var store = new PersistedGrantStore(session, loggerMock.Object);
                testGrant.Expiration = newExpirationDate;
                await store.StoreAsync(testGrant);
            }

            using (var session = testDb.OpenSession())
            {
                var foundGrant = await session.GetAsync<Entities.PersistedGrant>(testGrant.Key);
                Assert.NotNull(foundGrant.Expiration);
                Assert.NotNull(newExpirationDate);
                foundGrant.Expiration.Value.Should().Be(newExpirationDate.Value);
            }

            await CleanupTestDataAsync(testDb);
        }

        [Theory]
        [MemberData(nameof(TestDatabases))]
        public async Task Should_Get_Stored_Grant(TestDatabase testDb)
        {
            var testGrant = CreateTestGrant();
            var loggerMock = new Mock<ILogger<PersistedGrantStore>>();

            using (var session = testDb.OpenSession())
            {
                await session.SaveAsync(testGrant.ToEntity());
                await session.FlushAsync();
            }

            using (var session = testDb.OpenSession())
            {
                var store = new PersistedGrantStore(session, loggerMock.Object);
                (await store.GetAsync(testGrant.Key)).Should().BeEquivalentTo(testGrant);
            }

            await CleanupTestDataAsync(testDb);
        }

        [Theory]
        [MemberData(nameof(TestDatabases))]
        public async Task Should_Retrieve_Grant_By_SubjectId(TestDatabase testDb)
        {
            var testGrant = CreateTestGrant();
            var loggerMock = new Mock<ILogger<PersistedGrantStore>>();

            using (var session = testDb.OpenSession())
            {
                await session.SaveAsync(testGrant.ToEntity());
                await session.FlushAsync();
            }

            IList<PersistedGrant> foundGrants;
            using (var session = testDb.OpenSession())
            {
                var store = new PersistedGrantStore(session, loggerMock.Object);
                foundGrants = (await store.GetAllAsync(testGrant.SubjectId)).ToList();
            }

            foundGrants.Should().NotBeEmpty();

            await CleanupTestDataAsync(testDb);
        }

        [Theory]
        [MemberData(nameof(TestDatabases))]
        public async Task Should_Remove_Persisted_Grant_By_Key(TestDatabase testDb)
        {
            var testGrant = CreateTestGrant();
            var loggerMock = new Mock<ILogger<PersistedGrantStore>>();

            using (var session = testDb.OpenSession())
            {
                await session.SaveAsync(testGrant.ToEntity());
                await session.FlushAsync();
            }

            using (var session = testDb.OpenSession())
            {
                var store = new PersistedGrantStore(session, loggerMock.Object);
                await store.RemoveAsync(testGrant.Key);
            }

            using (var session = testDb.OpenSession())
            {
                var foundGrant = await session.GetAsync<Entities.PersistedGrant>(testGrant.Key);
                foundGrant.Should().BeNull();
            }

            await CleanupTestDataAsync(testDb);
        }

        [Theory]
        [MemberData(nameof(TestDatabases))]
        public async Task Should_Remove_All_Persisted_Grant_By_Subject_And_Client(TestDatabase testDb)
        {
            var testGrant = CreateTestGrant();
            var loggerMock = new Mock<ILogger<PersistedGrantStore>>();

            using (var session = testDb.OpenSession())
            {
                await session.SaveAsync(testGrant.ToEntity());
                await session.FlushAsync();
            }

            var filter = new PersistedGrantFilter()
            {
                SubjectId = testGrant.SubjectId,
                ClientId = testGrant.ClientId
            };

            using (var session = testDb.OpenSession())
            {
                var store = new PersistedGrantStore(session, loggerMock.Object);
                await store.RemoveAllAsync(filter);
            }

            using (var session = testDb.OpenSession())
            {
                var foundGrant = await session.GetAsync<Entities.PersistedGrant>(testGrant.Key);
                foundGrant.Should().BeNull();
            }

            await CleanupTestDataAsync(testDb);
        }

        [Theory]
        [MemberData(nameof(TestDatabases))]
        public async Task Should_Remove_All_Persisted_Grant_By_Subject_Client_Type(TestDatabase testDb)
        {
            var testGrant = CreateTestGrant();
            var loggerMock = new Mock<ILogger<PersistedGrantStore>>();

            using (var session = testDb.OpenSession())
            {
                await session.SaveAsync(testGrant.ToEntity());
                await session.FlushAsync();
            }

            var filter = new PersistedGrantFilter()
            {
                SubjectId = testGrant.SubjectId,
                ClientId = testGrant.ClientId,
                Type = testGrant.Type
            };

            using (var session = testDb.OpenSession())
            {
                var store = new PersistedGrantStore(session, loggerMock.Object);
                await store.RemoveAllAsync(filter);
            }

            using (var session = testDb.OpenSession())
            {
                var foundGrant = await session.GetAsync<Entities.PersistedGrant>(testGrant.Key);
                foundGrant.Should().BeNull();
            }

            await CleanupTestDataAsync(testDb);
        }

        [Theory]
        [MemberData(nameof(TestDatabases))]
        public async Task Should_Filter_Grants_When_Retrieving_All(TestDatabase testDb)
        {
            var loggerMock = new Mock<ILogger<PersistedGrantStore>>();

            try
            {
                await PopulateFilterTestGrantsAsync(testDb);

                foreach (var (filter, expectedCount) in FilterTestCases())
                {
                    using (var session = testDb.OpenSession())
                    {
                        var store = new PersistedGrantStore(session, loggerMock.Object);
                        (await store.GetAllAsync(filter)).Should().HaveCount(expectedCount, DescribeFilter(filter));
                    }
                }
            }
            finally
            {
                await CleanupTestDataAsync(testDb);
            }
        }

        [Theory]
        [MemberData(nameof(TestDatabases))]
        public async Task Should_Filter_Grants_When_Removing_All(TestDatabase testDb)
        {
            var loggerMock = new Mock<ILogger<PersistedGrantStore>>();

            try
            {
                foreach (var (filter, expectedRemoved) in FilterTestCases())
                {
                    var totalCount = await PopulateFilterTestGrantsAsync(testDb);

                    using (var session = testDb.OpenSession())
                    {
                        var store = new PersistedGrantStore(session, loggerMock.Object);
                        await store.RemoveAllAsync(filter);
                    }

                    using (var session = testDb.OpenSession())
                    {
                        (await session.QueryOver<Entities.PersistedGrant>().RowCountAsync())
                            .Should().Be(totalCount - expectedRemoved, DescribeFilter(filter));
                    }
                }
            }
            finally
            {
                await CleanupTestDataAsync(testDb);
            }
        }

        private static IEnumerable<(PersistedGrantFilter Filter, int ExpectedCount)> FilterTestCases()
        {
            yield return (new PersistedGrantFilter { SubjectId = "sub1" }, 9);
            yield return (new PersistedGrantFilter { SubjectId = "sub2" }, 0);
            yield return (new PersistedGrantFilter { SubjectId = "sub1", ClientId = "c1" }, 4);
            yield return (new PersistedGrantFilter { SubjectId = "sub1", ClientId = "c2" }, 4);
            yield return (new PersistedGrantFilter { SubjectId = "sub1", ClientId = "c3" }, 1);
            yield return (new PersistedGrantFilter { SubjectId = "sub1", ClientId = "c4" }, 0);
            yield return (new PersistedGrantFilter { SubjectId = "sub1", ClientId = "c1", SessionId = "s1" }, 2);
            yield return (new PersistedGrantFilter { SubjectId = "sub1", ClientId = "c3", SessionId = "s1" }, 0);
            yield return (new PersistedGrantFilter { SubjectId = "sub1", ClientId = "c1", SessionId = "s1", Type = "t1" }, 1);
            yield return (new PersistedGrantFilter { SubjectId = "sub1", ClientId = "c1", SessionId = "s1", Type = "t3" }, 0);
        }

        private static string DescribeFilter(PersistedGrantFilter filter)
        {
            return $"filter SubjectId={filter.SubjectId}, ClientId={filter.ClientId}, SessionId={filter.SessionId}, Type={filter.Type}";
        }

        private static async Task<int> PopulateFilterTestGrantsAsync(TestDatabase testDb)
        {
            await CleanupTestDataAsync(testDb);

            var grants = new[]
            {
                CreateFilterTestGrant("sub1", "c1", "s1", "t1"),
                CreateFilterTestGrant("sub1", "c1", "s1", "t2"),
                CreateFilterTestGrant("sub1", "c1", "s2", "t1"),
                CreateFilterTestGrant("sub1", "c1", "s2", "t2"),
                CreateFilterTestGrant("sub1", "c2", "s1", "t1"),
                CreateFilterTestGrant("sub1", "c2", "s1", "t2"),
                CreateFilterTestGrant("sub1", "c2", "s2", "t1"),
                CreateFilterTestGrant("sub1", "c2", "s2", "t2"),
                CreateFilterTestGrant("sub1", "c3", "s3", "t3"),
                CreateFilterTestGrant(Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), Guid.NewGuid().ToString(), "authorization_code")
            };

            using (var session = testDb.OpenSession())
            {
                using (var tx = session.BeginTransaction())
                {
                    foreach (var grant in grants)
                    {
                        await session.SaveAsync(grant.ToEntity());
                    }
                    await tx.CommitAsync();
                }
            }

            return grants.Length;
        }

        private static PersistedGrant CreateFilterTestGrant(string subjectId, string clientId, string sessionId, string type)
        {
            var grant = CreateTestGrant(clientId, sessionId);
            grant.SubjectId = subjectId;
            grant.Type = type;
            return grant;
        }

        private static PersistedGrant CreateTestGrant(string clientId = "test_client", string sessionId = null)
        {
            return new PersistedGrant
            {
                Key = Guid.NewGuid().ToString(),
                Type = "authorization_code",
                ClientId = clientId,
                SessionId = sessionId,
                SubjectId = "test_subject",
                CreationTime = new DateTime(2018, 11, 01),
                Description = "test grant",
                Expiration = new DateTime(2018, 11, 30),
                ConsumedTime = new DateTime(2018, 11, 15),
                Data = "test data for this grant"
            };
        }

        private static async Task CleanupTestDataAsync(TestDatabase db)
        {
            using (var session = db.OpenSession())
            {
                using (var tx = session.BeginTransaction())
                {
                    await session.DeleteAsync("from PersistedGrant pg");
                    await tx.CommitAsync();
                }
            }
        }
    }
}
