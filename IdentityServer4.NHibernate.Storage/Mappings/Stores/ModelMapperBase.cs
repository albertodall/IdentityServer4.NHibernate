using System;
using IdentityServer4.NHibernate.Options;
using NHibernate.Mapping.ByCode;

namespace IdentityServer4.NHibernate.Mappings.Stores
{
    internal abstract class ModelMapperBase : ModelMapper
    {
        protected ModelMapperBase()
        {
            BeforeMapProperty += MapDateTimeAsUtc;
        }

        /// <summary>
        /// Maps every date property with <see cref="LocalToUtcDateTimeType"/>, because IdentityServer compares dates with the current UTC time.
        /// </summary>
        private static void MapDateTimeAsUtc(IModelInspector modelInspector, PropertyPath member, IPropertyMapper propertyCustomizer)
        {
            var propertyType = member.LocalMember.GetPropertyOrFieldType();
            if (propertyType == typeof(DateTime) || propertyType == typeof(DateTime?))
            {
                propertyCustomizer.Type<LocalToUtcDateTimeType>();
            }
        }

        protected static TableDefinition GetTableDefinition<TOptions>(string tableObjectName, TOptions options)
            where TOptions : StoreOptionsBase
        {
            var prop = typeof(TOptions).GetProperty(tableObjectName);
            if (prop != null)
            {
                return prop.GetValue(options, null) as TableDefinition;
            }
            return null;
        }
    }
}
