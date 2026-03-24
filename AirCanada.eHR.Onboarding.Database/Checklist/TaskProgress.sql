CREATE TABLE [Checklist].[TaskProgress]
(
	[Id] UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(), 
    [TaskId] INT NOT NULL, 
    [EmployeeId] VARCHAR(10) NOT NULL, 
    [StartedOn] DATETIME2 NOT NULL, 
    [CompletedOn] DATETIME2 NULL,

    CONSTRAINT [PK_TaskProgress] PRIMARY KEY NONCLUSTERED ([Id]),
    CONSTRAINT [FK_TaskProgress_ToTask] FOREIGN KEY ([TaskId]) REFERENCES Checklist.Task ([Id]),
    CONSTRAINT [FK_TaskProgress_ToEmployeeProfile] FOREIGN KEY ([EmployeeId]) REFERENCES Personal.EmployeeProfile ([EmployeeId])
)
