using IdentityServer4.NHibernate.Entities;
using NHibernate.Mapping.ByCode;
using NHibernate.Mapping.ByCode.Conformist;

namespace IdentityServer4.NHibernate.Mappings.Stores.Operational
{
    internal sealed class PersistedGrantMap : ClassMapping<PersistedGrant>
    {
        public PersistedGrantMap()
        {
            Id(p => p.ID, map =>
            {
                map.Column("Key");
                map.Generator(Generators.Assigned);
                map.Length(200);
            });

            Property(p => p.SubjectId, map => map.Length(200));

            Property(p => p.SessionId, map => map.Length(100));

            Property(p => p.ClientId, map =>
            {
                map.Length(200);
                map.NotNullable(true);
            });

            Property(p => p.Type, map =>
            {
                map.Length(50);
                map.NotNullable(true);
            });

            Property(p => p.CreationTime, map => map.NotNullable(true));
            Property(p => p.Expiration, map =>
            {
                map.Index("IX_PersistedGrant_Expiration");
            });
            Property(p => p.ConsumedTime);
            Property(p => p.Description, map => map.Length(200));
            Property(p => p.Data, map => 
            {
                map.Length(50000);
                map.NotNullable(true);
            });
        }
    }
}