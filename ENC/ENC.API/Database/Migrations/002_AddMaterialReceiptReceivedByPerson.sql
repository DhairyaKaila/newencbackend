-- Migration 002: Add Material Receipt ReceivedByPerson Column
-- Add ReceivedByPerson NVARCHAR(100) NULL column to OPE_MaterialReceipt table

IF COL_LENGTH('dbo.OPE_MaterialReceipt', 'ReceivedByPerson') IS NULL
BEGIN
    ALTER TABLE dbo.OPE_MaterialReceipt
    ADD ReceivedByPerson NVARCHAR(100) NULL;
END
ELSE
BEGIN
    -- Column exists, verify definition matches expected
    DECLARE @col_length INT;
    DECLARE @is_nullable BIT;

    SELECT @col_length = max_length, @is_nullable = is_nullable
    FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.OPE_MaterialReceipt')
      AND name = 'ReceivedByPerson';

    -- max_length for NVARCHAR is 2 * character length, so 200 = 100 chars
    IF @col_length <> 200 OR @is_nullable <> 1
    BEGIN
        -- Use PRINT with CONCAT instead of RAISERROR to avoid parameter issues
        DECLARE @msg NVARCHAR(500) = CONCAT('WARNING: Existing ReceivedByPerson column definition does not match expected NVARCHAR(100) NULL. Current: max_length=', @col_length, ', is_nullable=', @is_nullable);
        PRINT @msg;
    END
END