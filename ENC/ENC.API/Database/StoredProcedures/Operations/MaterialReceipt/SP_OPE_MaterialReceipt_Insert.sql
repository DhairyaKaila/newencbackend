CREATE OR ALTER PROCEDURE dbo.SP_OPE_MaterialReceipt_Insert
    @UserID INT,
    @ReceiptNumber NVARCHAR(50),
    @ReceiptDate DATE,
    @SiteID INT,
    @VendorID INT,
    @MaterialID INT,
    @Quantity DECIMAL(18,2),
    @UnitID INT,
    @Rate DECIMAL(18,2),
    @GST DECIMAL(18,2),
    @InvoiceNumber NVARCHAR(50) = NULL,
    @InvoiceDate DATE = NULL,
    @VehicleNumber NVARCHAR(20),
    @ReceivedByPerson NVARCHAR(100),
    @ChallanNumber NVARCHAR(50),
    @ChallanDate DATE,
    @ChallanPhoto NVARCHAR(200) = NULL,
    @Remarks NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.SEC_User WHERE UserID = @UserID AND IsActive = 1 AND Role = N'Admin')
        THROW 50001, 'Invalid or inactive admin.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.MST_ConstructionSite WHERE SiteID = @SiteID AND CreatedByUserID = @UserID)
        THROW 50002, 'Invalid site or access denied.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.MST_ConstructionSite WHERE SiteID = @SiteID AND IsActive = 1)
        THROW 50003, 'Inactive site.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.MST_Vendor WHERE VendorID = @VendorID AND CreatedByUserID = @UserID AND IsActive = 1)
        THROW 50004, 'Invalid or inactive vendor.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.MST_Material WHERE MaterialID = @MaterialID AND CreatedByUserID = @UserID AND IsActive = 1)
        THROW 50005, 'Invalid or inactive material.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.MST_Unit WHERE UnitID = @UnitID AND CreatedByUserID = @UserID AND IsActive = 1)
        THROW 50006, 'Invalid or inactive unit.', 1;
    IF @Quantity IS NULL OR @Quantity <= 0
        THROW 50007, 'Quantity must be positive.', 1;
    IF @Rate IS NULL OR @Rate <= 0
        THROW 50008, 'Rate must be positive.', 1;
    IF @GST IS NULL OR @GST < 0 OR @GST > 100
        THROW 50009, 'Invalid GST percentage.', 1;
    IF NULLIF(TRIM(@VehicleNumber), '') IS NULL
        THROW 50010, 'Vehicle number is required.', 1;
    IF NULLIF(TRIM(@ReceivedByPerson), '') IS NULL
        THROW 50011, 'Received by person is required.', 1;
    IF NULLIF(TRIM(@ChallanNumber), '') IS NULL
        THROW 50012, 'Challan number is required.', 1;
    IF @ChallanDate IS NULL
        THROW 50013, 'Challan date is required.', 1;
    SET @ReceiptNumber = NULLIF(TRIM(@ReceiptNumber), '');
    IF @ReceiptNumber IS NULL
        SET @ReceiptNumber = CONCAT('MR-', REPLACE(CONVERT(NVARCHAR(36), NEWID()), '-', ''));
    IF EXISTS (SELECT 1 FROM dbo.OPE_MaterialReceipt WHERE ReceiptNumber = @ReceiptNumber)
        THROW 50016, 'Receipt number already exists.', 1;
    IF @ReceiptDate IS NULL
        SET @ReceiptDate = CAST(GETDATE() AS DATE);
    INSERT INTO dbo.OPE_MaterialReceipt
    (ReceiptNumber, ReceiptDate, SiteID, VendorID, MaterialID, Quantity, UnitID, Rate, GST, InvoiceNumber, InvoiceDate, VehicleNumber, ReceivedByPerson, ChallanNumber, ChallanDate, ChallanPhoto, Remarks, IsApproved, CreatedByUserID, ModifiedByUserID, CreatedDate, ModifiedDate)
    VALUES (@ReceiptNumber, @ReceiptDate, @SiteID, @VendorID, @MaterialID, @Quantity, @UnitID, @Rate, @GST, NULLIF(TRIM(@InvoiceNumber), ''), @InvoiceDate, TRIM(@VehicleNumber), TRIM(@ReceivedByPerson), TRIM(@ChallanNumber), @ChallanDate, NULLIF(TRIM(@ChallanPhoto), ''), NULLIF(TRIM(@Remarks), ''), 1, @UserID, @UserID, SYSDATETIME(), SYSDATETIME());
    DECLARE @ReceiptID INT = CAST(SCOPE_IDENTITY() AS INT);
    SELECT CAST(1 AS BIT) AS Success, 'Material receipt created successfully.' AS Message, ReceiptID, ReceiptNumber, Amount
    FROM dbo.OPE_MaterialReceipt WHERE ReceiptID = @ReceiptID AND SiteID = @SiteID AND CreatedByUserID = @UserID;
END;