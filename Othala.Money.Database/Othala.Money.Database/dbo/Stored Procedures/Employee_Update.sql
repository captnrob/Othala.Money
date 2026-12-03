CREATE PROCEDURE [dbo].[Employee_Update]( 
    @ID INT, 
    @UserID INT, 
    @EmployeeFirstName VARCHAR(50), 
    @EmployeeLastName VARCHAR(50), 
    @DateOfHire DATE, 
    @DateTerminated DATE = NULL, 
   @EmployerID INT 
)
AS
BEGIN
   SET NOCOUNT ON;
   
   UPDATE dbo.Employees
   SET 
      EmployeeFirstName = @EmployeeFirstName, 
      EmployeeLastName = @EmployeeLastName, 
      DateOfHire = @DateOfHire, 
      DateTerminated = @DateTerminated, 
      EmployerID = @EmployerID, 
	  UpdatedBy = @UserID, 
	  UpdatedDate = GETDATE()
   WHERE EmployeeID = @ID AND SubscriberID = (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID)

   
END