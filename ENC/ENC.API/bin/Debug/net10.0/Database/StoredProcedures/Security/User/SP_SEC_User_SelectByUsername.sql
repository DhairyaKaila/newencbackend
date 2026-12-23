CREATE OR ALTER PROCEDURE dbo.SP_SEC_User_SelectByUsername
    @Username NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        UserID,
        Username,
        FullName,
        Email,
        Mobile,
        Role,
        IsActive,
        CreatedDate,
        ModifiedDate
    FROM dbo.SEC_User
    WHERE Username = @Username
        AND IsActive = 1;
END;
