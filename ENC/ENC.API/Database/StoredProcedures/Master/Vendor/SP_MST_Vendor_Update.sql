DROP PROCEDURE IF EXISTS `SP_MST_Vendor_Update`;
CREATE PROCEDURE `SP_MST_Vendor_Update`(
    p_VendorID INT,
    p_UserID INT,
    p_VendorName VARCHAR(200),
    p_ContactPerson VARCHAR(100),
    p_ContactNumber VARCHAR(20),
    p_Email VARCHAR(100),
    p_Address TEXT,
    p_City VARCHAR(100),
    p_State VARCHAR(100),
    p_Pincode VARCHAR(10),
    p_GSTNumber VARCHAR(15),
    p_PANNumber VARCHAR(20),
    p_IsActive TINYINT,
    p_Remarks VARCHAR(4000)
)
BEGIN
    IF NOT EXISTS (SELECT 1 FROM `SEC_User` WHERE `UserID` = p_UserID AND `IsActive` = 1) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50001|Invalid or inactive user.';
    END IF;
    IF NULLIF(TRIM(p_VendorName), '') IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50010|VendorName is required.';
    END IF;
    IF NULLIF(TRIM(p_ContactPerson), '') IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50011|ContactPerson is required.';
    END IF;
    IF NULLIF(TRIM(p_ContactNumber), '') IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50012|ContactNumber is required.';
    END IF;
    IF NULLIF(TRIM(p_Email), '') IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50013|Email is required.';
    END IF;
    IF NULLIF(TRIM(p_Address), '') IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50014|Address is required.';
    END IF;
    IF NULLIF(TRIM(p_City), '') IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50015|City is required.';
    END IF;
    IF NULLIF(TRIM(p_State), '') IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50016|State is required.';
    END IF;
    IF NULLIF(TRIM(p_Pincode), '') IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50017|Pincode is required.';
    END IF;
    IF NULLIF(TRIM(p_GSTNumber), '') IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50018|GSTNumber is required.';
    END IF;
    IF NULLIF(TRIM(p_PANNumber), '') IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50019|PANNumber is required.';
    END IF;
    IF p_IsActive IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50020|Active status is required.';
    END IF;
    IF TRIM(p_Email) NOT LIKE '%_@_%._%' OR TRIM(p_Email) LIKE '% %' THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50021|Invalid email format.';
    END IF;
    IF CHAR_LENGTH(TRIM(p_Pincode)) <> 6 OR TRIM(p_Pincode) REGEXP '[^0-9]' THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50022|Pincode must contain six digits.';
    END IF;
    IF CHAR_LENGTH(TRIM(p_GSTNumber)) <> 15 THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50023|GST number must contain 15 characters.';
    END IF;
    IF NULLIF(TRIM(p_GSTNumber), '') IS NOT NULL
       AND EXISTS (SELECT 1 FROM `MST_Vendor` WHERE `GSTNumber` = TRIM(p_GSTNumber) AND `VendorID` <> p_VendorID) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50025|Duplicate GST number or unique value.';
    END IF;
    UPDATE `MST_Vendor`
    SET `VendorName` = TRIM(p_VendorName),
        `ContactPerson` = TRIM(p_ContactPerson),
        `ContactNumber` = TRIM(p_ContactNumber),
        `Email` = TRIM(p_Email),
        `Address` = TRIM(p_Address),
        `City` = TRIM(p_City),
        `State` = TRIM(p_State),
        `Pincode` = TRIM(p_Pincode),
        `GSTNumber` = TRIM(p_GSTNumber),
        `PANNumber` = TRIM(p_PANNumber),
        `IsActive` = p_IsActive,
        `Remarks` = p_Remarks,
        `ModifiedByUserID` = p_UserID,
        `ModifiedDate` = NOW(6)
    WHERE `VendorID` = p_VendorID AND `CreatedByUserID` = p_UserID;
    IF ROW_COUNT() = 0 THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50024|Vendor not found or access denied.';
    END IF;
    SELECT p_VendorID AS `VendorID`, 'Vendor updated successfully.' AS `Message`, 1 AS `Success`;
END;
