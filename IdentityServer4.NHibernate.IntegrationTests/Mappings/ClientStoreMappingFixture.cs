using System;
using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using IdentityServer4.Models;
using IdentityServer4.NHibernate.Extensions;
using Xunit;

namespace IdentityServer4.NHibernate.IntegrationTests.Mappings
{
    public class ClientStoreMappingFixture
    {
        [Fact]
        public void Should_Map_Empty_Client()
        {
            var entity = new Client().ToEntity();

            entity.Should().NotBeNull();
            entity.ToModel().Should().NotBeNull();
        }

        [Fact]
        public void Should_Map_Client_Properties()
        {
            var model = new Client
            {
                Properties =
                {
                    { "foo1", "bar1" },
                    { "foo2", "bar2" }
                }
            };

            var entity = model.ToEntity();

            entity.Properties.Should().HaveCount(2);
            entity.Properties.Should().Contain(p => p.Key == "foo1" && p.Value == "bar1");
            entity.Properties.Should().Contain(p => p.Key == "foo2" && p.Value == "bar2");

            entity.ToModel().Properties.Should().BeEquivalentTo(new Dictionary<string, string> { { "foo1", "bar1" }, { "foo2", "bar2" } });
        }

        [Fact]
        public void Should_Throw_When_Client_Has_Duplicate_Property_Keys()
        {
            var entity = new Entities.Client
            {
                Properties =
                {
                    new Entities.ClientProperty { Key = "foo1", Value = "bar1" },
                    new Entities.ClientProperty { Key = "foo1", Value = "bar2" }
                }
            };

            Action act = () => entity.ToModel();

            act.Should().Throw<Exception>();
        }

        [Fact]
        public void Should_Use_Defaults_When_Client_Values_Are_Missing()
        {
            var entity = new Entities.Client
            {
                ClientSecrets = { new Entities.ClientSecret() }
            };

            var model = entity.ToModel();

            model.ProtocolType.Should().Be(new Client().ProtocolType);
            model.ClientSecrets.Single().Type.Should().Be(new Secret("foo").Type);
        }
    }
}
