DROP PROCEDURE IF EXISTS `SP_OPE_MaterialReceipt_SelectByIds`;
CREATE PROCEDURE `SP_OPE_MaterialReceipt_SelectByIds`(
    p_UserID INT,
    p_ReceiptIDs VARCHAR(4000)
)
BEGIN
    IF NOT EXISTS (SELECT 1 FROM `SEC_User` WHERE `UserID` = p_UserID AND `IsActive` = 1 AND `Role` = 'Admin') THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50001|Invalid or inactive admin.';
    END IF;
    SELECT R.`ReceiptID`, R.`SiteID`, S.`SiteName`,
           R.`VendorID`, V.`VendorName`, R.`MaterialID`, M.`MaterialName`, R.`Quantity`,
           R.`UnitID`, U.`UnitName`, U.`UnitSymbol`, R.`Rate`, R.`GST`, R.`Amount`,
           R.`InvoiceNumber`, R.`InvoiceDate`,
           R.`VehicleNumber`, R.`ReceivedByPerson`, R.`ChallanNumber`, R.`ChallanDate`,
           R.`ChallanPhoto`, R.`Remarks`, R.`IsApproved`, R.`ApprovedByUserID`,
           R.`ApprovedDate`, R.`CreatedByUserID`,
           R.`ModifiedByUserID`, R.`CreatedDate`, R.`ModifiedDate`
    FROM `OPE_MaterialReceipt` R
    INNER JOIN `MST_ConstructionSite` S ON R.`SiteID` = S.`SiteID`
    INNER JOIN `MST_Vendor` V ON R.`VendorID` = V.`VendorID`
    INNER JOIN `MST_Material` M ON R.`MaterialID` = M.`MaterialID`
    INNER JOIN `MST_Unit` U ON R.`UnitID` = U.`UnitID`
    WHERE R.`CreatedByUserID` = p_UserID
      AND S.`CreatedByUserID` = p_UserID
      AND FIND_IN_SET(CAST(R.`ReceiptID` AS CHAR) COLLATE utf8mb4_unicode_ci, p_ReceiptIDs COLLATE utf8mb4_unicode_ci) > 0
    ORDER BY R.`CreatedDate` DESC, R.`ReceiptID` DESC;
END;
