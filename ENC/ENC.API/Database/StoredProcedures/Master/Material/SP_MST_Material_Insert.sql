DROP PROCEDURE IF EXISTS `SP_MST_Material_Insert`;
CREATE PROCEDURE `SP_MST_Material_Insert`(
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
    INSERT INTO `MST_Material`
        (`MaterialName`, `Description`, `Category`, `IsActive`, `CreatedByUserID`, `ModifiedByUserID`, `CreatedDate`, `ModifiedDate`)
    VALUES (TRIM(p_MaterialName), p_Remark, p_Category, p_IsActive, p_UserID, p_UserID, NOW(6), NOW(6));
    SELECT CAST(LAST_INSERT_ID() AS SIGNED) AS `MaterialID`, 'Material created successfully.' AS `Message`, 1 AS `Success`;
END;
