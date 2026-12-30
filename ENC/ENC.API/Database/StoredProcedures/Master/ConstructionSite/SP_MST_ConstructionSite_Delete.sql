DROP PROCEDURE IF EXISTS `SP_MST_ConstructionSite_Delete`;
CREATE PROCEDURE `SP_MST_ConstructionSite_Delete`(
    p_SiteID INT,
    p_UserID INT
)
BEGIN
    IF NOT EXISTS (SELECT 1 FROM `SEC_User` WHERE `UserID` = p_UserID AND `IsActive` = 1) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50001|Invalid or inactive user.';
    END IF;

    IF NOT EXISTS (SELECT 1 FROM `MST_ConstructionSite` WHERE `SiteID` = p_SiteID AND `CreatedByUserID` = p_UserID) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50010|Site not found or access denied.';
    END IF;

    START TRANSACTION;

    DELETE FROM `OPE_MaterialReceipt` WHERE `SiteID` = p_SiteID;
    DELETE FROM `OPE_MaterialConsumption` WHERE `SiteID` = p_SiteID;
    DELETE FROM `OPE_MaterialTransfer` WHERE `FromSiteID` = p_SiteID OR `ToSiteID` = p_SiteID;
    DELETE FROM `OPE_ICJ` WHERE `SiteID` = p_SiteID;

    DELETE FROM `MST_ConstructionSite` WHERE `SiteID` = p_SiteID AND `CreatedByUserID` = p_UserID;
    IF ROW_COUNT() = 0 THEN
        ROLLBACK;
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = '50010|Site not found or access denied.';
    END IF;

    COMMIT;
    SELECT p_SiteID AS `SiteID`, 'Site deleted successfully.' AS `Message`, 1 AS `Success`;
END;
