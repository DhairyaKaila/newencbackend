CREATE OR ALTER PROCEDURE dbo.SP_MST_Vendor_Delete
    @VendorID INT,
    @UserID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.SEC_User WHERE UserID = @UserID AND IsActive = 1)
        THROW 50001, 'Invalid or inactive user.', 1;
    BEGIN TRY
        DELETE FROM dbo.MST_Vendor WHERE VendorID = @VendorID AND CreatedByUserID = @UserID;
        IF @@ROWCOUNT = 0
            THROW 50024, 'Vendor not found or access denied.', 1;
        SELECT CAST(1 AS BIT) AS Success, 'Vendor deleted successfully.' AS Message, @VendorID AS VendorID;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() = 547
            THROW 50026, 'Vendor is in use and cannot be deleted.', 1;
        THROW;
    END CATCH;
END;