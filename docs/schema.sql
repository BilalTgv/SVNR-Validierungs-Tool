CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" TEXT NOT NULL CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY,
    "ProductVersion" TEXT NOT NULL
);

BEGIN TRANSACTION;
CREATE TABLE "SvnrPruefungen" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_SvnrPruefungen" PRIMARY KEY AUTOINCREMENT,
    "Svnr" TEXT NOT NULL,
    "Geburtsdatum" TEXT NOT NULL,
    "IstGueltig" INTEGER NOT NULL,
    "Fehlerbeschreibung" TEXT NULL,
    "QrCodeDaten" TEXT NOT NULL,
    "ValidiertAm" TEXT NOT NULL,
    "ErstelltAm" TEXT NOT NULL,
    "GeaendertAm" TEXT NOT NULL
);

CREATE INDEX "IX_SvnrPruefungen_ValidiertAm" ON "SvnrPruefungen" ("ValidiertAm");

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261214191144_ErstelleSvnrPruefungen', '10.0.16');

COMMIT;

