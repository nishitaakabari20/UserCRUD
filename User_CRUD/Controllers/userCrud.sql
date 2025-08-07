create database UserCRUD

CREATE table UserTable(
UserId int primary key identity(1,1),
UserSID varchar(50),
UserName varchar(100) ,
Password varchar(100),
Email varchar(100),
PhoneNumber varchar(100),
Age int
);

CREATE table UserTables(
UserId int primary key identity(1,1),
UserSID varchar(50),
UserName varchar(100) ,
Password varchar(100),
Email varchar(100),
PhoneNumber varchar(100),
Age int
);
UPDATE UserTables
SET UserSID = 'User' + CAST(NEWID() AS VARCHAR(36)) ;


INSERT INTO UserTables (UserName, Password, Email, PhoneNumber, Age)
VALUES 
('Alice', 'alice123', 'alice@example.com', '9876543210', 25),
('Bob', 'bob456', 'bob@example.com', '8765432109', 30),
('Charlie', 'charlie789', 'charlie@example.com', '7654321098', 28);

select * from UserTables
