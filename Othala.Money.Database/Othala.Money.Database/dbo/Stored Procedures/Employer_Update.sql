
CREATE PROCEDURE [dbo].[Employer_Update]( 
      @ID INT, 
      @EmployerName VARCHAR(50), 
      @PayrollURL VARCHAR(255), 
      @NoteID INT=NULL, 
      @UserID INT, 
      @AddressID INT=NULL, 
      @EmployerPhone VARCHAR(20) 
)
AS
BEGIN
   SET NOCOUNT ON;
   
   UPDATE dbo.Employers
   SET EmployerName = @EmployerName, 
      PayrollURL = @PayrollURL, 
      NoteID = @NoteID, 
      AddressID = @AddressID, 
      EmployerPhone = @EmployerPhone, 
	  UpdatedBy = @UserID, 
	  UpdatedDate = GETDATE()
   WHERE EmployerID = @ID and SubscriberID =  (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID)

   
END