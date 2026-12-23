using IdentityServer4.NHibernate.Entities;
using NHibernate.Mapping.ByCode;
using NHibernate.Mapping.ByCode.Conformist;

namespace IdentityServer4.NHibernate.Mappings.Stores.Operational
{
    internal sealed class DeviceFlowCodesMap : ClassMapping<DeviceFlowCodes>
    {
        public DeviceFlowCodesMap()
        {
            Id(p => p.ID, map =>
            {
                map.Column("UserCode");
                map.Generator(Generators.Assigned);
                map.Length(200);
            });

            Property(p => p.DeviceCode, map =>
            {
                map.Length(200);
                map.UniqueKey("UK_DeviceCode");
                map.NotNullable(true);
            });

            Property(p => p.SubjectId, map => map.Length(200));

            Property(p => p.SessionId, map => map.Length(100));

            Property(p => p.ClientId, map =>
            {
                map.Length(200);
                map.NotNullable(true);
            });

            Property(p => p.Description, map => map.Length(200));
            Property(p => p.CreationTime, map => map.NotNullable(true));
            Property(p => p.Expiration, map =>
            {
                map.NotNullable(true);
                map.Index("IX_DeviceFlowCodes_Expiration");
            });
            Property(p => p.Data, map => 
            {
                map.Length(50000);
                map.NotNullable(true);
            });
        }
    }
}
