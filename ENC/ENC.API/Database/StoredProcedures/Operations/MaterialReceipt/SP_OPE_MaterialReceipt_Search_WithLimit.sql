DROP PROCEDURE IF EXISTS `SP_OPE_MaterialReceipt_Search_WithLimit`;
CREATE PROCEDURE `SP_OPE_MaterialReceipt_Search_WithLimit`(
    p_UserID INT,
    p_SiteID INT,
    p_SearchText VARCHAR(200),
    p_PageNumber INT
)
BEGIN
    DECLARE v_Offset INT DEFAULT 0;
    IF NOT EXISTS (SELECT 1 FROM `SEC_User` WHERE `UserID` = p_UserID AND `IsActive` = 1 AND `Role` = 'Admin') THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50001|Invalid or inactive admin.';
    END IF;
    IF NOT EXISTS (SELECT 1 FROM `MST_ConstructionSite` WHERE `SiteID` = p_SiteID AND `CreatedByUserID` = p_UserID) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50002|Invalid site or access denied.';
    END IF;
    IF p_PageNumber IS NULL OR p_PageNumber < 1 THEN
        SET p_PageNumber = 1;
    END IF;
    SET p_SearchText = TRIM(IFNULL(p_SearchText, ''));
    SET v_Offset = (p_PageNumber - 1) * 5;

    SELECT R.`ReceiptID`, R.`SiteID`, S.`SiteName`,
           R.`VendorID`, V.`VendorName`, R.`MaterialID`, M.`MaterialName`, R.`Quantity`,
           R.`UnitID`, U.`UnitName`, U.`UnitSymbol`, R.`Rate`, R.`GST`, R.`Amount`,
           R.`VehicleNumber`, R.`ReceivedByPerson`, R.`ChallanNumber`, R.`ChallanDate`,
           R.`ChallanPhoto`, R.`Remarks`, R.`IsApproved`, R.`ApprovedByUserID`,
           R.`ApprovedDate`, R.`InvoiceNumber`, R.`InvoiceDate`, R.`CreatedByUserID`,
           R.`ModifiedByUserID`, R.`CreatedDate`, R.`ModifiedDate`,
           COUNT(*) OVER() AS `TotalCount`
    FROM `OPE_MaterialReceipt` R
    INNER JOIN `MST_ConstructionSite` S ON R.`SiteID` = S.`SiteID`
    INNER JOIN `MST_Vendor` V ON R.`VendorID` = V.`VendorID`
    INNER JOIN `MST_Material` M ON R.`MaterialID` = M.`MaterialID`
    INNER JOIN `MST_Unit` U ON R.`UnitID` = U.`UnitID`
    WHERE R.`SiteID` = p_SiteID AND R.`CreatedByUserID` = p_UserID AND S.`CreatedByUserID` = p_UserID
      AND (p_SearchText = '' OR LOCATE(p_SearchText, M.`MaterialName`) > 0
           OR LOCATE(p_SearchText, V.`VendorName`) > 0
           OR LOCATE(p_SearchText, R.`ChallanNumber`) > 0
           OR LOCATE(p_SearchText, R.`VehicleNumber`) > 0
           OR LOCATE(p_SearchText, R.`ReceivedByPerson`) > 0)
    ORDER BY R.`CreatedDate` DESC, R.`ReceiptID` DESC
    LIMIT v_Offset, 5;
END;
