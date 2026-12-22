CREATE OR ALTER PROCEDURE dbo.SP_MST_Material_Delete
    @MaterialID INT,
    @UserID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.SEC_User WHERE UserID = @UserID AND IsActive = 1)
        THROW 50001, 'Invalid or inactive user.', 1;
    BEGIN TRY
        BEGIN TRANSACTION;

        IF EXISTS (SELECT 1 FROM dbo.OPE_MaterialReceipt WHERE MaterialID = @MaterialID)
        BEGIN
            ROLLBACK TRANSACTION;
            THROW 50005, 'Material is already in use and cannot be deleted.', 1;
        END

        DELETE FROM dbo.OPE_MaterialReceipt WHERE MaterialID = @MaterialID;
        DELETE FROM dbo.OPE_MaterialConsumption WHERE MaterialID = @MaterialID;
        DELETE FROM dbo.OPE_ICJ WHERE MaterialID = @MaterialID;
        DELETE FROM dbo.OPE_MaterialTransfer WHERE MaterialID = @MaterialID;

        DELETE FROM dbo.MST_Material
        WHERE MaterialID = @MaterialID AND CreatedByUserID = @UserID;
        IF @@ROWCOUNT = 0
        BEGIN
            ROLLBACK TRANSACTION;
            THROW 50004, 'Material not found or access denied.', 1;
        END

        COMMIT TRANSACTION;
        SELECT CAST(1 AS BIT) AS Success, 'Material deleted successfully.' AS Message, @MaterialID AS MaterialID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        IF ERROR_NUMBER() = 547
            THROW 50005, 'Material is already in use and cannot be deleted.', 1;
        THROW;
    END CATCH;
END;
