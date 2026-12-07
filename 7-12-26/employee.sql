SELECT * from employees;

SELECT * from employees where salary>60000;

select * from employees where Department='IT' and city='Hyderabad';


UPDATE Employees
SET Salary = 70000
WHERE EmployeeID = 1;

UPDATE Employees
SET Salary = 50000, City='Hyderabad'
WHERE EmployeeID = 3;


DELETE FROM Employees
WHERE CIty='Delhi';


select * from employees where Department='Finance';



# 1. Retrieve all employees from the Finance department.

select * from employees where Department='Finance';

# 2. Retrieve employees earning more than 50,000.
select * from employees where Salary>50000;

#3. Retrieve IT employees working in Bangalore.
select * from employees where Department='IT' and Location='Bangalore';