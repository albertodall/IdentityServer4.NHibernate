-- Upgrades a 3.x schema to 4.0.0 on SQLite.
-- Back up the database first.
-- SQLite can't change the nullability of an existing column without rebuilding its table:
-- the script fills the NULL values instead, and the new NOT NULL columns keep a default value.

BEGIN TRANSACTION;

ALTER TABLE Clients ADD COLUMN RequireRequestObject INTEGER NOT NULL DEFAULT 0;
ALTER TABLE Clients ADD COLUMN Created TEXT NOT NULL DEFAULT '';
ALTER TABLE Clients ADD COLUMN Updated TEXT;
ALTER TABLE Clients ADD COLUMN LastAccessed TEXT;
ALTER TABLE Clients ADD COLUMN UserSsoLifetime INTEGER;
ALTER TABLE Clients ADD COLUMN DeviceCodeLifetime INTEGER NOT NULL DEFAULT 300;
ALTER TABLE Clients ADD COLUMN NonEditable INTEGER NOT NULL DEFAULT 0;
UPDATE Clients SET Created = strftime('%Y-%m-%d %H:%M:%f', 'now');
UPDATE Clients SET RefreshTokenExpiration = 1 WHERE RefreshTokenExpiration IS NULL;
UPDATE Clients SET AccessTokenType = 0 WHERE AccessTokenType IS NULL;

ALTER TABLE ClientSecrets ADD COLUMN Type TEXT NOT NULL DEFAULT 'SharedSecret';
ALTER TABLE ClientSecrets ADD COLUMN Created TEXT NOT NULL DEFAULT '';
UPDATE ClientSecrets SET Created = strftime('%Y-%m-%d %H:%M:%f', 'now');

UPDATE IdentityResources SET Enabled = 1 WHERE Enabled IS NULL;
UPDATE IdentityResources SET Required = 0 WHERE Required IS NULL;
UPDATE IdentityResources SET Emphasize = 0 WHERE Emphasize IS NULL;
ALTER TABLE IdentityResources ADD COLUMN Created TEXT NOT NULL DEFAULT '';
ALTER TABLE IdentityResources ADD COLUMN Updated TEXT;
ALTER TABLE IdentityResources ADD COLUMN NonEditable INTEGER NOT NULL DEFAULT 0;
UPDATE IdentityResources SET Created = strftime('%Y-%m-%d %H:%M:%f', 'now');

ALTER TABLE ApiResources ADD COLUMN Enabled INTEGER NOT NULL DEFAULT 1;
ALTER TABLE ApiResources ADD COLUMN ShowInDiscoveryDocument INTEGER NOT NULL DEFAULT 1;
ALTER TABLE ApiResources ADD COLUMN Created TEXT NOT NULL DEFAULT '';
ALTER TABLE ApiResources ADD COLUMN Updated TEXT;
ALTER TABLE ApiResources ADD COLUMN LastAccessed TEXT;
ALTER TABLE ApiResources ADD COLUMN NonEditable INTEGER NOT NULL DEFAULT 0;
UPDATE ApiResources SET Created = strftime('%Y-%m-%d %H:%M:%f', 'now');

ALTER TABLE ApiResourceSecrets ADD COLUMN Expiration TEXT;
ALTER TABLE ApiResourceSecrets ADD COLUMN Created TEXT NOT NULL DEFAULT '';
UPDATE ApiResourceSecrets SET Created = strftime('%Y-%m-%d %H:%M:%f', 'now');

UPDATE ApiScopes SET Enabled = 1 WHERE Enabled IS NULL;
UPDATE ApiScopes SET Emphasize = 0 WHERE Emphasize IS NULL;
UPDATE ApiScopes SET ShowInDiscoveryDocument = 1 WHERE ShowInDiscoveryDocument IS NULL;
ALTER TABLE ApiScopes ADD COLUMN Required INTEGER NOT NULL DEFAULT 0;

CREATE TABLE ApiScopeProperties (
    Id integer PRIMARY KEY AUTOINCREMENT,
    "Key" TEXT NOT NULL,
    "Value" TEXT NOT NULL,
    ApiScopeId INTEGER NOT NULL,
    CONSTRAINT FK_ApiScopeProperties_ApiScope FOREIGN KEY (ApiScopeId) REFERENCES ApiScopes
);

ALTER TABLE PersistedGrants ADD COLUMN Description TEXT;
ALTER TABLE PersistedGrants ADD COLUMN ConsumedTime TEXT;
DROP INDEX IX_Subject_Client_Type;
DROP INDEX IX_Subject_Session_Type;
CREATE INDEX IX_Subject_Client_Type ON PersistedGrants (SubjectId, ClientId, Type);
CREATE INDEX IX_Subject_Session_Type ON PersistedGrants (SubjectId, SessionId, Type);

CREATE INDEX IX_DeviceFlowCodes_Expiration ON DeviceCodes (Expiration);

COMMIT;
