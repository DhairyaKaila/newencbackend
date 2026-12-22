CREATE OR ALTER PROCEDURE dbo.SP_SEC_User_Login
    @LoginIdentifier NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        UserID,
        Username,
        PasswordHash,
        FullName,
        Email,
        Mobile,
        Role,
        IsActive,
        CreatedDate
    FROM dbo.SEC_User
    WHERE
        (
            Username = @LoginIdentifier
            OR Email = @LoginIdentifier
            OR Mobile = @LoginIdentifier
        )
        AND IsActive = 1;
END;