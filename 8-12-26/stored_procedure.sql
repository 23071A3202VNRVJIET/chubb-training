--Amazon

--Amazon Order Delivered successfully:

--Stored Procedure{

--You should get a mail
--you should get a sms
--A feedback mail
--Update inventory to remove the item -- phone remove
--Delhivery / Bees -- Amazon has to update the delivery payment
--Replinish the items which are below threshold


--1.stored procedure 

CREATE PROCEDURE GetAllEmployees
AS
BEGIN
SELECT * FROM Employees;
END; 
GO

--execute stored procedure

Exec GetAllEmployees

--2. example

CREATE PROCEDURE GetEmployeesByDepartment
	@DepartmentID INT

AS
BEGIN
	SELECT *
	FROM Employees
	WHERE DepartmentID = @DepartmentID;
END;
GO

EXEC GetEmployeesByDepartment 101;

EXEC GetEmployeesByDepartment 102

EXEC GetEmployeesByDepartment 103;

--3. example
create procedure GetEmployeesBySalary
@MinSalary decimal(10,2),
@MaxSalary decimal(10,2)

as
begin
select EmployeeName, Salary
from Employees
where  Salary BETWEEN @MinSalary AND @MaxSalary;
end;
go

EXEC GetEmployeesBySalary 45000, 75000;

--4.example

CREATE PROCEDURE GetHighSalaryEmployees
@MinSalary DECIMAL(10,2) = 50000

AS
BEGIN
SELECT *
FROM Employees
WHERE Salary > @MinSalary;
END;
GO

Exec GetHighSalaryEmployees

Exec GetHighSalaryEmployees 70000


--5.example
CREATE PROCEDURE AddEmployee
@EmployeeName VARCHAR(100),
@Salary DECIMAL(10,2),
@DepartmentID INT

AS
BEGIN
INSERT INTO Employees
(EmployeeName,Salary, DepartmentID)
VALUES
(@EmployeeName, @Salary, @DepartmentID);

END;
GO

EXEC AddEmployee 'Joseph', 55000, 1;

EXEC AddEmployee 'Ananya', 65000, 2;

--6.example
CREATE PROCEDURE FindEmployee
@EmployeeID INT

AS
BEGIN
	IF EXISTS (
		SELECT 1
		FROM Employees
		WHERE EmployeeID = @EmployeeID
	)
	BEGIN
		SELECT *
		FROM Employees
		WHERE EmployeeID = @EmployeeID;

	END
	ELSE
	BEGIN
	   PRINT 'Employee not found';
	END
END;
GO

Exec FindEmployee 1;
Exec FindEmployee 999;


--7.example

CREATE DATABASE BankingDB;
GO

USE BankingDB;
GO

CREATE TABLE Accounts (
AccountID INT PRIMARY KEY,
AccountHolder VARCHAR(100),
Balance DECIMAL(12,2)
);

INSERT INTO Accounts VALUES
(101, 'Rahul', 50000),
(102, 'Priya', 30000),
(103, 'Arjun', 75000);

SELECT * FROM Accounts;

--transaction

BEGIN TRANSACTION;

UPDATE Accounts
SET Balance = Balance - 10000
WHERE AccountID = 101;

UPDATE Accounts
SET Balance = Balance + 10000
WHERE AccountID = 102;

COMMIT TRANSACTION;

SELECT * FROM Accounts;