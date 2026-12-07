1. What is RDBMS ?

![alt text](image.png)

RDBMS stands for Relational Database Management Systems. A database is an organized collection of data stored in a computer system and usually controlled by a database management system (DBMS). It is a program that allows us to create, delete, and update a relational database.

2. Advantages of RDBMS?

i) Easy to Manage: Each table can be independently manipulated without affecting others.
ii) Security: It is more secure consisting of multiple levels of security. Access of data shared can be limited.
iii) Flexible: Updating of data can be done at a single point without making amendments at multiple files.
iv) Users: RDBMS supports client-side architecture storing multiple users together. Facilitates storage and retrieval of large amount of data.
v) Fault Tolerance: Replication of databases provides simultaneous access and helps the system recover in case of disasters, such as power failures .
vi) Data consistency is ensured as RDBMS is based on ACID properties for data transactions

3. What is a Table?

![alt text](image-1.png)

A table is a collection of related data in an organized manner in the form of rows and columns. Here is the pictorial representation of the table and its different components containing the data about different students that is ID, name, Age, and course.

i)Data must be stored in tabular form in DB file and it should be organized in the form of rows and columns.
ii)Each row of table is called record/tuple . Collection of such records is known as the cardinality of the table.
iii)Each column of the table is called an attribute/field. Collection of such columns is called the arity of the table.
iv)No two records of the DB table can be same. Data duplicity is therefore avoided by using a candidate key. Candidate Key is a minimum set of attributes required to identify each record uniquely.
v)Tables are related to each other with the help for foreign keys.
vi)Database tables also allow NULL values, that is if the values of any of the element of the table are not filled or are missing, it becomes a NULL value. (NOTE: Primary key cannot have a NULL value).

4. What is a primary and foreign key?

![alt text](image-2.png)

i) Primary Key (Identity). A column (or set of columns) that gives every record in a table a distinct ID. It enforces entity integrity, ensuring no two rows are identical and no ID is left blank.

ii) Foreign Key (Reference). A column in a "child" table that points to the primary key in a "parent" table. It enforces referential integrity, preventing orphan records by ensuring you cannot reference a parent record that does not exist.

example:
Consider an online store with a Customers table and an Orders table:
• Customers Table: Customer_ID is the primary key. Every customer gets one unique ID (101, 102) that never repeats or stays empty.
• Orders Table: Order_ID is this table's primary key, while Customer_ID acts as a foreign key. If customer 101 places three orders, 101 appears three times in the Customer_ID column of the Orders table, linking all three purchases back to that single customer