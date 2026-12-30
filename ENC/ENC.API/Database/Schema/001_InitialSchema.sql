-- =============================================
-- ENC Database Baseline Schema (MySQL 8.4)
-- Idempotent: uses CREATE TABLE IF NOT EXISTS.
-- Existing tables are never dropped or recreated.
-- =============================================

SET NAMES utf8mb4;

-- =============================================
-- Table: SEC_User
-- =============================================
CREATE TABLE IF NOT EXISTS `SEC_User` (
	`UserID` INT NOT NULL AUTO_INCREMENT,
	`Username` VARCHAR(50) NOT NULL,
	`PasswordHash` VARCHAR(255) NOT NULL,
	`FullName` VARCHAR(100) NOT NULL,
	`Email` VARCHAR(100) NOT NULL,
	`Mobile` VARCHAR(20) NOT NULL,
	`Role` VARCHAR(20) NOT NULL,
	`IsActive` TINYINT(1) NULL DEFAULT 1,
	`CreatedByUserID` INT NULL,
	`ModifiedByUserID` INT NULL,
	`CreatedDate` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
	`ModifiedDate` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
	PRIMARY KEY (`UserID`),
	UNIQUE KEY `UQ_User_Email` (`Email`),
	UNIQUE KEY `UQ_User_Mobile` (`Mobile`),
	UNIQUE KEY `UQ_User_Username` (`Username`),
	KEY `IX_SEC_User_Role` (`Role`),
	CONSTRAINT `CHK_User_Email` CHECK ((`Email` LIKE '%_@_%._%' AND `Email` NOT LIKE '% %' AND (CHAR_LENGTH(`Email`) - CHAR_LENGTH(REPLACE(`Email`, '@', ''))) = 1)),
	CONSTRAINT `CHK_User_Mobile` CHECK ((`Mobile` IS NULL OR (CHAR_LENGTH(`Mobile`) = 10 AND `Mobile` NOT REGEXP '[^0-9]'))),
	CONSTRAINT `CHK_User_Role` CHECK ((`Role` IN ('Accountant', 'SiteSupervisor', 'Admin')))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =============================================
-- Table: MST_ConstructionSite
-- =============================================
CREATE TABLE IF NOT EXISTS `MST_ConstructionSite` (
	`SiteID` INT NOT NULL AUTO_INCREMENT,
	`SiteName` VARCHAR(200) NOT NULL,
	`Address` TEXT NULL,
	`City` VARCHAR(100) NULL,
	`State` VARCHAR(100) NULL,
	`Pincode` VARCHAR(10) NULL,
	`ContactPerson` VARCHAR(100) NULL,
	`ContactNumber` VARCHAR(20) NULL,
	`IsActive` TINYINT(1) NULL DEFAULT 1,
	`CreatedByUserID` INT NULL,
	`ModifiedByUserID` INT NULL,
	`CreatedDate` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
	`ModifiedDate` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
	`Remarks` VARCHAR(4000) NULL,
	PRIMARY KEY (`SiteID`),
	KEY `IX_MST_ConstructionSite_City` (`City`),
	KEY `IX_MST_ConstructionSite_SiteName` (`SiteName`),
	CONSTRAINT `CHK_Site_Pincode` CHECK ((`Pincode` IS NULL OR (CHAR_LENGTH(`Pincode`) = 6 AND `Pincode` NOT REGEXP '[^0-9]')))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =============================================
-- Table: MST_Material
-- =============================================
CREATE TABLE IF NOT EXISTS `MST_Material` (
	`MaterialID` INT NOT NULL AUTO_INCREMENT,
	`MaterialName` VARCHAR(200) NOT NULL,
	`Description` TEXT NULL,
	`Category` VARCHAR(100) NULL,
	`IsActive` TINYINT(1) NULL DEFAULT 1,
	`CreatedByUserID` INT NULL,
	`ModifiedByUserID` INT NULL,
	`CreatedDate` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
	`ModifiedDate` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
	PRIMARY KEY (`MaterialID`),
	KEY `IX_MST_Material_Category` (`Category`),
	KEY `IX_MST_Material_MaterialName` (`MaterialName`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =============================================
-- Table: MST_Unit
-- =============================================
CREATE TABLE IF NOT EXISTS `MST_Unit` (
	`UnitID` INT NOT NULL AUTO_INCREMENT,
	`UnitName` VARCHAR(50) NOT NULL,
	`UnitSymbol` VARCHAR(10) NOT NULL,
	`Description` VARCHAR(200) NULL,
	`IsActive` TINYINT(1) NULL DEFAULT 1,
	`CreatedByUserID` INT NULL,
	`ModifiedByUserID` INT NULL,
	`CreatedDate` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
	`ModifiedDate` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
	PRIMARY KEY (`UnitID`),
	KEY `IX_MST_Unit_UnitName` (`UnitName`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =============================================
-- Table: MST_Vendor
-- =============================================
CREATE TABLE IF NOT EXISTS `MST_Vendor` (
	`VendorID` INT NOT NULL AUTO_INCREMENT,
	`VendorName` VARCHAR(200) NOT NULL,
	`Address` TEXT NULL,
	`City` VARCHAR(100) NULL,
	`State` VARCHAR(100) NULL,
	`Pincode` VARCHAR(10) NULL,
	`GSTNumber` VARCHAR(15) NULL,
	`PANNumber` VARCHAR(20) NULL,
	`ContactPerson` VARCHAR(100) NULL,
	`ContactNumber` VARCHAR(20) NULL,
	`Email` VARCHAR(100) NULL,
	`IsActive` TINYINT(1) NULL DEFAULT 1,
	`CreatedByUserID` INT NULL,
	`ModifiedByUserID` INT NULL,
	`CreatedDate` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
	`ModifiedDate` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
	`Remarks` VARCHAR(4000) NULL,
	PRIMARY KEY (`VendorID`),
	UNIQUE KEY `UQ_Vendor_GSTNumber` (`GSTNumber`),
	KEY `IX_MST_Vendor_VendorName` (`VendorName`),
	CONSTRAINT `CHK_Vendor_Pincode` CHECK ((`Pincode` IS NULL OR (CHAR_LENGTH(`Pincode`) = 6 AND `Pincode` NOT REGEXP '[^0-9]')))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =============================================
-- Table: MST_WorkTypes
-- =============================================
CREATE TABLE IF NOT EXISTS `MST_WorkTypes` (
	`WorkTypeID` INT NOT NULL AUTO_INCREMENT,
	`WorkTypeName` VARCHAR(200) NOT NULL,
	`Description` TEXT NULL,
	`IsActive` TINYINT(1) NULL DEFAULT 1,
	`CreatedByUserID` INT NULL,
	`ModifiedByUserID` INT NULL,
	`CreatedDate` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
	`ModifiedDate` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
	PRIMARY KEY (`WorkTypeID`),
	KEY `IX_MST_WorkTypes_WorkTypeName` (`WorkTypeName`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =============================================
-- Table: MST_UserWiseConstructionSite
-- =============================================
CREATE TABLE IF NOT EXISTS `MST_UserWiseConstructionSite` (
	`UserSiteID` INT NOT NULL AUTO_INCREMENT,
	`UserID` INT NOT NULL,
	`SiteID` INT NOT NULL,
	`IsActive` TINYINT(1) NULL DEFAULT 1,
	`CreatedByUserID` INT NULL,
	`ModifiedByUserID` INT NULL,
	`CreatedDate` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
	`ModifiedDate` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
	PRIMARY KEY (`UserSiteID`),
	UNIQUE KEY `uk_user_site` (`UserID`, `SiteID`),
	KEY `IX_MST_UserWiseConstructionSite_SiteID` (`SiteID`),
	KEY `IX_MST_UserWiseConstructionSite_UserID` (`UserID`),
	CONSTRAINT `fk_user_site_site` FOREIGN KEY (`SiteID`) REFERENCES `MST_ConstructionSite` (`SiteID`) ON UPDATE CASCADE ON DELETE CASCADE,
	CONSTRAINT `fk_user_site_user` FOREIGN KEY (`UserID`) REFERENCES `SEC_User` (`UserID`) ON UPDATE CASCADE ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =============================================
-- Table: OPE_Attachment
-- =============================================
CREATE TABLE IF NOT EXISTS `OPE_Attachment` (
	`AttachmentID` INT NOT NULL AUTO_INCREMENT,
	`EntityType` VARCHAR(30) NOT NULL,
	`EntityID` INT NOT NULL,
	`FileName` VARCHAR(255) NOT NULL,
	`FilePath` VARCHAR(500) NOT NULL,
	`FileSize` BIGINT NOT NULL,
	`FileType` VARCHAR(50) NOT NULL,
	`UploadedByUserID` INT NULL,
	`UploadedDate` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
	PRIMARY KEY (`AttachmentID`),
	KEY `IX_OPE_Attachment_EntityID` (`EntityID`),
	KEY `IX_OPE_Attachment_EntityType` (`EntityType`),
	KEY `IX_OPE_Attachment_UploadedByUserID` (`UploadedByUserID`),
	CONSTRAINT `chk_attachment_entity_type` CHECK ((`EntityType` IN ('VendorPayment', 'MaterialConsumption', 'MaterialTransfer', 'MaterialReceipt'))),
	CONSTRAINT `fk_attachment_uploaded_by` FOREIGN KEY (`UploadedByUserID`) REFERENCES `SEC_User` (`UserID`) ON UPDATE CASCADE ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =============================================
-- Table: OPE_ICJ
-- =============================================
CREATE TABLE IF NOT EXISTS `OPE_ICJ` (
	`ICJID` INT NOT NULL AUTO_INCREMENT,
	`TransactionDate` DATE NOT NULL,
	`SiteID` INT NOT NULL,
	`MaterialID` INT NOT NULL,
	`TransactionType` VARCHAR(20) NOT NULL,
	`ReferenceID` INT NOT NULL,
	`ReferenceNumber` VARCHAR(50) NOT NULL,
	`InwardQuantity` DECIMAL(18,2) NULL DEFAULT 0.00,
	`OutwardQuantity` DECIMAL(18,2) NULL DEFAULT 0.00,
	`BalanceQuantity` DECIMAL(18,2) NOT NULL,
	`Remarks` TEXT NULL,
	`CreatedDate` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
	PRIMARY KEY (`ICJID`),
	KEY `IX_OPE_ICJ_MaterialID` (`MaterialID`),
	KEY `IX_OPE_ICJ_ReferenceID` (`ReferenceID`),
	KEY `IX_OPE_ICJ_ReferenceNumber` (`ReferenceNumber`),
	KEY `IX_OPE_ICJ_SiteID` (`SiteID`),
	KEY `IX_OPE_ICJ_TransactionDate` (`TransactionDate`),
	KEY `IX_OPE_ICJ_TransactionType` (`TransactionType`),
	CONSTRAINT `chk_icj_transaction_type` CHECK ((`TransactionType` IN ('Consumption', 'TransferOut', 'TransferIn', 'Receipt'))),
	CONSTRAINT `fk_icj_material` FOREIGN KEY (`MaterialID`) REFERENCES `MST_Material` (`MaterialID`) ON UPDATE CASCADE,
	CONSTRAINT `fk_icj_site` FOREIGN KEY (`SiteID`) REFERENCES `MST_ConstructionSite` (`SiteID`) ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =============================================
-- Table: OPE_MaterialConsumption
-- =============================================
CREATE TABLE IF NOT EXISTS `OPE_MaterialConsumption` (
	`ConsumptionID` INT NOT NULL AUTO_INCREMENT,
	`ConsumptionNumber` VARCHAR(50) NOT NULL,
	`ConsumptionDate` DATE NOT NULL,
	`SiteID` INT NOT NULL,
	`MaterialID` INT NOT NULL,
	`WorkTypeID` INT NULL,
	`Quantity` DECIMAL(18,2) NOT NULL,
	`Remarks` TEXT NULL,
	`IsApproved` TINYINT(1) NULL DEFAULT 0,
	`ApprovedByUserID` INT NULL,
	`ApprovedDate` DATETIME(6) NULL,
	`CreatedByUserID` INT NULL,
	`ModifiedByUserID` INT NULL,
	`CreatedDate` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
	`ModifiedDate` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
	PRIMARY KEY (`ConsumptionID`),
	UNIQUE KEY `UQ_Consumption_ConsumptionNumber` (`ConsumptionNumber`),
	KEY `IX_OPE_MaterialConsumption_ApprovedByUserID` (`ApprovedByUserID`),
	KEY `IX_OPE_MaterialConsumption_ConsumptionDate` (`ConsumptionDate`),
	KEY `IX_OPE_MaterialConsumption_MaterialID` (`MaterialID`),
	KEY `IX_OPE_MaterialConsumption_SiteID` (`SiteID`),
	KEY `IX_OPE_MaterialConsumption_WorkTypeID` (`WorkTypeID`),
	CONSTRAINT `chk_consumption_quantity` CHECK ((`Quantity` > 0)),
	CONSTRAINT `fk_consumption_approved_by` FOREIGN KEY (`ApprovedByUserID`) REFERENCES `SEC_User` (`UserID`) ON UPDATE CASCADE ON DELETE SET NULL,
	CONSTRAINT `fk_consumption_material` FOREIGN KEY (`MaterialID`) REFERENCES `MST_Material` (`MaterialID`) ON UPDATE CASCADE,
	CONSTRAINT `fk_consumption_site` FOREIGN KEY (`SiteID`) REFERENCES `MST_ConstructionSite` (`SiteID`) ON UPDATE CASCADE,
	CONSTRAINT `fk_consumption_work_type` FOREIGN KEY (`WorkTypeID`) REFERENCES `MST_WorkTypes` (`WorkTypeID`) ON UPDATE CASCADE ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =============================================
-- Table: OPE_MaterialReceipt
-- =============================================
CREATE TABLE IF NOT EXISTS `OPE_MaterialReceipt` (
	`ReceiptID` INT NOT NULL AUTO_INCREMENT,
	`SiteID` INT NOT NULL,
	`VendorID` INT NOT NULL,
	`MaterialID` INT NOT NULL,
	`UnitID` INT NOT NULL DEFAULT 1,
	`Quantity` DECIMAL(18,2) NOT NULL,
	`Rate` DECIMAL(18,2) NOT NULL,
	`InvoiceNumber` VARCHAR(50) NULL,
	`InvoiceDate` DATE NULL,
	`ChallanNumber` VARCHAR(50) NULL,
	`ChallanDate` DATE NULL,
	`VehicleNumber` VARCHAR(20) NULL,
	`Remarks` TEXT NULL,
	`ChallanPhoto` VARCHAR(200) NULL,
	`IsApproved` TINYINT(1) NULL DEFAULT 0,
	`ApprovedByUserID` INT NULL,
	`ApprovedDate` DATETIME(6) NULL,
	`CreatedByUserID` INT NULL,
	`ModifiedByUserID` INT NULL,
	`CreatedDate` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
	`ModifiedDate` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
	`GST` DECIMAL(18,2) NULL,
	`Amount` DECIMAL(18,2) GENERATED ALWAYS AS (CAST(`Quantity` * `Rate` * (1 + IFNULL(`GST`, 0) / 100) AS DECIMAL(18,2))) VIRTUAL,
	`ReceivedByPerson` VARCHAR(100) NULL,
	PRIMARY KEY (`ReceiptID`),
	KEY `IX_OPE_MaterialReceipt_MaterialID` (`MaterialID`),
	KEY `IX_OPE_MaterialReceipt_SiteID` (`SiteID`),
	KEY `IX_OPE_MaterialReceipt_UnitID` (`UnitID`),
	KEY `IX_OPE_MaterialReceipt_VendorID` (`VendorID`),
	CONSTRAINT `chk_receipt_quantity` CHECK ((`Quantity` > 0)),
	CONSTRAINT `chk_receipt_rate` CHECK ((`Rate` > 0)),
	CONSTRAINT `fk_receipt_approved_by` FOREIGN KEY (`ApprovedByUserID`) REFERENCES `SEC_User` (`UserID`) ON UPDATE CASCADE ON DELETE SET NULL,
	CONSTRAINT `fk_receipt_material` FOREIGN KEY (`MaterialID`) REFERENCES `MST_Material` (`MaterialID`) ON UPDATE CASCADE,
	CONSTRAINT `fk_receipt_site` FOREIGN KEY (`SiteID`) REFERENCES `MST_ConstructionSite` (`SiteID`) ON UPDATE CASCADE,
	CONSTRAINT `fk_receipt_unit` FOREIGN KEY (`UnitID`) REFERENCES `MST_Unit` (`UnitID`) ON UPDATE CASCADE,
	CONSTRAINT `fk_receipt_vendor` FOREIGN KEY (`VendorID`) REFERENCES `MST_Vendor` (`VendorID`) ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =============================================
-- Table: OPE_MaterialTransfer
-- =============================================
CREATE TABLE IF NOT EXISTS `OPE_MaterialTransfer` (
	`TransferID` INT NOT NULL AUTO_INCREMENT,
	`TransferNumber` VARCHAR(50) NOT NULL,
	`TransferDate` DATE NOT NULL,
	`FromSiteID` INT NOT NULL,
	`ToSiteID` INT NOT NULL,
	`MaterialID` INT NOT NULL,
	`Quantity` DECIMAL(18,2) NOT NULL,
	`Remarks` TEXT NULL,
	`IsApproved` TINYINT(1) NULL DEFAULT 0,
	`ApprovedByUserID` INT NULL,
	`ApprovedDate` DATETIME(6) NULL,
	`CreatedByUserID` INT NULL,
	`ModifiedByUserID` INT NULL,
	`CreatedDate` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
	`ModifiedDate` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
	PRIMARY KEY (`TransferID`),
	UNIQUE KEY `UQ_Transfer_TransferNumber` (`TransferNumber`),
	KEY `IX_OPE_MaterialTransfer_ApprovedByUserID` (`ApprovedByUserID`),
	KEY `IX_OPE_MaterialTransfer_FromSiteID` (`FromSiteID`),
	KEY `IX_OPE_MaterialTransfer_MaterialID` (`MaterialID`),
	KEY `IX_OPE_MaterialTransfer_ToSiteID` (`ToSiteID`),
	KEY `IX_OPE_MaterialTransfer_TransferDate` (`TransferDate`),
	CONSTRAINT `chk_transfer_quantity` CHECK ((`Quantity` > 0)),
	CONSTRAINT `fk_transfer_approved_by` FOREIGN KEY (`ApprovedByUserID`) REFERENCES `SEC_User` (`UserID`) ON UPDATE CASCADE ON DELETE SET NULL,
	CONSTRAINT `fk_transfer_from_site` FOREIGN KEY (`FromSiteID`) REFERENCES `MST_ConstructionSite` (`SiteID`),
	CONSTRAINT `fk_transfer_material` FOREIGN KEY (`MaterialID`) REFERENCES `MST_Material` (`MaterialID`) ON UPDATE CASCADE,
	CONSTRAINT `fk_transfer_to_site` FOREIGN KEY (`ToSiteID`) REFERENCES `MST_ConstructionSite` (`SiteID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =============================================
-- Table: OPE_VendorPayment
-- =============================================
CREATE TABLE IF NOT EXISTS `OPE_VendorPayment` (
	`PaymentID` INT NOT NULL AUTO_INCREMENT,
	`PaymentNumber` VARCHAR(50) NOT NULL,
	`PaymentDate` DATE NOT NULL,
	`VendorID` INT NOT NULL,
	`Amount` DECIMAL(18,2) NOT NULL,
	`PaymentMode` VARCHAR(20) NOT NULL,
	`ReferenceNumber` VARCHAR(50) NULL,
	`BankName` VARCHAR(100) NULL,
	`BranchName` VARCHAR(100) NULL,
	`AccountNumber` VARCHAR(20) NULL,
	`Remarks` TEXT NULL,
	`IsApproved` TINYINT(1) NULL DEFAULT 0,
	`ApprovedByUserID` INT NULL,
	`ApprovedDate` DATETIME(6) NULL,
	`CreatedByUserID` INT NULL,
	`ModifiedByUserID` INT NULL,
	`CreatedDate` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
	`ModifiedDate` DATETIME(6) NULL DEFAULT CURRENT_TIMESTAMP(6),
	PRIMARY KEY (`PaymentID`),
	UNIQUE KEY `UQ_Payment_PaymentNumber` (`PaymentNumber`),
	KEY `IX_OPE_VendorPayment_ApprovedByUserID` (`ApprovedByUserID`),
	KEY `IX_OPE_VendorPayment_PaymentDate` (`PaymentDate`),
	KEY `IX_OPE_VendorPayment_PaymentMode` (`PaymentMode`),
	KEY `IX_OPE_VendorPayment_VendorID` (`VendorID`),
	CONSTRAINT `chk_payment_amount` CHECK ((`Amount` > 0)),
	CONSTRAINT `chk_payment_mode` CHECK ((`PaymentMode` IN ('UPI', 'RTGS', 'NEFT', 'Cheque', 'Cash'))),
	CONSTRAINT `fk_payment_approved_by` FOREIGN KEY (`ApprovedByUserID`) REFERENCES `SEC_User` (`UserID`) ON UPDATE CASCADE ON DELETE SET NULL,
	CONSTRAINT `fk_payment_vendor` FOREIGN KEY (`VendorID`) REFERENCES `MST_Vendor` (`VendorID`) ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- =============================================
-- Triggers (ModifiedDate maintenance)
-- =============================================
DROP TRIGGER IF EXISTS `TRG_MST_ConstructionSite_ModifiedDate`;
CREATE TRIGGER `TRG_MST_ConstructionSite_ModifiedDate` BEFORE UPDATE ON `MST_ConstructionSite` FOR EACH ROW
BEGIN
    IF NEW.`ModifiedDate` = OLD.`ModifiedDate` THEN
        SET NEW.`ModifiedDate` = NOW(6);
    END IF;
END;

DROP TRIGGER IF EXISTS `TRG_MST_Material_ModifiedDate`;
CREATE TRIGGER `TRG_MST_Material_ModifiedDate` BEFORE UPDATE ON `MST_Material` FOR EACH ROW
BEGIN
    IF NEW.`ModifiedDate` = OLD.`ModifiedDate` THEN
        SET NEW.`ModifiedDate` = NOW(6);
    END IF;
END;

DROP TRIGGER IF EXISTS `TRG_MST_Unit_ModifiedDate`;
CREATE TRIGGER `TRG_MST_Unit_ModifiedDate` BEFORE UPDATE ON `MST_Unit` FOR EACH ROW
BEGIN
    IF NEW.`ModifiedDate` = OLD.`ModifiedDate` THEN
        SET NEW.`ModifiedDate` = NOW(6);
    END IF;
END;

DROP TRIGGER IF EXISTS `TRG_MST_UserWiseConstructionSite_ModifiedDate`;
CREATE TRIGGER `TRG_MST_UserWiseConstructionSite_ModifiedDate` BEFORE UPDATE ON `MST_UserWiseConstructionSite` FOR EACH ROW
BEGIN
    IF NEW.`ModifiedDate` = OLD.`ModifiedDate` THEN
        SET NEW.`ModifiedDate` = NOW(6);
    END IF;
END;

DROP TRIGGER IF EXISTS `TRG_MST_Vendor_ModifiedDate`;
CREATE TRIGGER `TRG_MST_Vendor_ModifiedDate` BEFORE UPDATE ON `MST_Vendor` FOR EACH ROW
BEGIN
    IF NEW.`ModifiedDate` = OLD.`ModifiedDate` THEN
        SET NEW.`ModifiedDate` = NOW(6);
    END IF;
END;

DROP TRIGGER IF EXISTS `TRG_MST_WorkTypes_ModifiedDate`;
CREATE TRIGGER `TRG_MST_WorkTypes_ModifiedDate` BEFORE UPDATE ON `MST_WorkTypes` FOR EACH ROW
BEGIN
    IF NEW.`ModifiedDate` = OLD.`ModifiedDate` THEN
        SET NEW.`ModifiedDate` = NOW(6);
    END IF;
END;

DROP TRIGGER IF EXISTS `TRG_OPE_MaterialConsumption_ModifiedDate`;
CREATE TRIGGER `TRG_OPE_MaterialConsumption_ModifiedDate` BEFORE UPDATE ON `OPE_MaterialConsumption` FOR EACH ROW
BEGIN
    IF NEW.`ModifiedDate` = OLD.`ModifiedDate` THEN
        SET NEW.`ModifiedDate` = NOW(6);
    END IF;
END;

DROP TRIGGER IF EXISTS `TRG_OPE_MaterialReceipt_ModifiedDate`;
CREATE TRIGGER `TRG_OPE_MaterialReceipt_ModifiedDate` BEFORE UPDATE ON `OPE_MaterialReceipt` FOR EACH ROW
BEGIN
    IF NEW.`ModifiedDate` = OLD.`ModifiedDate` THEN
        SET NEW.`ModifiedDate` = NOW(6);
    END IF;
END;

DROP TRIGGER IF EXISTS `TRG_OPE_MaterialTransfer_ModifiedDate`;
CREATE TRIGGER `TRG_OPE_MaterialTransfer_ModifiedDate` BEFORE UPDATE ON `OPE_MaterialTransfer` FOR EACH ROW
BEGIN
    IF NEW.`ModifiedDate` = OLD.`ModifiedDate` THEN
        SET NEW.`ModifiedDate` = NOW(6);
    END IF;
END;

DROP TRIGGER IF EXISTS `TRG_OPE_VendorPayment_ModifiedDate`;
CREATE TRIGGER `TRG_OPE_VendorPayment_ModifiedDate` BEFORE UPDATE ON `OPE_VendorPayment` FOR EACH ROW
BEGIN
    IF NEW.`ModifiedDate` = OLD.`ModifiedDate` THEN
        SET NEW.`ModifiedDate` = NOW(6);
    END IF;
END;

DROP TRIGGER IF EXISTS `TRG_SEC_User_ModifiedDate`;
CREATE TRIGGER `TRG_SEC_User_ModifiedDate` BEFORE UPDATE ON `SEC_User` FOR EACH ROW
BEGIN
    IF NEW.`ModifiedDate` = OLD.`ModifiedDate` THEN
        SET NEW.`ModifiedDate` = NOW(6);
    END IF;
END;
