USE master;
GO

DROP DATABASE IF EXISTS n_plus_1_demo;
GO

CREATE DATABASE n_plus_1_demo;
GO

USE n_plus_1_demo;
GO

CREATE TABLE Departments(
	DepartmentID INT IDENTITY(1,1) NOT NULL,
	Name NVARCHAR(50),
	PRIMARY KEY(DepartmentID)
); 

CREATE TABLE Employees(
	EmployeeID INT IDENTITY(1,1) NOT NULL,
	Name NVARCHAR(50),
	DepartmentID INT,
	PRIMARY KEY(EmployeeID),
	FOREIGN KEY(DepartmentID) REFERENCES Departments(DepartmentID)
); 

GO


INSERT INTO Departments(Name) 
VALUES 
	(N'IT'),
	(N'HR');

INSERT INTO Employees(Name, DepartmentID) 
VALUES 
	(N'John', 1),
	(N'Mary', 1),
	(N'Bob', 2);

GO
