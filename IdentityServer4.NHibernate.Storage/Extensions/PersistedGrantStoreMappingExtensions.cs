namespace IdentityServer4.NHibernate.Extensions
{
    /// <summary>
    /// Mapping between <see cref="Entities.PersistedGrant"/> entities and models.
    /// </summary>
    public static class PersistedGrantStoreMappingExtensions
    {
        /// <summary>
        /// Maps a "PersistedGrant" entity to a "PersistedGrant" model.
        /// </summary>
        /// <param name="entity">The entity.</param>
        public static Models.PersistedGrant ToModel(this Entities.PersistedGrant entity)
        {
            if (entity == null)
            {
                return null;
            }

            return new Models.PersistedGrant
            {
                Key = entity.ID,
                Type = entity.Type,
                SubjectId = entity.SubjectId,
                SessionId = entity.SessionId,
                ClientId = entity.ClientId,
                Description = entity.Description,
                CreationTime = entity.CreationTime,
                Expiration = entity.Expiration,
                ConsumedTime = entity.ConsumedTime,
                Data = entity.Data
            };
        }

        /// <summary>
        /// Maps a "PersistedGrant" model to a "PersistedGrant" entity.
        /// </summary>
        /// <param name="model">The model.</param>
        public static Entities.PersistedGrant ToEntity(this Models.PersistedGrant model)
        {
            if (model == null)
            {
                return null;
            }

            var entity = new Entities.PersistedGrant();
            model.UpdateEntity(entity);
            return entity;
        }

        /// <summary>
        /// Updates an entity from a model.
        /// </summary>
        /// <param name="model">The source model.</param>
        /// <param name="entity">The entity to update.</param>
        public static void UpdateEntity(this Models.PersistedGrant model, Entities.PersistedGrant entity)
        {
            entity.ID = model.Key;
            entity.Type = model.Type;
            entity.SubjectId = model.SubjectId;
            entity.SessionId = model.SessionId;
            entity.ClientId = model.ClientId;
            entity.Description = model.Description;
            entity.CreationTime = model.CreationTime;
            entity.Expiration = model.Expiration;
            entity.ConsumedTime = model.ConsumedTime;
            entity.Data = model.Data;
        }
    }
}
