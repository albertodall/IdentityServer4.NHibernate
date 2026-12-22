-- Upgrades a 3.x schema to 4.0.0 on PostgreSQL.
-- Back up the database first. If the stores use a schema other than the default one, prefix the table names with it.

BEGIN;

ALTER TABLE Clients
    ADD COLUMN RequireRequestObject boolean NOT NULL DEFAULT false,
    ADD COLUMN Created timestamp NOT NULL DEFAULT (now() AT TIME ZONE 'utc'),
    ADD COLUMN Updated timestamp,
    ADD COLUMN LastAccessed timestamp,
    ADD COLUMN UserSsoLifetime int4,
    ADD COLUMN DeviceCodeLifetime int4 NOT NULL DEFAULT 300,
    ADD COLUMN NonEditable boolean NOT NULL DEFAULT false;
ALTER TABLE Clients
    ALTER COLUMN RequireRequestObject DROP DEFAULT,
    ALTER COLUMN Created DROP DEFAULT,
    ALTER COLUMN DeviceCodeLifetime DROP DEFAULT,
    ALTER COLUMN NonEditable DROP DEFAULT;
UPDATE Clients SET RefreshTokenExpiration = 1 WHERE RefreshTokenExpiration IS NULL;
UPDATE Clients SET AccessTokenType = 0 WHERE AccessTokenType IS NULL;
ALTER TABLE Clients
    ALTER COLUMN RefreshTokenExpiration SET NOT NULL,
    ALTER COLUMN AccessTokenType SET NOT NULL;

ALTER TABLE ClientSecrets
    ADD COLUMN Type varchar(250) NOT NULL DEFAULT 'SharedSecret',
    ADD COLUMN Created timestamp NOT NULL DEFAULT (now() AT TIME ZONE 'utc'),
    ALTER COLUMN "Value" TYPE varchar(4000);
ALTER TABLE ClientSecrets
    ALTER COLUMN Type DROP DEFAULT,
    ALTER COLUMN Created DROP DEFAULT;

UPDATE IdentityResources SET Enabled = true WHERE Enabled IS NULL;
UPDATE IdentityResources SET Required = false WHERE Required IS NULL;
UPDATE IdentityResources SET Emphasize = false WHERE Emphasize IS NULL;
ALTER TABLE IdentityResources
    ALTER COLUMN Enabled SET NOT NULL,
    ALTER COLUMN Required SET NOT NULL,
    ALTER COLUMN Emphasize SET NOT NULL,
    ADD COLUMN Created timestamp NOT NULL DEFAULT (now() AT TIME ZONE 'utc'),
    ADD COLUMN Updated timestamp,
    ADD COLUMN NonEditable boolean NOT NULL DEFAULT false;
ALTER TABLE IdentityResources
    ALTER COLUMN Created DROP DEFAULT,
    ALTER COLUMN NonEditable DROP DEFAULT;

ALTER TABLE ApiResources
    ADD COLUMN Enabled boolean NOT NULL DEFAULT true,
    ADD COLUMN ShowInDiscoveryDocument boolean NOT NULL DEFAULT true,
    ADD COLUMN Created timestamp NOT NULL DEFAULT (now() AT TIME ZONE 'utc'),
    ADD COLUMN Updated timestamp,
    ADD COLUMN LastAccessed timestamp,
    ADD COLUMN NonEditable boolean NOT NULL DEFAULT false;
ALTER TABLE ApiResources
    ALTER COLUMN Enabled DROP DEFAULT,
    ALTER COLUMN ShowInDiscoveryDocument DROP DEFAULT,
    ALTER COLUMN Created DROP DEFAULT,
    ALTER COLUMN NonEditable DROP DEFAULT;

ALTER TABLE ApiResourceSecrets
    ADD COLUMN Expiration timestamp,
    ADD COLUMN Created timestamp NOT NULL DEFAULT (now() AT TIME ZONE 'utc');
ALTER TABLE ApiResourceSecrets
    ALTER COLUMN Created DROP DEFAULT;

UPDATE ApiScopes SET Enabled = true WHERE Enabled IS NULL;
UPDATE ApiScopes SET Emphasize = false WHERE Emphasize IS NULL;
UPDATE ApiScopes SET ShowInDiscoveryDocument = true WHERE ShowInDiscoveryDocument IS NULL;
ALTER TABLE ApiScopes
    ALTER COLUMN Enabled SET NOT NULL,
    ALTER COLUMN Emphasize SET NOT NULL,
    ALTER COLUMN ShowInDiscoveryDocument SET NOT NULL,
    ADD COLUMN Required boolean NOT NULL DEFAULT false;
ALTER TABLE ApiScopes
    ALTER COLUMN Required DROP DEFAULT;

CREATE TABLE ApiScopeProperties (
    Id int4 NOT NULL,
    Key varchar(250) NOT NULL,
    "Value" varchar(2000) NOT NULL,
    ApiScopeId int4 NOT NULL,
    PRIMARY KEY (Id)
);
ALTER TABLE ApiScopeProperties
    ADD CONSTRAINT FK_ApiScopeProperties_ApiScope FOREIGN KEY (ApiScopeId) REFERENCES ApiScopes;

ALTER TABLE PersistedGrants
    ADD COLUMN Description varchar(200),
    ADD COLUMN ConsumedTime timestamp;
DROP INDEX IX_Subject_Client_Type;
DROP INDEX IX_Subject_Session_Type;
CREATE INDEX IX_Subject_Client_Type ON PersistedGrants (SubjectId, ClientId, Type);
CREATE INDEX IX_Subject_Session_Type ON PersistedGrants (SubjectId, SessionId, Type);

CREATE INDEX IX_DeviceFlowCodes_Expiration ON DeviceCodes (Expiration);

COMMIT;
