CREATE OR ALTER PROCEDURE dbo.SP_MST_Material_Search_WithLimit
    @UserID INT,
    @SearchText NVARCHAR(200),
    @PageNumber INT = 1
AS
BEGIN
    SET NOCOUNT ON;
    IF @PageNumber IS NULL OR @PageNumber < 1 SET @PageNumber = 1;
    SET @SearchText = TRIM(ISNULL(@SearchText, ''));
    SELECT MaterialID, MaterialName, Description AS Remark, Category, IsActive,
           CreatedByUserID, ModifiedByUserID, CreatedDate, ModifiedDate,
           COUNT(*) OVER() AS TotalCount
    FROM dbo.MST_Material
    WHERE CreatedByUserID = @UserID AND CHARINDEX(@SearchText, MaterialName) > 0
    ORDER BY CreatedDate DESC, MaterialID DESC
    OFFSET (CAST(@PageNumber AS BIGINT) - 1) * 5 ROWS
    FETCH NEXT 5 ROWS ONLY;
END;