CREATE DATABASE JoinsDB;
GO

USE JoinsDB;
GO

CREATE TABLE Employees (
    EmployeeID INT PRIMARY KEY,
    EmployeeName VARCHAR(100),
    DepartmentID INT,
    Salary DECIMAL(10,2)
);

CREATE TABLE Departments (
    DepartmentID INT PRIMARY KEY,
    DepartmentName VARCHAR(100)
);

INSERT INTO Employees VALUES
(1, 'Rahul', 101, 60000),
(2, 'Priya', 102, 55000),
(3, 'Arjun', 101, 75000),
(4, 'Sneha', 103, 45000),
(5, 'David', NULL, 50000),
(6, 'Kiran', 999, 65000);

INSERT INTO Departments VALUES
(101, 'IT'),
(102, 'HR'),
(103, 'Finance'),
(104, 'Marketing'),
(105, 'Sales');

--Inner join

SELECT e. EmployeeName, d. DepartmentName
FROM Employees e
INNER JOIN Departments d
ON e.DepartmentID = d.DepartmentID;

--left join

SELECT e. EmployeeName, d. DepartmentName
FROM Employees e
LEFT JOIN Departments d
ON e.DepartmentID = d.DepartmentID;

--RIGHT JOIN

SELECT e. EmployeeName, d. DepartmentName
FROM Employees e
RIGHT JOIN Departments d
ON e.DepartmentID = d.DepartmentID;

--FULL OUTER JOIN 

SELECT e. EmployeeName, d. DepartmentName
FROM Employees e
FULL OUTER JOIN Departments d
ON e.DepartmentID = d.DepartmentID;

--USE 'WITH'
WITH HighSalaryEmployees AS (
SELECT EmployeeID, EmployeeName, Salary
FROM Employees
WHERE Salary > 60000
)

SELECT * FROM HighSalaryEmployees;

--2. with

WITH EmployeeDetails AS (
SELECT e.EmployeeName,
e.Salary,
d.DepartmentName
FROM Employees e
INNER JOIN Departments d
ON e.DepartmentID = d.DepartmentID
)
SELECT *
FROM EmployeeDetails
WHERE DepartmentName = 'IT';


