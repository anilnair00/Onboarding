CREATE TABLE [Travel].[SubmissionDependent]
(
	[SubmissionId] UNIQUEIDENTIFIER NOT NULL,
	[DependentId] UNIQUEIDENTIFIER NOT NULL,

	CONSTRAINT [PK_SubmissionDependent] PRIMARY KEY NONCLUSTERED ([SubmissionId], [DependentId]),
	CONSTRAINT [FK_SubmissionDependent_ToSubmission] FOREIGN KEY ([SubmissionId]) REFERENCES [Travel].[Submission] ([Id]),
	CONSTRAINT [FK_SubmissionDependent_ToDependent] FOREIGN KEY ([DependentId]) REFERENCES [Travel].[Dependent] ([Id])
)
