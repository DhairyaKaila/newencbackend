CREATE OR ALTER PROCEDURE dbo.SP_MST_Material_SelectAll_WithLimit
    @UserID INT,
    @PageNumber INT = 1
AS
BEGIN
    SET NOCOUNT ON;
    IF @PageNumber IS NULL OR @PageNumber < 1 SET @PageNumber = 1;
    SELECT MaterialID, MaterialName, Description AS Remark, Category, IsActive,
           CreatedByUserID, ModifiedByUserID, CreatedDate, ModifiedDate,
           COUNT(*) OVER() AS TotalCount
    FROM dbo.MST_Material
    WHERE CreatedByUserID = @UserID
    ORDER BY CreatedDate DESC, MaterialID DESC
    OFFSET (CAST(@PageNumber AS BIGINT) - 1) * 5 ROWS
    FETCH NEXT 5 ROWS ONLY;
END;