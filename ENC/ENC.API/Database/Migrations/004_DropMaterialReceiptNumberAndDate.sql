-- Migration 004: Drop ReceiptNumber and ReceiptDate columns from OPE_MaterialReceipt
-- These fields are removed from the material receipt feature entirely (MySQL 8.4, idempotent).

DROP PROCEDURE IF EXISTS `_migration_004_drop_receipt_fields`;
CREATE PROCEDURE `_migration_004_drop_receipt_fields`()
BEGIN
    IF EXISTS (
        SELECT 1
        FROM INFORMATION_SCHEMA.STATISTICS
        WHERE TABLE_SCHEMA = DATABASE()
          AND TABLE_NAME = 'OPE_MaterialReceipt'
          AND INDEX_NAME = 'IX_OPE_MaterialReceipt_ReceiptDate'
    ) THEN
        ALTER TABLE `OPE_MaterialReceipt` DROP INDEX `IX_OPE_MaterialReceipt_ReceiptDate`;
    END IF;

    IF EXISTS (
        SELECT 1
        FROM INFORMATION_SCHEMA.STATISTICS
        WHERE TABLE_SCHEMA = DATABASE()
          AND TABLE_NAME = 'OPE_MaterialReceipt'
          AND INDEX_NAME = 'UQ_Receipt_ReceiptNumber'
    ) THEN
        ALTER TABLE `OPE_MaterialReceipt` DROP INDEX `UQ_Receipt_ReceiptNumber`;
    END IF;

    IF EXISTS (
        SELECT 1
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_SCHEMA = DATABASE()
          AND TABLE_NAME = 'OPE_MaterialReceipt'
          AND COLUMN_NAME = 'ReceiptNumber'
    ) THEN
        ALTER TABLE `OPE_MaterialReceipt` DROP COLUMN `ReceiptNumber`;
    END IF;

    IF EXISTS (
        SELECT 1
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_SCHEMA = DATABASE()
          AND TABLE_NAME = 'OPE_MaterialReceipt'
          AND COLUMN_NAME = 'ReceiptDate'
    ) THEN
        ALTER TABLE `OPE_MaterialReceipt` DROP COLUMN `ReceiptDate`;
    END IF;
END;

CALL `_migration_004_drop_receipt_fields`();
DROP PROCEDURE `_migration_004_drop_receipt_fields`;
