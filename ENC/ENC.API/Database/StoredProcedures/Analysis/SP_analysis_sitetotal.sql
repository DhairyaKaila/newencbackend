CREATE OR ALTER PROCEDURE dbo.SP_analysis_sitetotal
    @UserID INT,
    @SiteID INT
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.SEC_User WHERE UserID = @UserID AND IsActive = 1 AND Role = N'Admin')
        THROW 50001, 'Invalid or inactive admin.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.MST_ConstructionSite WHERE SiteID = @SiteID AND CreatedByUserID = @UserID)
        THROW 50002, 'Invalid site or access denied.', 1;

    SELECT S.SiteID,
           S.SiteName,
           COUNT(R.ReceiptID) AS TotalReceipts,
           SUM(CASE WHEN R.ReceiptID IS NOT NULL AND ISNULL(R.IsApproved, 0) = 1 THEN 1 ELSE 0 END) AS ApprovedReceipts,
           SUM(CASE WHEN R.ReceiptID IS NOT NULL AND ISNULL(R.IsApproved, 0) = 0 THEN 1 ELSE 0 END) AS PendingReceipts,
           ISNULL(SUM(R.Quantity), 0) AS TotalQuantity,
           ISNULL(SUM(R.Amount), 0) AS TotalAmount
    FROM dbo.MST_ConstructionSite S
    LEFT JOIN dbo.OPE_MaterialReceipt R ON R.SiteID = S.SiteID
    WHERE S.SiteID = @SiteID
    GROUP BY S.SiteID, S.SiteName;
END;
