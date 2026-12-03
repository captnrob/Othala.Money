




CREATE PROCEDURE [dbo].[AllocationAccount_Update](
		@ID INT,
		@AllocationAccountName VARCHAR(25), 
		@UserID INT
)
AS
BEGIN

	UPDATE [dbo].[AllocationAccounts]
	   SET [AllocationAccountName] = @AllocationAccountName
		  ,[UpdatedBy] = @UserID
		  ,[UpdatedDate] = GETDATE()
	 WHERE AllocationAccountID = @ID AND 
		SubscriberID = (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID)

	

END






