DROP PROCEDURE IF EXISTS `SP_MST_Vendor_Delete`;
CREATE PROCEDURE `SP_MST_Vendor_Delete`(
    p_VendorID INT,
    p_UserID INT
)
BEGIN
    IF NOT EXISTS (SELECT 1 FROM `SEC_User` WHERE `UserID` = p_UserID AND `IsActive` = 1) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50001|Invalid or inactive user.';
    END IF;

    IF NOT EXISTS (SELECT 1 FROM `MST_Vendor` WHERE `VendorID` = p_VendorID AND `CreatedByUserID` = p_UserID) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50024|Vendor not found or access denied.';
    END IF;

    IF EXISTS (SELECT 1 FROM `OPE_MaterialReceipt` WHERE `VendorID` = p_VendorID) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50026|Vendor is in use and cannot be deleted.';
    END IF;

    START TRANSACTION;

    DELETE FROM `OPE_MaterialReceipt` WHERE `VendorID` = p_VendorID;
    DELETE FROM `OPE_VendorPayment` WHERE `VendorID` = p_VendorID;

    DELETE FROM `MST_Vendor` WHERE `VendorID` = p_VendorID AND `CreatedByUserID` = p_UserID;
    IF ROW_COUNT() = 0 THEN
        ROLLBACK;
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50024|Vendor not found or access denied.';
    END IF;

    COMMIT;
    SELECT p_VendorID AS `VendorID`, 'Vendor deleted successfully.' AS `Message`, 1 AS `Success`;
END;
