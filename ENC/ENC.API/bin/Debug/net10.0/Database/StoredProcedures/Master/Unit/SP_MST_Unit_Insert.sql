CREATE OR ALTER PROCEDURE dbo.SP_MST_Unit_Insert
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

    INSERT INTO dbo.MST_Unit
        (UnitName, UnitSymbol, Description, IsActive, CreatedByUserID, ModifiedByUserID, CreatedDate, ModifiedDate)
    VALUES (TRIM(@UnitName), TRIM(@UnitSymbol), @Description, @IsActive, @UserID, @UserID, SYSDATETIME(), SYSDATETIME());

    SELECT CAST(1 AS BIT) AS Success, 'Unit created successfully.' AS Message,
           CAST(SCOPE_IDENTITY() AS INT) AS UnitID;
END;