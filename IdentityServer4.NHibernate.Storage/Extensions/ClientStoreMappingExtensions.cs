using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using IdentityServer4.Models;

namespace IdentityServer4.NHibernate.Extensions
{
    /// <summary>
    /// Mapping between <see cref="Entities.Client"/> entities and models.
    /// </summary>
    public static class ClientStoreMappingExtensions
    {
        /// <summary>
        /// Maps a "Client" entity to a "Client" model.
        /// </summary>
        /// <param name="entity">The entity.</param>
        public static Models.Client ToModel(this Entities.Client entity)
        {
            if (entity == null)
            {
                return null;
            }

            return new Models.Client
            {
                Enabled = entity.Enabled,
                ClientId = entity.ClientId,
                ProtocolType = entity.ProtocolType,
                ClientSecrets = new HashSet<Secret>(entity.ClientSecrets.OrEmpty().Select(s => new Secret
                {
                    Description = s.Description,
                    Value = s.Value,
                    Expiration = s.Expiration,
                    Type = s.Type
                })),
                RequireClientSecret = entity.RequireClientSecret,
                ClientName = entity.ClientName,
                Description = entity.Description,
                ClientUri = entity.ClientUri,
                LogoUri = entity.LogoUri,
                RequireConsent = entity.RequireConsent,
                AllowRememberConsent = entity.AllowRememberConsent,
                AllowedGrantTypes = entity.AllowedGrantTypes.OrEmpty().Select(g => g.GrantType).ToList(),
                RequirePkce = entity.RequirePkce,
                AllowPlainTextPkce = entity.AllowPlainTextPkce,
                RequireRequestObject = entity.RequireRequestObject,
                AllowAccessTokensViaBrowser = entity.AllowAccessTokensViaBrowser,
                RedirectUris = new HashSet<string>(entity.RedirectUris.OrEmpty().Select(u => u.RedirectUri)),
                PostLogoutRedirectUris = new HashSet<string>(entity.PostLogoutRedirectUris.OrEmpty().Select(u => u.PostLogoutRedirectUri)),
                FrontChannelLogoutUri = entity.FrontChannelLogoutUri,
                FrontChannelLogoutSessionRequired = entity.FrontChannelLogoutSessionRequired,
                BackChannelLogoutUri = entity.BackChannelLogoutUri,
                BackChannelLogoutSessionRequired = entity.BackChannelLogoutSessionRequired,
                AllowOfflineAccess = entity.AllowOfflineAccess,
                AllowedScopes = new HashSet<string>(entity.AllowedScopes.OrEmpty().Select(s => s.Scope)),
                AlwaysIncludeUserClaimsInIdToken = entity.AlwaysIncludeUserClaimsInIdToken,
                IdentityTokenLifetime = entity.IdentityTokenLifetime,
                AllowedIdentityTokenSigningAlgorithms = entity.AllowedIdentityTokenSigningAlgorithms.SplitCommaSeparatedString(),
                AccessTokenLifetime = entity.AccessTokenLifetime,
                AuthorizationCodeLifetime = entity.AuthorizationCodeLifetime,
                AbsoluteRefreshTokenLifetime = entity.AbsoluteRefreshTokenLifetime,
                SlidingRefreshTokenLifetime = entity.SlidingRefreshTokenLifetime,
                ConsentLifetime = entity.ConsentLifetime,
                RefreshTokenUsage = (TokenUsage)entity.RefreshTokenUsage,
                UpdateAccessTokenClaimsOnRefresh = entity.UpdateAccessTokenClaimsOnRefresh,
                RefreshTokenExpiration = (TokenExpiration)entity.RefreshTokenExpiration,
                AccessTokenType = (AccessTokenType)entity.AccessTokenType,
                EnableLocalLogin = entity.EnableLocalLogin,
                IdentityProviderRestrictions = new HashSet<string>(entity.IdentityProviderRestrictions.OrEmpty().Select(r => r.Provider)),
                IncludeJwtId = entity.IncludeJwtId,
                Claims = new HashSet<ClientClaim>(entity.Claims.OrEmpty().Select(c => new ClientClaim(c.Type, c.Value, ClaimValueTypes.String))),
                AlwaysSendClientClaims = entity.AlwaysSendClientClaims,
                ClientClaimsPrefix = entity.ClientClaimsPrefix,
                PairWiseSubjectSalt = entity.PairWiseSubjectSalt,
                UserSsoLifetime = entity.UserSsoLifetime,
                UserCodeType = entity.UserCodeType,
                DeviceCodeLifetime = entity.DeviceCodeLifetime,
                AllowedCorsOrigins = new HashSet<string>(entity.AllowedCorsOrigins.OrEmpty().Select(o => o.Origin)),
                Properties = entity.Properties.OrEmpty().ToDictionary(p => p.Key, p => p.Value)
            };
        }

        /// <summary>
        /// Maps a "Client" model to a "Client" entity.
        /// </summary>
        /// <param name="model">The model.</param>
        public static Entities.Client ToEntity(this Models.Client model)
        {
            if (model == null)
            {
                return null;
            }

            return new Entities.Client
            {
                Enabled = model.Enabled,
                ClientId = model.ClientId,
                ProtocolType = model.ProtocolType,
                ClientSecrets = new HashSet<Entities.ClientSecret>(model.ClientSecrets.OrEmpty().Select(s => new Entities.ClientSecret
                {
                    Description = s.Description,
                    Value = s.Value,
                    Expiration = s.Expiration,
                    Type = s.Type
                })),
                RequireClientSecret = model.RequireClientSecret,
                ClientName = model.ClientName,
                Description = model.Description,
                ClientUri = model.ClientUri,
                LogoUri = model.LogoUri,
                RequireConsent = model.RequireConsent,
                AllowRememberConsent = model.AllowRememberConsent,
                AllowedGrantTypes = new HashSet<Entities.ClientGrantType>(model.AllowedGrantTypes.OrEmpty().Select(g => new Entities.ClientGrantType { GrantType = g })),
                RequirePkce = model.RequirePkce,
                AllowPlainTextPkce = model.AllowPlainTextPkce,
                RequireRequestObject = model.RequireRequestObject,
                AllowAccessTokensViaBrowser = model.AllowAccessTokensViaBrowser,
                RedirectUris = new HashSet<Entities.ClientRedirectUri>(model.RedirectUris.OrEmpty().Select(u => new Entities.ClientRedirectUri { RedirectUri = u })),
                PostLogoutRedirectUris = new HashSet<Entities.ClientPostLogoutRedirectUri>(model.PostLogoutRedirectUris.OrEmpty().Select(u => new Entities.ClientPostLogoutRedirectUri { PostLogoutRedirectUri = u })),
                FrontChannelLogoutUri = model.FrontChannelLogoutUri,
                FrontChannelLogoutSessionRequired = model.FrontChannelLogoutSessionRequired,
                BackChannelLogoutUri = model.BackChannelLogoutUri,
                BackChannelLogoutSessionRequired = model.BackChannelLogoutSessionRequired,
                AllowOfflineAccess = model.AllowOfflineAccess,
                AllowedScopes = new HashSet<Entities.ClientScope>(model.AllowedScopes.OrEmpty().Select(s => new Entities.ClientScope { Scope = s })),
                AlwaysIncludeUserClaimsInIdToken = model.AlwaysIncludeUserClaimsInIdToken,
                IdentityTokenLifetime = model.IdentityTokenLifetime,
                AllowedIdentityTokenSigningAlgorithms = model.AllowedIdentityTokenSigningAlgorithms.ToCommaSeparatedString(),
                AccessTokenLifetime = model.AccessTokenLifetime,
                AuthorizationCodeLifetime = model.AuthorizationCodeLifetime,
                AbsoluteRefreshTokenLifetime = model.AbsoluteRefreshTokenLifetime,
                SlidingRefreshTokenLifetime = model.SlidingRefreshTokenLifetime,
                ConsentLifetime = model.ConsentLifetime,
                RefreshTokenUsage = (int)model.RefreshTokenUsage,
                UpdateAccessTokenClaimsOnRefresh = model.UpdateAccessTokenClaimsOnRefresh,
                RefreshTokenExpiration = (int)model.RefreshTokenExpiration,
                AccessTokenType = (int)model.AccessTokenType,
                EnableLocalLogin = model.EnableLocalLogin,
                IdentityProviderRestrictions = new HashSet<Entities.ClientIdPRestriction>(model.IdentityProviderRestrictions.OrEmpty().Select(r => new Entities.ClientIdPRestriction { Provider = r })),
                IncludeJwtId = model.IncludeJwtId,
                Claims = new HashSet<Entities.ClientClaim>(model.Claims.OrEmpty().Select(c => new Entities.ClientClaim { Type = c.Type, Value = c.Value })),
                AlwaysSendClientClaims = model.AlwaysSendClientClaims,
                ClientClaimsPrefix = model.ClientClaimsPrefix,
                PairWiseSubjectSalt = model.PairWiseSubjectSalt,
                UserSsoLifetime = model.UserSsoLifetime,
                UserCodeType = model.UserCodeType,
                DeviceCodeLifetime = model.DeviceCodeLifetime,
                AllowedCorsOrigins = new HashSet<Entities.ClientCorsOrigin>(model.AllowedCorsOrigins.OrEmpty().Select(o => new Entities.ClientCorsOrigin { Origin = o })),
                Properties = new HashSet<Entities.ClientProperty>(model.Properties.OrEmpty().Select(p => new Entities.ClientProperty { Key = p.Key, Value = p.Value }))
            };
        }
    }
}
