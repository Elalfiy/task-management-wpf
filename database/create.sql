CREATE TABLE Users
(
	UserID INT IDENTITY(1,1) PRIMARY KEY,
	Name_ NVARCHAR(100),
	Email NVARCHAR(100) UNIQUE ,
	Password_ NVARCHAR(100),
	Role_ NVARCHAR(100)
);
INSERT INTO Users(Name_,Email,Password_,Role_) VALUES
('Youssef Elalfy', 'youssef@test.com', '123456', 'Manager'),
('Test Employee', 'employee@test.com', '123456', 'Employee'),
('Test User 1', 'user1@test.com', '123456', 'Employee'),
('Test User 2', 'user2@test.com', '123456', 'Employee'),
('Test User 3', 'user3@test.com', '123456', 'Employee'),
('Test User 4', 'user4@test.com', '123456', 'Manager'),
('Test User 5', 'user5@test.com', '123456', 'Employee'),
('Test User 6', 'user6@test.com', '123456', 'Employee'),
('Test User 7', 'user7@test.com', '123456', 'Manager'),
('Test User 8', 'user8@test.com', '123456', 'Employee'),
('Test User 9', 'user9@test.com', '123456', 'Manager');

CREATE TABLE Tasks
(
	TaskID INT IDENTITY(100,1) PRIMARY KEY,
	Title NVARCHAR(100),
	Description_ NVARCHAR(100),
	Status_ NVARCHAR(100),
	TaskUserID INT,
	FOREIGN KEY (TaskUserID) REFERENCES Users(UserID)
);
INSERT INTO Tasks (Title,Description_,Status_) VALUES
('frontend', 'finsh loginpage', 'pending'),
('backend', 'finish codebehind', 'in progress'),
('database', 'not finsh database', 'completed'),
('design', 'create homepage', 'pending'),
('testing', 'fiansh test loginfunction', 'in progress'),
('deployment', 'doesnt finsh app to server', 'completed'),
('api', 'integrate user authent', 'pending'),
('ui',' show components', 'in progress'),
('secure', 'hash pass', 'completed'),
('perform', 'check perfrom of app', 'pending');
