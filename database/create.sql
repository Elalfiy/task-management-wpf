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
('youssef', 'youssef@gmail.com', '12345678', 'Employee'),
('yara', 'yara@gmail.com', '87654321', 'Employee'),
('ibrahim', 'ibrahim@gmail.com', 'password1', 'Employee'),
('hassan', 'hassan@gmail.com', 'password2', 'Manager'),
('farah', 'farah@gmail.com', 'abcd1234', 'Employee'),
('ahmed', 'ahmed@gmail.com', 'ahmed2023', 'Employee'),
('mariam', 'mariam@gmail.com', 'pass1234', 'Manager'),
('sara', 'sara@gmail.com', 'qwerty78', 'Employee'),
('khaled', 'khaled@gmail.com', 'password3', 'Manager');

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
