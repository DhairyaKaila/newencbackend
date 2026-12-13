CREATE OR ALTER PROCEDURE dbo.SP_MST_Material_Update
    @MaterialID INT,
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
    UPDATE dbo.MST_Material
    SET MaterialName = TRIM(@MaterialName), Description = @Remark, Category = @Category,
        IsActive = @IsActive, ModifiedByUserID = @UserID, ModifiedDate = SYSDATETIME()
    WHERE MaterialID = @MaterialID AND CreatedByUserID = @UserID;
    IF @@ROWCOUNT = 0
        THROW 50004, 'Material not found or access denied.', 1;
    SELECT CAST(1 AS BIT) AS Success, 'Material updated successfully.' AS Message, @MaterialID AS MaterialID;
END;