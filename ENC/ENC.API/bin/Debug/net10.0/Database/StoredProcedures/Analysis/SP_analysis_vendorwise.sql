CREATE OR ALTER PROCEDURE dbo.SP_analysis_vendorwise
    @UserID INT,
    @SiteID INT,
    @VendorID INT,
    @StartDate DATE = NULL,
    @EndDate DATE = NULL,
    @MaterialID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.SEC_User WHERE UserID = @UserID AND IsActive = 1 AND Role = N'Admin')
        THROW 50001, 'Invalid or inactive admin.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.MST_ConstructionSite WHERE SiteID = @SiteID AND CreatedByUserID = @UserID)
        THROW 50002, 'Invalid site or access denied.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.MST_Vendor WHERE VendorID = @VendorID)
        THROW 50016, 'Vendor not found.', 1;

    SELECT V.VendorID, V.VendorName
    FROM dbo.MST_Vendor V
    WHERE V.VendorID = @VendorID;

    SELECT R.MaterialID,
           M.MaterialName,
           R.UnitID,
           U.UnitName,
           U.UnitSymbol,
           COUNT(*) AS ReceiptCount,
           ISNULL(SUM(R.Quantity), 0) AS TotalQuantity,
           ISNULL(SUM(R.Amount), 0) AS TotalAmount
    FROM dbo.OPE_MaterialReceipt R
    INNER JOIN dbo.MST_Material M ON R.MaterialID = M.MaterialID
    INNER JOIN dbo.MST_Unit U ON R.UnitID = U.UnitID
    WHERE R.SiteID = @SiteID
      AND R.VendorID = @VendorID
      AND (@MaterialID IS NULL OR R.MaterialID = @MaterialID)
      AND (@StartDate IS NULL OR R.ChallanDate IS NULL OR R.ChallanDate >= @StartDate)
      AND (@EndDate IS NULL OR R.ChallanDate IS NULL OR R.ChallanDate <= @EndDate)
    GROUP BY R.MaterialID, M.MaterialName, R.UnitID, U.UnitName, U.UnitSymbol
    ORDER BY TotalAmount DESC, M.MaterialName, U.UnitName;

    SELECT R.ReceiptID,
           R.MaterialID,
           R.UnitID,
           U.UnitName,
           U.UnitSymbol,
           R.Quantity,
           R.Rate,
           R.GST,
           R.Amount,
           R.InvoiceNumber,
           R.InvoiceDate,
           R.VehicleNumber,
           R.ReceivedByPerson,
           R.ChallanNumber,
           R.ChallanDate,
           R.ChallanPhoto,
           R.Remarks,
           R.IsApproved,
           R.CreatedDate,
           R.ModifiedDate
    FROM dbo.OPE_MaterialReceipt R
    INNER JOIN dbo.MST_Unit U ON R.UnitID = U.UnitID
    WHERE R.SiteID = @SiteID
      AND R.VendorID = @VendorID
      AND (@MaterialID IS NULL OR R.MaterialID = @MaterialID)
      AND (@StartDate IS NULL OR R.ChallanDate IS NULL OR R.ChallanDate >= @StartDate)
      AND (@EndDate IS NULL OR R.ChallanDate IS NULL OR R.ChallanDate <= @EndDate)
    ORDER BY R.MaterialID, R.ChallanDate, R.ReceiptID;
END;
