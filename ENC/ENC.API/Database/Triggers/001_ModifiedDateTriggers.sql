-- ModifiedDate maintenance triggers (MySQL 8.4, idempotent)
-- Deployed independently of baseline schema so existing databases get them too.

DROP TRIGGER IF EXISTS `TRG_MST_ConstructionSite_ModifiedDate`;
CREATE TRIGGER `TRG_MST_ConstructionSite_ModifiedDate` BEFORE UPDATE ON `MST_ConstructionSite` FOR EACH ROW
BEGIN
    IF NEW.`ModifiedDate` = OLD.`ModifiedDate` THEN
        SET NEW.`ModifiedDate` = NOW(6);
    END IF;
END;

DROP TRIGGER IF EXISTS `TRG_MST_Material_ModifiedDate`;
CREATE TRIGGER `TRG_MST_Material_ModifiedDate` BEFORE UPDATE ON `MST_Material` FOR EACH ROW
BEGIN
    IF NEW.`ModifiedDate` = OLD.`ModifiedDate` THEN
        SET NEW.`ModifiedDate` = NOW(6);
    END IF;
END;

DROP TRIGGER IF EXISTS `TRG_MST_Unit_ModifiedDate`;
CREATE TRIGGER `TRG_MST_Unit_ModifiedDate` BEFORE UPDATE ON `MST_Unit` FOR EACH ROW
BEGIN
    IF NEW.`ModifiedDate` = OLD.`ModifiedDate` THEN
        SET NEW.`ModifiedDate` = NOW(6);
    END IF;
END;

DROP TRIGGER IF EXISTS `TRG_MST_UserWiseConstructionSite_ModifiedDate`;
CREATE TRIGGER `TRG_MST_UserWiseConstructionSite_ModifiedDate` BEFORE UPDATE ON `MST_UserWiseConstructionSite` FOR EACH ROW
BEGIN
    IF NEW.`ModifiedDate` = OLD.`ModifiedDate` THEN
        SET NEW.`ModifiedDate` = NOW(6);
    END IF;
END;

DROP TRIGGER IF EXISTS `TRG_MST_Vendor_ModifiedDate`;
CREATE TRIGGER `TRG_MST_Vendor_ModifiedDate` BEFORE UPDATE ON `MST_Vendor` FOR EACH ROW
BEGIN
    IF NEW.`ModifiedDate` = OLD.`ModifiedDate` THEN
        SET NEW.`ModifiedDate` = NOW(6);
    END IF;
END;

DROP TRIGGER IF EXISTS `TRG_MST_WorkTypes_ModifiedDate`;
CREATE TRIGGER `TRG_MST_WorkTypes_ModifiedDate` BEFORE UPDATE ON `MST_WorkTypes` FOR EACH ROW
BEGIN
    IF NEW.`ModifiedDate` = OLD.`ModifiedDate` THEN
        SET NEW.`ModifiedDate` = NOW(6);
    END IF;
END;

DROP TRIGGER IF EXISTS `TRG_OPE_MaterialConsumption_ModifiedDate`;
CREATE TRIGGER `TRG_OPE_MaterialConsumption_ModifiedDate` BEFORE UPDATE ON `OPE_MaterialConsumption` FOR EACH ROW
BEGIN
    IF NEW.`ModifiedDate` = OLD.`ModifiedDate` THEN
        SET NEW.`ModifiedDate` = NOW(6);
    END IF;
END;

DROP TRIGGER IF EXISTS `TRG_OPE_MaterialReceipt_ModifiedDate`;
CREATE TRIGGER `TRG_OPE_MaterialReceipt_ModifiedDate` BEFORE UPDATE ON `OPE_MaterialReceipt` FOR EACH ROW
BEGIN
    IF NEW.`ModifiedDate` = OLD.`ModifiedDate` THEN
        SET NEW.`ModifiedDate` = NOW(6);
    END IF;
END;

DROP TRIGGER IF EXISTS `TRG_OPE_MaterialTransfer_ModifiedDate`;
CREATE TRIGGER `TRG_OPE_MaterialTransfer_ModifiedDate` BEFORE UPDATE ON `OPE_MaterialTransfer` FOR EACH ROW
BEGIN
    IF NEW.`ModifiedDate` = OLD.`ModifiedDate` THEN
        SET NEW.`ModifiedDate` = NOW(6);
    END IF;
END;

DROP TRIGGER IF EXISTS `TRG_OPE_VendorPayment_ModifiedDate`;
CREATE TRIGGER `TRG_OPE_VendorPayment_ModifiedDate` BEFORE UPDATE ON `OPE_VendorPayment` FOR EACH ROW
BEGIN
    IF NEW.`ModifiedDate` = OLD.`ModifiedDate` THEN
        SET NEW.`ModifiedDate` = NOW(6);
    END IF;
END;

DROP TRIGGER IF EXISTS `TRG_SEC_User_ModifiedDate`;
CREATE TRIGGER `TRG_SEC_User_ModifiedDate` BEFORE UPDATE ON `SEC_User` FOR EACH ROW
BEGIN
    IF NEW.`ModifiedDate` = OLD.`ModifiedDate` THEN
        SET NEW.`ModifiedDate` = NOW(6);
    END IF;
END;
