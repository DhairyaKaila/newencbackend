DROP PROCEDURE IF EXISTS `SP_MST_Material_Update`;
CREATE PROCEDURE `SP_MST_Material_Update`(
    p_MaterialID INT,
    p_UserID INT,
    p_MaterialName VARCHAR(200),
    p_Remark TEXT,
    p_Category VARCHAR(100),
    p_IsActive TINYINT
)
BEGIN
    IF NOT EXISTS (SELECT 1 FROM `SEC_User` WHERE `UserID` = p_UserID AND `IsActive` = 1) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50001|Invalid or inactive user.';
    END IF;
    IF NULLIF(TRIM(p_MaterialName), '') IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50002|Material name is required.';
    END IF;
    IF p_IsActive IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50003|Active status is required.';
    END IF;
    UPDATE `MST_Material`
    SET `MaterialName` = TRIM(p_MaterialName), `Description` = p_Remark, `Category` = p_Category,
        `IsActive` = p_IsActive, `ModifiedByUserID` = p_UserID, `ModifiedDate` = NOW(6)
    WHERE `MaterialID` = p_MaterialID AND `CreatedByUserID` = p_UserID;
    IF ROW_COUNT() = 0 THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50004|Material not found or access denied.';
    END IF;
    SELECT p_MaterialID AS `MaterialID`, 'Material updated successfully.' AS `Message`, 1 AS `Success`;
END;
