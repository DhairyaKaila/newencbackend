DROP PROCEDURE IF EXISTS `SP_MST_Material_Search_WithLimit`;
CREATE PROCEDURE `SP_MST_Material_Search_WithLimit`(
    p_UserID INT,
    p_SearchText VARCHAR(200),
    p_PageNumber INT
)
BEGIN
    DECLARE v_Offset INT DEFAULT 0;
    IF p_PageNumber IS NULL OR p_PageNumber < 1 THEN
        SET p_PageNumber = 1;
    END IF;
    SET p_SearchText = TRIM(IFNULL(p_SearchText, ''));
    SET v_Offset = (p_PageNumber - 1) * 5;

    SELECT `MaterialID`, `MaterialName`, `Description` AS `Remark`, `Category`, `IsActive`,
           `CreatedByUserID`, `ModifiedByUserID`, `CreatedDate`, `ModifiedDate`,
           COUNT(*) OVER() AS `TotalCount`
    FROM `MST_Material`
    WHERE `CreatedByUserID` = p_UserID
      AND (p_SearchText = '' OR LOCATE(p_SearchText, `MaterialName`) > 0)
    ORDER BY `CreatedDate` DESC, `MaterialID` DESC
    LIMIT v_Offset, 5;
END;
