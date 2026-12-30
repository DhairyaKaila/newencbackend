DROP PROCEDURE IF EXISTS `SP_analysis_sitetotal`;
CREATE PROCEDURE `SP_analysis_sitetotal`(
    p_UserID INT,
    p_SiteID INT
)
BEGIN
    IF NOT EXISTS (SELECT 1 FROM `SEC_User` WHERE `UserID` = p_UserID AND `IsActive` = 1 AND `Role` = 'Admin') THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50001|Invalid or inactive admin.';
    END IF;
    IF NOT EXISTS (SELECT 1 FROM `MST_ConstructionSite` WHERE `SiteID` = p_SiteID AND `CreatedByUserID` = p_UserID) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50002|Invalid site or access denied.';
    END IF;

    SELECT S.`SiteID`,
           S.`SiteName`,
           COUNT(R.`ReceiptID`) AS `TotalReceipts`,
           SUM(CASE WHEN R.`ReceiptID` IS NOT NULL AND IFNULL(R.`IsApproved`, 0) = 1 THEN 1 ELSE 0 END) AS `ApprovedReceipts`,
           SUM(CASE WHEN R.`ReceiptID` IS NOT NULL AND IFNULL(R.`IsApproved`, 0) = 0 THEN 1 ELSE 0 END) AS `PendingReceipts`,
           IFNULL(SUM(R.`Quantity`), 0) AS `TotalQuantity`,
           IFNULL(SUM(R.`Amount`), 0) AS `TotalAmount`
    FROM `MST_ConstructionSite` S
    LEFT JOIN `OPE_MaterialReceipt` R ON R.`SiteID` = S.`SiteID`
    WHERE S.`SiteID` = p_SiteID
    GROUP BY S.`SiteID`, S.`SiteName`;
END;
