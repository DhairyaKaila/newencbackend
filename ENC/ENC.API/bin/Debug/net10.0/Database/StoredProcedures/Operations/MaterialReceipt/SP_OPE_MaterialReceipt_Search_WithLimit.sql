CREATE OR ALTER PROCEDURE dbo.SP_OPE_MaterialReceipt_Search_WithLimit
    @UserID INT,
    @SiteID INT,
    @SearchText NVARCHAR(200),
    @PageNumber INT = 1
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.SEC_User WHERE UserID = @UserID AND IsActive = 1 AND Role = N'Admin')
        THROW 50001, 'Invalid or inactive admin.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.MST_ConstructionSite WHERE SiteID = @SiteID AND CreatedByUserID = @UserID)
        THROW 50002, 'Invalid site or access denied.', 1;
    IF @PageNumber IS NULL OR @PageNumber < 1 SET @PageNumber = 1;
    SET @SearchText = TRIM(ISNULL(@SearchText, ''));
    SELECT R.ReceiptID, R.ReceiptNumber, R.ReceiptDate, R.SiteID, S.SiteName,
           R.VendorID, V.VendorName, R.MaterialID, M.MaterialName, R.Quantity,
           R.UnitID, U.UnitName, U.UnitSymbol, R.Rate, R.GST, R.Amount,
           R.VehicleNumber, R.ReceivedByPerson, R.ChallanNumber, R.ChallanDate,
           R.ChallanPhoto, R.Remarks, R.IsApproved, R.ApprovedByUserID,
           R.ApprovedDate, R.InvoiceNumber, R.InvoiceDate, R.CreatedByUserID,
           R.ModifiedByUserID, R.CreatedDate, R.ModifiedDate,
           COUNT(*) OVER() AS TotalCount
    FROM dbo.OPE_MaterialReceipt R
    INNER JOIN dbo.MST_ConstructionSite S ON R.SiteID = S.SiteID
    INNER JOIN dbo.MST_Vendor V ON R.VendorID = V.VendorID
    INNER JOIN dbo.MST_Material M ON R.MaterialID = M.MaterialID
    INNER JOIN dbo.MST_Unit U ON R.UnitID = U.UnitID
    WHERE R.SiteID = @SiteID AND R.CreatedByUserID = @UserID AND S.CreatedByUserID = @UserID
      AND (@SearchText = '' OR CHARINDEX(@SearchText, M.MaterialName) > 0
           OR CHARINDEX(@SearchText, V.VendorName) > 0
           OR CHARINDEX(@SearchText, R.ChallanNumber) > 0
           OR CHARINDEX(@SearchText, R.ReceiptNumber) > 0
           OR CHARINDEX(@SearchText, R.VehicleNumber) > 0
           OR CHARINDEX(@SearchText, R.ReceivedByPerson) > 0)
    ORDER BY R.CreatedDate DESC, R.ReceiptID DESC
    OFFSET (CAST(@PageNumber AS BIGINT) - 1) * 5 ROWS FETCH NEXT 5 ROWS ONLY;
END;