using System;
using System.Data.Common;
using NHibernate.Engine;
using NHibernate.Type;

namespace IdentityServer4.NHibernate.Mappings.Stores
{
    /// <summary>
    /// Reads dates as UTC. SQLite stores dates as text, and NHibernate converts them to local time when it parses them.
    /// </summary>
    [Serializable]
    internal sealed class LocalToUtcDateTimeType : DateTimeType
    {
        protected override DateTime GetDateTime(DbDataReader rs, int index, ISessionImplementor session)
        {
            var value = base.GetDateTime(rs, index, session);

            // Only SQLite returns local dates; the other databases return them as they were stored.
            return value.Kind == DateTimeKind.Local ? value.ToUniversalTime() : value;
        }
    }
}
