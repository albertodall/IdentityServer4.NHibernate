using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using IdentityServer4.Models;
using IdentityServer4.NHibernate.Entities;
using IdentityServer4.NHibernate.Extensions;
using IdentityServer4.Stores;
using Microsoft.Extensions.Logging;
using NHibernate;
using NHibernate.Criterion;
using NHibernate.Transform;

namespace IdentityServer4.NHibernate.Stores
{
    /// <summary>
    /// Implementation of the NHibernate-based IResourceStore.
    /// </summary>
    /// <seealso cref="IdentityServer4.Stores.IResourceStore" />
    public class ResourceStore : IResourceStore
    {
        private readonly ISession _session;
        private readonly ILogger<ResourceStore> _logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="ResourceStore"/> class.
        /// </summary>
        /// <param name="session">The NHibernate session used to retrieve the data.</param>
        /// <param name="logger">The logger.</param>
        public ResourceStore(ISession session, ILogger<ResourceStore> logger)
        {
            _session = session ?? throw new ArgumentNullException(nameof(session));
            _logger = logger;
        }

        /// <summary>
        /// Finds the API resources by name.
        /// </summary>
        /// <param name="apiResourceNames">The names.</param>
        /// <returns></returns>
        public async Task<IEnumerable<Models.ApiResource>> FindApiResourcesByNameAsync(IEnumerable<string> apiResourceNames)
        {
            if (apiResourceNames == null) throw new ArgumentNullException(nameof(apiResourceNames));

            var names = apiResourceNames.ToList();
            var byName = Restrictions.On<Entities.ApiResource>(r => r.Name).IsIn(names);

            var resourcesQuery = _session.QueryOver<Entities.ApiResource>()
                .Where(byName)
                .Fetch(SelectMode.Fetch, api => api.Secrets)
                .TransformUsing(Transformers.DistinctRootEntity)
                .Future();
            IncludeResourceChildCollection<Entities.ApiResource>(api => api.Scopes, byName);
            IncludeResourceChildCollection<Entities.ApiResource>(api => api.UserClaims, byName);
            IncludeResourceChildCollection<Entities.ApiResource>(api => api.Properties, byName);

            var result = (await resourcesQuery.GetEnumerableAsync())
                .Where(r => names.Contains(r.Name))
                .ToList();

            var models = result.Select(x => x.ToModel()).ToArray();

            if (result.Any())
            {
                _logger.LogDebug("Found {apis} API resource in database", result.Select(x => x.Name));
            }
            else
            {
                _logger.LogDebug("Did not find {apis} API resource in database", apiResourceNames);
            }

            return models;
        }

        /// <summary>
        /// Gets API resources by scope name.
        /// </summary>
        /// <param name="scopeNames">Scope name/names.</param>
        /// <returns></returns>
        public async Task<IEnumerable<Models.ApiResource>> FindApiResourcesByScopeNameAsync(IEnumerable<string> scopeNames)
        {
            var names = scopeNames.ToList();
            var resourcesWithScopes = QueryOver.Of<Entities.ApiResource>()
                .JoinQueryOver<ApiResourceScope>(api => api.Scopes)
                    .Where(s => s.Scope.IsIn(names))
                .Select(api => api.ID);

            var byScope = Subqueries.WhereProperty<Entities.ApiResource>(api => api.ID).In(resourcesWithScopes);

            var resourcesQuery = _session.QueryOver<Entities.ApiResource>()
                .Where(byScope)
                .Fetch(SelectMode.Fetch, api => api.Secrets)
                .TransformUsing(Transformers.DistinctRootEntity)
                .Future();
            IncludeResourceChildCollection<Entities.ApiResource>(api => api.Scopes, byScope);
            IncludeResourceChildCollection<Entities.ApiResource>(api => api.UserClaims, byScope);
            IncludeResourceChildCollection<Entities.ApiResource>(api => api.Properties, byScope);

            var results = (await resourcesQuery.GetEnumerableAsync())
                .Where(api => api.Scopes.Any(s => names.Contains(s.Scope)));

            var models = results.Select(x => x.ToModel()).ToArray();

            _logger.LogDebug("Found {apis} API scopes in database", models.Select(x => x.Name));

            return models;
        }
        
        /// <summary>
        /// Gets identity resources by scope names.
        /// </summary>
        /// <param name="scopeNames">Scope name/names.</param>
        public async Task<IEnumerable<Models.IdentityResource>> FindIdentityResourcesByScopeNameAsync(IEnumerable<string> scopeNames)
        {
            var names = scopeNames.ToList();
            var byName = Restrictions.On<Entities.IdentityResource>(r => r.Name).IsIn(names);

            var resourcesQuery = _session.QueryOver<Entities.IdentityResource>()
                .Where(byName)
                .Fetch(SelectMode.Fetch, ir => ir.UserClaims)
                .TransformUsing(Transformers.DistinctRootEntity)
                .Future();
            IncludeResourceChildCollection<Entities.IdentityResource>(ir => ir.Properties, byName);

            var results = (await resourcesQuery.GetEnumerableAsync())
                .Where(r => names.Contains(r.Name))
                .ToList();

            _logger.LogDebug("Found {scopes} identity scopes in database", results.Select(x => x.Name));

            return results.Select(x => x.ToModel()).ToArray();
        }

        /// <summary>
        /// Gets scopes by scope name.
        /// </summary>
        /// <param name="scopeNames">Scope name/names.</param>
        public async Task<IEnumerable<Models.ApiScope>> FindApiScopesByNameAsync(IEnumerable<string> scopeNames)
        {
            var names = scopeNames.ToList();
            var byName = Restrictions.On<Entities.ApiScope>(scope => scope.Name).IsIn(names);

            var apiScopesQuery = _session.QueryOver<Entities.ApiScope>()
                .Where(byName)
                .Fetch(SelectMode.Fetch, scope => scope.UserClaims)
                .TransformUsing(Transformers.DistinctRootEntity)
                .Future();
            IncludeResourceChildCollection<Entities.ApiScope>(scope => scope.Properties, byName);

            var results = (await apiScopesQuery.GetEnumerableAsync())
                .Where(scope => names.Contains(scope.Name))
                .ToList();

            _logger.LogDebug("Found {scopes} scopes in database", results.Select(x => x.Name));

            return results.Select(x => x.ToModel()).ToArray();
        }

        /// <summary>
        /// Gets all resources.
        /// </summary>
        public async Task<Resources> GetAllResourcesAsync()
        {
            Resources result;
            using (var tx = _session.BeginTransaction())
            {
                var identityResources = _session.QueryOver<Entities.IdentityResource>()
                    .Fetch(SelectMode.Fetch, ir => ir.UserClaims)
                    .TransformUsing(Transformers.DistinctRootEntity)
                    .Future();
                IncludeResourceChildCollection<Entities.IdentityResource>(ir => ir.Properties);

                var apiResources = _session.QueryOver<Entities.ApiResource>()
                    .Fetch(SelectMode.Fetch, ar => ar.Secrets)
                    .TransformUsing(Transformers.DistinctRootEntity)
                    .Future();
                IncludeResourceChildCollection<Entities.ApiResource>(ar => ar.Scopes);
                IncludeResourceChildCollection<Entities.ApiResource>(ar => ar.UserClaims);
                IncludeResourceChildCollection<Entities.ApiResource>(ar => ar.Properties);

                var apiScopes = _session.QueryOver<Entities.ApiScope>()
                    .Fetch(SelectMode.Fetch, scope => scope.UserClaims)
                    .TransformUsing(Transformers.DistinctRootEntity)
                    .Future();
                IncludeResourceChildCollection<Entities.ApiScope>(scope => scope.Properties);

                result = new Resources(
                    (await identityResources.GetEnumerableAsync())
                        .Select(identity => identity.ToModel())
                        .ToArray(),
                    (await apiResources.GetEnumerableAsync())
                        .Select(api => api.ToModel())
                        .ToArray(),
                    (await apiScopes.GetEnumerableAsync())
                        .Select(scope => scope.ToModel())
                        .ToArray()
                );

                await tx.CommitAsync();
            }

            _logger.LogDebug("Found {scopes} as all scopes, and {apis} as API resources",
                result.IdentityResources.Select(identity => identity.Name)
                    .Union(result.ApiScopes.Select(scope => scope.Name)),
                result.ApiResources.Select(r => r.Name));

            return result;
        }

        /// <summary>
        /// Queues a query that adds one collection to the entities loaded by the first query, so collections don't multiply each other's rows.
        /// </summary>
        private void IncludeResourceChildCollection<T>(Expression<Func<T, object>> collection, ICriterion filter = null)
            where T : class
        {
            var query = _session.QueryOver<T>();
            if (filter != null)
            {
                query.Where(filter);
            }

            query
                .Fetch(SelectMode.ChildFetch, entity => entity)
                .Fetch(SelectMode.Fetch, collection)
                .Future();
        }
    }
}
