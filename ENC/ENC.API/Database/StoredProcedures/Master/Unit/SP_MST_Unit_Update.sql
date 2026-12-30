DROP PROCEDURE IF EXISTS `SP_MST_Unit_Update`;
CREATE PROCEDURE `SP_MST_Unit_Update`(
    p_UnitID INT,
    p_UserID INT,
    p_UnitName VARCHAR(50),
    p_UnitSymbol VARCHAR(10),
    p_Description VARCHAR(200),
    p_IsActive TINYINT
)
BEGIN
    IF NOT EXISTS (SELECT 1 FROM `SEC_User` WHERE `UserID` = p_UserID AND `IsActive` = 1) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50001|Invalid or inactive user.';
    END IF;
    IF NULLIF(TRIM(p_UnitName), '') IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50002|Unit name is required.';
    END IF;
    IF NULLIF(TRIM(p_UnitSymbol), '') IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50003|Unit symbol is required.';
    END IF;
    IF p_IsActive IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50004|Active status is required.';
    END IF;
    UPDATE `MST_Unit`
    SET `UnitName` = TRIM(p_UnitName), `UnitSymbol` = TRIM(p_UnitSymbol), `Description` = p_Description,
        `IsActive` = p_IsActive, `ModifiedByUserID` = p_UserID, `ModifiedDate` = NOW(6)
    WHERE `UnitID` = p_UnitID AND `CreatedByUserID` = p_UserID;
    IF ROW_COUNT() = 0 THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50005|Unit not found or access denied.';
    END IF;
    SELECT p_UnitID AS `UnitID`, 'Unit updated successfully.' AS `Message`, 1 AS `Success`;
END;
