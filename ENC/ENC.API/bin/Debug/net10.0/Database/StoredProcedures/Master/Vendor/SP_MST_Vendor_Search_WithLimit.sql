CREATE OR ALTER PROCEDURE dbo.SP_MST_Vendor_Search_WithLimit
    @UserID INT,
    @SearchText NVARCHAR(200),
    @PageNumber INT = 1
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.SEC_User WHERE UserID = @UserID AND IsActive = 1)
        THROW 50001, 'Invalid or inactive user.', 1;
    IF @PageNumber IS NULL OR @PageNumber < 1 SET @PageNumber = 1;
    SET @SearchText = TRIM(ISNULL(@SearchText, ''));
    SELECT VendorID, VendorName, ContactPerson, ContactNumber, Email, Address, City, State, Pincode, GSTNumber, PANNumber, IsActive, CreatedByUserID, ModifiedByUserID, CreatedDate, ModifiedDate, Remarks,
           COUNT(*) OVER() AS TotalCount
    FROM dbo.MST_Vendor
    WHERE CreatedByUserID = @UserID
      AND (@SearchText = '' OR CHARINDEX(@SearchText, VendorName) > 0)
    ORDER BY CreatedDate DESC, VendorID DESC
    OFFSET (CAST(@PageNumber AS BIGINT) - 1) * 5 ROWS
    FETCH NEXT 5 ROWS ONLY;
END;