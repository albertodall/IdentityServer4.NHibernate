# IdentityServer4.NHibernate
IdentityServer4.NHibernate is a persistence layer for IdentityServer4 configuration and operational data that uses [NHibernate](https://github.com/nhibernate/nhibernate-core) to access the storage layer.
It's heavily based on the [Entity Framework provider](https://github.com/DuendeArchive/IdentityServer4/tree/4.1.2/src/EntityFramework), to implement all the features required by IdentityServer.

I decided not to use [FluentNHibernate](https://github.com/nhibernate/fluent-nhibernate) for mappings, to keep the number of dependencies as small as possible.
All mappings are defined using the integrated _Mapping By Code_ feature and the _Loquacious API_.

# Current status
### NuGet
[![NuGet](https://img.shields.io/nuget/v/IdentityServer4.Contrib.NHibernate.svg)](https://www.nuget.org/packages/IdentityServer4.Contrib.NHibernate/)

# Requirements
- .NET 10
- IdentityServer4 4.1.2


# Configuration
To configure the provider, add it to the IdentityServer configuration in `Program.cs`.

```c#
builder.Services.AddIdentityServer()
    .AddDeveloperSigningCredential()
    .AddNHibernateStores(
        Databases.SqlServer()
            .UsingConnectionString(builder.Configuration.GetConnectionString("Default"))
            .EnableSqlStatementsLogging(),
        cfgStore =>
        {
            cfgStore.DefaultSchema = "dbo";
        },
        opStore =>
        {
            opStore.DefaultSchema = "dbo";
        }
    )
```
In this example, we are configuring the NHibernate provider in order to:

1. Store the configuration data in a [SQL Server](https://www.microsoft.com/en-us/sql-server/) 2012 (or later) database, whose connection string is the one called `Default` in the `appsettings.json` file.
2. Show all the generated SQL statements in the console (`EnableSqlStatementsLogging()`).
3. Put all the configuration store objects and operational store objects in the `dbo` schema.


# Supported Databases

Currently, the provider directly supports the following databases:

- SQL Server 2012 or later
- [SQLite](https://www.sqlite.org)
- [SQLite](https://www.sqlite.org) in-memory (not suitable for production).
- [PostgreSQL](https://www.postgresql.org)
- [MySQL](https://dev.mysql.com)

You can also use any other database supported by NHibernate, by passing a configuration with its dialect and driver.

Remember to add the driver package for your database to your IdentityServer project:

- For [SQL Server](https://www.nuget.org/packages/Microsoft.Data.SqlClient): `Install-Package Microsoft.Data.SqlClient`
- For [SQLite](https://www.nuget.org/packages/System.Data.SQLite.Core): `Install-Package System.Data.SQLite.Core`
- For [PostgreSQL](https://www.nuget.org/packages/Npgsql): `Install-Package Npgsql`
- For [MySQL](https://www.nuget.org/packages/MySql.Data): `Install-Package MySql.Data`

`Microsoft.Data.SqlClient` encrypts connections by default: if the SQL Server certificate isn't trusted by the client, add `TrustServerCertificate=True` (or `Encrypt=False`) to the connection string.

# Database Schema Creation
In the package's _content/Scripts_ folder you will find the schema creation scripts for every supported database.
You can use these scripts to create the database objects in the database you're going to use.
Before running them, remember to adapt them to your database schema.

# Upgrading from 3.x
Version 4.0.0 changes the database schema. Before deploying it, back up the database and run the upgrade script for your database, found in the package's _content/Scripts/Migrations/4.0.0_ folder and in the [Migrations/4.0.0](https://github.com/albertodall/IdentityServer4.NHibernate/tree/4.0.0/Migrations/4.0.0) folder of this repository.

# Additional configuration options
The `ConfigurationStoreOptions` class has an additional `EnableConfigurationStoreCache` option that enables the default cache for the configuration store.

# Known Issues
1. Like the official Entity Framework provider, this one splits the storage into two logical stores:

    - _Configuration Store_
    - _Operational Store_

    The difference here is that the Entity Framework provider configures two `DbContext` instances, one for each store, so you could put each store in a dedicated database.
    With this provider, both stores are managed by the same NHibernate *SessionFactory*, so they have to be created in the same database. It's possible to put them in different database schemas, but the database has to be the same.

2. The SQLite in-memory database exists only while the application keeps a connection to it open, and it isn't shared with other processes, so its data is lost when the application stops.
That's why it's not recommended to use this provider in production with an in-memory SQLite backing store.

3. IdentityServer4 is archived and no longer maintained. Version 4.1.2 and some of the packages it depends on have known vulnerabilities, which this provider can't fix.

4. The token cleanup deletes each batch with a single query that has one parameter per record. SQL Server accepts at most 2100 parameters per query, so keep `TokenCleanupBatchSize` below that value on SQL Server (the default is 100).

# Contributors
I wish to thank all the contributors to this project:

- [Ivan](https://github.com/mtivan)
- [Hiller](https://github.com/Hiller)

# Acknowledgements
This package has been built using these awesome Open Source projects:

- [.NET](https://github.com/dotnet)
- [FluentAssertions](https://github.com/fluentassertions)
- [MinVer](https://github.com/adamralph/minver)
- [NHibernate](https://github.com/NHibernate)
- [xUnit](https://github.com/xunit)

And obviously, [IdentityServer](https://github.com/IdentityServer). :-)

Thanks everybody for the great work!
