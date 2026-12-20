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
 forgot the IDENTITY(1,1) constraint in Students table creation leading to ID to be passed by client. 
FIX: altered the table and added the constarint 