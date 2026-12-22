CREATE OR ALTER PROCEDURE dbo.SP_MST_ConstructionSite_Delete
    @SiteID INT,
    @UserID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.SEC_User WHERE UserID = @UserID AND IsActive = 1)
        THROW 50001, 'Invalid or inactive user.', 1;
    BEGIN TRY
        BEGIN TRANSACTION;

        DELETE FROM dbo.OPE_MaterialReceipt WHERE SiteID = @SiteID;
        DELETE FROM dbo.OPE_MaterialConsumption WHERE SiteID = @SiteID;
        DELETE FROM dbo.OPE_MaterialTransfer WHERE FromSiteID = @SiteID OR ToSiteID = @SiteID;
        DELETE FROM dbo.OPE_ICJ WHERE SiteID = @SiteID;

        DELETE FROM dbo.MST_ConstructionSite WHERE SiteID = @SiteID AND CreatedByUserID = @UserID;
        IF @@ROWCOUNT = 0
        BEGIN
            ROLLBACK TRANSACTION;
            THROW 50010, 'Site not found or access denied.', 1;
        END

        COMMIT TRANSACTION;
        SELECT CAST(1 AS BIT) AS Success, 'Site deleted successfully.' AS Message, @SiteID AS SiteID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        IF ERROR_NUMBER() = 547
            THROW 50011, 'Site is already in use and cannot be deleted.', 1;
        THROW;
    END CATCH;
END;
