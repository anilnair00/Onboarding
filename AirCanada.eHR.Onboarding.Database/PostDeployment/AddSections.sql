PRINT N'Updating Sections'
SET IDENTITY_INSERT Checklist.Section ON

MERGE Checklist.Section t
USING (VALUES
	(1, 'Onboarding', 1),
	(2, 'Personal Information', 2),
	(3, 'Employee ID Card', 3),
	(4, 'Pay Information', 4),
	(5, 'Benefits Program', 5),
	(6, 'Pension Contribution', 6),
	(7, 'Travel Privileges', 7),
	(8, 'Uniform Program', 9),
	(9, 'Governance Documents', 10),
	(10, 'Shine', 8)
) AS s (Id, Name, SortOrder) ON t.Id = s.Id
WHEN MATCHED THEN UPDATE SET t.Name = s.Name, SortOrder = s.SortOrder
WHEN NOT MATCHED BY TARGET THEN INSERT (Id, Name, SortOrder) VALUES (s.Id, s.Name, s.SortOrder)
WHEN NOT MATCHED BY SOURCE THEN DELETE
;

SET IDENTITY_INSERT Checklist.Section OFF
