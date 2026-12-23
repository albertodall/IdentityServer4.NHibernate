using IdentityServer4.NHibernate.Entities;
using NHibernate.Mapping.ByCode.Conformist;

namespace IdentityServer4.NHibernate.Mappings.Stores.Configuration
{
    internal sealed class ClientSecretMap : ClassMapping<ClientSecret>
    {
        public ClientSecretMap()
        {
            Id(p => p.ID);

            Property(p => p.Description, map => map.Length(2000));

            Property(p => p.Value, map =>
            {
                map.Length(4000);
                map.NotNullable(true);
            });

            Property(p => p.Expiration);

            Property(p => p.Type, map =>
            {
                map.Length(250);
                map.NotNullable(true);
            });

            Property(p => p.Created, map => map.NotNullable(true));
        }
    }
}
