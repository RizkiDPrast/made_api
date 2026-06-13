CREATE TABLE `Category` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Name` text NULL,
    `Description` text NULL,
    PRIMARY KEY (`Id`)
);

CREATE TABLE `ClientDeposit` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Name` text NULL,
    `CustomerData` text NULL,
    `Balance` decimal(18, 2) NOT NULL,
    `LastNote` text NULL,
    PRIMARY KEY (`Id`)
);

CREATE TABLE `SalesManager` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `CreatedAt` datetime NOT NULL,
    `CreatedBy` varchar(256) NULL,
    `CreatedByName` text NULL,
    `ModifiedAt` datetime NOT NULL,
    `ModifiedBy` varchar(256) NULL,
    `ModifiedByName` text NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_SalesManager_AspNetUsers_CreatedBy` FOREIGN KEY (`CreatedBy`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_SalesManager_AspNetUsers_ModifiedBy` FOREIGN KEY (`ModifiedBy`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT
);

CREATE TABLE `StockOpname` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `CreatedAt` datetime NOT NULL,
    `CreatedBy` varchar(256) NULL,
    `CreatedByName` text NULL,
    `ModifiedAt` datetime NOT NULL,
    `ModifiedBy` varchar(256) NULL,
    `ModifiedByName` text NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_StockOpname_AspNetUsers_CreatedBy` FOREIGN KEY (`CreatedBy`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_StockOpname_AspNetUsers_ModifiedBy` FOREIGN KEY (`ModifiedBy`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT
);

CREATE TABLE `StockOpnameViewModel` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `ProductId` int NOT NULL,
    `UnitId` int NOT NULL,
    `PetshopProduct` tinyint(1) NOT NULL,
    `CategoryName` text NULL,
    `ProductName` text NULL,
    `UnitName` text NULL,
    `Qty` int NOT NULL,
    `MinimumQty` int NOT NULL,
    `PurchasingPrice` decimal(18, 2) NOT NULL,
    `SellingPrice` decimal(18, 2) NOT NULL,
    `ExpDate` datetime NULL,
    `ModifiedAt` datetime NULL,
    `LastNote` text NULL,
    PRIMARY KEY (`Id`)
);

CREATE TABLE `Supplier` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `CreatedAt` datetime NOT NULL,
    `CreatedBy` varchar(256) NULL,
    `CreatedByName` text NULL,
    `ModifiedAt` datetime NOT NULL,
    `ModifiedBy` varchar(256) NULL,
    `ModifiedByName` text NULL,
    `Name` varchar(50) NOT NULL,
    `Phones` text NULL,
    `Email` text NULL,
    `Address` text NULL,
    `Notes` text NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Supplier_AspNetUsers_CreatedBy` FOREIGN KEY (`CreatedBy`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_Supplier_AspNetUsers_ModifiedBy` FOREIGN KEY (`ModifiedBy`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT
);

CREATE TABLE `Unit` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Name` text NULL,
    `Description` text NULL,
    PRIMARY KEY (`Id`)
);

CREATE TABLE `Sale` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `CreatedAt` datetime NOT NULL,
    `CreatedBy` varchar(256) NULL,
    `CreatedByName` text NULL,
    `ModifiedAt` datetime NOT NULL,
    `ModifiedBy` varchar(256) NULL,
    `ModifiedByName` text NULL,
    `ClientId` int NULL,
    `SalesManagerId` int NULL,
    `ReceiptCode` text NULL,
    `SaleDate` datetime NOT NULL,
    `SubTotal` decimal(18, 2) NOT NULL,
    `PercentDiscount` double NOT NULL,
    `MoneyDiscount` decimal(18, 2) NOT NULL,
    `Total` decimal(18, 2) NOT NULL,
    `Cash` decimal(18, 2) NOT NULL,
    `Transfer` decimal(18, 2) NOT NULL,
    `Deposit` decimal(18, 2) NOT NULL,
    `CCEdcType` int NOT NULL,
    `CreditCard` decimal(18, 2) NOT NULL,
    `CardSurcharge` decimal(18, 2) NOT NULL,
    `DCEdcType` int NOT NULL,
    `DebitCard` decimal(18, 2) NOT NULL,
    `Tax` decimal(18, 2) NOT NULL,
    `TotalPayment` decimal(18, 2) NOT NULL,
    `Change` decimal(18, 2) NOT NULL,
    `Note` text NULL,
    `IsClosed` tinyint(1) NOT NULL,
    `OnSiteId` int NULL,
    `IsTracked` tinyint(1) NOT NULL,
    `Unpaid` decimal(18, 2) NOT NULL,
    `SaleLineId` int NULL,
    `SaleRef` text NULL,
    `VetNames` text NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Sale_Client_ClientId` FOREIGN KEY (`ClientId`) REFERENCES `Client` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_Sale_AspNetUsers_CreatedBy` FOREIGN KEY (`CreatedBy`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_Sale_AspNetUsers_ModifiedBy` FOREIGN KEY (`ModifiedBy`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_Sale_OnSite_OnSiteId` FOREIGN KEY (`OnSiteId`) REFERENCES `OnSite` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_Sale_SalesManager_SalesManagerId` FOREIGN KEY (`SalesManagerId`) REFERENCES `SalesManager` (`Id`) ON DELETE RESTRICT
);

CREATE TABLE `Purchase` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `CreatedAt` datetime NOT NULL,
    `CreatedBy` varchar(256) NULL,
    `CreatedByName` text NULL,
    `ModifiedAt` datetime NOT NULL,
    `ModifiedBy` varchar(256) NULL,
    `ModifiedByName` text NULL,
    `PurchaseDate` datetime NOT NULL,
    `InvoiceNumber` text NULL,
    `TotalQty` decimal(18, 2) NOT NULL,
    `TotalCost` decimal(18, 2) NOT NULL,
    `RealCost` decimal(18, 2) NOT NULL,
    `SupplierId` int NULL,
    `SupplierName` text NULL,
    `IsPaid` tinyint(1) NOT NULL,
    `PaidAt` datetime NULL,
    `AccountCode` text NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Purchase_AspNetUsers_CreatedBy` FOREIGN KEY (`CreatedBy`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_Purchase_AspNetUsers_ModifiedBy` FOREIGN KEY (`ModifiedBy`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_Purchase_Supplier_SupplierId` FOREIGN KEY (`SupplierId`) REFERENCES `Supplier` (`Id`) ON DELETE RESTRICT
);

CREATE TABLE `Product` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `CreatedAt` datetime NOT NULL,
    `CreatedBy` varchar(256) NULL,
    `CreatedByName` text NULL,
    `ModifiedAt` datetime NOT NULL,
    `ModifiedBy` varchar(256) NULL,
    `ModifiedByName` text NULL,
    `Sku` varchar(25) NULL,
    `Name` varchar(100) NOT NULL,
    `UnitId` int NOT NULL,
    `CategoryId` int NULL,
    `PurchasingPrice` decimal(18, 2) NOT NULL,
    `NetPrice` decimal(18, 2) NOT NULL,
    `Markup` decimal(18, 2) NOT NULL,
    `MarkupPercent` decimal(18, 2) NOT NULL,
    `Discount` decimal(18, 2) NOT NULL,
    `DiscountPercent` decimal(18, 2) NOT NULL,
    `ProductionCost` decimal(18, 2) NOT NULL,
    `SellingPrice` decimal(18, 2) NOT NULL,
    `Qty` decimal(18, 2) NOT NULL,
    `TrackInventory` tinyint(1) NOT NULL,
    `MinimumQty` int NOT NULL,
    `PetShopProduct` tinyint(1) NOT NULL,
    `ProductGroup` text NULL,
    `Discontinued` tinyint(1) NOT NULL,
    `Notes` text NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Product_Category_CategoryId` FOREIGN KEY (`CategoryId`) REFERENCES `Category` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_Product_AspNetUsers_CreatedBy` FOREIGN KEY (`CreatedBy`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_Product_AspNetUsers_ModifiedBy` FOREIGN KEY (`ModifiedBy`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_Product_Unit_UnitId` FOREIGN KEY (`UnitId`) REFERENCES `Unit` (`Id`) ON DELETE CASCADE
);

CREATE TABLE `CashInOut` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `CreatedAt` datetime NOT NULL,
    `CreatedBy` varchar(256) NULL,
    `CreatedByName` text NULL,
    `ModifiedAt` datetime NOT NULL,
    `ModifiedBy` varchar(256) NULL,
    `ModifiedByName` text NULL,
    `SalesManagerId` int NULL,
    `SaleId` int NULL,
    `SaleCode` text NULL,
    `CashIn` decimal(18, 2) NOT NULL,
    `CashOut` decimal(18, 2) NOT NULL,
    `Note` varchar(100) NULL,
    `UserId` varchar(256) NULL,
    `TransferToSales` tinyint(1) NOT NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_CashInOut_AspNetUsers_CreatedBy` FOREIGN KEY (`CreatedBy`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_CashInOut_AspNetUsers_ModifiedBy` FOREIGN KEY (`ModifiedBy`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_CashInOut_Sale_SaleId` FOREIGN KEY (`SaleId`) REFERENCES `Sale` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_CashInOut_SalesManager_SalesManagerId` FOREIGN KEY (`SalesManagerId`) REFERENCES `SalesManager` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_CashInOut_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT
);

CREATE TABLE `DepositTransaction` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `CreatedAt` datetime NOT NULL,
    `CreatedBy` varchar(256) NULL,
    `CreatedByName` text NULL,
    `ModifiedAt` datetime NOT NULL,
    `ModifiedBy` varchar(256) NULL,
    `ModifiedByName` text NULL,
    `SalesManagerId` int NULL,
    `DepositCode` text NULL,
    `ClientId` int NOT NULL,
    `Debit` decimal(18, 2) NOT NULL,
    `Credit` decimal(18, 2) NOT NULL,
    `Note` varchar(100) NULL,
    `SaleId` int NULL,
    `IsForBoarding` tinyint(1) NOT NULL,
    `PaymentType` int NOT NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_DepositTransaction_Client_ClientId` FOREIGN KEY (`ClientId`) REFERENCES `Client` (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_DepositTransaction_AspNetUsers_CreatedBy` FOREIGN KEY (`CreatedBy`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_DepositTransaction_AspNetUsers_ModifiedBy` FOREIGN KEY (`ModifiedBy`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_DepositTransaction_Sale_SaleId` FOREIGN KEY (`SaleId`) REFERENCES `Sale` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_DepositTransaction_SalesManager_SalesManagerId` FOREIGN KEY (`SalesManagerId`) REFERENCES `SalesManager` (`Id`) ON DELETE RESTRICT
);

CREATE TABLE `ProductUnit` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `ProductId` int NOT NULL,
    `UnitId` int NOT NULL,
    `UnitName` text NOT NULL,
    `BaseUnitId` int NOT NULL,
    `ToBaseMultiplier` decimal(18, 2) NOT NULL,
    `UnitPrice` decimal(18, 2) NOT NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_ProductUnit_Unit_BaseUnitId` FOREIGN KEY (`BaseUnitId`) REFERENCES `Unit` (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_ProductUnit_Product_ProductId` FOREIGN KEY (`ProductId`) REFERENCES `Product` (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_ProductUnit_Unit_UnitId` FOREIGN KEY (`UnitId`) REFERENCES `Unit` (`Id`) ON DELETE CASCADE
);

CREATE TABLE `PurchaseLine` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `CreatedAt` datetime NOT NULL,
    `CreatedBy` varchar(256) NULL,
    `CreatedByName` text NULL,
    `ModifiedAt` datetime NOT NULL,
    `ModifiedBy` varchar(256) NULL,
    `ModifiedByName` text NULL,
    `PurchaseId` int NOT NULL,
    `ProductId` int NULL,
    `ItemName` text NOT NULL,
    `UnitId` int NOT NULL,
    `Qty` decimal(18, 2) NOT NULL,
    `LineCost` decimal(18, 2) NOT NULL,
    `UnitCost` decimal(18, 2) NOT NULL,
    `ExpDate` datetime NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_PurchaseLine_AspNetUsers_CreatedBy` FOREIGN KEY (`CreatedBy`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_PurchaseLine_AspNetUsers_ModifiedBy` FOREIGN KEY (`ModifiedBy`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_PurchaseLine_Product_ProductId` FOREIGN KEY (`ProductId`) REFERENCES `Product` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_PurchaseLine_Purchase_PurchaseId` FOREIGN KEY (`PurchaseId`) REFERENCES `Purchase` (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_PurchaseLine_Unit_UnitId` FOREIGN KEY (`UnitId`) REFERENCES `Unit` (`Id`) ON DELETE CASCADE
);

CREATE TABLE `SaleLine` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `CreatedAt` datetime NOT NULL,
    `CreatedBy` varchar(256) NULL,
    `CreatedByName` text NULL,
    `ModifiedAt` datetime NOT NULL,
    `ModifiedBy` varchar(256) NULL,
    `ModifiedByName` text NULL,
    `SaleId` int NOT NULL,
    `ProductId` int NULL,
    `PatientId` int NULL,
    `UnitId` int NOT NULL,
    `ItemName` text NOT NULL,
    `Category` text NULL,
    `UnitPrice` decimal(18, 2) NOT NULL,
    `UnitCost` decimal(18, 2) NOT NULL,
    `Qty` decimal(18, 2) NOT NULL,
    `PercentDiscount` double NOT NULL,
    `MoneyDiscount` decimal(18, 2) NOT NULL,
    `LineTotal` decimal(18, 2) NOT NULL,
    `DebtSaleId` int NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_SaleLine_AspNetUsers_CreatedBy` FOREIGN KEY (`CreatedBy`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_SaleLine_Sale_DebtSaleId` FOREIGN KEY (`DebtSaleId`) REFERENCES `Sale` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_SaleLine_AspNetUsers_ModifiedBy` FOREIGN KEY (`ModifiedBy`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_SaleLine_Patient_PatientId` FOREIGN KEY (`PatientId`) REFERENCES `Patient` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_SaleLine_Product_ProductId` FOREIGN KEY (`ProductId`) REFERENCES `Product` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_SaleLine_Sale_SaleId` FOREIGN KEY (`SaleId`) REFERENCES `Sale` (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_SaleLine_Unit_UnitId` FOREIGN KEY (`UnitId`) REFERENCES `Unit` (`Id`) ON DELETE CASCADE
);

CREATE TABLE `StockJournal` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `CreatedAt` datetime NOT NULL,
    `CreatedBy` varchar(256) NULL,
    `CreatedByName` text NULL,
    `ModifiedAt` datetime NOT NULL,
    `ModifiedBy` varchar(256) NULL,
    `ModifiedByName` text NULL,
    `ProductId` int NOT NULL,
    `UnitId` int NOT NULL,
    `PurchaseRef` text NULL,
    `PurchaseLineId` int NULL,
    `SaleLineIds` text NULL,
    `ItemUsageIds` text NULL,
    `StockIn` decimal(18, 2) NOT NULL,
    `StockOut` decimal(18, 2) NOT NULL,
    `StockInOut` decimal(18, 2) AS ((StockIn - StockOut)),
    `UnitCost` decimal(18, 2) NOT NULL,
    `ExpDate` datetime NULL,
    `Note` varchar(100) NULL,
    `HideZeroStock` tinyint(1) NOT NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_StockJournal_AspNetUsers_CreatedBy` FOREIGN KEY (`CreatedBy`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_StockJournal_AspNetUsers_ModifiedBy` FOREIGN KEY (`ModifiedBy`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_StockJournal_Product_ProductId` FOREIGN KEY (`ProductId`) REFERENCES `Product` (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_StockJournal_PurchaseLine_PurchaseLineId` FOREIGN KEY (`PurchaseLineId`) REFERENCES `PurchaseLine` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_StockJournal_Unit_UnitId` FOREIGN KEY (`UnitId`) REFERENCES `Unit` (`Id`) ON DELETE CASCADE
);

CREATE TABLE `StockOpnameData` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `CreatedAt` datetime NOT NULL,
    `CreatedBy` varchar(256) NULL,
    `CreatedByName` text NULL,
    `ModifiedAt` datetime NOT NULL,
    `ModifiedBy` varchar(256) NULL,
    `ModifiedByName` text NULL,
    `StockOpnameId` int NOT NULL,
    `ProductId` int NOT NULL,
    `UnitId` int NOT NULL,
    `PurchaseRef` text NULL,
    `PurchaseLineId` int NULL,
    `SaleLineIds` text NULL,
    `ItemUsageIds` text NULL,
    `StockIn` decimal(18, 2) NOT NULL,
    `StockOut` decimal(18, 2) NOT NULL,
    `StockInOut` decimal(18, 2) AS ((StockIn - StockOut)),
    `UnitCost` decimal(18, 2) NOT NULL,
    `ExpDate` datetime NULL,
    `Note` varchar(100) NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_StockOpnameData_AspNetUsers_CreatedBy` FOREIGN KEY (`CreatedBy`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_StockOpnameData_AspNetUsers_ModifiedBy` FOREIGN KEY (`ModifiedBy`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_StockOpnameData_Product_ProductId` FOREIGN KEY (`ProductId`) REFERENCES `Product` (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_StockOpnameData_PurchaseLine_PurchaseLineId` FOREIGN KEY (`PurchaseLineId`) REFERENCES `PurchaseLine` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_StockOpnameData_StockOpname_StockOpnameId` FOREIGN KEY (`StockOpnameId`) REFERENCES `StockOpname` (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_StockOpnameData_Unit_UnitId` FOREIGN KEY (`UnitId`) REFERENCES `Unit` (`Id`) ON DELETE CASCADE
);

CREATE TABLE `ItemUsage` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `CreatedAt` datetime NOT NULL,
    `CreatedBy` varchar(256) NULL,
    `CreatedByName` text NULL,
    `ModifiedAt` datetime NOT NULL,
    `ModifiedBy` varchar(256) NULL,
    `ModifiedByName` text NULL,
    `SaleLineId` int NULL,
    `ClientId` int NOT NULL,
    `ProductId` int NULL,
    `PatientId` int NULL,
    `UnitId` int NOT NULL,
    `ItemName` text NOT NULL,
    `Category` text NULL,
    `UnitPrice` decimal(18, 2) NOT NULL,
    `Qty` decimal(18, 2) NOT NULL,
    `PercentDiscount` double NOT NULL,
    `MoneyDiscount` decimal(18, 2) NOT NULL,
    `LineTotal` decimal(18, 2) NOT NULL,
    `TransferedToReceipt` tinyint(1) NOT NULL,
    `SaleId` int NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_ItemUsage_Client_ClientId` FOREIGN KEY (`ClientId`) REFERENCES `Client` (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_ItemUsage_AspNetUsers_CreatedBy` FOREIGN KEY (`CreatedBy`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_ItemUsage_AspNetUsers_ModifiedBy` FOREIGN KEY (`ModifiedBy`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_ItemUsage_Patient_PatientId` FOREIGN KEY (`PatientId`) REFERENCES `Patient` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_ItemUsage_Product_ProductId` FOREIGN KEY (`ProductId`) REFERENCES `Product` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_ItemUsage_Sale_SaleId` FOREIGN KEY (`SaleId`) REFERENCES `Sale` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_ItemUsage_SaleLine_SaleLineId` FOREIGN KEY (`SaleLineId`) REFERENCES `SaleLine` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_ItemUsage_Unit_UnitId` FOREIGN KEY (`UnitId`) REFERENCES `Unit` (`Id`) ON DELETE CASCADE
);

CREATE INDEX `IX_CashInOut_CreatedBy` ON `CashInOut` (`CreatedBy`);

CREATE INDEX `IX_CashInOut_ModifiedBy` ON `CashInOut` (`ModifiedBy`);

CREATE INDEX `IX_CashInOut_SaleId` ON `CashInOut` (`SaleId`);

CREATE INDEX `IX_CashInOut_SalesManagerId` ON `CashInOut` (`SalesManagerId`);

CREATE INDEX `IX_CashInOut_UserId` ON `CashInOut` (`UserId`);

CREATE INDEX `IX_DepositTransaction_ClientId` ON `DepositTransaction` (`ClientId`);

CREATE INDEX `IX_DepositTransaction_CreatedBy` ON `DepositTransaction` (`CreatedBy`);

CREATE INDEX `IX_DepositTransaction_ModifiedBy` ON `DepositTransaction` (`ModifiedBy`);

CREATE INDEX `IX_DepositTransaction_SaleId` ON `DepositTransaction` (`SaleId`);

CREATE INDEX `IX_DepositTransaction_SalesManagerId` ON `DepositTransaction` (`SalesManagerId`);

CREATE INDEX `IX_ItemUsage_ClientId` ON `ItemUsage` (`ClientId`);

CREATE INDEX `IX_ItemUsage_CreatedBy` ON `ItemUsage` (`CreatedBy`);

CREATE INDEX `IX_ItemUsage_ModifiedBy` ON `ItemUsage` (`ModifiedBy`);

CREATE INDEX `IX_ItemUsage_PatientId` ON `ItemUsage` (`PatientId`);

CREATE INDEX `IX_ItemUsage_ProductId` ON `ItemUsage` (`ProductId`);

CREATE INDEX `IX_ItemUsage_SaleId` ON `ItemUsage` (`SaleId`);

CREATE INDEX `IX_ItemUsage_SaleLineId` ON `ItemUsage` (`SaleLineId`);

CREATE INDEX `IX_ItemUsage_UnitId` ON `ItemUsage` (`UnitId`);

CREATE INDEX `IX_Product_CategoryId` ON `Product` (`CategoryId`);

CREATE INDEX `IX_Product_CreatedBy` ON `Product` (`CreatedBy`);

CREATE INDEX `IX_Product_ModifiedBy` ON `Product` (`ModifiedBy`);

CREATE INDEX `IX_Product_UnitId` ON `Product` (`UnitId`);

CREATE INDEX `IX_ProductUnit_BaseUnitId` ON `ProductUnit` (`BaseUnitId`);

CREATE INDEX `IX_ProductUnit_ProductId` ON `ProductUnit` (`ProductId`);

CREATE INDEX `IX_ProductUnit_UnitId` ON `ProductUnit` (`UnitId`);

CREATE INDEX `IX_Purchase_CreatedBy` ON `Purchase` (`CreatedBy`);

CREATE INDEX `IX_Purchase_ModifiedBy` ON `Purchase` (`ModifiedBy`);

CREATE INDEX `IX_Purchase_SupplierId` ON `Purchase` (`SupplierId`);

CREATE INDEX `IX_PurchaseLine_CreatedBy` ON `PurchaseLine` (`CreatedBy`);

CREATE INDEX `IX_PurchaseLine_ModifiedBy` ON `PurchaseLine` (`ModifiedBy`);

CREATE INDEX `IX_PurchaseLine_ProductId` ON `PurchaseLine` (`ProductId`);

CREATE INDEX `IX_PurchaseLine_PurchaseId` ON `PurchaseLine` (`PurchaseId`);

CREATE INDEX `IX_PurchaseLine_UnitId` ON `PurchaseLine` (`UnitId`);

CREATE INDEX `IX_Sale_ClientId` ON `Sale` (`ClientId`);

CREATE INDEX `IX_Sale_CreatedBy` ON `Sale` (`CreatedBy`);

CREATE INDEX `IX_Sale_ModifiedBy` ON `Sale` (`ModifiedBy`);

CREATE INDEX `IX_Sale_OnSiteId` ON `Sale` (`OnSiteId`);

CREATE INDEX `IX_Sale_SalesManagerId` ON `Sale` (`SalesManagerId`);

CREATE INDEX `IX_SaleLine_CreatedBy` ON `SaleLine` (`CreatedBy`);

CREATE UNIQUE INDEX `IX_SaleLine_DebtSaleId` ON `SaleLine` (`DebtSaleId`);

CREATE INDEX `IX_SaleLine_ModifiedBy` ON `SaleLine` (`ModifiedBy`);

CREATE INDEX `IX_SaleLine_PatientId` ON `SaleLine` (`PatientId`);

CREATE INDEX `IX_SaleLine_ProductId` ON `SaleLine` (`ProductId`);

CREATE INDEX `IX_SaleLine_SaleId` ON `SaleLine` (`SaleId`);

CREATE INDEX `IX_SaleLine_UnitId` ON `SaleLine` (`UnitId`);

CREATE INDEX `IX_SalesManager_CreatedBy` ON `SalesManager` (`CreatedBy`);

CREATE INDEX `IX_SalesManager_ModifiedBy` ON `SalesManager` (`ModifiedBy`);

CREATE INDEX `IX_StockJournal_CreatedBy` ON `StockJournal` (`CreatedBy`);

CREATE INDEX `IX_StockJournal_ModifiedBy` ON `StockJournal` (`ModifiedBy`);

CREATE INDEX `IX_StockJournal_ProductId` ON `StockJournal` (`ProductId`);

CREATE INDEX `IX_StockJournal_PurchaseLineId` ON `StockJournal` (`PurchaseLineId`);

CREATE INDEX `IX_StockJournal_UnitId` ON `StockJournal` (`UnitId`);

CREATE INDEX `IX_StockOpname_CreatedBy` ON `StockOpname` (`CreatedBy`);

CREATE INDEX `IX_StockOpname_ModifiedBy` ON `StockOpname` (`ModifiedBy`);

CREATE INDEX `IX_StockOpnameData_CreatedBy` ON `StockOpnameData` (`CreatedBy`);

CREATE INDEX `IX_StockOpnameData_ModifiedBy` ON `StockOpnameData` (`ModifiedBy`);

CREATE INDEX `IX_StockOpnameData_ProductId` ON `StockOpnameData` (`ProductId`);

CREATE INDEX `IX_StockOpnameData_PurchaseLineId` ON `StockOpnameData` (`PurchaseLineId`);

CREATE INDEX `IX_StockOpnameData_StockOpnameId` ON `StockOpnameData` (`StockOpnameId`);

CREATE INDEX `IX_StockOpnameData_UnitId` ON `StockOpnameData` (`UnitId`);

CREATE INDEX `IX_Supplier_CreatedBy` ON `Supplier` (`CreatedBy`);

CREATE INDEX `IX_Supplier_ModifiedBy` ON `Supplier` (`ModifiedBy`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20230904120102_trxData', '3.1.10');

create trigger UpdateDepositCode_Before_DepositInsert 
before insert on DepositTransaction for each row
begin
declare yd varchar(10);
declare maxCode varchar(25);
declare maxNum  int;
declare newNum  int;
declare prefix varchar(4);
declare ln int;
set yd = concat('D', right(YEAR(now()),2),  right(concat('0', month(now())),2));
set maxCode = (select max(depositCode) from deposittransaction where left(depositCode,5) = yd);
if (maxCode is null) then 
	set maxNum  = 0;
else  
	set maxNum  = (substring(maxCode,6, length(maxCode)) * 1);
end if;
set newNum  = maxNum  + 1;
if(length(newNum ) > 5) then
set ln = 0;
else
set ln = 5 - length(newNum);
end if;
set prefix = repeat('0', ln);
set new.depositCode = concat(yd,prefix, newNum );
end;

create trigger UpdateReceiptCode_Before_SalesInsert 
before insert on Sale for each row
begin
declare yd varchar(10);
declare maxCode varchar(25);
declare maxNum  int;
declare newNum  int;
declare prefix varchar(4);
declare ln int;
set yd = concat('S', right(YEAR(now()),2),  right(concat('0', month(now())),2));
set maxCode = (select max(ReceiptCode) from Sale where left(ReceiptCode,5) = yd);
if (maxCode is null) then 
	set maxNum  = 0;
else  
	set maxNum  = (substring(maxCode,6, length(maxCode)) * 1);
end if;
set newNum  = maxNum  + 1;
if(length(newNum ) > 5) then
set ln = 0;
else
set ln = 5 - length(newNum);
end if;
set prefix = repeat('0', ln);
set new.ReceiptCode = concat(yd,prefix, newNum );
end;


    CREATE TRIGGER TRG_UPDATE_CLIENT_PET_COUNT_AFTER_INS
AFTER insert
ON patient FOR EACH row
begin 
	update client set TotalPets = (select ifnull(count(1),0) from patient where clientId = new.ClientId);
end;
CREATE TRIGGER TRG_UPDATE_CLIENT_PET_COUNT_BEFORE_DEL
before DELETE
ON patient FOR EACH row
begin 
	update client set TotalPets = (select ifnull(count(1),0) from patient where clientId = old.ClientId);
end;



    CREATE TRIGGER TRG_UPDATE_CLIENT_TOTAL_SALES_AFTER_INSERT
after insert
ON sale FOR EACH row
begin 
	update client set TotalSales = (select ifnull(sum(TotalPayment),0) from sale where clientId = new.ClientId);
end;

CREATE TRIGGER TRG_UPDATE_CLIENT_TOTAL_SALES_AFTER_UPDATE
after update
ON sale FOR EACH row
begin 
	update client set TotalSales = (select ifnull(sum(TotalPayment),0) from sale where clientId = new.ClientId);
end;

CREATE TRIGGER TRG_UPDATE_CLIENT_TOTAL_SALES_BEFORE_DELETE
before delete
ON sale FOR EACH row
begin 
	update client set TotalSales = (select ifnull(sum(TotalPayment),0) from sale where clientId = old.ClientId);
end;



INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20230904120238_triggers', '3.1.10');

ALTER TABLE `Sale` MODIFY `ReceiptCode` varchar(767) NULL;

ALTER TABLE `Purchase` MODIFY `InvoiceNumber` varchar(767) NULL;

ALTER TABLE `DepositTransaction` MODIFY `DepositCode` varchar(767) NULL;

CREATE UNIQUE INDEX `IX_Sale_ReceiptCode` ON `Sale` (`ReceiptCode`);

CREATE UNIQUE INDEX `IX_Purchase_InvoiceNumber` ON `Purchase` (`InvoiceNumber`);

CREATE UNIQUE INDEX `IX_Product_Sku` ON `Product` (`Sku`);

CREATE UNIQUE INDEX `IX_DepositTransaction_DepositCode` ON `DepositTransaction` (`DepositCode`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20230913140548_uniq', '3.1.10');

CREATE TABLE `AppointmentType` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Name` text NOT NULL,
    `ColorCode` text NULL,
    PRIMARY KEY (`Id`)
);

CREATE TABLE `Appointment` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `AppointmentTypeId` int NOT NULL,
    `ClientId` int NULL,
    `Name` varchar(25) NOT NULL,
    `WaPhone` varchar(20) NULL,
    `OtherPhones` text NULL,
    `DueDate` datetime NOT NULL,
    `DueDateEnd` datetime NOT NULL,
    `Note` text NOT NULL,
    `ConfirmedByClient` tinyint(1) NOT NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_Appointment_AppointmentType_AppointmentTypeId` FOREIGN KEY (`AppointmentTypeId`) REFERENCES `AppointmentType` (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_Appointment_Client_ClientId` FOREIGN KEY (`ClientId`) REFERENCES `Client` (`Id`) ON DELETE RESTRICT
);

CREATE INDEX `IX_Appointment_AppointmentTypeId` ON `Appointment` (`AppointmentTypeId`);

CREATE INDEX `IX_Appointment_ClientId` ON `Appointment` (`ClientId`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20230913222639_1', '3.1.10');

ALTER TABLE `Signalement` ADD `AdditionalTreatmentRecommendation` text NULL;

ALTER TABLE `Signalement` ADD `Anorexia` tinyint(1) NULL;

ALTER TABLE `Signalement` ADD `Dehydration` tinyint(1) NULL;

ALTER TABLE `Signalement` ADD `Diarhea` tinyint(1) NULL;

ALTER TABLE `Signalement` ADD `GeneralCondition` text NULL;

ALTER TABLE `Signalement` ADD `ImmuneBoostered` tinyint(1) NULL;

ALTER TABLE `Signalement` ADD `Infused` tinyint(1) NULL;

ALTER TABLE `Signalement` ADD `SkinStatus` text NULL;

ALTER TABLE `Signalement` ADD `Vomit` tinyint(1) NULL;

ALTER TABLE `Signalement` ADD `VuStatus` text NULL;

CREATE TABLE `SignalementNotification` (
    `Id` int NOT NULL,
    `CreatedAt` datetime NOT NULL,
    `CreatedBy` varchar(256) NULL,
    `CreatedByName` text NULL,
    `ModifiedAt` datetime NOT NULL,
    `ModifiedBy` varchar(256) NULL,
    `ModifiedByName` text NULL,
    `Title` varchar(80) NULL,
    `Content` text NULL,
    `ResolvedAt` datetime NULL,
    `Status` text NULL,
    PRIMARY KEY (`Id`),
    CONSTRAINT `FK_SignalementNotification_AspNetUsers_CreatedBy` FOREIGN KEY (`CreatedBy`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT,
    CONSTRAINT `FK_SignalementNotification_Signalement_Id` FOREIGN KEY (`Id`) REFERENCES `Signalement` (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_SignalementNotification_AspNetUsers_ModifiedBy` FOREIGN KEY (`ModifiedBy`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT
);

CREATE INDEX `IX_SignalementNotification_CreatedBy` ON `SignalementNotification` (`CreatedBy`);

CREATE INDEX `IX_SignalementNotification_ModifiedBy` ON `SignalementNotification` (`ModifiedBy`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20230922234017_notification', '3.1.10');

