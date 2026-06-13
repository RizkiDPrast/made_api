DROP TABLE `ClinicFee`;

ALTER TABLE `Signalement` DROP COLUMN `ClinicFee`;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20231013130733_removeClinicFees', '3.1.10');

ALTER TABLE `Vet` ADD `ActionName` text NOT NULL DEFAULT 'Outpatient';

ALTER TABLE `Vet` ADD CONSTRAINT `CHK_VALID_SIG_ACTIONS` CHECK (ActionName in ('Outpatient','Inpatient','Laboratory','Xray','Usg','Surgery'));

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20231014004540_signalementActions', '3.1.10');

