CREATE OR ALTER PROCEDURE dbo.SP_SEC_User_Insert
    @Username NVARCHAR(50),
    @PasswordHash NVARCHAR(255),
    @FullName NVARCHAR(100),
    @Email NVARCHAR(100),
    @Mobile NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1 FROM dbo.SEC_User
        WHERE Username = @Username
    )
    BEGIN
        THROW 50001, 'Username already exists.', 1;
    END;

    IF EXISTS (
        SELECT 1 FROM dbo.SEC_User
        WHERE Email = @Email
    )
    BEGIN
        THROW 50002, 'Email already exists.', 1;
    END;

    IF EXISTS (
        SELECT 1 FROM dbo.SEC_User
        WHERE Mobile = @Mobile
    )
    BEGIN
        THROW 50003, 'Mobile number already exists.', 1;
    END;

    INSERT INTO dbo.SEC_User
    (
        Username,
        PasswordHash,
        FullName,
        Email,
        Mobile,
        Role,
        IsActive,
        CreatedDate,
        ModifiedDate
    )
    VALUES
    (
        @Username,
        @PasswordHash,
        @FullName,
        @Email,
        @Mobile,
        N'Admin',
        1,
        SYSDATETIME(),
        SYSDATETIME()
    );

    SELECT
        CAST(1 AS BIT) AS Success,
        'User registered successfully.' AS Message,
        CAST(SCOPE_IDENTITY() AS INT) AS UserID;
END;