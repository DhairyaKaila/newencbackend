DROP PROCEDURE IF EXISTS `SP_SEC_User_Login`;
CREATE PROCEDURE `SP_SEC_User_Login`(
    p_LoginIdentifier VARCHAR(100)
)
BEGIN
    SELECT
        `UserID`,
        `Username`,
        `PasswordHash`,
        `FullName`,
        `Email`,
        `Mobile`,
        `Role`,
        `IsActive`,
        `CreatedDate`
    FROM `SEC_User`
    WHERE
        (
            `Username` = p_LoginIdentifier
            OR `Email` = p_LoginIdentifier
            OR `Mobile` = p_LoginIdentifier
        )
        AND `IsActive` = 1;
END;
