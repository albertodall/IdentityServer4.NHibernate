-- Upgrades a 3.x schema to 4.0.0 on MySQL.
-- Back up the database first: MySQL commits each schema change, so a failed script can't be rolled back.

ALTER TABLE Clients
    ADD COLUMN RequireRequestObject TINYINT(1) NOT NULL DEFAULT 0,
    ADD COLUMN Created DATETIME,
    ADD COLUMN Updated DATETIME,
    ADD COLUMN LastAccessed DATETIME,
    ADD COLUMN UserSsoLifetime INTEGER,
    ADD COLUMN DeviceCodeLifetime INTEGER NOT NULL DEFAULT 300,
    ADD COLUMN NonEditable TINYINT(1) NOT NULL DEFAULT 0;
UPDATE Clients SET Created = UTC_TIMESTAMP();
UPDATE Clients SET RefreshTokenExpiration = 1 WHERE RefreshTokenExpiration IS NULL;
UPDATE Clients SET AccessTokenType = 0 WHERE AccessTokenType IS NULL;
ALTER TABLE Clients
    ALTER COLUMN RequireRequestObject DROP DEFAULT,
    ALTER COLUMN DeviceCodeLifetime DROP DEFAULT,
    ALTER COLUMN NonEditable DROP DEFAULT,
    MODIFY Created DATETIME NOT NULL,
    MODIFY RefreshTokenExpiration INTEGER NOT NULL,
    MODIFY AccessTokenType INTEGER NOT NULL;

ALTER TABLE ClientSecrets
    ADD COLUMN Type VARCHAR(250) NOT NULL DEFAULT 'SharedSecret',
    ADD COLUMN Created DATETIME;
UPDATE ClientSecrets SET Created = UTC_TIMESTAMP();
ALTER TABLE ClientSecrets
    ALTER COLUMN Type DROP DEFAULT,
    MODIFY Created DATETIME NOT NULL;

UPDATE IdentityResources SET Enabled = 1 WHERE Enabled IS NULL;
UPDATE IdentityResources SET Required = 0 WHERE Required IS NULL;
UPDATE IdentityResources SET Emphasize = 0 WHERE Emphasize IS NULL;
ALTER TABLE IdentityResources
    MODIFY Enabled TINYINT(1) NOT NULL,
    MODIFY Required TINYINT(1) NOT NULL,
    MODIFY Emphasize TINYINT(1) NOT NULL,
    ADD COLUMN Created DATETIME,
    ADD COLUMN Updated DATETIME,
    ADD COLUMN NonEditable TINYINT(1) NOT NULL DEFAULT 0;
UPDATE IdentityResources SET Created = UTC_TIMESTAMP();
ALTER TABLE IdentityResources
    ALTER COLUMN NonEditable DROP DEFAULT,
    MODIFY Created DATETIME NOT NULL;

ALTER TABLE ApiResources
    ADD COLUMN Enabled TINYINT(1) NOT NULL DEFAULT 1,
    ADD COLUMN ShowInDiscoveryDocument TINYINT(1) NOT NULL DEFAULT 1,
    ADD COLUMN Created DATETIME,
    ADD COLUMN Updated DATETIME,
    ADD COLUMN LastAccessed DATETIME,
    ADD COLUMN NonEditable TINYINT(1) NOT NULL DEFAULT 0;
UPDATE ApiResources SET Created = UTC_TIMESTAMP();
ALTER TABLE ApiResources
    ALTER COLUMN Enabled DROP DEFAULT,
    ALTER COLUMN ShowInDiscoveryDocument DROP DEFAULT,
    ALTER COLUMN NonEditable DROP DEFAULT,
    MODIFY Created DATETIME NOT NULL;

ALTER TABLE ApiResourceSecrets
    ADD COLUMN Expiration DATETIME,
    ADD COLUMN Created DATETIME;
UPDATE ApiResourceSecrets SET Created = UTC_TIMESTAMP();
ALTER TABLE ApiResourceSecrets
    MODIFY Created DATETIME NOT NULL;

UPDATE ApiScopes SET Enabled = 1 WHERE Enabled IS NULL;
UPDATE ApiScopes SET Emphasize = 0 WHERE Emphasize IS NULL;
UPDATE ApiScopes SET ShowInDiscoveryDocument = 1 WHERE ShowInDiscoveryDocument IS NULL;
ALTER TABLE ApiScopes
    MODIFY Enabled TINYINT(1) NOT NULL,
    MODIFY Emphasize TINYINT(1) NOT NULL,
    MODIFY ShowInDiscoveryDocument TINYINT(1) NOT NULL,
    ADD COLUMN Required TINYINT(1) NOT NULL DEFAULT 0;
ALTER TABLE ApiScopes
    ALTER COLUMN Required DROP DEFAULT;

CREATE TABLE ApiScopeProperties (
    Id INTEGER NOT NULL AUTO_INCREMENT,
    `Key` VARCHAR(250) NOT NULL,
    `Value` TEXT NOT NULL,
    ApiScopeId INTEGER NOT NULL,
    PRIMARY KEY (Id)
);
ALTER TABLE ApiScopeProperties
    ADD INDEX (ApiScopeId),
    ADD CONSTRAINT FK_ApiScopeProperties_ApiScope FOREIGN KEY (ApiScopeId) REFERENCES ApiScopes (Id);

ALTER TABLE PersistedGrants
    ADD COLUMN Description VARCHAR(200),
    ADD COLUMN ConsumedTime DATETIME;
DROP INDEX IX_Subject_Client_Type ON PersistedGrants;
DROP INDEX IX_Subject_Session_Type ON PersistedGrants;
CREATE INDEX IX_Subject_Client_Type ON PersistedGrants (SubjectId, ClientId, Type);
CREATE INDEX IX_Subject_Session_Type ON PersistedGrants (SubjectId, SessionId, Type);

CREATE INDEX IX_DeviceFlowCodes_Expiration ON DeviceCodes (Expiration);
