Question 1.
async Task: returns an awaitable task, enabling exception handling.
aync void:"fire and forget", can't await it, sends errors and exception directly to the threadpool, which might lead to app crash.

Question 2.
ExecuteReader: used when query returns multiple columns, records, e.g. SELECT statements, INSERT with output returning multiple columns 
ExecuteNonQuery: used in statements that don't return rows, UPDATE,DELETE it returns the #rows affected 
ExecuteScalar: used to return a single value, COUNT(), for example.

Question 3.
why service depends on IRepository not on Repository?
to achieve clean architecture in the project, high level business rules don't depend on low level implementation details.

Question 4.
what SQL mistakes did i make and how i fixed them?
 1- forgot the IDENTITY(1,1) constraint in Students table creation leading to ID to be passed by client.
 2- built the tables in ssms instead of using a database.sql file to fully use ADO.NET functionality 
FIX: altered the table and added the constarint 

Question 5.
Why left-join not inner-join?
inner join returns only the records that match both tables.
left join returns returnes all matching records in the students table, and all records in the departmets table whether they match or not.
if i had used inner join departments with no students would not be returned.

Question 6.
NVARCHAR VS VARCHAR?
NVARCHAR uses 2 bytes per character for memory, and is used for text in several languages e.g. Arabic because it is unicode
VARCHAR uses 1 byte per character and is only used with the english language. 

Question 7.
Including each students department in the endpoint?
left join between Students table and Departments table to ensure that students with no departments are also returned

