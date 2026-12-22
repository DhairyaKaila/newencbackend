CREATE OR ALTER PROCEDURE dbo.SP_MST_Unit_Delete
    @UnitID INT,
    @UserID INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.SEC_User WHERE UserID = @UserID AND IsActive = 1)
        THROW 50001, 'Invalid or inactive user.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF EXISTS (SELECT 1 FROM dbo.OPE_MaterialReceipt WHERE UnitID = @UnitID)
        BEGIN
            ROLLBACK TRANSACTION;
            THROW 50006, 'Unit is already in use and cannot be deleted.', 1;
        END

        DELETE FROM dbo.OPE_MaterialReceipt WHERE UnitID = @UnitID;

        DELETE FROM dbo.MST_Unit WHERE UnitID = @UnitID AND CreatedByUserID = @UserID;
        IF @@ROWCOUNT = 0
        BEGIN
            ROLLBACK TRANSACTION;
            THROW 50005, 'Unit not found or access denied.', 1;
        END

        COMMIT TRANSACTION;
        SELECT CAST(1 AS BIT) AS Success, 'Unit deleted successfully.' AS Message, @UnitID AS UnitID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        IF ERROR_NUMBER() = 547
            THROW 50006, 'Unit is already in use and cannot be deleted.', 1;
        THROW;
    END CATCH;
END;
