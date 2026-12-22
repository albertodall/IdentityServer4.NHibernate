using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using IdentityServer4.Models;
using IdentityServer4.NHibernate.Extensions;
using Xunit;

namespace IdentityServer4.NHibernate.IntegrationTests.Mappings
{
    public class ResourceStoreMappingFixture
    {
        [Fact]
        public void Should_Map_Empty_Api_Resource()
        {
            var entity = new ApiResource().ToEntity();

            entity.Should().NotBeNull();
            entity.ToModel().Should().NotBeNull();
        }

        [Fact]
        public void Should_Map_Api_Resource_Properties()
        {
            var model = new ApiResource
            {
                Description = "description",
                DisplayName = "displayname",
                Name = "foo",
                Scopes = { "foo1", "foo2" },
                Enabled = false
            };

            var entity = model.ToEntity();

            entity.Scopes.Select(s => s.Scope).Should().BeEquivalentTo("foo1", "foo2");

            var mappedModel = entity.ToModel();

            mappedModel.Description.Should().Be("description");
            mappedModel.DisplayName.Should().Be("displayname");
            mappedModel.Enabled.Should().BeFalse();
            mappedModel.Name.Should().Be("foo");
        }

        [Fact]
        public void Should_Use_Default_Secret_Type_When_Api_Resource_Secret_Type_Is_Missing()
        {
            var entity = new Entities.ApiResource
            {
                Secrets = { new Entities.ApiResourceSecret() }
            };

            var model = entity.ToModel();

            model.ApiSecrets.Single().Type.Should().Be(new Secret("foo").Type);
        }

        [Fact]
        public void Should_Map_Empty_Identity_Resource()
        {
            var entity = new IdentityResource().ToEntity();

            entity.Should().NotBeNull();
            entity.ToModel().Should().NotBeNull();
        }

        [Fact]
        public void Should_Map_Empty_Api_Scope()
        {
            var entity = new ApiScope().ToEntity();

            entity.Should().NotBeNull();
            entity.ToModel().Should().NotBeNull();
        }

        [Fact]
        public void Should_Map_Api_Scope_Properties()
        {
            var model = new ApiScope
            {
                Description = "description",
                DisplayName = "displayname",
                Name = "foo",
                UserClaims = { "c1", "c2" },
                Properties =
                {
                    { "x", "xx" },
                    { "y", "yy" }
                },
                Enabled = false
            };

            var entity = model.ToEntity();

            entity.Description.Should().Be("description");
            entity.DisplayName.Should().Be("displayname");
            entity.Name.Should().Be("foo");
            entity.UserClaims.Select(c => c.Type).Should().BeEquivalentTo("c1", "c2");
            entity.Properties.Should().HaveCount(2);
            entity.Properties.Should().Contain(p => p.Key == "x" && p.Value == "xx");
            entity.Properties.Should().Contain(p => p.Key == "y" && p.Value == "yy");

            var mappedModel = entity.ToModel();

            mappedModel.Description.Should().Be("description");
            mappedModel.DisplayName.Should().Be("displayname");
            mappedModel.Enabled.Should().BeFalse();
            mappedModel.Name.Should().Be("foo");
            mappedModel.UserClaims.Should().BeEquivalentTo("c1", "c2");
            mappedModel.Properties.Should().BeEquivalentTo(new Dictionary<string, string> { { "x", "xx" }, { "y", "yy" } });
        }
    }
}
