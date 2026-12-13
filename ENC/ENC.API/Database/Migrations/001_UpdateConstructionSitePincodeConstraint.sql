-- Migration 001: Update Construction Site Pincode Constraint
-- Allow 1 to 10 numeric digits in site Pincode.
-- Run in ENC database. Existing vendor constraint is unchanged.

SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;

    -- Check if the constraint exists before dropping
    IF EXISTS (
        SELECT 1
        FROM sys.check_constraints
        WHERE name = 'CHK_Site_Pincode'
          AND parent_object_id = OBJECT_ID('dbo.MST_ConstructionSite')
    )
    BEGIN
        ALTER TABLE dbo.MST_ConstructionSite DROP CONSTRAINT CHK_Site_Pincode;
    END

    -- Verify existing data complies with new constraint (1-10 digits)
    -- Report incompatible records
    IF EXISTS (
        SELECT 1
        FROM dbo.MST_ConstructionSite
        WHERE Pincode IS NOT NULL
          AND (
              DATALENGTH(TRIM(Pincode)) NOT BETWEEN 2 AND 20
              OR TRIM(Pincode) COLLATE Latin1_General_100_BIN2 LIKE '%[^0-9]%'
          )
    )
    BEGIN
        -- Report incompatible records but do not fail - log them
        SELECT SiteID, SiteName, Pincode
        FROM dbo.MST_ConstructionSite
        WHERE Pincode IS NOT NULL
          AND (
              DATALENGTH(TRIM(Pincode)) NOT BETWEEN 2 AND 20
              OR TRIM(Pincode) COLLATE Latin1_General_100_BIN2 LIKE '%[^0-9]%'
          );
        -- Use PRINT instead of RAISERROR to avoid parameter issues
        PRINT 'WARNING: Existing ConstructionSite records have incompatible Pincode values. Migration will proceed but constraint may fail on existing data.';
    END

    ALTER TABLE dbo.MST_ConstructionSite WITH CHECK ADD CONSTRAINT CHK_Site_Pincode CHECK (
        DATALENGTH(Pincode) BETWEEN 2 AND 20
        AND Pincode COLLATE Latin1_General_100_BIN2 NOT LIKE '%[^0-9]%'
    );

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;