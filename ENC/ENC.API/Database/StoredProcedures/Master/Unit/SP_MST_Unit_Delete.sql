DROP PROCEDURE IF EXISTS `SP_MST_Unit_Delete`;
CREATE PROCEDURE `SP_MST_Unit_Delete`(
    p_UnitID INT,
    p_UserID INT
)
BEGIN
    IF NOT EXISTS (SELECT 1 FROM `SEC_User` WHERE `UserID` = p_UserID AND `IsActive` = 1) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50001|Invalid or inactive user.';
    END IF;

    IF NOT EXISTS (SELECT 1 FROM `MST_Unit` WHERE `UnitID` = p_UnitID AND `CreatedByUserID` = p_UserID) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50005|Unit not found or access denied.';
    END IF;

    IF EXISTS (SELECT 1 FROM `OPE_MaterialReceipt` WHERE `UnitID` = p_UnitID) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50006|Unit is already in use and cannot be deleted.';
    END IF;

    START TRANSACTION;

    DELETE FROM `OPE_MaterialReceipt` WHERE `UnitID` = p_UnitID;

    DELETE FROM `MST_Unit` WHERE `UnitID` = p_UnitID AND `CreatedByUserID` = p_UserID;
    IF ROW_COUNT() = 0 THEN
        ROLLBACK;
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50005|Unit not found or access denied.';
    END IF;

    COMMIT;
    SELECT p_UnitID AS `UnitID`, 'Unit deleted successfully.' AS `Message`, 1 AS `Success`;
END;
