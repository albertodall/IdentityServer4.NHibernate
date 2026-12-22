using System.Collections.Generic;
using System.Linq;

namespace IdentityServer4.NHibernate.Extensions
{
    /// <summary>
    /// Mapping between <see cref="Entities.ApiResource"/>, <see cref="Entities.IdentityResource"/>
    /// and <see cref="Entities.ApiScope"/> entities and models.
    /// </summary>
    public static class ResourceStoreMappingExtensions
    {
        /// <summary>
        /// Maps a "ApiResource" entity to a "ApiResource" model.
        /// </summary>
        /// <param name="entity">The entity.</param>
        public static Models.ApiResource ToModel(this Entities.ApiResource entity)
        {
            if (entity == null)
            {
                return null;
            }

            return new Models.ApiResource
            {
                Enabled = entity.Enabled,
                Name = entity.Name,
                DisplayName = entity.DisplayName,
                Description = entity.Description,
                ShowInDiscoveryDocument = entity.ShowInDiscoveryDocument,
                UserClaims = new HashSet<string>(entity.UserClaims.OrEmpty().Select(c => c.Type)),
                Properties = entity.Properties.OrEmpty().ToDictionary(p => p.Key, p => p.Value),
                ApiSecrets = new HashSet<Models.Secret>(entity.Secrets.OrEmpty().Select(s => new Models.Secret
                {
                    Description = s.Description,
                    Value = s.Value,
                    Expiration = s.Expiration,
                    Type = s.Type
                })),
                Scopes = new HashSet<string>(entity.Scopes.OrEmpty().Select(s => s.Scope)),
                AllowedAccessTokenSigningAlgorithms = entity.AllowedAccessTokenSigningAlgorithms.SplitCommaSeparatedString()
            };
        }

        /// <summary>
        /// Maps a "ApiResource" model to an "ApiResource" entity.
        /// </summary>
        /// <param name="model">The model.</param>
        public static Entities.ApiResource ToEntity(this Models.ApiResource model)
        {
            if (model == null)
            {
                return null;
            }

            return new Entities.ApiResource
            {
                Enabled = model.Enabled,
                Name = model.Name,
                DisplayName = model.DisplayName,
                Description = model.Description,
                ShowInDiscoveryDocument = model.ShowInDiscoveryDocument,
                UserClaims = new HashSet<Entities.ApiResourceClaim>(model.UserClaims.OrEmpty().Select(c => new Entities.ApiResourceClaim { Type = c })),
                Properties = new HashSet<Entities.ApiResourceProperty>(model.Properties.OrEmpty().Select(p => new Entities.ApiResourceProperty { Key = p.Key, Value = p.Value })),
                Secrets = new HashSet<Entities.ApiResourceSecret>(model.ApiSecrets.OrEmpty().Select(s => new Entities.ApiResourceSecret
                {
                    Description = s.Description,
                    Value = s.Value,
                    Expiration = s.Expiration,
                    Type = s.Type
                })),
                Scopes = new HashSet<Entities.ApiResourceScope>(model.Scopes.OrEmpty().Select(s => new Entities.ApiResourceScope { Scope = s })),
                AllowedAccessTokenSigningAlgorithms = model.AllowedAccessTokenSigningAlgorithms.ToCommaSeparatedString()
            };
        }

        /// <summary>
        /// Maps an "IdentityResource" entity to an "IdentityResource" model.
        /// </summary>
        /// <param name="entity">The entity.</param>
        public static Models.IdentityResource ToModel(this Entities.IdentityResource entity)
        {
            if (entity == null)
            {
                return null;
            }

            return new Models.IdentityResource
            {
                Enabled = entity.Enabled,
                Name = entity.Name,
                DisplayName = entity.DisplayName,
                Description = entity.Description,
                ShowInDiscoveryDocument = entity.ShowInDiscoveryDocument,
                UserClaims = new HashSet<string>(entity.UserClaims.OrEmpty().Select(c => c.Type)),
                Properties = entity.Properties.OrEmpty().ToDictionary(p => p.Key, p => p.Value),
                Required = entity.Required,
                Emphasize = entity.Emphasize
            };
        }

        /// <summary>
        /// Maps an "IdentityResource" model to an "IdentityResource" entity.
        /// </summary>
        /// <param name="model">The model.</param>
        public static Entities.IdentityResource ToEntity(this Models.IdentityResource model)
        {
            if (model == null)
            {
                return null;
            }

            return new Entities.IdentityResource
            {
                Enabled = model.Enabled,
                Name = model.Name,
                DisplayName = model.DisplayName,
                Description = model.Description,
                ShowInDiscoveryDocument = model.ShowInDiscoveryDocument,
                UserClaims = new HashSet<Entities.IdentityResourceClaim>(model.UserClaims.OrEmpty().Select(c => new Entities.IdentityResourceClaim { Type = c })),
                Properties = new HashSet<Entities.IdentityResourceProperty>(model.Properties.OrEmpty().Select(p => new Entities.IdentityResourceProperty { Key = p.Key, Value = p.Value })),
                Required = model.Required,
                Emphasize = model.Emphasize
            };
        }

        /// <summary>
        /// Maps an "ApiScope" entity to an "ApiScope" model.
        /// </summary>
        /// <param name="entity">The entity.</param>
        public static Models.ApiScope ToModel(this Entities.ApiScope entity)
        {
            if (entity == null)
            {
                return null;
            }

            return new Models.ApiScope
            {
                Enabled = entity.Enabled,
                Name = entity.Name,
                DisplayName = entity.DisplayName,
                Description = entity.Description,
                ShowInDiscoveryDocument = entity.ShowInDiscoveryDocument,
                UserClaims = new HashSet<string>(entity.UserClaims.OrEmpty().Select(c => c.Type)),
                Properties = entity.Properties.OrEmpty().ToDictionary(p => p.Key, p => p.Value),
                Required = entity.Required,
                Emphasize = entity.Emphasize
            };
        }

        /// <summary>
        /// Maps an "ApiScope" model to an "ApiScope" entity.
        /// </summary>
        /// <param name="model">The model.</param>
        public static Entities.ApiScope ToEntity(this Models.ApiScope model)
        {
            if (model == null)
            {
                return null;
            }

            return new Entities.ApiScope
            {
                Enabled = model.Enabled,
                Name = model.Name,
                DisplayName = model.DisplayName,
                Description = model.Description,
                ShowInDiscoveryDocument = model.ShowInDiscoveryDocument,
                UserClaims = new HashSet<Entities.ApiScopeClaim>(model.UserClaims.OrEmpty().Select(c => new Entities.ApiScopeClaim { Type = c })),
                Properties = new HashSet<Entities.ApiScopeProperty>(model.Properties.OrEmpty().Select(p => new Entities.ApiScopeProperty { Key = p.Key, Value = p.Value })),
                Required = model.Required,
                Emphasize = model.Emphasize
            };
        }
    }
}
