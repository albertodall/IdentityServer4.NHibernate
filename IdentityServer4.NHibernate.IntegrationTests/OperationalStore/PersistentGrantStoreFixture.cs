using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using IdentityServer4.NHibernate.Extensions;
using IdentityServer4.NHibernate.Stores;
using IdentityServer4.Models;
using FluentAssertions;
using IdentityServer4.Stores;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace IdentityServer4.NHibernate.IntegrationTests.OperationalStore
{
    public abstract class PersistentGrantStoreFixture : IntegrationTestFixture
    {
        protected PersistentGrantStoreFixture(DatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }

        [Fact]
        public async Task Should_Store_New_Grant()
        {
            var testGrant = CreateTestGrant();

            using (var session = TestDb.OpenSession())
            {
                var store = new PersistedGrantStore(session, NullLogger<PersistedGrantStore>.Instance);
                await store.StoreAsync(testGrant);
            }
           
            using (var session = TestDb.OpenSession())
            {
                (await session.GetAsync<Entities.PersistedGrant>(testGrant.Key)).Should().NotBeNull();
            }
        }

        [Fact]
        public async Task Should_Update_Grant()
        {
            var testGrant = CreateTestGrant();

            using (var session = TestDb.OpenSession())
            {
                await session.SaveAsync(testGrant.ToEntity());
                await session.FlushAsync();
            }

            var newExpirationDate = testGrant.Expiration?.AddHours(1);
            using (var session = TestDb.OpenSession())
            {
                var store = new PersistedGrantStore(session, NullLogger<PersistedGrantStore>.Instance);
                testGrant.Expiration = newExpirationDate;
                await store.StoreAsync(testGrant);
            }

            using (var session = TestDb.OpenSession())
            {
                var foundGrant = await session.GetAsync<Entities.PersistedGrant>(testGrant.Key);
                Assert.NotNull(foundGrant.Expiration);
                Assert.NotNull(newExpirationDate);
                foundGrant.Expiration.Value.Should().Be(newExpirationDate.Value);
            }
        }

        [Fact]
        public async Task Should_Get_Stored_Grant()
        {
            var testGrant = CreateTestGrant();

            using (var session = TestDb.OpenSession())
            {
                await session.SaveAsync(testGrant.ToEntity());
                await session.FlushAsync();
            }

            using (var session = TestDb.OpenSession())
            {
                var store = new PersistedGrantStore(session, NullLogger<PersistedGrantStore>.Instance);
                (await store.GetAsync(testGrant.Key)).Should().BeEquivalentTo(testGrant);
            }
        }

        [Fact]
        public async Task Should_Get_Stored_Grant_With_Its_Utc_Dates()
        {
            var now = DateTime.UtcNow.TruncateToSeconds();
            var testGrant = CreateTestGrant();
            testGrant.CreationTime = now;
            testGrant.ConsumedTime = now.AddMinutes(10);
            testGrant.Expiration = now.AddMinutes(30);

            using (var session = TestDb.OpenSession())
            {
                var store = new PersistedGrantStore(session, NullLogger<PersistedGrantStore>.Instance);
                await store.StoreAsync(testGrant);
            }

            PersistedGrant storedGrant;
            using (var session = TestDb.OpenSession())
            {
                var store = new PersistedGrantStore(session, NullLogger<PersistedGrantStore>.Instance);
                storedGrant = await store.GetAsync(testGrant.Key);
            }

            storedGrant.CreationTime.Should().Be(testGrant.CreationTime);
            storedGrant.ConsumedTime.Should().Be(testGrant.ConsumedTime);
            storedGrant.Expiration.Should().Be(testGrant.Expiration);
        }

        [Fact]
        public async Task Should_Retrieve_Grant_By_SubjectId()
        {
            var testGrant = CreateTestGrant();

            using (var session = TestDb.OpenSession())
            {
                await session.SaveAsync(testGrant.ToEntity());
                await session.FlushAsync();
            }

            IList<PersistedGrant> foundGrants;
            using (var session = TestDb.OpenSession())
            {
                var store = new PersistedGrantStore(session, NullLogger<PersistedGrantStore>.Instance);
                foundGrants = (await store.GetAllAsync(testGrant.SubjectId)).ToList();
            }

            foundGrants.Should().NotBeEmpty();
        }

        [Fact]
        public async Task Should_Remove_Persisted_Grant_By_Key()
        {
            var testGrant = CreateTestGrant();

            using (var session = TestDb.OpenSession())
            {
                await session.SaveAsync(testGrant.ToEntity());
                await session.FlushAsync();
            }

            using (var session = TestDb.OpenSession())
            {
                var store = new PersistedGrantStore(session, NullLogger<PersistedGrantStore>.Instance);
                await store.RemoveAsync(testGrant.Key);
            }

            using (var session = TestDb.OpenSession())
            {
                var foundGrant = await session.GetAsync<Entities.PersistedGrant>(testGrant.Key);
                foundGrant.Should().BeNull();
            }
        }

        [Fact]
        public async Task Should_Remove_All_Persisted_Grant_By_Subject_And_Client()
        {
            var testGrant = CreateTestGrant();

            using (var session = TestDb.OpenSession())
            {
                await session.SaveAsync(testGrant.ToEntity());
                await session.FlushAsync();
            }

            var filter = new PersistedGrantFilter()
            {
                SubjectId = testGrant.SubjectId,
                ClientId = testGrant.ClientId
            };

            using (var session = TestDb.OpenSession())
            {
                var store = new PersistedGrantStore(session, NullLogger<PersistedGrantStore>.Instance);
                await store.RemoveAllAsync(filter);
            }

            using (var session = TestDb.OpenSession())
            {
                var foundGrant = await session.GetAsync<Entities.PersistedGrant>(testGrant.Key);
                foundGrant.Should().BeNull();
            }
        }

        [Fact]
        public async Task Should_Remove_All_Persisted_Grant_By_Subject_Client_Type()
        {
            var testGrant = CreateTestGrant();

            using (var session = TestDb.OpenSession())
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

            using (var session = TestDb.OpenSession())
            {
                var store = new PersistedGrantStore(session, NullLogger<PersistedGrantStore>.Instance);
                await store.RemoveAllAsync(filter);
            }

            using (var session = TestDb.OpenSession())
            {
                var foundGrant = await session.GetAsync<Entities.PersistedGrant>(testGrant.Key);
                foundGrant.Should().BeNull();
            }
        }

        [Fact]
        public async Task Should_Filter_Grants_When_Retrieving_All()
        {
            await PopulateFilterTestGrantsAsync();

            foreach (var (filter, expectedCount) in FilterTestCases())
            {
                using (var session = TestDb.OpenSession())
                {
                    var store = new PersistedGrantStore(session, NullLogger<PersistedGrantStore>.Instance);
                    (await store.GetAllAsync(filter)).Should().HaveCount(expectedCount, DescribeFilter(filter));
                }
            }
        }

        [Fact]
        public async Task Should_Filter_Grants_When_Removing_All()
        {
            foreach (var (filter, expectedRemoved) in FilterTestCases())
            {
                var totalCount = await PopulateFilterTestGrantsAsync();

                using (var session = TestDb.OpenSession())
                {
                    var store = new PersistedGrantStore(session, NullLogger<PersistedGrantStore>.Instance);
                    await store.RemoveAllAsync(filter);
                }

                using (var session = TestDb.OpenSession())
                {
                    (await session.QueryOver<Entities.PersistedGrant>().RowCountAsync())
                        .Should().Be(totalCount - expectedRemoved, DescribeFilter(filter));
                }
            }
        }

        [Fact]
        public async Task Should_Not_Get_Or_Remove_Grant_With_Different_Key_Case()
        {
            var testGrant = CreateTestGrant();

            using (var session = TestDb.OpenSession())
            {
                await session.SaveAsync(testGrant.ToEntity());
                await session.FlushAsync();
            }

            using (var session = TestDb.OpenSession())
            {
                var store = new PersistedGrantStore(session, NullLogger<PersistedGrantStore>.Instance);
                (await store.GetAsync(testGrant.Key.ToUpperInvariant())).Should().BeNull();
                await store.RemoveAsync(testGrant.Key.ToUpperInvariant());
            }

            using (var session = TestDb.OpenSession())
            {
                (await session.GetAsync<Entities.PersistedGrant>(testGrant.Key)).Should().NotBeNull();
            }
        }

        [Fact]
        public async Task Should_Not_Get_Or_Remove_Grants_With_Different_Filter_Case()
        {
            var testGrant = CreateTestGrant();
            var filter = new PersistedGrantFilter { SubjectId = testGrant.SubjectId.ToUpperInvariant() };

            using (var session = TestDb.OpenSession())
            {
                await session.SaveAsync(testGrant.ToEntity());
                await session.FlushAsync();
            }

            using (var session = TestDb.OpenSession())
            {
                var store = new PersistedGrantStore(session, NullLogger<PersistedGrantStore>.Instance);
                (await store.GetAllAsync(filter)).Should().BeEmpty();
                (await store.GetAllAsync(filter.SubjectId)).Should().BeEmpty();
                await store.RemoveAllAsync(filter);
            }

            using (var session = TestDb.OpenSession())
            {
                (await session.GetAsync<Entities.PersistedGrant>(testGrant.Key)).Should().NotBeNull();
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

        private async Task<int> PopulateFilterTestGrantsAsync()
        {
            await CleanupTestDataAsync();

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

            using (var session = TestDb.OpenSession())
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

        protected override async Task CleanupTestDataAsync()
        {
            using (var session = TestDb.OpenSession())
            {
                using (var tx = session.BeginTransaction())
                {
                    await session.DeleteAsync("from PersistedGrant pg");
                    await tx.CommitAsync();
                }
            }
        }
    }

    public class PersistentGrantStoreSQLServerFixture : PersistentGrantStoreFixture, IClassFixture<SQLServerDatabaseFixture>
    {
        public PersistentGrantStoreSQLServerFixture(SQLServerDatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }
    }

    public class PersistentGrantStoreSQLiteFixture : PersistentGrantStoreFixture, IClassFixture<SQLiteDatabaseFixture>
    {
        public PersistentGrantStoreSQLiteFixture(SQLiteDatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }
    }

    public class PersistentGrantStoreSQLiteInMemoryFixture : PersistentGrantStoreFixture, IClassFixture<SQLiteInMemoryDatabaseFixture>
    {
        public PersistentGrantStoreSQLiteInMemoryFixture(SQLiteInMemoryDatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }
    }

    public class PersistentGrantStorePostgreSQLFixture : PersistentGrantStoreFixture, IClassFixture<PostgreSQLDatabaseFixture>
    {
        public PersistentGrantStorePostgreSQLFixture(PostgreSQLDatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }
    }

    public class PersistentGrantStoreMySqlFixture : PersistentGrantStoreFixture, IClassFixture<MySqlDatabaseFixture>
    {
        public PersistentGrantStoreMySqlFixture(MySqlDatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }
    }
}
