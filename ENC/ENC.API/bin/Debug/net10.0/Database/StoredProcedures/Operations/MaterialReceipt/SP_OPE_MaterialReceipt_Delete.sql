CREATE OR ALTER PROCEDURE dbo.SP_OPE_MaterialReceipt_Delete
    @ReceiptID INT,
    @UserID INT,
    @SiteID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.SEC_User WHERE UserID = @UserID AND IsActive = 1 AND Role = N'Admin')
        THROW 50001, 'Invalid or inactive admin.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.MST_ConstructionSite WHERE SiteID = @SiteID AND CreatedByUserID = @UserID)
        THROW 50002, 'Invalid site or access denied.', 1;
    BEGIN TRY
        DELETE FROM dbo.OPE_MaterialReceipt WHERE ReceiptID = @ReceiptID AND SiteID = @SiteID AND CreatedByUserID = @UserID AND ISNULL(IsApproved, 0) = 0;
        IF @@ROWCOUNT = 0
            THROW 50014, 'Receipt not found, approved or access denied.', 1;
        SELECT CAST(1 AS BIT) AS Success, 'Material receipt deleted successfully.' AS Message, @ReceiptID AS ReceiptID;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() = 547
            THROW 50015, 'Material receipt is already in use.', 1;
        THROW;
    END CATCH;
END;