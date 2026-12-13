-- =============================================
-- ENC Database Baseline Schema
-- Generated from ENC_Database.sql
-- This file contains only executable schema objects
-- for automatic database initialization
-- =============================================

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;

-- =============================================
-- Table: dbo.MST_ConstructionSite
-- =============================================
CREATE TABLE [dbo].[MST_ConstructionSite](
	[SiteID] [int] IDENTITY(1,1) NOT NULL,
	[SiteName] [nvarchar](200) NOT NULL,
	[Address] [nvarchar](max) NULL,
	[City] [nvarchar](100) NULL,
	[State] [nvarchar](100) NULL,
	[Pincode] [nvarchar](10) NULL,
	[ContactPerson] [nvarchar](100) NULL,
	[ContactNumber] [nvarchar](20) NULL,
	[IsActive] [bit] NULL,
	[CreatedByUserID] [int] NULL,
	[ModifiedByUserID] [int] NULL,
	[CreatedDate] [datetime2](0) NULL,
	[ModifiedDate] [datetime2](0) NULL,
	[Remarks] [nvarchar](4000) NULL,
PRIMARY KEY CLUSTERED 
(
	[SiteID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];
GO

ALTER TABLE [dbo].[MST_ConstructionSite] ADD  DEFAULT ((1)) FOR [IsActive];
GO
ALTER TABLE [dbo].[MST_ConstructionSite] ADD  DEFAULT (sysdatetime()) FOR [CreatedDate];
GO
ALTER TABLE [dbo].[MST_ConstructionSite] ADD  DEFAULT (sysdatetime()) FOR [ModifiedDate];
GO

-- =============================================
-- Table: dbo.MST_Material
-- =============================================
CREATE TABLE [dbo].[MST_Material](
	[MaterialID] [int] IDENTITY(1,1) NOT NULL,
	[MaterialName] [nvarchar](200) NOT NULL,
	[Description] [nvarchar](max) NULL,
	[Category] [nvarchar](100) NULL,
	[IsActive] [bit] NULL,
	[CreatedByUserID] [int] NULL,
	[ModifiedByUserID] [int] NULL,
	[CreatedDate] [datetime2](0) NULL,
	[ModifiedDate] [datetime2](0) NULL,
PRIMARY KEY CLUSTERED 
(
	[MaterialID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];
GO

ALTER TABLE [dbo].[MST_Material] ADD  DEFAULT ((1)) FOR [IsActive];
GO
ALTER TABLE [dbo].[MST_Material] ADD  DEFAULT (sysdatetime()) FOR [CreatedDate];
GO
ALTER TABLE [dbo].[MST_Material] ADD  DEFAULT (sysdatetime()) FOR [ModifiedDate];
GO

-- =============================================
-- Table: dbo.MST_Unit
-- =============================================
CREATE TABLE [dbo].[MST_Unit](
	[UnitID] [int] IDENTITY(1,1) NOT NULL,
	[UnitName] [nvarchar](50) NOT NULL,
	[UnitSymbol] [nvarchar](10) NOT NULL,
	[Description] [nvarchar](200) NULL,
	[IsActive] [bit] NULL,
	[CreatedByUserID] [int] NULL,
	[ModifiedByUserID] [int] NULL,
	[CreatedDate] [datetime2](0) NULL,
	[ModifiedDate] [datetime2](0) NULL,
PRIMARY KEY CLUSTERED 
(
	[UnitID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY];
GO

ALTER TABLE [dbo].[MST_Unit] ADD  DEFAULT ((1)) FOR [IsActive];
GO
ALTER TABLE [dbo].[MST_Unit] ADD  DEFAULT (sysdatetime()) FOR [CreatedDate];
GO
ALTER TABLE [dbo].[MST_Unit] ADD  DEFAULT (sysdatetime()) FOR [ModifiedDate];
GO

-- =============================================
-- Table: dbo.MST_UserWiseConstructionSite
-- =============================================
CREATE TABLE [dbo].[MST_UserWiseConstructionSite](
	[UserSiteID] [int] IDENTITY(1,1) NOT NULL,
	[UserID] [int] NOT NULL,
	[SiteID] [int] NOT NULL,
	[IsActive] [bit] NULL,
	[CreatedByUserID] [int] NULL,
	[ModifiedByUserID] [int] NULL,
	[CreatedDate] [datetime2](0) NULL,
	[ModifiedDate] [datetime2](0) NULL,
PRIMARY KEY CLUSTERED 
(
	[UserSiteID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [uk_user_site] UNIQUE NONCLUSTERED 
(
	[UserID] ASC,
	[SiteID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY];
GO

ALTER TABLE [dbo].[MST_UserWiseConstructionSite] ADD  DEFAULT ((1)) FOR [IsActive];
GO
ALTER TABLE [dbo].[MST_UserWiseConstructionSite] ADD  DEFAULT (sysdatetime()) FOR [CreatedDate];
GO
ALTER TABLE [dbo].[MST_UserWiseConstructionSite] ADD  DEFAULT (sysdatetime()) FOR [ModifiedDate];
GO

-- =============================================
-- Table: dbo.MST_Vendor
-- =============================================
CREATE TABLE [dbo].[MST_Vendor](
	[VendorID] [int] IDENTITY(1,1) NOT NULL,
	[VendorName] [nvarchar](200) NOT NULL,
	[Address] [nvarchar](max) NULL,
	[City] [nvarchar](100) NULL,
	[State] [nvarchar](100) NULL,
	[Pincode] [nvarchar](10) NULL,
	[GSTNumber] [nvarchar](15) NULL,
	[PANNumber] [nvarchar](20) NULL,
	[ContactPerson] [nvarchar](100) NULL,
	[ContactNumber] [nvarchar](20) NULL,
	[Email] [nvarchar](100) NULL,
	[IsActive] [bit] NULL,
	[CreatedByUserID] [int] NULL,
	[ModifiedByUserID] [int] NULL,
	[CreatedDate] [datetime2](0) NULL,
	[ModifiedDate] [datetime2](0) NULL,
	[Remarks] [nvarchar](4000) NULL,
PRIMARY KEY CLUSTERED 
(
	[VendorID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];
GO

ALTER TABLE [dbo].[MST_Vendor] ADD  DEFAULT ((1)) FOR [IsActive];
GO
ALTER TABLE [dbo].[MST_Vendor] ADD  DEFAULT (sysdatetime()) FOR [CreatedDate];
GO
ALTER TABLE [dbo].[MST_Vendor] ADD  DEFAULT (sysdatetime()) FOR [ModifiedDate];
GO

-- =============================================
-- Table: dbo.MST_WorkTypes
-- =============================================
CREATE TABLE [dbo].[MST_WorkTypes](
	[WorkTypeID] [int] IDENTITY(1,1) NOT NULL,
	[WorkTypeName] [nvarchar](200) NOT NULL,
	[Description] [nvarchar](max) NULL,
	[IsActive] [bit] NULL,
	[CreatedByUserID] [int] NULL,
	[ModifiedByUserID] [int] NULL,
	[CreatedDate] [datetime2](0) NULL,
	[ModifiedDate] [datetime2](0) NULL,
PRIMARY KEY CLUSTERED 
(
	[WorkTypeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];
GO

ALTER TABLE [dbo].[MST_WorkTypes] ADD  DEFAULT ((1)) FOR [IsActive];
GO
ALTER TABLE [dbo].[MST_WorkTypes] ADD  DEFAULT (sysdatetime()) FOR [CreatedDate];
GO
ALTER TABLE [dbo].[MST_WorkTypes] ADD  DEFAULT (sysdatetime()) FOR [ModifiedDate];
GO

-- =============================================
-- Table: dbo.OPE_Attachment
-- =============================================
CREATE TABLE [dbo].[OPE_Attachment](
	[AttachmentID] [int] IDENTITY(1,1) NOT NULL,
	[EntityType] [nvarchar](30) NOT NULL,
	[EntityID] [int] NOT NULL,
	[FileName] [nvarchar](255) NOT NULL,
	[FilePath] [nvarchar](500) NOT NULL,
	[FileSize] [bigint] NOT NULL,
	[FileType] [nvarchar](50) NOT NULL,
	[UploadedByUserID] [int] NULL,
	[UploadedDate] [datetime2](0) NULL,
PRIMARY KEY CLUSTERED 
(
	[AttachmentID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY];
GO

ALTER TABLE [dbo].[OPE_Attachment] ADD  DEFAULT (sysdatetime()) FOR [UploadedDate];
GO

-- =============================================
-- Table: dbo.OPE_ICJ
-- =============================================
CREATE TABLE [dbo].[OPE_ICJ](
	[ICJID] [int] IDENTITY(1,1) NOT NULL,
	[TransactionDate] [date] NOT NULL,
	[SiteID] [int] NOT NULL,
	[MaterialID] [int] NOT NULL,
	[TransactionType] [nvarchar](20) NOT NULL,
	[ReferenceID] [int] NOT NULL,
	[ReferenceNumber] [nvarchar](50) NOT NULL,
	[InwardQuantity] [decimal](18, 2) NULL,
	[OutwardQuantity] [decimal](18, 2) NULL,
	[BalanceQuantity] [decimal](18, 2) NOT NULL,
	[Remarks] [nvarchar](max) NULL,
	[CreatedDate] [datetime2](0) NULL,
PRIMARY KEY CLUSTERED 
(
	[ICJID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];
GO

ALTER TABLE [dbo].[OPE_ICJ] ADD  DEFAULT ((0.00)) FOR [InwardQuantity];
GO
ALTER TABLE [dbo].[OPE_ICJ] ADD  DEFAULT ((0.00)) FOR [OutwardQuantity];
GO
ALTER TABLE [dbo].[OPE_ICJ] ADD  DEFAULT (sysdatetime()) FOR [CreatedDate];
GO

-- =============================================
-- Table: dbo.OPE_MaterialConsumption
-- =============================================
CREATE TABLE [dbo].[OPE_MaterialConsumption](
	[ConsumptionID] [int] IDENTITY(1,1) NOT NULL,
	[ConsumptionNumber] [nvarchar](50) NOT NULL,
	[ConsumptionDate] [date] NOT NULL,
	[SiteID] [int] NOT NULL,
	[MaterialID] [int] NOT NULL,
	[WorkTypeID] [int] NULL,
	[Quantity] [decimal](18, 2) NOT NULL,
	[Remarks] [nvarchar](max) NULL,
	[IsApproved] [bit] NULL,
	[ApprovedByUserID] [int] NULL,
	[ApprovedDate] [datetime2](0) NULL,
	[CreatedByUserID] [int] NULL,
	[ModifiedByUserID] [int] NULL,
	[CreatedDate] [datetime2](0) NULL,
	[ModifiedDate] [datetime2](0) NULL,
PRIMARY KEY CLUSTERED 
(
	[ConsumptionID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Consumption_ConsumptionNumber] UNIQUE NONCLUSTERED 
(
	[ConsumptionNumber] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];
GO

ALTER TABLE [dbo].[OPE_MaterialConsumption] ADD  DEFAULT ((0)) FOR [IsApproved];
GO
ALTER TABLE [dbo].[OPE_MaterialConsumption] ADD  DEFAULT (sysdatetime()) FOR [CreatedDate];
GO
ALTER TABLE [dbo].[OPE_MaterialConsumption] ADD  DEFAULT (sysdatetime()) FOR [ModifiedDate];
GO

-- =============================================
-- Table: dbo.OPE_MaterialReceipt
-- =============================================
CREATE TABLE [dbo].[OPE_MaterialReceipt](
	[ReceiptID] [int] IDENTITY(1,1) NOT NULL,
	[ReceiptNumber] [nvarchar](50) NOT NULL,
	[ReceiptDate] [date] NOT NULL,
	[SiteID] [int] NOT NULL,
	[VendorID] [int] NOT NULL,
	[MaterialID] [int] NOT NULL,
	[UnitID] [int] NOT NULL,
	[Quantity] [decimal](18, 2) NOT NULL,
	[Rate] [decimal](18, 2) NOT NULL,
	[InvoiceNumber] [nvarchar](50) NULL,
	[InvoiceDate] [date] NULL,
	[ChallanNumber] [nvarchar](50) NULL,
	[ChallanDate] [date] NULL,
	[VehicleNumber] [nvarchar](20) NULL,
	[Remarks] [nvarchar](max) NULL,
	[ChallanPhoto] [nvarchar](200) NULL,
	[IsApproved] [bit] NULL,
	[ApprovedByUserID] [int] NULL,
	[ApprovedDate] [datetime2](0) NULL,
	[CreatedByUserID] [int] NULL,
	[ModifiedByUserID] [int] NULL,
	[CreatedDate] [datetime2](0) NULL,
	[ModifiedDate] [datetime2](0) NULL,
	[GST] [decimal](18, 2) NULL,
	[Amount]  AS (CONVERT([decimal](18,2),([Quantity]*[Rate])*((1)+isnull([GST],(0))/(100)))) PERSISTED,
	[ReceivedByPerson] [nvarchar](100) NULL,
PRIMARY KEY CLUSTERED 
(
	[ReceiptID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Receipt_ReceiptNumber] UNIQUE NONCLUSTERED 
(
	[ReceiptNumber] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];
GO

ALTER TABLE [dbo].[OPE_MaterialReceipt] ADD  DEFAULT ((1)) FOR [UnitID];
GO
ALTER TABLE [dbo].[OPE_MaterialReceipt] ADD  DEFAULT ((0)) FOR [IsApproved];
GO
ALTER TABLE [dbo].[OPE_MaterialReceipt] ADD  DEFAULT (sysdatetime()) FOR [CreatedDate];
GO
ALTER TABLE [dbo].[OPE_MaterialReceipt] ADD  DEFAULT (sysdatetime()) FOR [ModifiedDate];
GO

-- =============================================
-- Table: dbo.OPE_MaterialTransfer
-- =============================================
CREATE TABLE [dbo].[OPE_MaterialTransfer](
	[TransferID] [int] IDENTITY(1,1) NOT NULL,
	[TransferNumber] [nvarchar](50) NOT NULL,
	[TransferDate] [date] NOT NULL,
	[FromSiteID] [int] NOT NULL,
	[ToSiteID] [int] NOT NULL,
	[MaterialID] [int] NOT NULL,
	[Quantity] [decimal](18, 2) NOT NULL,
	[Remarks] [nvarchar](max) NULL,
	[IsApproved] [bit] NULL,
	[ApprovedByUserID] [int] NULL,
	[ApprovedDate] [datetime2](0) NULL,
	[CreatedByUserID] [int] NULL,
	[ModifiedByUserID] [int] NULL,
	[CreatedDate] [datetime2](0) NULL,
	[ModifiedDate] [datetime2](0) NULL,
PRIMARY KEY CLUSTERED 
(
	[TransferID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Transfer_TransferNumber] UNIQUE NONCLUSTERED 
(
	[TransferNumber] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];
GO

ALTER TABLE [dbo].[OPE_MaterialTransfer] ADD  DEFAULT ((0)) FOR [IsApproved];
GO
ALTER TABLE [dbo].[OPE_MaterialTransfer] ADD  DEFAULT (sysdatetime()) FOR [CreatedDate];
GO
ALTER TABLE [dbo].[OPE_MaterialTransfer] ADD  DEFAULT (sysdatetime()) FOR [ModifiedDate];
GO

-- =============================================
-- Table: dbo.OPE_VendorPayment
-- =============================================
CREATE TABLE [dbo].[OPE_VendorPayment](
	[PaymentID] [int] IDENTITY(1,1) NOT NULL,
	[PaymentNumber] [nvarchar](50) NOT NULL,
	[PaymentDate] [date] NOT NULL,
	[VendorID] [int] NOT NULL,
	[Amount] [decimal](18, 2) NOT NULL,
	[PaymentMode] [nvarchar](20) NOT NULL,
	[ReferenceNumber] [nvarchar](50) NULL,
	[BankName] [nvarchar](100) NULL,
	[BranchName] [nvarchar](100) NULL,
	[AccountNumber] [nvarchar](20) NULL,
	[Remarks] [nvarchar](max) NULL,
	[IsApproved] [bit] NULL,
	[ApprovedByUserID] [int] NULL,
	[ApprovedDate] [datetime2](0) NULL,
	[CreatedByUserID] [int] NULL,
	[ModifiedByUserID] [int] NULL,
	[CreatedDate] [datetime2](0) NULL,
	[ModifiedDate] [datetime2](0) NULL,
PRIMARY KEY CLUSTERED 
(
	[PaymentID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Payment_PaymentNumber] UNIQUE NONCLUSTERED 
(
	[PaymentNumber] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];
GO

ALTER TABLE [dbo].[OPE_VendorPayment] ADD  DEFAULT ((0)) FOR [IsApproved];
GO
ALTER TABLE [dbo].[OPE_VendorPayment] ADD  DEFAULT (sysdatetime()) FOR [CreatedDate];
GO
ALTER TABLE [dbo].[OPE_VendorPayment] ADD  DEFAULT (sysdatetime()) FOR [ModifiedDate];
GO

-- =============================================
-- Table: dbo.SEC_User
-- =============================================
CREATE TABLE [dbo].[SEC_User](
	[UserID] [int] IDENTITY(1,1) NOT NULL,
	[Username] [nvarchar](50) NOT NULL,
	[PasswordHash] [nvarchar](255) NOT NULL,
	[FullName] [nvarchar](100) NOT NULL,
	[Email] [nvarchar](100) NOT NULL,
	[Mobile] [nvarchar](20) NOT NULL,
	[Role] [nvarchar](20) NOT NULL,
	[IsActive] [bit] NULL,
	[CreatedByUserID] [int] NULL,
	[ModifiedByUserID] [int] NULL,
	[CreatedDate] [datetime2](0) NULL,
	[ModifiedDate] [datetime2](0) NULL,
PRIMARY KEY CLUSTERED 
(
	[UserID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_User_Email] UNIQUE NONCLUSTERED 
(
	[Email] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_User_Mobile] UNIQUE NONCLUSTERED 
(
	[Mobile] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_User_Username] UNIQUE NONCLUSTERED 
(
	[Username] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY];
GO

ALTER TABLE [dbo].[SEC_User] ADD  DEFAULT ((1)) FOR [IsActive];
GO
ALTER TABLE [dbo].[SEC_User] ADD  DEFAULT (sysdatetime()) FOR [CreatedDate];
GO
ALTER TABLE [dbo].[SEC_User] ADD  DEFAULT (sysdatetime()) FOR [ModifiedDate];
GO

-- =============================================
-- Indexes
-- =============================================
CREATE NONCLUSTERED INDEX [IX_MST_ConstructionSite_City] ON [dbo].[MST_ConstructionSite]([City] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_MST_ConstructionSite_SiteName] ON [dbo].[MST_ConstructionSite]([SiteName] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_MST_Material_Category] ON [dbo].[MST_Material]([Category] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_MST_Material_MaterialName] ON [dbo].[MST_Material]([MaterialName] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_MST_Unit_UnitName] ON [dbo].[MST_Unit]([UnitName] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_MST_UserWiseConstructionSite_SiteID] ON [dbo].[MST_UserWiseConstructionSite]([SiteID] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_MST_UserWiseConstructionSite_UserID] ON [dbo].[MST_UserWiseConstructionSite]([UserID] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_MST_Vendor_VendorName] ON [dbo].[MST_Vendor]([VendorName] ASC);
GO
CREATE UNIQUE NONCLUSTERED INDEX [UQ_Vendor_GSTNumber] ON [dbo].[MST_Vendor]([GSTNumber] ASC) WHERE ([GSTNumber] IS NOT NULL);
GO
CREATE NONCLUSTERED INDEX [IX_MST_WorkTypes_WorkTypeName] ON [dbo].[MST_WorkTypes]([WorkTypeName] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_OPE_Attachment_EntityID] ON [dbo].[OPE_Attachment]([EntityID] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_OPE_Attachment_EntityType] ON [dbo].[OPE_Attachment]([EntityType] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_OPE_Attachment_UploadedByUserID] ON [dbo].[OPE_Attachment]([UploadedByUserID] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_OPE_ICJ_MaterialID] ON [dbo].[OPE_ICJ]([MaterialID] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_OPE_ICJ_ReferenceID] ON [dbo].[OPE_ICJ]([ReferenceID] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_OPE_ICJ_ReferenceNumber] ON [dbo].[OPE_ICJ]([ReferenceNumber] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_OPE_ICJ_SiteID] ON [dbo].[OPE_ICJ]([SiteID] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_OPE_ICJ_TransactionDate] ON [dbo].[OPE_ICJ]([TransactionDate] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_OPE_ICJ_TransactionType] ON [dbo].[OPE_ICJ]([TransactionType] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_OPE_MaterialConsumption_ApprovedByUserID] ON [dbo].[OPE_MaterialConsumption]([ApprovedByUserID] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_OPE_MaterialConsumption_ConsumptionDate] ON [dbo].[OPE_MaterialConsumption]([ConsumptionDate] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_OPE_MaterialConsumption_MaterialID] ON [dbo].[OPE_MaterialConsumption]([MaterialID] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_OPE_MaterialConsumption_SiteID] ON [dbo].[OPE_MaterialConsumption]([SiteID] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_OPE_MaterialConsumption_WorkTypeID] ON [dbo].[OPE_MaterialConsumption]([WorkTypeID] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_OPE_MaterialReceipt_MaterialID] ON [dbo].[OPE_MaterialReceipt]([MaterialID] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_OPE_MaterialReceipt_ReceiptDate] ON [dbo].[OPE_MaterialReceipt]([ReceiptDate] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_OPE_MaterialReceipt_SiteID] ON [dbo].[OPE_MaterialReceipt]([SiteID] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_OPE_MaterialReceipt_UnitID] ON [dbo].[OPE_MaterialReceipt]([UnitID] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_OPE_MaterialReceipt_VendorID] ON [dbo].[OPE_MaterialReceipt]([VendorID] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_OPE_MaterialTransfer_ApprovedByUserID] ON [dbo].[OPE_MaterialTransfer]([ApprovedByUserID] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_OPE_MaterialTransfer_FromSiteID] ON [dbo].[OPE_MaterialTransfer]([FromSiteID] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_OPE_MaterialTransfer_MaterialID] ON [dbo].[OPE_MaterialTransfer]([MaterialID] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_OPE_MaterialTransfer_ToSiteID] ON [dbo].[OPE_MaterialTransfer]([ToSiteID] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_OPE_MaterialTransfer_TransferDate] ON [dbo].[OPE_MaterialTransfer]([TransferDate] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_OPE_VendorPayment_ApprovedByUserID] ON [dbo].[OPE_VendorPayment]([ApprovedByUserID] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_OPE_VendorPayment_PaymentDate] ON [dbo].[OPE_VendorPayment]([PaymentDate] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_OPE_VendorPayment_PaymentMode] ON [dbo].[OPE_VendorPayment]([PaymentMode] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_OPE_VendorPayment_VendorID] ON [dbo].[OPE_VendorPayment]([VendorID] ASC);
GO
CREATE NONCLUSTERED INDEX [IX_SEC_User_Role] ON [dbo].[SEC_User]([Role] ASC);
GO

-- =============================================
-- Check Constraints (Initial - will be updated by migrations)
-- =============================================
-- Note: CHK_Site_Pincode will be updated by Migration 001
-- Note: ReceivedByPerson column will be added by Migration 002
ALTER TABLE [dbo].[MST_ConstructionSite]  WITH CHECK ADD  CONSTRAINT [CHK_Site_Pincode] CHECK  ((datalength([Pincode])=(12) AND NOT ([Pincode]) collate Latin1_General_100_BIN2 like '%[^0-9]%'));
GO
ALTER TABLE [dbo].[MST_ConstructionSite] CHECK CONSTRAINT [CHK_Site_Pincode];
GO
ALTER TABLE [dbo].[MST_Vendor]  WITH CHECK ADD  CONSTRAINT [CHK_Vendor_Pincode] CHECK  ((datalength([Pincode])=(12) AND NOT ([Pincode]) collate Latin1_General_100_BIN2 like '%[^0-9]%'));
GO
ALTER TABLE [dbo].[MST_Vendor] CHECK CONSTRAINT [CHK_Vendor_Pincode];
GO
ALTER TABLE [dbo].[OPE_Attachment]  WITH CHECK ADD  CONSTRAINT [chk_attachment_entity_type] CHECK  (([EntityType]=N'VendorPayment' OR [EntityType]=N'MaterialConsumption' OR [EntityType]=N'MaterialTransfer' OR [EntityType]=N'MaterialReceipt'));
GO
ALTER TABLE [dbo].[OPE_Attachment] CHECK CONSTRAINT [chk_attachment_entity_type];
GO
ALTER TABLE [dbo].[OPE_ICJ]  WITH CHECK ADD  CONSTRAINT [chk_icj_transaction_type] CHECK  (([TransactionType]=N'Consumption' OR [TransactionType]=N'TransferOut' OR [TransactionType]=N'TransferIn' OR [TransactionType]=N'Receipt'));
GO
ALTER TABLE [dbo].[OPE_ICJ] CHECK CONSTRAINT [chk_icj_transaction_type];
GO
ALTER TABLE [dbo].[OPE_MaterialConsumption]  WITH CHECK ADD  CONSTRAINT [chk_consumption_quantity] CHECK  (([Quantity]>(0)));
GO
ALTER TABLE [dbo].[OPE_MaterialConsumption] CHECK CONSTRAINT [chk_consumption_quantity];
GO
ALTER TABLE [dbo].[OPE_MaterialReceipt]  WITH CHECK ADD  CONSTRAINT [chk_receipt_quantity] CHECK  (([Quantity]>(0)));
GO
ALTER TABLE [dbo].[OPE_MaterialReceipt] CHECK CONSTRAINT [chk_receipt_quantity];
GO
ALTER TABLE [dbo].[OPE_MaterialReceipt]  WITH CHECK ADD  CONSTRAINT [chk_receipt_rate] CHECK  (([Rate]>(0)));
GO
ALTER TABLE [dbo].[OPE_MaterialReceipt] CHECK CONSTRAINT [chk_receipt_rate];
GO
ALTER TABLE [dbo].[OPE_MaterialTransfer]  WITH CHECK ADD  CONSTRAINT [chk_transfer_quantity] CHECK  (([Quantity]>(0)));
GO
ALTER TABLE [dbo].[OPE_MaterialTransfer] CHECK CONSTRAINT [chk_transfer_quantity];
GO
ALTER TABLE [dbo].[OPE_VendorPayment]  WITH CHECK ADD  CONSTRAINT [chk_payment_amount] CHECK  (([Amount]>(0)));
GO
ALTER TABLE [dbo].[OPE_VendorPayment] CHECK CONSTRAINT [chk_payment_amount];
GO
ALTER TABLE [dbo].[OPE_VendorPayment]  WITH CHECK ADD  CONSTRAINT [chk_payment_mode] CHECK  (([PaymentMode]=N'UPI' OR [PaymentMode]=N'RTGS' OR [PaymentMode]=N'NEFT' OR [PaymentMode]=N'Cheque' OR [PaymentMode]=N'Cash'));
GO
ALTER TABLE [dbo].[OPE_VendorPayment] CHECK CONSTRAINT [chk_payment_mode];
GO
ALTER TABLE [dbo].[SEC_User]  WITH CHECK ADD  CONSTRAINT [CHK_User_Email] CHECK  (([Email] like '%_@_%._%' AND NOT [Email] like '% %' AND (len([Email])-len(replace([Email],'@','')))=(1)));
GO
ALTER TABLE [dbo].[SEC_User] CHECK CONSTRAINT [CHK_User_Email];
GO
ALTER TABLE [dbo].[SEC_User]  WITH CHECK ADD  CONSTRAINT [CHK_User_Mobile] CHECK  ((datalength([Mobile])=(20) AND NOT ([Mobile]) collate Latin1_General_100_BIN2 like '%[^0-9]%'));
GO
ALTER TABLE [dbo].[SEC_User] CHECK CONSTRAINT [CHK_User_Mobile];
GO
ALTER TABLE [dbo].[SEC_User]  WITH CHECK ADD  CONSTRAINT [CHK_User_Role] CHECK  (([Role]=N'Accountant' OR [Role]=N'SiteSupervisor' OR [Role]=N'Admin'));
GO
ALTER TABLE [dbo].[SEC_User] CHECK CONSTRAINT [CHK_User_Role];
GO

-- =============================================
-- Foreign Keys
-- =============================================
ALTER TABLE [dbo].[MST_UserWiseConstructionSite]  WITH CHECK ADD  CONSTRAINT [fk_user_site_site] FOREIGN KEY([SiteID]) REFERENCES [dbo].[MST_ConstructionSite] ([SiteID]) ON UPDATE CASCADE ON DELETE CASCADE;
GO
ALTER TABLE [dbo].[MST_UserWiseConstructionSite] CHECK CONSTRAINT [fk_user_site_site];
GO
ALTER TABLE [dbo].[MST_UserWiseConstructionSite]  WITH CHECK ADD  CONSTRAINT [fk_user_site_user] FOREIGN KEY([UserID]) REFERENCES [dbo].[SEC_User] ([UserID]) ON UPDATE CASCADE ON DELETE CASCADE;
GO
ALTER TABLE [dbo].[MST_UserWiseConstructionSite] CHECK CONSTRAINT [fk_user_site_user];
GO
ALTER TABLE [dbo].[OPE_Attachment]  WITH CHECK ADD  CONSTRAINT [fk_attachment_uploaded_by] FOREIGN KEY([UploadedByUserID]) REFERENCES [dbo].[SEC_User] ([UserID]) ON UPDATE CASCADE ON DELETE SET NULL;
GO
ALTER TABLE [dbo].[OPE_Attachment] CHECK CONSTRAINT [fk_attachment_uploaded_by];
GO
ALTER TABLE [dbo].[OPE_ICJ]  WITH CHECK ADD  CONSTRAINT [fk_icj_material] FOREIGN KEY([MaterialID]) REFERENCES [dbo].[MST_Material] ([MaterialID]) ON UPDATE CASCADE;
GO
ALTER TABLE [dbo].[OPE_ICJ] CHECK CONSTRAINT [fk_icj_material];
GO
ALTER TABLE [dbo].[OPE_ICJ]  WITH CHECK ADD  CONSTRAINT [fk_icj_site] FOREIGN KEY([SiteID]) REFERENCES [dbo].[MST_ConstructionSite] ([SiteID]) ON UPDATE CASCADE;
GO
ALTER TABLE [dbo].[OPE_ICJ] CHECK CONSTRAINT [fk_icj_site];
GO
ALTER TABLE [dbo].[OPE_MaterialConsumption]  WITH CHECK ADD  CONSTRAINT [fk_consumption_approved_by] FOREIGN KEY([ApprovedByUserID]) REFERENCES [dbo].[SEC_User] ([UserID]) ON UPDATE CASCADE ON DELETE SET NULL;
GO
ALTER TABLE [dbo].[OPE_MaterialConsumption] CHECK CONSTRAINT [fk_consumption_approved_by];
GO
ALTER TABLE [dbo].[OPE_MaterialConsumption]  WITH CHECK ADD  CONSTRAINT [fk_consumption_material] FOREIGN KEY([MaterialID]) REFERENCES [dbo].[MST_Material] ([MaterialID]) ON UPDATE CASCADE;
GO
ALTER TABLE [dbo].[OPE_MaterialConsumption] CHECK CONSTRAINT [fk_consumption_material];
GO
ALTER TABLE [dbo].[OPE_MaterialConsumption]  WITH CHECK ADD  CONSTRAINT [fk_consumption_site] FOREIGN KEY([SiteID]) REFERENCES [dbo].[MST_ConstructionSite] ([SiteID]) ON UPDATE CASCADE;
GO
ALTER TABLE [dbo].[OPE_MaterialConsumption] CHECK CONSTRAINT [fk_consumption_site];
GO
ALTER TABLE [dbo].[OPE_MaterialConsumption]  WITH CHECK ADD  CONSTRAINT [fk_consumption_work_type] FOREIGN KEY([WorkTypeID]) REFERENCES [dbo].[MST_WorkTypes] ([WorkTypeID]) ON UPDATE CASCADE ON DELETE SET NULL;
GO
ALTER TABLE [dbo].[OPE_MaterialConsumption] CHECK CONSTRAINT [fk_consumption_work_type];
GO
ALTER TABLE [dbo].[OPE_MaterialReceipt]  WITH CHECK ADD  CONSTRAINT [fk_receipt_approved_by] FOREIGN KEY([ApprovedByUserID]) REFERENCES [dbo].[SEC_User] ([UserID]) ON UPDATE CASCADE ON DELETE SET NULL;
GO
ALTER TABLE [dbo].[OPE_MaterialReceipt] CHECK CONSTRAINT [fk_receipt_approved_by];
GO
ALTER TABLE [dbo].[OPE_MaterialReceipt]  WITH CHECK ADD  CONSTRAINT [fk_receipt_material] FOREIGN KEY([MaterialID]) REFERENCES [dbo].[MST_Material] ([MaterialID]) ON UPDATE CASCADE;
GO
ALTER TABLE [dbo].[OPE_MaterialReceipt] CHECK CONSTRAINT [fk_receipt_material];
GO
ALTER TABLE [dbo].[OPE_MaterialReceipt]  WITH CHECK ADD  CONSTRAINT [fk_receipt_site] FOREIGN KEY([SiteID]) REFERENCES [dbo].[MST_ConstructionSite] ([SiteID]) ON UPDATE CASCADE;
GO
ALTER TABLE [dbo].[OPE_MaterialReceipt] CHECK CONSTRAINT [fk_receipt_site];
GO
ALTER TABLE [dbo].[OPE_MaterialReceipt]  WITH CHECK ADD  CONSTRAINT [fk_receipt_unit] FOREIGN KEY([UnitID]) REFERENCES [dbo].[MST_Unit] ([UnitID]) ON UPDATE CASCADE;
GO
ALTER TABLE [dbo].[OPE_MaterialReceipt] CHECK CONSTRAINT [fk_receipt_unit];
GO
ALTER TABLE [dbo].[OPE_MaterialReceipt]  WITH CHECK ADD  CONSTRAINT [fk_receipt_vendor] FOREIGN KEY([VendorID]) REFERENCES [dbo].[MST_Vendor] ([VendorID]) ON UPDATE CASCADE;
GO
ALTER TABLE [dbo].[OPE_MaterialReceipt] CHECK CONSTRAINT [fk_receipt_vendor];
GO
ALTER TABLE [dbo].[OPE_MaterialTransfer]  WITH CHECK ADD  CONSTRAINT [fk_transfer_approved_by] FOREIGN KEY([ApprovedByUserID]) REFERENCES [dbo].[SEC_User] ([UserID]) ON UPDATE CASCADE ON DELETE SET NULL;
GO
ALTER TABLE [dbo].[OPE_MaterialTransfer] CHECK CONSTRAINT [fk_transfer_approved_by];
GO
ALTER TABLE [dbo].[OPE_MaterialTransfer]  WITH CHECK ADD  CONSTRAINT [fk_transfer_from_site] FOREIGN KEY([FromSiteID]) REFERENCES [dbo].[MST_ConstructionSite] ([SiteID]);
GO
ALTER TABLE [dbo].[OPE_MaterialTransfer] CHECK CONSTRAINT [fk_transfer_from_site];
GO
ALTER TABLE [dbo].[OPE_MaterialTransfer]  WITH CHECK ADD  CONSTRAINT [fk_transfer_material] FOREIGN KEY([MaterialID]) REFERENCES [dbo].[MST_Material] ([MaterialID]) ON UPDATE CASCADE;
GO
ALTER TABLE [dbo].[OPE_MaterialTransfer] CHECK CONSTRAINT [fk_transfer_material];
GO
ALTER TABLE [dbo].[OPE_MaterialTransfer]  WITH CHECK ADD  CONSTRAINT [fk_transfer_to_site] FOREIGN KEY([ToSiteID]) REFERENCES [dbo].[MST_ConstructionSite] ([SiteID]);
GO
ALTER TABLE [dbo].[OPE_MaterialTransfer] CHECK CONSTRAINT [fk_transfer_to_site];
GO
ALTER TABLE [dbo].[OPE_VendorPayment]  WITH CHECK ADD  CONSTRAINT [fk_payment_approved_by] FOREIGN KEY([ApprovedByUserID]) REFERENCES [dbo].[SEC_User] ([UserID]) ON UPDATE CASCADE ON DELETE SET NULL;
GO
ALTER TABLE [dbo].[OPE_VendorPayment] CHECK CONSTRAINT [fk_payment_approved_by];
GO
ALTER TABLE [dbo].[OPE_VendorPayment]  WITH CHECK ADD  CONSTRAINT [fk_payment_vendor] FOREIGN KEY([VendorID]) REFERENCES [dbo].[MST_Vendor] ([VendorID]) ON UPDATE CASCADE;
GO
ALTER TABLE [dbo].[OPE_VendorPayment] CHECK CONSTRAINT [fk_payment_vendor];
GO

-- =============================================
-- Triggers
-- =============================================
CREATE TRIGGER [dbo].[TRG_MST_ConstructionSite_ModifiedDate]
ON [dbo].[MST_ConstructionSite] AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF TRIGGER_NESTLEVEL(@@PROCID) > 1 RETURN;
    IF UPDATE(ModifiedDate) RETURN;
    UPDATE T SET ModifiedDate = SYSDATETIME()
    FROM dbo.MST_ConstructionSite AS T INNER JOIN inserted AS I ON T.SiteID = I.SiteID;
END;
GO
ALTER TABLE [dbo].[MST_ConstructionSite] ENABLE TRIGGER [TRG_MST_ConstructionSite_ModifiedDate];
GO

CREATE TRIGGER [dbo].[TRG_MST_Material_ModifiedDate]
ON [dbo].[MST_Material] AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF TRIGGER_NESTLEVEL(@@PROCID) > 1 RETURN;
    IF UPDATE(ModifiedDate) RETURN;
    UPDATE T SET ModifiedDate = SYSDATETIME()
    FROM dbo.MST_Material AS T INNER JOIN inserted AS I ON T.MaterialID = I.MaterialID;
END;
GO
ALTER TABLE [dbo].[MST_Material] ENABLE TRIGGER [TRG_MST_Material_ModifiedDate];
GO

CREATE TRIGGER [dbo].[TRG_MST_Unit_ModifiedDate]
ON [dbo].[MST_Unit] AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF TRIGGER_NESTLEVEL(@@PROCID) > 1 RETURN;
    IF UPDATE(ModifiedDate) RETURN;
    UPDATE T SET ModifiedDate = SYSDATETIME()
    FROM dbo.MST_Unit AS T INNER JOIN inserted AS I ON T.UnitID = I.UnitID;
END;
GO
ALTER TABLE [dbo].[MST_Unit] ENABLE TRIGGER [TRG_MST_Unit_ModifiedDate];
GO

CREATE TRIGGER [dbo].[TRG_MST_UserWiseConstructionSite_ModifiedDate]
ON [dbo].[MST_UserWiseConstructionSite] AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF TRIGGER_NESTLEVEL(@@PROCID) > 1 RETURN;
    IF UPDATE(ModifiedDate) RETURN;
    UPDATE T SET ModifiedDate = SYSDATETIME()
    FROM dbo.MST_UserWiseConstructionSite AS T INNER JOIN inserted AS I ON T.UserSiteID = I.UserSiteID;
END;
GO
ALTER TABLE [dbo].[MST_UserWiseConstructionSite] ENABLE TRIGGER [TRG_MST_UserWiseConstructionSite_ModifiedDate];
GO

CREATE TRIGGER [dbo].[TRG_MST_Vendor_ModifiedDate]
ON [dbo].[MST_Vendor] AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF TRIGGER_NESTLEVEL(@@PROCID) > 1 RETURN;
    IF UPDATE(ModifiedDate) RETURN;
    UPDATE T SET ModifiedDate = SYSDATETIME()
    FROM dbo.MST_Vendor AS T INNER JOIN inserted AS I ON T.VendorID = I.VendorID;
END;
GO
ALTER TABLE [dbo].[MST_Vendor] ENABLE TRIGGER [TRG_MST_Vendor_ModifiedDate];
GO

CREATE TRIGGER [dbo].[TRG_MST_WorkTypes_ModifiedDate]
ON [dbo].[MST_WorkTypes] AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF TRIGGER_NESTLEVEL(@@PROCID) > 1 RETURN;
    IF UPDATE(ModifiedDate) RETURN;
    UPDATE T SET ModifiedDate = SYSDATETIME()
    FROM dbo.MST_WorkTypes AS T INNER JOIN inserted AS I ON T.WorkTypeID = I.WorkTypeID;
END;
GO
ALTER TABLE [dbo].[MST_WorkTypes] ENABLE TRIGGER [TRG_MST_WorkTypes_ModifiedDate];
GO

CREATE TRIGGER [dbo].[TRG_OPE_MaterialConsumption_ModifiedDate]
ON [dbo].[OPE_MaterialConsumption] AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF TRIGGER_NESTLEVEL(@@PROCID) > 1 RETURN;
    IF UPDATE(ModifiedDate) RETURN;
    UPDATE T SET ModifiedDate = SYSDATETIME()
    FROM dbo.OPE_MaterialConsumption AS T INNER JOIN inserted AS I ON T.ConsumptionID = I.ConsumptionID;
END;
GO
ALTER TABLE [dbo].[OPE_MaterialConsumption] ENABLE TRIGGER [TRG_OPE_MaterialConsumption_ModifiedDate];
GO

CREATE TRIGGER [dbo].[TRG_OPE_MaterialReceipt_ModifiedDate]
ON [dbo].[OPE_MaterialReceipt] AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF TRIGGER_NESTLEVEL(@@PROCID) > 1 RETURN;
    IF UPDATE(ModifiedDate) RETURN;
    UPDATE T SET ModifiedDate = SYSDATETIME()
    FROM dbo.OPE_MaterialReceipt AS T INNER JOIN inserted AS I ON T.ReceiptID = I.ReceiptID;
END;
GO
ALTER TABLE [dbo].[OPE_MaterialReceipt] ENABLE TRIGGER [TRG_OPE_MaterialReceipt_ModifiedDate];
GO

CREATE TRIGGER [dbo].[TRG_OPE_MaterialTransfer_ModifiedDate]
ON [dbo].[OPE_MaterialTransfer] AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF TRIGGER_NESTLEVEL(@@PROCID) > 1 RETURN;
    IF UPDATE(ModifiedDate) RETURN;
    UPDATE T SET ModifiedDate = SYSDATETIME()
    FROM dbo.OPE_MaterialTransfer AS T INNER JOIN inserted AS I ON T.TransferID = I.TransferID;
END;
GO
ALTER TABLE [dbo].[OPE_MaterialTransfer] ENABLE TRIGGER [TRG_OPE_MaterialTransfer_ModifiedDate];
GO

CREATE TRIGGER [dbo].[TRG_OPE_VendorPayment_ModifiedDate]
ON [dbo].[OPE_VendorPayment] AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF TRIGGER_NESTLEVEL(@@PROCID) > 1 RETURN;
    IF UPDATE(ModifiedDate) RETURN;
    UPDATE T SET ModifiedDate = SYSDATETIME()
    FROM dbo.OPE_VendorPayment AS T INNER JOIN inserted AS I ON T.PaymentID = I.PaymentID;
END;
GO
ALTER TABLE [dbo].[OPE_VendorPayment] ENABLE TRIGGER [TRG_OPE_VendorPayment_ModifiedDate];
GO

CREATE TRIGGER [dbo].[TRG_SEC_User_ModifiedDate]
ON [dbo].[SEC_User] AFTER UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF TRIGGER_NESTLEVEL(@@PROCID) > 1 RETURN;
    IF UPDATE(ModifiedDate) RETURN;
    UPDATE T SET ModifiedDate = SYSDATETIME()
    FROM dbo.SEC_User AS T INNER JOIN inserted AS I ON T.UserID = I.UserID;
END;
GO
ALTER TABLE [dbo].[SEC_User] ENABLE TRIGGER [TRG_SEC_User_ModifiedDate];
GO