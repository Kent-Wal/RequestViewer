

INSERT INTO dbo.Requests (FirstName, LastName, Department, Request, TimeRequested)
VALUES
('Kent', 'Walden', 'Blast Furnace', 'Get status of something', GETDATE()),
('Kevin', 'Vu', 'Steelmaking', 'Get operations running', GETDATE()),
('Evan', 'Belontz', 'Human Resources', 'Hire a new intern', GETDATE());

SELECT * FROM dbo.Requests;

DELETE FROM dbo.Requests
WHERE Id IN (4, 5, 6);