CREATE OR ALTER PROCEDURE dbo.SP_MST_Vendor_Insert
    @UserID INT,
    @VendorName NVARCHAR(200),
    @ContactPerson NVARCHAR(100),
    @ContactNumber NVARCHAR(20),
    @Email NVARCHAR(100),
    @Address NVARCHAR(MAX),
    @City NVARCHAR(100),
    @State NVARCHAR(100),
    @Pincode NVARCHAR(10),
    @GSTNumber NVARCHAR(15),
    @PANNumber NVARCHAR(20),
    @IsActive BIT,
    @Remarks NVARCHAR(4000) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.SEC_User WHERE UserID = @UserID AND IsActive = 1)
        THROW 50001, 'Invalid or inactive user.', 1;
    IF NULLIF(TRIM(@VendorName), '') IS NULL
        THROW 50010, 'VendorName is required.', 1;
    IF NULLIF(TRIM(@ContactPerson), '') IS NULL
        THROW 50011, 'ContactPerson is required.', 1;
    IF NULLIF(TRIM(@ContactNumber), '') IS NULL
        THROW 50012, 'ContactNumber is required.', 1;
    IF NULLIF(TRIM(@Email), '') IS NULL
        THROW 50013, 'Email is required.', 1;
    IF NULLIF(TRIM(@Address), '') IS NULL
        THROW 50014, 'Address is required.', 1;
    IF NULLIF(TRIM(@City), '') IS NULL
        THROW 50015, 'City is required.', 1;
    IF NULLIF(TRIM(@State), '') IS NULL
        THROW 50016, 'State is required.', 1;
    IF NULLIF(TRIM(@Pincode), '') IS NULL
        THROW 50017, 'Pincode is required.', 1;
    IF NULLIF(TRIM(@GSTNumber), '') IS NULL
        THROW 50018, 'GSTNumber is required.', 1;
    IF NULLIF(TRIM(@PANNumber), '') IS NULL
        THROW 50019, 'PANNumber is required.', 1;
    IF @IsActive IS NULL
        THROW 50020, 'Active status is required.', 1;
    IF TRIM(@Email) NOT LIKE '%_@_%._%' OR TRIM(@Email) LIKE '% %'
        THROW 50021, 'Invalid email format.', 1;
    IF LEN(TRIM(@Pincode)) <> 6 OR TRIM(@Pincode) COLLATE Latin1_General_100_BIN2 LIKE '%[^0-9]%'
        THROW 50022, 'Pincode must contain six digits.', 1;
    IF LEN(TRIM(@GSTNumber)) <> 15
        THROW 50023, 'GST number must contain 15 characters.', 1;
    BEGIN TRY
        INSERT INTO dbo.MST_Vendor
            (VendorName, ContactPerson, ContactNumber, Email, Address, City, State, Pincode, GSTNumber, PANNumber, IsActive, Remarks, CreatedByUserID, ModifiedByUserID, CreatedDate, ModifiedDate)
        VALUES
            (TRIM(@VendorName), TRIM(@ContactPerson), TRIM(@ContactNumber), TRIM(@Email), TRIM(@Address), TRIM(@City), TRIM(@State), TRIM(@Pincode), TRIM(@GSTNumber), TRIM(@PANNumber), @IsActive, @Remarks, @UserID, @UserID, SYSDATETIME(), SYSDATETIME());
        SELECT CAST(1 AS BIT) AS Success, 'Vendor created successfully.' AS Message, CAST(SCOPE_IDENTITY() AS INT) AS VendorID;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() IN (2601, 2627)
            THROW 50025, 'Duplicate GST number or unique value.', 1;
        THROW;
    END CATCH;
END;