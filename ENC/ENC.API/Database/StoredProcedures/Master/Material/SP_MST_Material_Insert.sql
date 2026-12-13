CREATE OR ALTER PROCEDURE dbo.SP_MST_Material_Insert
    @UserID INT,
    @MaterialName NVARCHAR(200),
    @Remark NVARCHAR(MAX) = NULL,
    @Category NVARCHAR(100) = NULL,
    @IsActive BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.SEC_User WHERE UserID = @UserID AND IsActive = 1)
        THROW 50001, 'Invalid or inactive user.', 1;
    IF NULLIF(TRIM(@MaterialName), '') IS NULL
        THROW 50002, 'Material name is required.', 1;
    IF @IsActive IS NULL
        THROW 50003, 'Active status is required.', 1;
    INSERT INTO dbo.MST_Material
        (MaterialName, Description, Category, IsActive, CreatedByUserID, ModifiedByUserID, CreatedDate, ModifiedDate)
    VALUES (TRIM(@MaterialName), @Remark, @Category, @IsActive, @UserID, @UserID, SYSDATETIME(), SYSDATETIME());
    SELECT CAST(1 AS BIT) AS Success, 'Material created successfully.' AS Message,
           CAST(SCOPE_IDENTITY() AS INT) AS MaterialID;
END;