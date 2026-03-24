CREATE TABLE [Personal].[EmployeeProfile]
(
	[EmployeeId] VARCHAR(10) NOT NULL,
	[MaritalStatus] VARCHAR(10) NULL,
    [MaritalStatusEffectiveDate] DATE NULL,
    [MaritalStatusDocumentId] UNIQUEIDENTIFIER NULL,
    [IsCardRequested] BIT NOT NULL DEFAULT 0,
    [IsUniformRequired] BIT NOT NULL DEFAULT  0,

    [IsNewHire] BIT NOT NULL DEFAULT 0, 
    CONSTRAINT [PK_EmpoyeeProfile] PRIMARY KEY CLUSTERED ([EmployeeId]), 
    CONSTRAINT [CK_EmployeeProfile_MaritalStatus] CHECK ([MaritalStatus] IN ('SINGLE', 'MARRIED', 'C-LAW')),
    CONSTRAINT [FK_EmployeeProfile_ToAttachment] FOREIGN KEY ([MaritalStatusDocumentId]) REFERENCES [Checklist].[Attachment]([Id]),
)
