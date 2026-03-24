CREATE TABLE [Checklist].[Attachment]
(
	[Id] UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
	[EmployeeId] VARCHAR(10) NOT NULL,
	[AttachmentType] VARCHAR(10) NOT NULL,
	[SubmittedOn] DATETIME2 NOT NULL,
	[FileName] VARCHAR(256) NOT NULL,

	CONSTRAINT [PK_Attachment] PRIMARY KEY NONCLUSTERED ([Id]),
	CONSTRAINT [FK_Attachment_ToEmployeeProfile] FOREIGN KEY ([EmployeeId]) REFERENCES [Personal].[EmployeeProfile] ([EmployeeId]),
	CONSTRAINT [CK_Attachment_DocumentType] CHECK ([AttachmentType] IN ('MARRIAGE', 'AFFIDAVIT', 'BIRTH', 'FTAX', 'PTAX'))
)
