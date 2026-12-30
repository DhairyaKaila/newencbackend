DROP PROCEDURE IF EXISTS `SP_analysis_sitevendortotal`;
CREATE PROCEDURE `SP_analysis_sitevendortotal`(
    p_UserID INT,
    p_SiteID INT,
    p_MaterialID INT,
    p_SearchText VARCHAR(200),
    p_StartDate DATE,
    p_EndDate DATE,
    p_PageNumber INT
)
BEGIN
    DECLARE v_Offset INT DEFAULT 0;
    IF NOT EXISTS (SELECT 1 FROM `SEC_User` WHERE `UserID` = p_UserID AND `IsActive` = 1 AND `Role` = 'Admin') THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50001|Invalid or inactive admin.';
    END IF;
    IF NOT EXISTS (SELECT 1 FROM `MST_ConstructionSite` WHERE `SiteID` = p_SiteID AND `CreatedByUserID` = p_UserID) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50002|Invalid site or access denied.';
    END IF;
    IF p_PageNumber IS NULL OR p_PageNumber < 1 THEN
        SET p_PageNumber = 1;
    END IF;
    SET v_Offset = (p_PageNumber - 1) * 15;

    WITH VendorTotals AS (
        SELECT V.`VendorID`,
               V.`VendorName`,
               COUNT(R.`ReceiptID`) AS `ReceiptCount`,
               IFNULL(SUM(R.`Amount`), 0) AS `TotalAmount`
        FROM `OPE_MaterialReceipt` R
        INNER JOIN `MST_Vendor` V ON R.`VendorID` = V.`VendorID`
        WHERE R.`SiteID` = p_SiteID
          AND (p_MaterialID IS NULL OR R.`MaterialID` = p_MaterialID)
          AND (p_SearchText IS NULL OR p_SearchText = '' OR V.`VendorName` LIKE CONCAT('%', p_SearchText, '%'))
          AND (p_StartDate IS NULL OR R.`ChallanDate` IS NULL OR R.`ChallanDate` >= p_StartDate)
          AND (p_EndDate IS NULL OR R.`ChallanDate` IS NULL OR R.`ChallanDate` <= p_EndDate)
        GROUP BY V.`VendorID`, V.`VendorName`
    )
    SELECT `VendorID`,
           `VendorName`,
           `ReceiptCount`,
           `TotalAmount`,
           COUNT(*) OVER () AS `TotalCount`
    FROM VendorTotals
    ORDER BY `TotalAmount` DESC, `VendorName`
    LIMIT v_Offset, 15;

    SELECT IFNULL(SUM(T.`TotalAmount`), 0) AS `VendorTotalAmount`
    FROM (
        SELECT IFNULL(SUM(R.`Amount`), 0) AS `TotalAmount`
        FROM `OPE_MaterialReceipt` R
        INNER JOIN `MST_Vendor` V ON R.`VendorID` = V.`VendorID`
        WHERE R.`SiteID` = p_SiteID
          AND (p_MaterialID IS NULL OR R.`MaterialID` = p_MaterialID)
          AND (p_SearchText IS NULL OR p_SearchText = '' OR V.`VendorName` LIKE CONCAT('%', p_SearchText, '%'))
          AND (p_StartDate IS NULL OR R.`ChallanDate` IS NULL OR R.`ChallanDate` >= p_StartDate)
          AND (p_EndDate IS NULL OR R.`ChallanDate` IS NULL OR R.`ChallanDate` <= p_EndDate)
        GROUP BY V.`VendorID`, V.`VendorName`
    ) AS T;
END;
