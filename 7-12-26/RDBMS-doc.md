1. What is RDBMS ?

![alt text](image.png)

RDBMS stands for Relational Database Management System. To understand what an RDBMS is, it helps to break the term down into its core components:

Data: Raw, unorganized facts, figures, or observations—such as a customer’s name, a product price, a timestamp, or a student's test score. On its own, data lacks context.

Database: An organized, structured collection of electronically stored data. By organizing raw data into logical structures, it becomes meaningful information that can be easily accessed, managed, and analyzed.

Database Management System (DBMS): The software layer that sits between the physical database files on a storage drive and the end-users or applications. It provides the interface and tools to create, read, update, and delete (CRUD) data safely and efficiently without requiring users to manage raw binary files directly.

Relational Database Management System (RDBMS): An advanced type of DBMS specifically designed around the Relational Model, proposed by computer scientist E.F. Codd at IBM in 1970. Unlike older hierarchical or network databases that stored data in rigid tree-like structures or linked lists, an RDBMS organizes data into interconnected two-dimensional tables (formally called relations).

How an RDBMS Works Under the Hood
An RDBMS acts as a complete data engine. When an application or user interacts with an RDBMS, several internal subsystems work together:

Storage Engine: Manages how data is physically written to and read from disk or memory, utilizing data structures like B-Trees and Hash Indexes to locate records in milliseconds.

Query Processor & Optimizer: Accepts commands—almost universally written in SQL (Structured Query Language)—parses the syntax, checks user permissions, and calculates the fastest possible execution plan to retrieve or modify the requested data.

Transaction Manager: Ensures that concurrent operations by thousands of users do not corrupt the data, handling locks, logs, and recovery mechanisms.

Metadata Catalog (Data Dictionary): A set of internal system tables that store information about the database itself, such as table names, column data types, constraints, indexes, and user privileges.

RDBMS vs. Traditional Flat-File DBMS
In early computing, data was often stored in flat files (such as standalone spreadsheets or CSV files). While simple, flat files suffer from severe limitations when data grows:

Data Redundancy: Repeating the same customer address across hundreds of order rows wastes storage space.

Update Anomalies: Changing a single piece of information requires hunting down and editing every single duplicate entry.

Lack of Relationship Enforcement: Nothing stops a user from entering an order for a customer ID that does not exist.

An RDBMS solves these problems by splitting data into logical, specialized tables and linking them together dynamically through mathematical relationships. Popular enterprise and open-source RDBMS platforms include PostgreSQL, MySQL, Oracle Database, Microsoft SQL Server, MariaDB, and SQLite.

2. Advantages of RDBMS?

The relational model has remained the backbone of enterprise software, banking, healthcare, and e-commerce for over five decades because of several foundational architectural strengths:

i) Easy to Manage
In an RDBMS, data is partitioned into distinct logical tables (e.g., Customers, Products, Employees, Invoices). Because each table is an independent entity with its own schema (structure), database administrators and developers can manipulate, index, back up, or alter one table without disrupting or rewriting unrelated tables. Furthermore, the RDBMS enforces Data Independence:

Physical Data Independence: You can upgrade storage hardware, move database files to a faster SSD, or reorganize internal disk partitions without needing to change a single line of application SQL code.

Logical Data Independence: You can add new columns or create new views on a table without breaking existing applications that query the original columns.

ii) Security
Enterprise data often contains sensitive financial records, personally identifiable information (PII), or proprietary business intelligence. An RDBMS provides granular, multi-layered security mechanisms far superior to file-system permissions:

Authentication & Role-Based Access Control (RBAC): Administrators can create specific user accounts and roles, granting precise privileges (SELECT, INSERT, UPDATE, DELETE) down to the individual database, table, or even specific column level. For example, an HR clerk might be allowed to view an employee's name and department, while the Salary column remains restricted strictly to payroll managers.

Views for Data Masking: Administrators can create virtual tables called Views that expose only a subset of rows or columns to specific users, hiding sensitive fields completely.

Encryption & Auditing: Modern RDBMS engines support Transparent Data Encryption (TDE) for data at rest, TLS/SSL encryption for data in transit, and detailed audit logs that record who accessed or modified specific records and when.

iii) Flexible
Because relational databases normalize data—storing each distinct entity in its own dedicated table—information is stored in a single authoritative location (a "single source of truth").

When a customer changes their shipping address or phone number, that update is performed at a single point in the Customers table. Every historical and future order linked to that customer automatically reflects the updated information without requiring tedious amendments across multiple files.

Additionally, SQL is a declarative language that allows users to join, filter, aggregate, and reshape data on the fly in ways that were never anticipated when the database was first designed.

iv) Multi-User Architecture & Scalability
RDBMS platforms are engineered around a robust client-server architecture, allowing hundreds or thousands of concurrent users and applications to connect to a centralized database simultaneously.

Concurrency Control: Using advanced locking mechanisms and MVCC (Multi-Version Concurrency Control), an RDBMS allows multiple users to read and write data at the exact same time without blocking each other or reading half-written, inconsistent data.

Large-Scale Storage & Retrieval: Through indexing, table partitioning, query caching, and parallel processing, an RDBMS can efficiently store and query terabytes of structured data containing billions of rows while maintaining sub-second response times.

v) Fault Tolerance & High Availability
Business-critical applications cannot afford downtime or permanent data loss. RDBMS systems include built-in fault tolerance and disaster recovery features:

Database Replication: Data can be continuously copied in real time from a primary (master) database server to one or more standby (replica) servers located in different data centers or geographic regions. Replicas can share read traffic for simultaneous access and immediately take over operations (automatic failover) if the primary server suffers a hardware crash or power failure.

Write-Ahead Logging (WAL) & Point-in-Time Recovery: Before any change is permanently written to the main database files, it is recorded in a sequential transaction log. If a sudden power outage occurs mid-operation, the RDBMS automatically replays or rolls back incomplete operations from the log upon restart, restoring the database to a clean, uncorrupted state.

vi) Data Consistency via ACID Properties
Perhaps the most celebrated advantage of an RDBMS is its strict adherence to ACID properties for database transactions. A transaction is a single logical unit of work (such as transferring $500 from Savings to Checking, which involves both debiting one account and crediting another). ACID guarantees that data remains accurate and trustworthy even in the face of errors or system crashes:

Atomicity ("All or Nothing"): Every operation within a transaction must succeed completely, or the entire transaction fails and rolls back to its initial state. You will never end up in a state where money is debited from Account A without being credited to Account B.

Consistency: Any transaction must bring the database from one valid state to another, strictly obeying all defined rules, data types, triggers, and integrity constraints.

Isolation: Concurrent transactions execute independently without interfering with one another. Intermediate, uncommitted changes made by one user remain invisible to other users until the transaction is officially committed.

Durability: Once a transaction has been committed, its changes are permanently saved to non-volatile storage and will survive subsequent power losses, crashes, or system restarts.

3. What is a Table?

![alt text](image-1.png)

A table is a collection of related data in an organized manner in the form of rows and columns. Here is the pictorial representation of the table and its different components containing the data about different students that is ID, name, Age, and course.

ore Structural Components & Rules of a Table
Tabular Organization (Rows and Columns):
All data within an RDBMS must be stored in tabular format inside database files. Every cell at the intersection of a row and a column holds a single atomic (indivisible) value—meaning you do not store a comma-separated list of multiple phone numbers or courses inside a single cell.

Records / Tuples and Cardinality:

Each horizontal row in a table is called a Record or Tuple. A single row represents one complete instance of the entity described by the table (e.g., all details belonging to student 101, Aarav Sharma).

The total number of rows (records) currently stored in a table is known as the Cardinality of the table. In the Students example above, the cardinality is 4. Cardinality changes dynamically as rows are inserted or deleted.

Attributes / Fields and Arity (Degree):

Each vertical column in a table is called an Attribute or Field. An attribute defines a specific property or characteristic of the entity (e.g., Name, Age, Course). Every column is assigned a strict Data Type (such as INT, VARCHAR, DATE, or DECIMAL) ensuring that text cannot accidentally be typed into a numeric Age column.

The total number of columns (attributes) in a table is called the Arity (or Degree) of the table. In the Students example above, the arity is 5. Arity is generally fixed during database design and rarely changes during normal daily operations.

Row Uniqueness & Candidate Keys:

In a true relational table, no two records can be completely identical. Duplicate rows create ambiguity when updating or retrieving data.

Data duplicity is prevented by identifying a Candidate Key—a minimal column (or combination of columns) whose values uniquely identify every single row in the table. For example, both Student_ID and Email could uniquely identify each student, making both of them candidate keys. One candidate key is chosen to serve as the official Primary Key, while any remaining candidate keys are referred to as Alternate Keys.

Inter-Table Relationships via Foreign Keys:
Tables do not exist in isolation. Rather than cramming every piece of university data into one giant, messy table, data is separated into clean, logical tables (Students, Courses, Enrollments, Professors) that are linked together through Foreign Keys.

Handling Missing Information with NULL Values:

Database tables support the special marker NULL to represent missing, unknown, or inapplicable data. For instance, if student 103 (Rohan Verma) has not yet registered an email address, his Email field stores NULL.

Crucial Distinction: NULL is not the same as the number zero (0) or a blank text string (""). Zero is a known numerical value; NULL indicates the complete absence of any value.

Constraint Rule: While regular columns can accept NULL values, a Primary Key column can never contain a NULL value, because every record must always have a valid, non-empty identifier.

4. What is a primary and foreign key?

![alt text](image-2.png)

Relational databases derive their power from their ability to link separate tables together reliably. This linking mechanism relies on two essential types of keys: Primary Keys and Foreign Keys.

i) Primary Key (Entity Identity)
A Primary Key (PK) is a column (or a composite set of columns) designated to uniquely identify every single record within its own table. Think of it like a government-issued Passport Number, Social Security Number, or a vehicle's VIN—two people might share the exact same first and last name, and even the same birthday, so a unique ID number is required to tell them apart without error.

Core Rules of a Primary Key:

Uniqueness: No two rows in the table may ever share the same primary key value.

Not Null: Every row must have a value for the primary key; NULL entries are strictly forbidden.

Immutability (Best Practice): A primary key value should rarely, if ever, change once assigned, because other tables depend on it to locate the record.

Purpose: It enforces Entity Integrity, guaranteeing that every entity stored in a table is distinct, identifiable, and addressable.

ii) Foreign Key (Cross-Table Reference)
A Foreign Key (FK) is a column (or group of columns) in one table (known as the child or referencing table) whose values must match the Primary Key values in another table (known as the parent or referenced table).

Core Rules of a Foreign Key:

Duplicates Allowed: Unlike a primary key, a foreign key can repeat many times within the child table (for example, one customer can place many orders).

Nulls Allowed (Optional Relationships): Unless restricted, a foreign key can contain NULL if a child record is not yet associated with a parent record.

Validation Against Parent: You cannot insert a foreign key value into the child table unless that exact value already exists as a primary key in the parent table.

Purpose: It enforces Referential Integrity, preventing "orphan records" (such as an invoice pointing to a deleted or non-existent customer) and ensuring database relationships remain synchronized.

Detailed Real-World Example: E-Commerce Store
Consider an online retail store that tracks customers and their purchases using two separate tables: Customers (the Parent Table) and Orders (the Child Table).

Table 1: Customers (Parent Table)
Primary Key: Customer_ID

Every registered customer receives one permanent, unique ID that never repeats and is never blank.

![alt text](image-3.png)

How This Design Protects Data Integrity in Action:
One-to-Many Relationship: Customer 101 (Ananya Rao) placed three separate orders (5001, 5003, and 5004). Because Customer_ID is a Foreign Key in the Orders table, 101 appears three times there, cleanly linking all three purchases back to Ananya's single profile without duplicating her name, email, or city on every order row.

Preventing Invalid Entries: If a buggy application tries to insert Order 5005 with Customer_ID = 999, the RDBMS immediately blocks the operation because Customer 999 does not exist in the Customers table.

Controlled Deletions: If an administrator attempts to delete Customer 101 from the Customers table while she still has active records in the Orders table, the RDBMS enforces referential integrity by either blocking the deletion (ON DELETE RESTRICT) or automatically removing/archiving her dependent orders according to pre-configured rules (ON DELETE CASCADE).

![alt text](image-4.png)