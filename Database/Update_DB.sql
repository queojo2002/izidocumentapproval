USE [Htex_V2];

-- 12/11/2025
ALTER TABLE TaskManagements ALTER COLUMN [Name] NVARCHAR(MAX);
ALTER TABLE TaskManagements ALTER COLUMN [Content] NVARCHAR(MAX);
ALTER TABLE TaskExtends ALTER COLUMN [Note] NVARCHAR(MAX);
ALTER TABLE TaskExtends ALTER COLUMN [ApproverNote] NVARCHAR(MAX);

-- 12/11/2025
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('Comment') AND type = 'U')
BEGIN
    CREATE TABLE Comment (
        Id UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
        ParentId UNIQUEIDENTIFIER NULL,
        ItemId UNIQUEIDENTIFIER NOT NULL,
        UserId UNIQUEIDENTIFIER NOT NULL,
        [Content] NVARCHAR(MAX) NULL,
        IsDeleted BIT NOT NULL DEFAULT 0,
        CreatedAt DATETIME2(3) NULL DEFAULT SYSDATETIME(),
        UpdatedAt DATETIME2(3) NULL
    );
END;
GO

-- 12/11/2025
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('CommentLike') AND type = 'U')
BEGIN
    CREATE TABLE CommentLike (
        Id UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
        CommentId UNIQUEIDENTIFIER NOT NULL,
        UserId UNIQUEIDENTIFIER NOT NULL,
        CreatedAt DATETIME2(3) NOT NULL DEFAULT SYSDATETIME()
    );
END;
GO

-- 12/11/2025
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('WorkflowDocument') AND type = 'U')
BEGIN
    CREATE TABLE WorkflowDocument (
        Id UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
        DocumentId UNIQUEIDENTIFIER NOT NULL,
        TemplateId UNIQUEIDENTIFIER NOT NULL,

        Created DATETIMEOFFSET(7) NULL,
        Modified DATETIMEOFFSET(7) NULL,

        CreatedById UNIQUEIDENTIFIER NULL,
        ModifiedById UNIQUEIDENTIFIER NULL,

        CreatedBy NVARCHAR(255) NULL,
        ModifiedBy NVARCHAR(255) NULL,

        CreatedByFullName NVARCHAR(255) NULL,
        ModifiedByFullName NVARCHAR(255) NULL,

        CONSTRAINT PK_WorkflowDocument PRIMARY KEY (Id)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'WorkflowDocumentHistory') AND type = 'U'
)
BEGIN
    CREATE TABLE WorkflowDocumentHistory (
        Id UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),

        CurrentStepId UNIQUEIDENTIFIER NOT NULL,
        WorkFlowInstanceId UNIQUEIDENTIFIER NOT NULL,
        UserAssignmentId UNIQUEIDENTIFIER NULL,
        UserId UNIQUEIDENTIFIER NOT NULL,

        TypeDocument NVARCHAR(10) NULL,
        Action NVARCHAR(MAX) NULL,
        Note NVARCHAR(MAX) NULL,
        Message NVARCHAR(MAX) NULL,

        Round SMALLINT NULL,

        IsCompleted BIT NOT NULL,
        IsTerminated BIT NOT NULL,
        IsRequestToChange BIT NOT NULL,
        IsAssignment BIT NOT NULL,

        Created DATETIMEOFFSET(7) NULL,
        Modified DATETIMEOFFSET(7) NULL,

        CreatedById UNIQUEIDENTIFIER NULL,
        ModifiedById UNIQUEIDENTIFIER NULL,

        CreatedBy NVARCHAR(255) NULL,
        ModifiedBy NVARCHAR(255) NULL,

        CreatedByFullName NVARCHAR(255) NULL,
        ModifiedByFullName NVARCHAR(255) NULL,

        CONSTRAINT PK_WorkflowDocumentHistory PRIMARY KEY (Id)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'WorkflowDocumentInstances') AND type = 'U'
)
BEGIN
    CREATE TABLE WorkflowDocumentInstances (
        Id UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),

        CurrentStepId UNIQUEIDENTIFIER NOT NULL,
        TemplateId UNIQUEIDENTIFIER NOT NULL,
        ItemId UNIQUEIDENTIFIER NOT NULL,
        UserId UNIQUEIDENTIFIER NOT NULL,

        TypeDocument NVARCHAR(10) NULL,
        InstancesName NVARCHAR(MAX) NULL,
        InstancesCode NVARCHAR(MAX) NULL,
        Message NVARCHAR(MAX) NULL,

        Round SMALLINT NULL,

        IsCompleted BIT NOT NULL,
        IsTerminated BIT NOT NULL,
        IsRequestToChange BIT NOT NULL,
        IsAssignment BIT NOT NULL,

        ApprovalDate DATETIME NULL,

        Created DATETIMEOFFSET(7) NULL,
        Modified DATETIMEOFFSET(7) NULL,

        CreatedById UNIQUEIDENTIFIER NULL,
        ModifiedById UNIQUEIDENTIFIER NULL,

        CreatedBy NVARCHAR(255) NULL,
        ModifiedBy NVARCHAR(255) NULL,

        CreatedByFullName NVARCHAR(255) NULL,
        ModifiedByFullName NVARCHAR(255) NULL,

        CONSTRAINT PK_WorkflowDocumentInstances PRIMARY KEY (Id)
    );
END;
GO

UPDATE Navigation SET MenuName = N'Danh mục văn bản' WHERE MenuName = N'Quản trị văn bản';
UPDATE MappingMenu SET MenuName = N'Danh mục văn bản' WHERE MenuName = N'Quản trị văn bản';

UPDATE Navigation SET MenuName = N'Danh mục kế toán' WHERE MenuName = N'Quản trị kế toán';
UPDATE MappingMenu SET MenuName = N'Danh mục kế toán' WHERE MenuName = N'Quản trị kế toán';

UPDATE Navigation SET MenuName = N'Quản lý ứng dụng' WHERE MenuName = N'Quản trị ứng dụng';
UPDATE MappingMenu SET MenuName = N'Quản lý ứng dụng' WHERE MenuName = N'Quản trị ứng dụng';

UPDATE Navigation SET MenuName = N'Quản lý hệ thống' WHERE MenuName = N'Quản trị hệ thống';
UPDATE MappingMenu SET MenuName = N'Quản lý hệ thống' WHERE MenuName = N'Quản trị hệ thống';

UPDATE Navigation SET IdParent = '949f028e-3158-46a4-acf9-77d9c23d911e' WHERE Id = 'fa75879a-ecbd-463e-9a70-f6a4017855e9';
UPDATE MappingMenu SET IdParent = '949f028e-3158-46a4-acf9-77d9c23d911e' WHERE IdMenu = 'fa75879a-ecbd-463e-9a70-f6a4017855e9';

DELETE FROM Navigation Where Id = '6a1a012e-4a49-47f9-8d56-ccbab51ed823'
DELETE FROM MappingMenu Where IdMenu = '6a1a012e-4a49-47f9-8d56-ccbab51ed823'
-- 12/11/2025
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GeneralInformation]') AND type = 'U'
)
BEGIN
    CREATE TABLE [dbo].[GeneralInformation] (
        [Id] UNIQUEIDENTIFIER NOT NULL
            CONSTRAINT PK_GeneralInformation PRIMARY KEY
            DEFAULT NEWID(),

        [OrganizationName] NVARCHAR(255) NOT NULL,

        [TaxCode] NVARCHAR(50) NULL,
        [BankAccount] NVARCHAR(100) NULL,
        [Address] NVARCHAR(500) NULL,
        [Phone] NVARCHAR(50) NULL,
        [Email] NVARCHAR(255) NULL,
        [WorkingTime] NVARCHAR(100) NULL,
        [Copyright] NVARCHAR(255) NULL,

        [Logo] VARBINARY(MAX) NULL,

        [Created] DATETIMEOFFSET(7) NULL,
        [Modified] DATETIMEOFFSET(7) NULL,

        [CreatedById] UNIQUEIDENTIFIER NULL,
        [ModifiedById] UNIQUEIDENTIFIER NULL,

        [CreatedBy] NVARCHAR(255) NULL,
        [ModifiedBy] NVARCHAR(255) NULL,

        [CreatedByFullName] NVARCHAR(255) NULL,
        [ModifiedByFullName] NVARCHAR(255) NULL
    );
END;
GO

ALTER TABLE TaskManagements ADD WorkflowInstanceId UNIQUEIDENTIFIER NULL, WorkflowStepId UNIQUEIDENTIFIER NULL;



ALTER TABLE TaskManagements
ADD WorkflowInstanceId UNIQUEIDENTIFIER NULL,
    WorkflowStepId UNIQUEIDENTIFIER NULL;

--24/12/2025

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'WorkflowForward') AND type = 'U'
)
BEGIN
    CREATE TABLE WorkflowForward
    (
        Id UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),

        WorkflowStepId UNIQUEIDENTIFIER NOT NULL,
        WorkFlowInstanceId UNIQUEIDENTIFIER NOT NULL,

        ForwardUserId UNIQUEIDENTIFIER NOT NULL,   -- người được chuyển tiếp
        RequestUserId UNIQUEIDENTIFIER NOT NULL,   -- người chuyển tiếp

        Opinion NVARCHAR(MAX) NULL,
        OpinionStatus NVARCHAR(MAX) NULL,

        CreatedDate DATETIMEOFFSET(7) NULL,
        CommentedDate DATETIMEOFFSET(7) NULL,

        CONSTRAINT PK_WorkflowForward PRIMARY KEY (Id)
    );
END;
GO


IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE Name = N'IsSendForward' AND Object_ID = Object_ID(N'WorkflowHistory')
)
BEGIN
    ALTER TABLE WorkflowHistory
    ADD IsSendForward BIT NOT NULL DEFAULT 0;
END;
GO

---26/12/2025

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Delegate]') AND type = 'U'
)
BEGIN
    CREATE TABLE [dbo].[Delegate]
    (
        Id UNIQUEIDENTIFIER NOT NULL,
        AppId UNIQUEIDENTIFIER NOT NULL,

        FromUserId UNIQUEIDENTIFIER NOT NULL,
        ToUserId UNIQUEIDENTIFIER NOT NULL,

        FromDate DATETIMEOFFSET(7) NULL,
        ToDate DATETIMEOFFSET(7) NULL,

        Created DATETIMEOFFSET(7) NULL,
        Modified DATETIMEOFFSET(7) NULL,

        CreatedById UNIQUEIDENTIFIER NULL,
        ModifiedById UNIQUEIDENTIFIER NULL,

        CreatedBy NVARCHAR(255) NULL,
        ModifiedBy NVARCHAR(255) NULL,

        CreatedByFullName NVARCHAR(255) NULL,
        ModifiedByFullName NVARCHAR(255) NULL,

        CONSTRAINT PK_UserDelegation PRIMARY KEY (Id)
    );
END;
GO


ALTER TABLE TaskManagements ADD TaskType NVARCHAR(20) NULL;

---29/12/2025
ALTER TABLE WorkflowTemplate ADD Freedom bit NULL;
ALTER TABLE [dbo].[User] ADD WorkflowMessage NVARCHAR(MAX) NULL;

--- 02/01/2026
ALTER TABLE WorkflowStep ADD ApproveButton NVARCHAR(225) NULL;
ALTER TABLE WorkflowStep ADD RejectButton NVARCHAR(225) NULL;
ALTER TABLE WorkflowStep ADD RequestEditButton NVARCHAR(225) NULL;
ALTER TABLE WorkflowStep ADD ForwardButton NVARCHAR(225) NULL;

IF OBJECT_ID('dbo.Notification', 'U') IS NOT NULL
BEGIN
    DROP TABLE dbo.Notification;
END
GO

CREATE TABLE dbo.Notification
(
    Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,

    AppId UNIQUEIDENTIFIER NULL,
    ItemId UNIQUEIDENTIFIER NULL,
    DocumentIncomingTextId UNIQUEIDENTIFIER NULL,
    DocumentInternalTextId UNIQUEIDENTIFIER NULL,
    DocumentOutgoingTextId UNIQUEIDENTIFIER NULL,
    TaskManagementId UNIQUEIDENTIFIER NULL,
    WorkflowInstanceId UNIQUEIDENTIFIER NULL,
    WorkflowDocumentInstanceId UNIQUEIDENTIFIER NULL,

    UserId UNIQUEIDENTIFIER NOT NULL,

    Title NVARCHAR(MAX) NOT NULL,
    MainContent NVARCHAR(MAX) NOT NULL,

    SenderId UNIQUEIDENTIFIER NOT NULL,

    Url NVARCHAR(MAX) NOT NULL,

    IsRead BIT NOT NULL,

    ReadDate DATETIME NULL,
    CreatedDate DATETIME NULL,

    Status smallint NULL
);
GO

ALTER TABLE AppField ADD DefaultValue NVARCHAR(MAX) NULL;

--- 05/01/2026
ALTER TABLE WorkflowTemplate ADD FinalButton NVARCHAR(225) NULL;
ALTER TABLE WorkflowTemplate ADD StartButton NVARCHAR(225) NULL;
