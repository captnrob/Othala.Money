CREATE PROCEDURE [dbo].[Employee_Get]( 
    @ID INT
)
AS
BEGIN
   SET NOCOUNT ON;
   
	SELECT
		EmployeeID, 
		SubscriberID, 
		EmployeeFirstName, 
		EmployeeLastName, 
		DateOfHire, 
		DateTerminated, 
		EmployerID
	FROM dbo.Employees 
	WHERE EmployeeID = @ID 


   
END