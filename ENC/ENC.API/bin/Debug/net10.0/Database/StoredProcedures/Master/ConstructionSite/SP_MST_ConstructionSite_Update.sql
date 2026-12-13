CREATE OR ALTER PROCEDURE dbo.SP_MST_ConstructionSite_Update
    @SiteID INT,
    @UserID INT,
    @SiteName NVARCHAR(200),
    @Address NVARCHAR(MAX),
    @City NVARCHAR(100),
    @State NVARCHAR(100),
    @Pincode NVARCHAR(MAX),
    @ContactPerson NVARCHAR(100),
    @ContactNumber NVARCHAR(20),
    @IsActive BIT,
    @Remarks NVARCHAR(4000) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.SEC_User WHERE UserID = @UserID AND IsActive = 1)
        THROW 50001, 'Invalid or inactive user.', 1;
    IF NULLIF(TRIM(@SiteName), N'') IS NULL
        THROW 50002, 'SiteName is required.', 1;
    IF NULLIF(TRIM(@Address), N'') IS NULL
        THROW 50003, 'Address is required.', 1;
    IF NULLIF(TRIM(@City), N'') IS NULL
        THROW 50004, 'City is required.', 1;
    IF NULLIF(TRIM(@State), N'') IS NULL
        THROW 50005, 'State is required.', 1;
    IF NULLIF(TRIM(@Pincode), N'') IS NULL
        THROW 50006, 'Pincode is required.', 1;
    IF NULLIF(TRIM(@ContactPerson), N'') IS NULL
        THROW 50007, 'ContactPerson is required.', 1;
    IF NULLIF(TRIM(@ContactNumber), N'') IS NULL
        THROW 50008, 'ContactNumber is required.', 1;
    IF LEN(TRIM(@Pincode)) NOT BETWEEN 1 AND 10 OR TRIM(@Pincode) COLLATE Latin1_General_100_BIN2 LIKE '%[^0-9]%'
        THROW 50012, 'Pincode must contain 1 to 10 digits.', 1;
    IF @IsActive IS NULL
        THROW 50009, 'Active status is required.', 1;
    UPDATE dbo.MST_ConstructionSite
    SET SiteName = TRIM(@SiteName),
        Address = TRIM(@Address),
        City = TRIM(@City),
        State = TRIM(@State),
        Pincode = TRIM(@Pincode),
        ContactPerson = TRIM(@ContactPerson),
        ContactNumber = TRIM(@ContactNumber),
        IsActive = @IsActive, Remarks = @Remarks, ModifiedByUserID = @UserID, ModifiedDate = SYSDATETIME()
    WHERE SiteID = @SiteID AND CreatedByUserID = @UserID;
    IF @@ROWCOUNT = 0
        THROW 50010, 'Site not found or access denied.', 1;
    SELECT CAST(1 AS BIT) AS Success, 'Site updated successfully.' AS Message, @SiteID AS SiteID;
END;