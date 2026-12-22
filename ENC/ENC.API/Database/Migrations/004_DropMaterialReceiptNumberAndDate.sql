-- Migration 004: Drop ReceiptNumber and ReceiptDate columns from OPE_MaterialReceipt
-- These fields are removed from the material receipt feature entirely.

IF EXISTS (SELECT 1 FROM sys.indexes
           WHERE name = 'IX_OPE_MaterialReceipt_ReceiptDate'
             AND object_id = OBJECT_ID('dbo.OPE_MaterialReceipt'))
BEGIN
    DROP INDEX IX_OPE_MaterialReceipt_ReceiptDate ON dbo.OPE_MaterialReceipt;
END

IF EXISTS (SELECT 1 FROM sys.key_constraints
           WHERE name = 'UQ_Receipt_ReceiptNumber'
             AND parent_object_id = OBJECT_ID('dbo.OPE_MaterialReceipt'))
BEGIN
    ALTER TABLE dbo.OPE_MaterialReceipt DROP CONSTRAINT UQ_Receipt_ReceiptNumber;
END

IF COL_LENGTH('dbo.OPE_MaterialReceipt', 'ReceiptNumber') IS NOT NULL
   OR COL_LENGTH('dbo.OPE_MaterialReceipt', 'ReceiptDate') IS NOT NULL
BEGIN
    ALTER TABLE dbo.OPE_MaterialReceipt DROP COLUMN ReceiptNumber, ReceiptDate;
END
