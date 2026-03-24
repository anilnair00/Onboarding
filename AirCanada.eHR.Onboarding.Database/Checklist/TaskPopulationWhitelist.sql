CREATE TABLE [Checklist].[TaskPopulationWhitelist]
(
	[Id] INT IDENTITY(1, 1) NOT NULL,
	[TaskId] INT NOT NULL,
	[Country] VARCHAR(5) NULL,
	[StateProvince] VARCHAR(5) NULL,
	[Union] VARCHAR(5) NULL,
	[Branch] VARCHAR(5) NULL,
	[Band] VARCHAR(5) NULL,
	[Company] VARCHAR(5) NULL,
	[PensionPlan] VARCHAR(5) NULL,
	[EmploymentStatus] VARCHAR(5) NULL,
	[Status] VARCHAR(5) NULL,
	[BenefitStatus] VARCHAR(5) NULL,

	CONSTRAINT [PK_TaskPopulationWhitelist] PRIMARY KEY CLUSTERED ([Id]),
	CONSTRAINT [FK_TaskPopulationWhitelist_ToTask] FOREIGN KEY ([TaskId]) REFERENCES [Checklist].[Task]([Id])
)
