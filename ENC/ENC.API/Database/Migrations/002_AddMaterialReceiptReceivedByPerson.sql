-- Migration 002: Add Material Receipt ReceivedByPerson Column
-- Add ReceivedByPerson VARCHAR(100) NULL column to OPE_MaterialReceipt table (MySQL 8.4, idempotent).

DROP PROCEDURE IF EXISTS `_migration_002_receivedbyperson`;
CREATE PROCEDURE `_migration_002_receivedbyperson`()
BEGIN
    IF NOT EXISTS (
        SELECT 1
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_SCHEMA = DATABASE()
          AND TABLE_NAME = 'OPE_MaterialReceipt'
          AND COLUMN_NAME = 'ReceivedByPerson'
    ) THEN
        ALTER TABLE `OPE_MaterialReceipt`
            ADD COLUMN `ReceivedByPerson` VARCHAR(100) NULL AFTER `Amount`;
    END IF;
END;

CALL `_migration_002_receivedbyperson`();
DROP PROCEDURE `_migration_002_receivedbyperson`;
