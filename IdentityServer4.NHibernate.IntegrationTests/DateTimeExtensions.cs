using System;

namespace IdentityServer4.NHibernate.IntegrationTests
{
    internal static class DateTimeExtensions
    {
        /// <summary>
        /// Drops the fraction of a second, whose precision depends on the database.
        /// </summary>
        public static DateTime TruncateToSeconds(this DateTime value) =>
            value.AddTicks(-(value.Ticks % TimeSpan.TicksPerSecond));
    }
}
