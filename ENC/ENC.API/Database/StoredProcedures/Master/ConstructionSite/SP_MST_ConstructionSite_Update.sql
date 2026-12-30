DROP PROCEDURE IF EXISTS `SP_MST_ConstructionSite_Update`;
CREATE PROCEDURE `SP_MST_ConstructionSite_Update`(
    p_SiteID INT,
    p_UserID INT,
    p_SiteName VARCHAR(200),
    p_Address TEXT,
    p_City VARCHAR(100),
    p_State VARCHAR(100),
    p_Pincode VARCHAR(10),
    p_ContactPerson VARCHAR(100),
    p_ContactNumber VARCHAR(20),
    p_IsActive TINYINT,
    p_Remarks VARCHAR(4000)
)
BEGIN
    IF NOT EXISTS (SELECT 1 FROM `SEC_User` WHERE `UserID` = p_UserID AND `IsActive` = 1) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50001|Invalid or inactive user.';
    END IF;
    IF NULLIF(TRIM(p_SiteName), '') IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50002|SiteName is required.';
    END IF;
    IF NULLIF(TRIM(p_Address), '') IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50003|Address is required.';
    END IF;
    IF NULLIF(TRIM(p_City), '') IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50004|City is required.';
    END IF;
    IF NULLIF(TRIM(p_State), '') IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50005|State is required.';
    END IF;
    IF NULLIF(TRIM(p_Pincode), '') IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50006|Pincode is required.';
    END IF;
    IF NULLIF(TRIM(p_ContactPerson), '') IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50007|ContactPerson is required.';
    END IF;
    IF NULLIF(TRIM(p_ContactNumber), '') IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50008|ContactNumber is required.';
    END IF;
    IF CHAR_LENGTH(TRIM(p_Pincode)) NOT BETWEEN 1 AND 10 OR TRIM(p_Pincode) REGEXP '[^0-9]' THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50012|Pincode must contain 1 to 10 digits.';
    END IF;
    IF p_IsActive IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50009|Active status is required.';
    END IF;
    UPDATE `MST_ConstructionSite`
    SET `SiteName` = TRIM(p_SiteName),
        `Address` = TRIM(p_Address),
        `City` = TRIM(p_City),
        `State` = TRIM(p_State),
        `Pincode` = TRIM(p_Pincode),
        `ContactPerson` = TRIM(p_ContactPerson),
        `ContactNumber` = TRIM(p_ContactNumber),
        `IsActive` = p_IsActive, `Remarks` = p_Remarks, `ModifiedByUserID` = p_UserID, `ModifiedDate` = NOW(6)
    WHERE `SiteID` = p_SiteID AND `CreatedByUserID` = p_UserID;
    IF ROW_COUNT() = 0 THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50010|Site not found or access denied.';
    END IF;
    SELECT p_SiteID AS `SiteID`, 'Site updated successfully.' AS `Message`, 1 AS `Success`;
END;
