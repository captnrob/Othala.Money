CREATE PROCEDURE [dbo].[Employee_Delete]( 
    @ID INT
)
AS
BEGIN

   
	DELETE
	FROM dbo.Employees 
	WHERE EmployeeID = @ID 


   
END