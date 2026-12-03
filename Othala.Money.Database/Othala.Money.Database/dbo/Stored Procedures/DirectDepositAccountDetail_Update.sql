CREATE PROCEDURE [dbo].[DirectDepositAccountDetail_Update]( 
		@ID INT, 
	   @UserID INT, 
	   @AccountID INT, 
	   @Amount DECIMAL, 
	   @DirectDepositAccountID INT
)
AS
BEGIN

   
	UPDATE dbo.DirectDepositAccountDetail 
	SET AccountID = @AccountID, Amount = @Amount, DirectDepositAccountID = @DirectDepositAccountID, UpdatedBy = @UserID, UpdatedDate = GETDATE()
	WHERE DirectDepositAccountDetailID = @ID AND SubscriberID = (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID) 
	
END 