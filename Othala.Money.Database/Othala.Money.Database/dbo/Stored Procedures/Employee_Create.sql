CREATE PROCEDURE [dbo].[Employee_Create]( 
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
   
   INSERT INTO dbo.Employees(
      SubscriberID, 
      EmployeeFirstName, 
      EmployeeLastName, 
      DateOfHire, 
      DateTerminated, 
      EmployerID,
	  CreatedBy,
	  CreatedDate,
	  UpdatedBy,
	  UpdatedDate)
   VALUES(
      (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID), 
      @EmployeeFirstName, 
      @EmployeeLastName, 
      @DateOfHire, 
      @DateTerminated, 
      @EmployerID,
	  @UserID,
	  Getdate(),
	  @UserID,
	  GETDATE())

   
END