using IdentityServer4.NHibernate.IntegrationTests.TestStorage;

namespace IdentityServer4.NHibernate.IntegrationTests
{
    public abstract class IntegrationTestFixture
    {
        protected IntegrationTestFixture(DatabaseFixture databaseFixture)
        {
            TestDb = databaseFixture.TestDatabase;
        }

        protected TestDatabase TestDb { get; }
    }
}
