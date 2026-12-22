CREATE OR ALTER PROCEDURE dbo.SP_analysis_sitevendortotal
    @UserID INT,
    @SiteID INT,
    @MaterialID INT = NULL,
    @SearchText NVARCHAR(200) = NULL,
    @StartDate DATE = NULL,
    @EndDate DATE = NULL,
    @PageNumber INT = 1
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.SEC_User WHERE UserID = @UserID AND IsActive = 1 AND Role = N'Admin')
        THROW 50001, 'Invalid or inactive admin.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.MST_ConstructionSite WHERE SiteID = @SiteID AND CreatedByUserID = @UserID)
        THROW 50002, 'Invalid site or access denied.', 1;
    IF @PageNumber IS NULL OR @PageNumber < 1 SET @PageNumber = 1;

    ;WITH VendorTotals AS (
        SELECT V.VendorID,
               V.VendorName,
               COUNT(R.ReceiptID) AS ReceiptCount,
               ISNULL(SUM(R.Amount), 0) AS TotalAmount
        FROM dbo.OPE_MaterialReceipt R
        INNER JOIN dbo.MST_Vendor V ON R.VendorID = V.VendorID
        WHERE R.SiteID = @SiteID
          AND (@MaterialID IS NULL OR R.MaterialID = @MaterialID)
          AND (@SearchText IS NULL OR @SearchText = '' OR V.VendorName LIKE '%' + @SearchText + '%')
          AND (@StartDate IS NULL OR R.ChallanDate IS NULL OR R.ChallanDate >= @StartDate)
          AND (@EndDate IS NULL OR R.ChallanDate IS NULL OR R.ChallanDate <= @EndDate)
        GROUP BY V.VendorID, V.VendorName
    )
    SELECT VendorID,
           VendorName,
           ReceiptCount,
           TotalAmount,
           COUNT(*) OVER () AS TotalCount
    FROM VendorTotals
    ORDER BY TotalAmount DESC, VendorName
    OFFSET (@PageNumber - 1) * 15 ROWS FETCH NEXT 15 ROWS ONLY;

    SELECT ISNULL(SUM(T.TotalAmount), 0) AS VendorTotalAmount
    FROM (
        SELECT ISNULL(SUM(R.Amount), 0) AS TotalAmount
        FROM dbo.OPE_MaterialReceipt R
        INNER JOIN dbo.MST_Vendor V ON R.VendorID = V.VendorID
        WHERE R.SiteID = @SiteID
          AND (@MaterialID IS NULL OR R.MaterialID = @MaterialID)
          AND (@SearchText IS NULL OR @SearchText = '' OR V.VendorName LIKE '%' + @SearchText + '%')
          AND (@StartDate IS NULL OR R.ChallanDate IS NULL OR R.ChallanDate >= @StartDate)
          AND (@EndDate IS NULL OR R.ChallanDate IS NULL OR R.ChallanDate <= @EndDate)
        GROUP BY V.VendorID, V.VendorName
    ) AS T;
END;
