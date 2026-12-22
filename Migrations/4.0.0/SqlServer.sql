-- Upgrades a 3.x schema to 4.0.0 on SQL Server 2008 or later.
-- Back up the database first. If the stores use a schema other than the default one, prefix the table names with it.

SET XACT_ABORT ON;
BEGIN TRANSACTION;

ALTER TABLE Clients ADD
    RequireRequestObject BIT NOT NULL CONSTRAINT DF_Clients_RequireRequestObject DEFAULT 0,
    Created DATETIME2 NOT NULL CONSTRAINT DF_Clients_Created DEFAULT SYSUTCDATETIME(),
    Updated DATETIME2 NULL,
    LastAccessed DATETIME2 NULL,
    UserSsoLifetime INT NULL,
    DeviceCodeLifetime INT NOT NULL CONSTRAINT DF_Clients_DeviceCodeLifetime DEFAULT 300,
    NonEditable BIT NOT NULL CONSTRAINT DF_Clients_NonEditable DEFAULT 0;
ALTER TABLE Clients DROP CONSTRAINT DF_Clients_RequireRequestObject, DF_Clients_Created, DF_Clients_DeviceCodeLifetime, DF_Clients_NonEditable;
UPDATE Clients SET RefreshTokenExpiration = 1 WHERE RefreshTokenExpiration IS NULL;
UPDATE Clients SET AccessTokenType = 0 WHERE AccessTokenType IS NULL;
ALTER TABLE Clients ALTER COLUMN RefreshTokenExpiration INT NOT NULL;
ALTER TABLE Clients ALTER COLUMN AccessTokenType INT NOT NULL;

ALTER TABLE ClientSecrets ADD
    Type NVARCHAR(250) NOT NULL CONSTRAINT DF_ClientSecrets_Type DEFAULT 'SharedSecret',
    Created DATETIME2 NOT NULL CONSTRAINT DF_ClientSecrets_Created DEFAULT SYSUTCDATETIME();
ALTER TABLE ClientSecrets DROP CONSTRAINT DF_ClientSecrets_Type, DF_ClientSecrets_Created;
ALTER TABLE ClientSecrets ALTER COLUMN [Value] NVARCHAR(4000) NOT NULL;

UPDATE IdentityResources SET Enabled = 1 WHERE Enabled IS NULL;
UPDATE IdentityResources SET Required = 0 WHERE Required IS NULL;
UPDATE IdentityResources SET Emphasize = 0 WHERE Emphasize IS NULL;
ALTER TABLE IdentityResources ALTER COLUMN Enabled BIT NOT NULL;
ALTER TABLE IdentityResources ALTER COLUMN Required BIT NOT NULL;
ALTER TABLE IdentityResources ALTER COLUMN Emphasize BIT NOT NULL;
ALTER TABLE IdentityResources ADD
    Created DATETIME2 NOT NULL CONSTRAINT DF_IdentityResources_Created DEFAULT SYSUTCDATETIME(),
    Updated DATETIME2 NULL,
    NonEditable BIT NOT NULL CONSTRAINT DF_IdentityResources_NonEditable DEFAULT 0;
ALTER TABLE IdentityResources DROP CONSTRAINT DF_IdentityResources_Created, DF_IdentityResources_NonEditable;

ALTER TABLE ApiResources ADD
    Enabled BIT NOT NULL CONSTRAINT DF_ApiResources_Enabled DEFAULT 1,
    ShowInDiscoveryDocument BIT NOT NULL CONSTRAINT DF_ApiResources_ShowInDiscoveryDocument DEFAULT 1,
    Created DATETIME2 NOT NULL CONSTRAINT DF_ApiResources_Created DEFAULT SYSUTCDATETIME(),
    Updated DATETIME2 NULL,
    LastAccessed DATETIME2 NULL,
    NonEditable BIT NOT NULL CONSTRAINT DF_ApiResources_NonEditable DEFAULT 0;
ALTER TABLE ApiResources DROP CONSTRAINT DF_ApiResources_Enabled, DF_ApiResources_ShowInDiscoveryDocument, DF_ApiResources_Created, DF_ApiResources_NonEditable;

ALTER TABLE ApiResourceSecrets ADD
    Expiration DATETIME2 NULL,
    Created DATETIME2 NOT NULL CONSTRAINT DF_ApiResourceSecrets_Created DEFAULT SYSUTCDATETIME();
ALTER TABLE ApiResourceSecrets DROP CONSTRAINT DF_ApiResourceSecrets_Created;

UPDATE ApiScopes SET Enabled = 1 WHERE Enabled IS NULL;
UPDATE ApiScopes SET Emphasize = 0 WHERE Emphasize IS NULL;
UPDATE ApiScopes SET ShowInDiscoveryDocument = 1 WHERE ShowInDiscoveryDocument IS NULL;
ALTER TABLE ApiScopes ALTER COLUMN Enabled BIT NOT NULL;
ALTER TABLE ApiScopes ALTER COLUMN Emphasize BIT NOT NULL;
ALTER TABLE ApiScopes ALTER COLUMN ShowInDiscoveryDocument BIT NOT NULL;
ALTER TABLE ApiScopes ADD Required BIT NOT NULL CONSTRAINT DF_ApiScopes_Required DEFAULT 0;
ALTER TABLE ApiScopes DROP CONSTRAINT DF_ApiScopes_Required;

CREATE TABLE ApiScopeProperties (
    Id INT IDENTITY NOT NULL,
    [Key] NVARCHAR(250) NOT NULL,
    [Value] NVARCHAR(2000) NOT NULL,
    ApiScopeId INT NOT NULL,
    PRIMARY KEY (Id)
);
ALTER TABLE ApiScopeProperties
    ADD CONSTRAINT FK_ApiScopeProperties_ApiScope FOREIGN KEY (ApiScopeId) REFERENCES ApiScopes;

ALTER TABLE PersistedGrants ADD
    Description NVARCHAR(200) NULL,
    ConsumedTime DATETIME2 NULL;
DROP INDEX IX_Subject_Client_Type ON PersistedGrants;
DROP INDEX IX_Subject_Session_Type ON PersistedGrants;
CREATE INDEX IX_Subject_Client_Type ON PersistedGrants (SubjectId, ClientId, Type);
CREATE INDEX IX_Subject_Session_Type ON PersistedGrants (SubjectId, SessionId, Type);

CREATE INDEX IX_DeviceFlowCodes_Expiration ON DeviceCodes (Expiration);

COMMIT TRANSACTION;
