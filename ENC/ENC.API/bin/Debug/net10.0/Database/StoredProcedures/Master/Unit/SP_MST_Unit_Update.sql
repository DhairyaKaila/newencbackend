CREATE OR ALTER PROCEDURE dbo.SP_MST_Unit_Update
    @UnitID INT,
    @UserID INT,
    @UnitName NVARCHAR(50),
    @UnitSymbol NVARCHAR(10),
    @Description NVARCHAR(200) = NULL,
    @IsActive BIT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.SEC_User WHERE UserID = @UserID AND IsActive = 1)
        THROW 50001, 'Invalid or inactive user.', 1;

    IF NULLIF(TRIM(@UnitName), '') IS NULL
        THROW 50002, 'Unit name is required.', 1;
    IF NULLIF(TRIM(@UnitSymbol), '') IS NULL
        THROW 50003, 'Unit symbol is required.', 1;
    IF @IsActive IS NULL
        THROW 50004, 'Active status is required.', 1;

    UPDATE dbo.MST_Unit
    SET UnitName = TRIM(@UnitName), UnitSymbol = TRIM(@UnitSymbol), Description = @Description,
        IsActive = @IsActive, ModifiedByUserID = @UserID, ModifiedDate = SYSDATETIME()
    WHERE UnitID = @UnitID AND CreatedByUserID = @UserID;
    IF @@ROWCOUNT = 0
        THROW 50005, 'Unit not found or access denied.', 1;
    SELECT CAST(1 AS BIT) AS Success, 'Unit updated successfully.' AS Message, @UnitID AS UnitID;
END;