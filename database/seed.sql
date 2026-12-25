-- sample tasks for the test users
IF NOT EXISTS (SELECT 1 FROM Tasks)
INSERT INTO Tasks (Title, Description_, Status_, TaskUserID) VALUES
('Frontend', 'Finish the login page', 'Pending', 2),
('Backend', 'Finish the code behind', 'In Progress', 2),
('Database', 'Create the tables', 'Completed', 2),
('Design', 'Create the home page', 'Pending', 3),
('Testing', 'Test the login function', 'In Progress', 3),
('Deployment', 'Publish the app', 'Completed', 4),
('API', 'Connect user login', 'Pending', 5),
('UI', 'Show the components', 'In Progress', 5),
('Security', 'Hash the passwords', 'Completed', 6),
('Performance', 'Check the app speed', 'Pending', 7);
