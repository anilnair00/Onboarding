PRINT N'Updating Task Blacklist'

SET IDENTITY_INSERT Checklist.TaskPopulationBlacklist ON

MERGE Checklist.TaskPopulationBlacklist t
USING (VALUES
	(1, 13, NULL, NULL, NULL, NULL, NULL, 't01', NULL, NULL, NULL, NULL),
	(2, 39, NULL, NULL, NULL, NULL, NULL, 't01', NULL, NULL, NULL, NULL),
	(3, 12, NULL, NULL, NULL, NULL, 'A', NULL, NULL, NULL, NULL, NULL),
	(4, 12, NULL, NULL, NULL, NULL, 'B', NULL, NULL, NULL, NULL, NULL),
	(5, 12, NULL, NULL, NULL, NULL, 'MD', NULL, NULL, NULL, NULL, NULL),
	(6, 12, NULL, NULL, NULL, NULL, 'SR', NULL, NULL, NULL, NULL, NULL),
	(7, 11, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'T', NULL, NULL),
	(8, 11, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'Q', NULL),
	(9, 11, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'R', NULL),
	(10, 11, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'NOB'),
	(11, 19, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'T', NULL, NULL),
	(12, 19, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'NOB'),
	(13, 20, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'T', NULL, NULL),
	(14, 20, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'Q', NULL),
	(15, 20, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'R', NULL),
	(16, 20, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'NOB'),
	(17, 21, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'T', NULL, NULL),
	(18, 21, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'Q', NULL),
	(19, 21, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'R', NULL),
	(20, 21, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'NOB'),
	(21, 22, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'T', NULL, NULL),
	(22, 22, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'Q', NULL),
	(23, 22, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'R', NULL),
	(24, 22, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'NOB'),
	(25, 23, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'T', NULL, NULL),
	(26, 23, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'Q', NULL),
	(27, 23, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'R', NULL),
	(28, 23, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'NOB'),
	(29, 24, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'T', NULL, NULL),
	(30, 24, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'Q', NULL),
	(31, 24, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'R', NULL),
	(32, 24, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'NOB'),
	(33, 25, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'T', NULL, NULL),
	(34, 25, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'NOB'),
	(35, 26, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'NOB'),
	(36, 27, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'NOB'),
	(37, 13, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'NOB'),
	(38, 14, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'NOB'),
	(39, 38, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'NOB'),
	(40, 39, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'NOB'),
	(41, 40, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, NULL, 'NOB'),
	(42, 12, NULL, NULL, NULL, NULL, NULL, 't01', NULL, NULL, NULL, NULL),
	(43, 30, NULL, NULL, NULL, NULL, NULL, 't01', NULL, NULL, NULL, NULL),
	(44, 46, NULL, NULL, NULL, NULL, 'A', NULL, NULL, NULL, NULL, NULL),
	(45, 46, NULL, NULL, NULL, NULL, 'B', NULL, NULL, NULL, NULL, NULL),
	(46, 46, NULL, NULL, NULL, NULL, 'MD', NULL, NULL, NULL, NULL, NULL),
	(47, 46, NULL, NULL, NULL, NULL, 'SR', NULL, NULL, NULL, NULL, NULL),
	(48, 48, NULL, NULL, NULL, NULL, NULL, 't01', NULL, NULL, NULL, NULL)
) AS s (
	[Id]
	, [TaskId]
	, [Country]
	, [StateProvince]
	, [Union]
	, [Branch]
	, [Band]
	, [Company]
	, [PensionPlan]
	, [EmploymentStatus]
	, [Status]
	, [BenefitStatus]) ON t.Id = s.Id
WHEN MATCHED THEN UPDATE SET
	TaskId = s.TaskId,
	Country = s.Country,
	StateProvince = s.StateProvince,
	[Union] = s.[Union],
	Branch = s.Branch,
	Band = s.Band,
	Company = s.Company,
	PensionPlan = s.PensionPlan,
	EmploymentStatus = s.EmploymentStatus,
	[Status] = s.[Status],
	[BenefitStatus] = s.[BenefitStatus]
WHEN NOT MATCHED BY TARGET THEN
	INSERT ([Id]
	, [TaskId]
	, [Country]
	, [StateProvince]
	, [Union]
	, [Branch]
	, [Band]
	, [Company]
	, [PensionPlan]
	, [EmploymentStatus]
	, [Status]
	, [BenefitStatus])
	VALUES (s.[Id]
	, s.[TaskId]
	, s.[Country]
	, s.[StateProvince]
	, s.[Union]
	, s.[Branch]
	, s.[Band]
	, s.[Company]
	, s.[PensionPlan]
	, s.[EmploymentStatus]
	, s.[Status]
	, s.[BenefitStatus])
WHEN NOT MATCHED BY SOURCE THEN DELETE
;

SET IDENTITY_INSERT Checklist.TaskPopulationBlacklist OFF