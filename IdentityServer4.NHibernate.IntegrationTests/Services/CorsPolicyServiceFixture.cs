using System;
using System.Threading.Tasks;
using IdentityServer4.Models;
using IdentityServer4.NHibernate.Extensions;
using IdentityServer4.NHibernate.IntegrationTests.TestStorage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using FluentAssertions;
using IdentityServer4.NHibernate.Services;
using Xunit;

namespace IdentityServer4.NHibernate.IntegrationTests.Services
{
    public abstract class CorsPolicyServiceFixture : IntegrationTestFixture
    {
        protected CorsPolicyServiceFixture(DatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }

        [Fact]
        public async Task Should_Check_For_Allowed_Origin()
        {
            const string testCorsOrigin = "https://www.site1.it/";

            using (var session = TestDb.SessionFactory.OpenSession())
            {
                await session.SaveAsync(
                    new Client()
                    {
                        ClientId = Guid.NewGuid().ToString(),
                        ClientName = "1st_client",
                        AllowedCorsOrigins = new[] { "https://www.site2.com" }
                    }.ToEntity()
                );
                
                await session.SaveAsync(
                    new Client
                    {
                        ClientId = Guid.NewGuid().ToString(),
                        ClientName = "2nd_client",
                        AllowedCorsOrigins = new[] { "https://www.site2.com", testCorsOrigin }
                    }.ToEntity()
                );
                await session.FlushAsync();
            }

            var ctx = CreateHttpContextAccessor(TestDb);

            var service = new CorsPolicyService(ctx, NullLogger<CorsPolicyService>.Instance);
            var result = await service.IsOriginAllowedAsync(testCorsOrigin);

            result.Should().BeTrue();

            await CleanupTestDataAsync(TestDb);
        }

        [Fact]
        public async Task Should_Check_For_Not_Allowed_Origin()
        {
            using (var session = TestDb.OpenSession())
            {
                await session.SaveAsync(
                    new Client()
                    {
                        ClientId = Guid.NewGuid().ToString(),
                        ClientName = "test_client",
                        AllowedCorsOrigins = new[] { "https://allowed.site.it" }
                    }.ToEntity()
                );
                await session.FlushAsync();
            }

            var ctx = CreateHttpContextAccessor(TestDb);

            var service = new CorsPolicyService(ctx, NullLogger<CorsPolicyService>.Instance);
            var result = await service.IsOriginAllowedAsync("https://not.allowed.site.it");

            result.Should().BeFalse();

            await CleanupTestDataAsync(TestDb);
        }

        private static HttpContextAccessor CreateHttpContextAccessor(TestDatabase testDb)
        {
            var ctx = new DefaultHttpContext();
            var svcs = new ServiceCollection();
            svcs.AddScoped(provider => testDb.OpenStatelessSession());
            ctx.RequestServices = svcs.BuildServiceProvider();

            var ctxAccessor = new HttpContextAccessor()
            {
                HttpContext = ctx
            };

            return ctxAccessor;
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

    public class CorsPolicyServiceSQLServerFixture : CorsPolicyServiceFixture, IClassFixture<SQLServerDatabaseFixture>
    {
        public CorsPolicyServiceSQLServerFixture(SQLServerDatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }
    }

    public class CorsPolicyServiceSQLiteFixture : CorsPolicyServiceFixture, IClassFixture<SQLiteDatabaseFixture>
    {
        public CorsPolicyServiceSQLiteFixture(SQLiteDatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }
    }

    public class CorsPolicyServiceSQLiteInMemoryFixture : CorsPolicyServiceFixture, IClassFixture<SQLiteInMemoryDatabaseFixture>
    {
        public CorsPolicyServiceSQLiteInMemoryFixture(SQLiteInMemoryDatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }
    }

    public class CorsPolicyServicePostgreSQLFixture : CorsPolicyServiceFixture, IClassFixture<PostgreSQLDatabaseFixture>
    {
        public CorsPolicyServicePostgreSQLFixture(PostgreSQLDatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }
    }

    public class CorsPolicyServiceMySqlFixture : CorsPolicyServiceFixture, IClassFixture<MySqlDatabaseFixture>
    {
        public CorsPolicyServiceMySqlFixture(MySqlDatabaseFixture databaseFixture)
            : base(databaseFixture)
        { }
    }
}
