DROP PROCEDURE IF EXISTS `SP_analysis_vendorwise`;
CREATE PROCEDURE `SP_analysis_vendorwise`(
    p_UserID INT,
    p_SiteID INT,
    p_VendorID INT,
    p_StartDate DATE,
    p_EndDate DATE,
    p_MaterialID INT
)
BEGIN
    IF NOT EXISTS (SELECT 1 FROM `SEC_User` WHERE `UserID` = p_UserID AND `IsActive` = 1 AND `Role` = 'Admin') THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50001|Invalid or inactive admin.';
    END IF;
    IF NOT EXISTS (SELECT 1 FROM `MST_ConstructionSite` WHERE `SiteID` = p_SiteID AND `CreatedByUserID` = p_UserID) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50002|Invalid site or access denied.';
    END IF;
    IF NOT EXISTS (SELECT 1 FROM `MST_Vendor` WHERE `VendorID` = p_VendorID) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50016|Vendor not found.';
    END IF;

    SELECT V.`VendorID`, V.`VendorName`
    FROM `MST_Vendor` V
    WHERE V.`VendorID` = p_VendorID;

    SELECT R.`MaterialID`,
           M.`MaterialName`,
           R.`UnitID`,
           U.`UnitName`,
           U.`UnitSymbol`,
           COUNT(*) AS `ReceiptCount`,
           IFNULL(SUM(R.`Quantity`), 0) AS `TotalQuantity`,
           IFNULL(SUM(R.`Amount`), 0) AS `TotalAmount`
    FROM `OPE_MaterialReceipt` R
    INNER JOIN `MST_Material` M ON R.`MaterialID` = M.`MaterialID`
    INNER JOIN `MST_Unit` U ON R.`UnitID` = U.`UnitID`
    WHERE R.`SiteID` = p_SiteID
      AND R.`VendorID` = p_VendorID
      AND (p_MaterialID IS NULL OR R.`MaterialID` = p_MaterialID)
      AND (p_StartDate IS NULL OR R.`ChallanDate` IS NULL OR R.`ChallanDate` >= p_StartDate)
      AND (p_EndDate IS NULL OR R.`ChallanDate` IS NULL OR R.`ChallanDate` <= p_EndDate)
    GROUP BY R.`MaterialID`, M.`MaterialName`, R.`UnitID`, U.`UnitName`, U.`UnitSymbol`
    ORDER BY `TotalAmount` DESC, M.`MaterialName`, U.`UnitName`;

    SELECT R.`ReceiptID`,
           R.`MaterialID`,
           R.`UnitID`
    FROM `OPE_MaterialReceipt` R
    WHERE R.`SiteID` = p_SiteID
      AND R.`VendorID` = p_VendorID
      AND (p_MaterialID IS NULL OR R.`MaterialID` = p_MaterialID)
      AND (p_StartDate IS NULL OR R.`ChallanDate` IS NULL OR R.`ChallanDate` >= p_StartDate)
      AND (p_EndDate IS NULL OR R.`ChallanDate` IS NULL OR R.`ChallanDate` <= p_EndDate)
    ORDER BY R.`MaterialID`, R.`UnitID`, R.`ReceiptID`;
END;
