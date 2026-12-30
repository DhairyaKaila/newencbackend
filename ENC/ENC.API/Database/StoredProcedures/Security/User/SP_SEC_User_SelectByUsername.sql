DROP PROCEDURE IF EXISTS `SP_SEC_User_SelectByUsername`;
CREATE PROCEDURE `SP_SEC_User_SelectByUsername`(
    p_Username VARCHAR(50)
)
BEGIN
    SELECT
        `UserID`,
        `Username`,
        `FullName`,
        `Email`,
        `Mobile`,
        `Role`,
        `IsActive`,
        `CreatedDate`,
        `ModifiedDate`
    FROM `SEC_User`
    WHERE `Username` = p_Username
        AND `IsActive` = 1;
END;
