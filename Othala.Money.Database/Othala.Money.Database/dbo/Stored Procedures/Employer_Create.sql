
CREATE PROCEDURE [dbo].[Employer_Create]( 
		@EmployerName VARCHAR(50), 
		@PayrollURL VARCHAR(255), 
		@NoteID INT = NULL, 
		@UserID INT, 
		@AddressID INT = NULL, 
		@EmployerPhone VARCHAR(20) 
)
AS
BEGIN
	SET NOCOUNT ON;
	
	INSERT INTO dbo.Employers(EmployerName, PayrollURL, NoteID, SubscriberID, AddressID, EmployerPhone,CreatedBy, CreatedDate, UpdatedBy, UpdatedDate) 
	VALUES(@EmployerName, @PayrollURL, @NoteID,  (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID), @AddressID, @EmployerPhone, @UserID, GETDATE(), @UserID, GETDATE())

	RETURN @@IDENTITY
	
END

