## Build 4.0.0
_Release notes - IdentityServer4.NHibernate - Version 4.0.0_

==breaking change==
- The package targets **only** `net10.0`, and requires IdentityServer4 4.1.2.
- The database schema changed: back up the database and run the upgrade script for your database before deploying this version. The scripts are in the package's _content/Scripts/Migrations/4.0.0_ folder and in the [Migrations/4.0.0](https://github.com/albertodall/IdentityServer4.NHibernate/tree/4.0.0/Migrations/4.0.0) folder of the repository.
  On SQLite, the script can't make the existing columns `NOT NULL`, and the new columns keep a default value; recreate the database to get the same schema as a new installation.
- The SQL Server configurations use the `Microsoft.Data.SqlClient` driver: install the [Microsoft.Data.SqlClient](https://www.nuget.org/packages/Microsoft.Data.SqlClient) package instead of `System.Data.SqlClient`.
  It encrypts connections by default, so add `TrustServerCertificate=True` (or `Encrypt=False`) to the connection string if the server certificate isn't trusted by the client.
  To keep the old driver, set it on the configuration: `Databases.SqlServer().DataBaseIntegration(db => db.Driver<Sql2008ClientDriver>())`.
- Lookups are case-sensitive on every database, like the Entity Framework provider: client ids, resource and scope names, persisted grant keys and filters, and device and user codes must match exactly. Before, SQL Server and MySQL, whose collations are usually case-insensitive, also matched values that differed only in case.
- `Databases.SqlServer2008()` and `Databases.SqlServer2012()` are replaced by `Databases.SqlServer()`, which uses the SQL Server 2012 dialect. The package's schema script for SQL Server is now _SqlServer.sql_.
  SQL Server 2008 is no longer supported; to keep using it, set the old dialect on the configuration: `Databases.SqlServer().DataBaseIntegration(db => db.Dialect<MsSql2008Dialect>())`.
- The `ResourceStore` constructor takes an `ISession` instead of an `IStatelessSession`. This only matters if you create the store yourself: `AddNHibernateStores` registers both sessions.

__New features__
- The schema now stores every property of the IdentityServer4 entities, like the Entity Framework provider:
  - `Clients`: `RequireRequestObject`, `UserSsoLifetime`, `DeviceCodeLifetime`, `Created`, `Updated`, `LastAccessed` and `NonEditable`
  - `ClientSecrets`: `Type` and `Created`; `Value` is now up to 4000 characters long
  - `ApiResources`: `Enabled`, `ShowInDiscoveryDocument`, `Created`, `Updated`, `LastAccessed` and `NonEditable`
  - `ApiResourceSecrets`: `Expiration` and `Created`
  - `ApiScopes`: `Required`, and the new `ApiScopeProperties` table
  - `IdentityResources`: `Created`, `Updated` and `NonEditable`
  - `PersistedGrants`: `Description` and `ConsumedTime`
- The `Enabled`, `Required`, `Emphasize` and `ShowInDiscoveryDocument` columns of `ApiScopes` and `IdentityResources`, and the `RefreshTokenExpiration` and `AccessTokenType` columns of `Clients`, are now `NOT NULL`.
- AutoMapper has been replaced by hand-written mappers; the `ToModel`, `ToEntity` and `UpdateEntity` extension methods keep their names.
- Upgraded to NHibernate 5.7.1.
- Symbols are published to NuGet.org.

__Resolved issues__
- Persisted grant filters on `SessionId` and `ClientId` compared the values with `SubjectId`.
- Persisted grants read from the store had no `Key`.
- The `IX_Subject_Client_Type` and `IX_Subject_Session_Type` indexes had the wrong columns; the device codes table had no index on `Expiration`.
- On SQLite, dates were read as local time instead of UTC, so client and API resource secrets expired late on servers ahead of UTC, and early on servers behind it, by the UTC offset.
- Fetching API scopes returned a scope more than once when it had several claims.
- Fetching API resources by scope name returned only the requested scopes of each resource.
- Fetching a client or resources loaded all their collections in a few joined queries, whose rows grew with the product of the collection sizes; each collection now has its own query, and all of them are sent in one round trip.
- [#17](https://github.com/albertodall/IdentityServer4.NHibernate/issues/17) - Automapper 9 - 10 Version Mismatch
- [#18](https://github.com/albertodall/IdentityServer4.NHibernate/issues/18) - Automapper 11 is not supported
- [#20](https://github.com/albertodall/IdentityServer4.NHibernate/pull/20) - Automapper and multitargetting ([@Hiller](https://github.com/Hiller))

__Known issues__
- IdentityServer4 is archived and no longer maintained. IdentityServer4 4.1.2 has known vulnerabilities, and so do some of the packages it depends on: `Newtonsoft.Json` 12.0.2, `System.IdentityModel.Tokens.Jwt` 5.6.0 and `Microsoft.IdentityModel.JsonWebTokens` 5.6.0.

## Build 3.1.0
_Release notes - IdentityServer4.NHibernate - Version 3.1.1_

__New features__
- Support for IdentityServer4 version 4.1

__Resolved issues__
- No issues

## Build 3.0.4
_Release notes - IdentityServer4.NHibernate - Version 3.0.4_

__New features__
- No new features

__Resolved issues__
- [#15](https://github.com/albertodall/IdentityServer4.NHibernate/issues/15) - SqlException: Incorrect syntax near the keyword 'Key'. ([@Hiller](https://github.com/Hiller)) 


## Build 3.0.3
_Release notes - IdentityServer4.NHibernate - Version 3.0.3_

__New features__
- Native support for [PostgreSQL](https://www.postgresql.org) and [MySQL](https://dev.mysql.com) databases.

__Resolved issues__
- [#13](https://github.com/albertodall/IdentityServer4.NHibernate/issues/13) - MySql support ([@pigsi](https://github.com/pigsi)) 

## Build 3.0.2
_Release notes - IdentityServer4.NHibernate - Version 3.0.2_

__New features__
- No new features

__Resolved issues__
- [#11](https://github.com/albertodall/IdentityServer4.NHibernate/issues/11) - Session is closed exception ([@lcetinapta](https://github.com/lcetinapta)) 

## Build 3.0.1
_Release notes - IdentityServer4.NHibernate - Version 3.0.1_

__New features__
- [SourceLink](https://github.com/dotnet/sourcelink) support

__Resolved issues__

- [#8](https://github.com/albertodall/IdentityServer4.NHibernate/issues/8) - Invalid DI configuration ([@mtivan](https://github.com/mtivan)) 

## Build 3.0.0
_Release notes - IdentityServer4.NHibernate - Version 3.0.0_

__New features__
- Support for IdentityServer4 version 4.0

## Build 2.1.4
_Release notes - IdentityServer4.NHibernate - Version 2.1.4_

__New features__
- No new features

__Resolved issues__
- [#15](https://github.com/albertodall/IdentityServer4.NHibernate/issues/15) - SqlException: Incorrect syntax near the keyword 'Key'. ([@Hiller](https://github.com/Hiller)) 

## Build 2.1.3
_Release notes - IdentityServer4.NHibernate - Version 2.1.3_

__New features__
- Native support for [PostgreSQL](https://www.postgresql.org) and [MySQL](https://dev.mysql.com) databases.

__Resolved issues__
- [#13](https://github.com/albertodall/IdentityServer4.NHibernate/issues/13) - MySql support ([@pigsi](https://github.com/pigsi)) 


## Build 2.1.2
_Release notes - IdentityServer4.NHibernate - Version 2.1.2_

__New features__
- None

__Resolved Issues__
- [#11](https://github.com/albertodall/IdentityServer4.NHibernate/issues/11) - Session is closed exception ([@lcetinapta](https://github.com/lcetinapta)) 

## Build 2.1.1
_Release notes - IdentityServer4.NHibernate - Version 2.1.1_

__New features__
- None

__Resolved Issues__
- [#8](https://github.com/albertodall/IdentityServer4.NHibernate/issues/8) - Invalid DI configuration ([@mtivan](https://github.com/mtivan)) 

## Build 2.1.0
_Release notes - IdentityServer4.NHibernate - Version 2.1.0_

__New features__
- Support for IdentityServer4 version 3.1
- Azure DevOps Multi-stage Pipeline deployment

==breaking change==
This version supports **only** `netcoreapp31` targeted projects. If your project doesn't target this .NET Core version, you can:
- Use version [2.0.0](https://www.nuget.org/packages/IdentityServer4.Contrib.NHibernate/2.0.0) if your project targets `netcoreapp3`.
- Use version [1.1.4](https://www.nuget.org/packages/IdentityServer4.Contrib.NHibernate/1.1.4) for older targets.

__Resolved issues__
- No issues

## Build 2.0.4
_Release notes - IdentityServer4.NHibernate - Version 2.0.4_

__New features__
- No new features

__Resolved issues__
- [#15](https://github.com/albertodall/IdentityServer4.NHibernate/issues/15) - SqlException: Incorrect syntax near the keyword 'Key'. ([@Hiller](https://github.com/Hiller)) 

## Build 2.0.3
_Release notes - IdentityServer4.NHibernate - Version 2.0.3_

__New features__
- Native support for [PostgreSQL](https://www.postgresql.org) and [MySQL](https://dev.mysql.com) databases.

__Resolved issues__
- [#13](https://github.com/albertodall/IdentityServer4.NHibernate/issues/13) - MySql support ([@pigsi](https://github.com/pigsi)) 


## Build 2.0.2
_Release notes - IdentityServer4.NHibernate - Version 2.0.2_

__New features__
- None

__Resolved issues__
- [#11](https://github.com/albertodall/IdentityServer4.NHibernate/issues/11) - Session is closed exception ([@lcetinapta](https://github.com/lcetinapta))

## Build 2.0.1
_Release notes - IdentityServer4.NHibernate - Version 2.0.1_

__New features__
- None

__Resolved issues__
- [#8](https://github.com/albertodall/IdentityServer4.NHibernate/issues/8) - Invalid DI configuration ([@mtivan](https://github.com/mtivan))

## Build 2.0.0
_Release notes - IdentityServer4.NHibernate - Version 2.0.0_

__New features__
- Support for IdentityServer4 version 3.0

==breaking change==
This version supports **only** `netcoreapp3` targeted projects. If your project doesn't target this .NET Core version, please, keep using the 1.x version.

__Resolved issues__
- No issues

## Build 1.1.8
_Release notes - IdentityServer4.NHibernate - Version 1.1.8_

__New features__
- No new features

__Resolved issues__
- [#15](https://github.com/albertodall/IdentityServer4.NHibernate/issues/15) - SqlException: Incorrect syntax near the keyword 'Key'. ([@Hiller](https://github.com/Hiller)) 

## Build 1.1.7
_Release notes - IdentityServer4.NHibernate - Version 1.1.7_

__New features__
- Native support for [PostgreSQL](https://www.postgresql.org) and [MySQL](https://dev.mysql.com) databases.

__Resolved issues__
- [#13](https://github.com/albertodall/IdentityServer4.NHibernate/issues/13) - MySql support ([@pigsi](https://github.com/pigsi)) 


## Build 1.1.6
_Release notes - IdentityServer4.NHibernate - Version 1.1.6_

__New features__
- No new features

__Resolved issues__
- [#11](https://github.com/albertodall/IdentityServer4.NHibernate/issues/11) - Session is closed exception ([@lcetinapta](https://github.com/lcetinapta)) 

## Build 1.1.5
_Release notes - IdentityServer4.NHibernate - Version 1.1.5_

__New features__
- No new features

__Resolved issues__
- [#8](https://github.com/albertodall/IdentityServer4.NHibernate/issues/8) - Invalid DI configuration ([@mtivan](https://github.com/mtivan)) 

## Build 1.1.4
_Release notes - IdentityServer4.NHibernate - Version 1.1.4_

__New features__
- No new features

__Resolved issues__
- #5 - Automapper 8 - 9 version mismatch.

## Build 1.1.2
_Release notes - IdentityServer4.NHibernate - Version 1.1.2_

__New features__
- YAML-based CI/CD pipeline.

__Resolved issues__
- No issues

## Build 1.1.1
_Release notes - IdentityServer4.NHibernate - Version 1.1.1_

__New features__
- No new features

__Resolved issues__
- #1 - Duplicate Api scopes found.

## Build 1.1.0
_Release notes - IdentityServer4.NHibernate - Version 1.1.0_

__New features__
- Initial release

__Resolved issues__
- No issues
