CREATE OR ALTER PROCEDURE dbo.SP_OPE_MaterialReceipt_Update
    @ReceiptID INT,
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
        THROW 50017, 'Receipt number is required.', 1;
    IF EXISTS (SELECT 1 FROM dbo.OPE_MaterialReceipt WHERE ReceiptNumber = @ReceiptNumber AND ReceiptID <> @ReceiptID)
        THROW 50016, 'Receipt number already exists.', 1;
    IF @ReceiptDate IS NULL
        THROW 50018, 'Receipt date is required.', 1;
    UPDATE dbo.OPE_MaterialReceipt
    SET ReceiptNumber = @ReceiptNumber,
        ReceiptDate = @ReceiptDate,
        VendorID = @VendorID,
        MaterialID = @MaterialID,
        Quantity = @Quantity,
        UnitID = @UnitID,
        Rate = @Rate,
        GST = @GST,
        InvoiceNumber = NULLIF(TRIM(@InvoiceNumber), ''),
        InvoiceDate = @InvoiceDate,
        VehicleNumber = TRIM(@VehicleNumber),
        ReceivedByPerson = TRIM(@ReceivedByPerson),
        ChallanNumber = TRIM(@ChallanNumber),
        ChallanDate = @ChallanDate,
        ChallanPhoto = NULLIF(TRIM(@ChallanPhoto), ''),
        Remarks = NULLIF(TRIM(@Remarks), ''),
        ModifiedByUserID = @UserID, ModifiedDate = SYSDATETIME()
    WHERE ReceiptID = @ReceiptID AND SiteID = @SiteID AND CreatedByUserID = @UserID;
    IF @@ROWCOUNT = 0
        THROW 50014, 'Receipt not found, approved or access denied.', 1;
    SELECT CAST(1 AS BIT) AS Success, 'Material receipt updated successfully.' AS Message, ReceiptID, ReceiptNumber, Amount
    FROM dbo.OPE_MaterialReceipt WHERE ReceiptID = @ReceiptID AND SiteID = @SiteID AND CreatedByUserID = @UserID;
END;