CREATE OR ALTER PROCEDURE dbo.SP_MST_Unit_SelectAll_WithLimit
    @UserID INT,
    @PageNumber INT = 1
AS
BEGIN
    SET NOCOUNT ON;
    IF @PageNumber IS NULL OR @PageNumber < 1
        SET @PageNumber = 1;
    SELECT UnitID, UnitName, UnitSymbol, Description, IsActive, CreatedByUserID, ModifiedByUserID, CreatedDate, ModifiedDate,
           COUNT(*) OVER() AS TotalCount
    FROM dbo.MST_Unit
    WHERE CreatedByUserID = @UserID
    ORDER BY CreatedDate DESC, UnitID DESC
    OFFSET (CAST(@PageNumber AS BIGINT) - 1) * 5 ROWS
    FETCH NEXT 5 ROWS ONLY;
END;