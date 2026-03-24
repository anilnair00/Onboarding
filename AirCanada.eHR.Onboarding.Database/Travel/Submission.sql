CREATE TABLE [Travel].[Submission]
(
	[Id] UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
	[EmployeeId] VARCHAR(10) NOT NULL,
	[SubmittedOn] DATETIME NOT NULL DEFAULT GETUTCDATE(),
	[ApprovedOn] DATETIME NULL,
	[ApprovedBy] VARCHAR(10) NULL,
	[Status] VARCHAR(10) NOT NULL DEFAULT 'PENDING',

	CONSTRAINT [PK_Submission] PRIMARY KEY NONCLUSTERED ([Id]),
	CONSTRAINT [FK_Submission_ToEmployeeProfile] FOREIGN KEY ([EmployeeId]) REFERENCES [Personal].[EmployeeProfile] ([EmployeeId]),
	CONSTRAINT [CK_SubmissionStatus] CHECK ([Status] IN ('PENDING', 'COMPLETED'))
)
