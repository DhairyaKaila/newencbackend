CREATE OR ALTER PROCEDURE dbo.SP_OPE_MaterialReceipt_SelectById
    @ReceiptID INT,
    @UserID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.SEC_User WHERE UserID = @UserID AND IsActive = 1 AND Role = N'Admin')
        THROW 50001, 'Invalid or inactive admin.', 1;
    SELECT R.ReceiptID, R.ReceiptNumber, R.ReceiptDate, R.SiteID, S.SiteName,
           R.VendorID, V.VendorName, R.MaterialID, M.MaterialName, R.Quantity,
           R.UnitID, U.UnitName, U.UnitSymbol, R.Rate, R.GST, R.Amount,
           R.InvoiceNumber, R.InvoiceDate,
           R.VehicleNumber, R.ReceivedByPerson, R.ChallanNumber, R.ChallanDate,
           R.ChallanPhoto, R.Remarks, R.IsApproved, R.ApprovedByUserID,
           R.ApprovedDate, R.CreatedByUserID,
           R.ModifiedByUserID, R.CreatedDate, R.ModifiedDate
    FROM dbo.OPE_MaterialReceipt R
    INNER JOIN dbo.MST_ConstructionSite S ON R.SiteID = S.SiteID
    INNER JOIN dbo.MST_Vendor V ON R.VendorID = V.VendorID
    INNER JOIN dbo.MST_Material M ON R.MaterialID = M.MaterialID
    INNER JOIN dbo.MST_Unit U ON R.UnitID = U.UnitID
    WHERE R.ReceiptID = @ReceiptID AND R.CreatedByUserID = @UserID AND S.CreatedByUserID = @UserID;
END;
