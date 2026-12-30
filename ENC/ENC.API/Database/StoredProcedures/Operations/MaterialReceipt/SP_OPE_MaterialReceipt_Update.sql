DROP PROCEDURE IF EXISTS `SP_OPE_MaterialReceipt_Update`;
CREATE PROCEDURE `SP_OPE_MaterialReceipt_Update`(
    p_ReceiptID INT,
    p_UserID INT,
    p_SiteID INT,
    p_VendorID INT,
    p_MaterialID INT,
    p_Quantity DECIMAL(18,2),
    p_UnitID INT,
    p_Rate DECIMAL(18,2),
    p_GST DECIMAL(18,2),
    p_InvoiceNumber VARCHAR(50),
    p_InvoiceDate DATE,
    p_VehicleNumber VARCHAR(20),
    p_ReceivedByPerson VARCHAR(100),
    p_ChallanNumber VARCHAR(50),
    p_ChallanDate DATE,
    p_ChallanPhoto VARCHAR(200),
    p_Remarks TEXT
)
BEGIN
    IF NOT EXISTS (SELECT 1 FROM `SEC_User` WHERE `UserID` = p_UserID AND `IsActive` = 1 AND `Role` = 'Admin') THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50001|Invalid or inactive admin.';
    END IF;
    IF NOT EXISTS (SELECT 1 FROM `MST_ConstructionSite` WHERE `SiteID` = p_SiteID AND `CreatedByUserID` = p_UserID) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50002|Invalid site or access denied.';
    END IF;
    IF NOT EXISTS (SELECT 1 FROM `MST_ConstructionSite` WHERE `SiteID` = p_SiteID AND `IsActive` = 1) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50003|Inactive site.';
    END IF;
    IF NOT EXISTS (SELECT 1 FROM `MST_Vendor` WHERE `VendorID` = p_VendorID AND `CreatedByUserID` = p_UserID AND `IsActive` = 1) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50004|Invalid or inactive vendor.';
    END IF;
    IF NOT EXISTS (SELECT 1 FROM `MST_Material` WHERE `MaterialID` = p_MaterialID AND `CreatedByUserID` = p_UserID AND `IsActive` = 1) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50005|Invalid or inactive material.';
    END IF;
    IF NOT EXISTS (SELECT 1 FROM `MST_Unit` WHERE `UnitID` = p_UnitID AND `CreatedByUserID` = p_UserID AND `IsActive` = 1) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50006|Invalid or inactive unit.';
    END IF;
    IF p_Quantity IS NULL OR p_Quantity <= 0 THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50007|Quantity must be positive.';
    END IF;
    IF p_Rate IS NULL OR p_Rate <= 0 THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50008|Rate must be positive.';
    END IF;
    IF p_GST IS NULL OR p_GST < 0 OR p_GST > 100 THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50009|Invalid GST percentage.';
    END IF;
    IF NULLIF(TRIM(p_VehicleNumber), '') IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50010|Vehicle number is required.';
    END IF;
    IF NULLIF(TRIM(p_ReceivedByPerson), '') IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50011|Received by person is required.';
    END IF;
    IF NULLIF(TRIM(p_ChallanNumber), '') IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50012|Challan number is required.';
    END IF;
    IF p_ChallanDate IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50013|Challan date is required.';
    END IF;
    UPDATE `OPE_MaterialReceipt`
    SET `VendorID` = p_VendorID,
        `MaterialID` = p_MaterialID,
        `Quantity` = p_Quantity,
        `UnitID` = p_UnitID,
        `Rate` = p_Rate,
        `GST` = p_GST,
        `InvoiceNumber` = NULLIF(TRIM(p_InvoiceNumber), ''),
        `InvoiceDate` = p_InvoiceDate,
        `VehicleNumber` = TRIM(p_VehicleNumber),
        `ReceivedByPerson` = TRIM(p_ReceivedByPerson),
        `ChallanNumber` = TRIM(p_ChallanNumber),
        `ChallanDate` = p_ChallanDate,
        `ChallanPhoto` = NULLIF(TRIM(p_ChallanPhoto), ''),
        `Remarks` = NULLIF(TRIM(p_Remarks), ''),
        `ModifiedByUserID` = p_UserID, `ModifiedDate` = NOW(6)
    WHERE `ReceiptID` = p_ReceiptID AND `SiteID` = p_SiteID AND `CreatedByUserID` = p_UserID;
    IF ROW_COUNT() = 0 THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50014|Receipt not found, approved or access denied.';
    END IF;
    SELECT 1 AS `Success`, 'Material receipt updated successfully.' AS `Message`, `ReceiptID`, `Amount`
    FROM `OPE_MaterialReceipt` WHERE `ReceiptID` = p_ReceiptID AND `SiteID` = p_SiteID AND `CreatedByUserID` = p_UserID;
END;
