using System;
using FluentAssertions;
using IdentityServer4.Models;
using IdentityServer4.NHibernate.Extensions;
using Xunit;

namespace IdentityServer4.NHibernate.IntegrationTests.Mappings
{
    public class PersistedGrantStoreMappingFixture
    {
        [Fact]
        public void Should_Map_Persisted_Grant_Consumed_Time()
        {
            var consumedTime = new DateTime(2020, 02, 03, 4, 5, 6);
            var model = new PersistedGrant { ConsumedTime = consumedTime };

            var entity = model.ToEntity();

            entity.ConsumedTime.Should().Be(consumedTime);
            entity.ToModel().ConsumedTime.Should().Be(consumedTime);
        }
    }
}
