-- Migration 003: Add Remarks Column to Vendor and ConstructionSite
-- Add Remarks NVARCHAR(4000) NULL column to MST_Vendor and MST_ConstructionSite tables

IF COL_LENGTH('dbo.MST_Vendor', 'Remarks') IS NULL
BEGIN
    ALTER TABLE dbo.MST_Vendor
    ADD Remarks NVARCHAR(4000) NULL;
END

IF COL_LENGTH('dbo.MST_ConstructionSite', 'Remarks') IS NULL
BEGIN
    ALTER TABLE dbo.MST_ConstructionSite
    ADD Remarks NVARCHAR(4000) NULL;
END
