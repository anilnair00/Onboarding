CREATE TABLE [Travel].[Dependent]
(
	[Id] UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
	[EmployeeId] VARCHAR(10) NOT NULL,

	[FirstName] VARCHAR(50) NOT NULL,
    [MiddleName] VARCHAR(50) NULL,
    [LastName] VARCHAR(50) NOT NULL,
    [Relation] VARCHAR(10) NOT NULL,
    [DateOfBirth] DATETIME NOT NULL,
    [Gender] VARCHAR(10) NULL,
    [AttachmentId] UNIQUEIDENTIFIER NULL,

    CONSTRAINT [PK_Dependent_Id] PRIMARY KEY NONCLUSTERED ([Id]),
    CONSTRAINT [FK_Dependent_ToEmployeeTravelProfile] FOREIGN KEY ([EmployeeId]) REFERENCES [Personal].[EmployeeProfile]([EmployeeId]),
    CONSTRAINT [FK_Dependent_ToAttachment] FOREIGN KEY ([AttachmentId]) REFERENCES [Checklist].[Attachment]([Id]),
    CONSTRAINT [CK_Dependent_Relation] CHECK ([Relation] IN ('DAUGHTER','FDAUGHTER','FSON','SON','SCHILD','WDAUGHTER','WSON','EMPLOYEE','FATHER','MOTHER','SFATHER','SMOTHER','NPARTNER','NDDAUGHTER','NDSON','CMLAW','SSPOUSE','SPOUSE'))
)
