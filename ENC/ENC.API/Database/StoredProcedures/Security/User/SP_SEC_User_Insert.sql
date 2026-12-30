DROP PROCEDURE IF EXISTS `SP_SEC_User_Insert`;
CREATE PROCEDURE `SP_SEC_User_Insert`(
    p_Username VARCHAR(50),
    p_PasswordHash VARCHAR(255),
    p_FullName VARCHAR(100),
    p_Email VARCHAR(100),
    p_Mobile VARCHAR(20)
)
BEGIN
    IF EXISTS (
        SELECT 1 FROM `SEC_User`
        WHERE `Username` = p_Username
    ) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50001|Username already exists.';
    END IF;

    IF EXISTS (
        SELECT 1 FROM `SEC_User`
        WHERE `Email` = p_Email
    ) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50002|Email already exists.';
    END IF;

    IF EXISTS (
        SELECT 1 FROM `SEC_User`
        WHERE `Mobile` = p_Mobile
    ) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50003|Mobile number already exists.';
    END IF;

    INSERT INTO `SEC_User`
    (
        `Username`,
        `PasswordHash`,
        `FullName`,
        `Email`,
        `Mobile`,
        `Role`,
        `IsActive`,
        `CreatedDate`,
        `ModifiedDate`
    )
    VALUES
    (
        p_Username,
        p_PasswordHash,
        p_FullName,
        p_Email,
        p_Mobile,
        'Admin',
        1,
        NOW(6),
        NOW(6)
    );

    SELECT CAST(LAST_INSERT_ID() AS SIGNED) AS `UserID`, 'User registered successfully.' AS `Message`, 1 AS `Success`;
END;
