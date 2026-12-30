-- Migration 003: Add Remarks Column to Vendor and ConstructionSite
-- Add Remarks VARCHAR(4000) NULL column to MST_Vendor and MST_ConstructionSite tables (MySQL 8.4, idempotent).

DROP PROCEDURE IF EXISTS `_migration_003_remarks`;
CREATE PROCEDURE `_migration_003_remarks`()
BEGIN
    IF NOT EXISTS (
        SELECT 1
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_SCHEMA = DATABASE()
          AND TABLE_NAME = 'MST_Vendor'
          AND COLUMN_NAME = 'Remarks'
    ) THEN
        ALTER TABLE `MST_Vendor`
            ADD COLUMN `Remarks` VARCHAR(4000) NULL;
    END IF;

    IF NOT EXISTS (
        SELECT 1
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_SCHEMA = DATABASE()
          AND TABLE_NAME = 'MST_ConstructionSite'
          AND COLUMN_NAME = 'Remarks'
    ) THEN
        ALTER TABLE `MST_ConstructionSite`
            ADD COLUMN `Remarks` VARCHAR(4000) NULL;
    END IF;
END;

CALL `_migration_003_remarks`();
DROP PROCEDURE `_migration_003_remarks`;
