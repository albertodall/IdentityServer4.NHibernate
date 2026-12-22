using System;
using System.Collections.Generic;
using System.Linq;

namespace IdentityServer4.NHibernate.Extensions
{
    internal static class MappingCollectionExtensions
    {
        public static IEnumerable<T> OrEmpty<T>(this IEnumerable<T> source)
        {
            return source ?? Enumerable.Empty<T>();
        }

        public static string ToCommaSeparatedString(this IEnumerable<string> values)
        {
            if (values == null || !values.Any())
            {
                return null;
            }

            return string.Join(",", values);
        }

        public static ICollection<string> SplitCommaSeparatedString(this string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return new HashSet<string>();
            }

            return new HashSet<string>(value.Trim().Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries));
        }
    }
}
