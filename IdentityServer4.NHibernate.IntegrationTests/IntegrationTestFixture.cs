using System.Threading.Tasks;
using IdentityServer4.NHibernate.IntegrationTests.TestStorage;
using Xunit;

namespace IdentityServer4.NHibernate.IntegrationTests
{
    public abstract class IntegrationTestFixture : IAsyncLifetime
    {
        protected IntegrationTestFixture(DatabaseFixture databaseFixture)
        {
            TestDb = databaseFixture.TestDatabase;
        }

        protected TestDatabase TestDb { get; }

        public ValueTask InitializeAsync() => default;

        public async ValueTask DisposeAsync()
        {
            await CleanupTestDataAsync();
        }

        /// <summary>
        /// Deletes the test data; runs after each test, even when it fails.
        /// </summary>
        protected abstract Task CleanupTestDataAsync();
    }
}
