DROP PROCEDURE IF EXISTS `SP_MST_Unit_Insert`;
CREATE PROCEDURE `SP_MST_Unit_Insert`(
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
    INSERT INTO `MST_Unit`
        (`UnitName`, `UnitSymbol`, `Description`, `IsActive`, `CreatedByUserID`, `ModifiedByUserID`, `CreatedDate`, `ModifiedDate`)
    VALUES (TRIM(p_UnitName), TRIM(p_UnitSymbol), p_Description, p_IsActive, p_UserID, p_UserID, NOW(6), NOW(6));
    SELECT CAST(LAST_INSERT_ID() AS SIGNED) AS `UnitID`, 'Unit created successfully.' AS `Message`, 1 AS `Success`;
END;
