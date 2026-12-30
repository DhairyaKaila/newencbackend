-- Migration 001: Update Construction Site Pincode Constraint
-- Allow 1 to 10 numeric digits in site Pincode (MySQL 8.4, idempotent).

DROP PROCEDURE IF EXISTS `_migration_001_pincode`;
CREATE PROCEDURE `_migration_001_pincode`()
BEGIN
    IF EXISTS (
        SELECT 1
        FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS
        WHERE CONSTRAINT_SCHEMA = DATABASE()
          AND TABLE_NAME = 'MST_ConstructionSite'
          AND CONSTRAINT_NAME = 'CHK_Site_Pincode'
          AND CONSTRAINT_TYPE = 'CHECK'
    ) THEN
        ALTER TABLE `MST_ConstructionSite` DROP CHECK `CHK_Site_Pincode`;
    END IF;

    ALTER TABLE `MST_ConstructionSite`
        ADD CONSTRAINT `CHK_Site_Pincode`
        CHECK (`Pincode` IS NULL OR (CHAR_LENGTH(`Pincode`) BETWEEN 1 AND 10 AND `Pincode` NOT REGEXP '[^0-9]'));
END;

CALL `_migration_001_pincode`();
DROP PROCEDURE `_migration_001_pincode`;
