CREATE PROCEDURE [dbo].[Employees_Get]( 
    @EmployerID INT,
	@UserID INT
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
	WHERE EmployerID = @EmployerID AND SubscriberID = (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID)
	ORDER BY EmployeeID 

   
END