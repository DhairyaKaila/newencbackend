DROP PROCEDURE IF EXISTS `SP_MST_Material_Delete`;
CREATE PROCEDURE `SP_MST_Material_Delete`(
    p_MaterialID INT,
    p_UserID INT
)
BEGIN
    IF NOT EXISTS (SELECT 1 FROM `SEC_User` WHERE `UserID` = p_UserID AND `IsActive` = 1) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50001|Invalid or inactive user.';
    END IF;

    IF NOT EXISTS (SELECT 1 FROM `MST_Material` WHERE `MaterialID` = p_MaterialID AND `CreatedByUserID` = p_UserID) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50004|Material not found or access denied.';
    END IF;

    IF EXISTS (SELECT 1 FROM `OPE_MaterialReceipt` WHERE `MaterialID` = p_MaterialID) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50005|Material is already in use and cannot be deleted.';
    END IF;

    START TRANSACTION;

    DELETE FROM `OPE_MaterialReceipt` WHERE `MaterialID` = p_MaterialID;
    DELETE FROM `OPE_MaterialConsumption` WHERE `MaterialID` = p_MaterialID;
    DELETE FROM `OPE_ICJ` WHERE `MaterialID` = p_MaterialID;
    DELETE FROM `OPE_MaterialTransfer` WHERE `MaterialID` = p_MaterialID;

    DELETE FROM `MST_Material` WHERE `MaterialID` = p_MaterialID AND `CreatedByUserID` = p_UserID;
    IF ROW_COUNT() = 0 THEN
        ROLLBACK;
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50004|Material not found or access denied.';
    END IF;

    COMMIT;
    SELECT p_MaterialID AS `MaterialID`, 'Material deleted successfully.' AS `Message`, 1 AS `Success`;
END;
