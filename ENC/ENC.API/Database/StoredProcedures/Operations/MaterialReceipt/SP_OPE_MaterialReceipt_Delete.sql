DROP PROCEDURE IF EXISTS `SP_OPE_MaterialReceipt_Delete`;
CREATE PROCEDURE `SP_OPE_MaterialReceipt_Delete`(
    p_ReceiptID INT,
    p_UserID INT,
    p_SiteID INT
)
BEGIN
    IF NOT EXISTS (SELECT 1 FROM `SEC_User` WHERE `UserID` = p_UserID AND `IsActive` = 1 AND `Role` = 'Admin') THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50001|Invalid or inactive admin.';
    END IF;
    IF NOT EXISTS (SELECT 1 FROM `MST_ConstructionSite` WHERE `SiteID` = p_SiteID AND `CreatedByUserID` = p_UserID) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50002|Invalid site or access denied.';
    END IF;
    DELETE FROM `OPE_MaterialReceipt` WHERE `ReceiptID` = p_ReceiptID AND `SiteID` = p_SiteID AND `CreatedByUserID` = p_UserID;
    IF ROW_COUNT() = 0 THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50014|Receipt not found or access denied.';
    END IF;
    SELECT p_ReceiptID AS `ReceiptID`, 'Material receipt deleted successfully.' AS `Message`, 1 AS `Success`;
END;
