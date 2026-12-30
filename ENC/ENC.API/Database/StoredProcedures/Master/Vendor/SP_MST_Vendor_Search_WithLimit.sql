DROP PROCEDURE IF EXISTS `SP_MST_Vendor_Search_WithLimit`;
CREATE PROCEDURE `SP_MST_Vendor_Search_WithLimit`(
    p_UserID INT,
    p_SearchText VARCHAR(200),
    p_PageNumber INT
)
BEGIN
    DECLARE v_Offset INT DEFAULT 0;
    IF NOT EXISTS (SELECT 1 FROM `SEC_User` WHERE `UserID` = p_UserID AND `IsActive` = 1) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50001|Invalid or inactive user.';
    END IF;
    IF p_PageNumber IS NULL OR p_PageNumber < 1 THEN
        SET p_PageNumber = 1;
    END IF;
    SET p_SearchText = TRIM(IFNULL(p_SearchText, ''));
    SET v_Offset = (p_PageNumber - 1) * 5;

    SELECT `VendorID`, `VendorName`, `ContactPerson`, `ContactNumber`, `Email`, `Address`, `City`, `State`, `Pincode`, `GSTNumber`, `PANNumber`, `IsActive`, `CreatedByUserID`, `ModifiedByUserID`, `CreatedDate`, `ModifiedDate`, `Remarks`,
           COUNT(*) OVER() AS `TotalCount`
    FROM `MST_Vendor`
    WHERE `CreatedByUserID` = p_UserID
      AND (p_SearchText = '' OR LOCATE(p_SearchText, `VendorName`) > 0)
    ORDER BY `CreatedDate` DESC, `VendorID` DESC
    LIMIT v_Offset, 5;
END;
