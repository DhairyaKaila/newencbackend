CREATE OR ALTER PROCEDURE dbo.SP_MST_ConstructionSite_Search_WithLimit
    @UserID INT,
    @SearchText NVARCHAR(200),
    @PageNumber INT = 1
AS
BEGIN
    SET NOCOUNT ON;
    IF @PageNumber IS NULL OR @PageNumber < 1 SET @PageNumber = 1;
    SET @SearchText = TRIM(ISNULL(@SearchText, N''));
    SELECT SiteID, SiteName, Address, City, State, Pincode, ContactPerson, ContactNumber, IsActive, CreatedByUserID, ModifiedByUserID, CreatedDate, ModifiedDate, Remarks,
           COUNT(*) OVER() AS TotalCount
    FROM dbo.MST_ConstructionSite
    WHERE CreatedByUserID = @UserID
      AND (@SearchText = N'' OR CHARINDEX(@SearchText, SiteName) > 0)
    ORDER BY CreatedDate DESC, SiteID DESC
    OFFSET (CAST(@PageNumber AS BIGINT) - 1) * 5 ROWS
    FETCH NEXT 5 ROWS ONLY;
END;