CREATE PROCEDURE [dbo].[DirectDepositAccount_Update]( 
   @ID INT, 
   @UserID INT, 
   @PayrollAccountID INT, 
   @AccountID INT, 
   @Amount DECIMAL 
)
AS
BEGIN

   
	UPDATE dbo.DirectDepositAccounts
	SET PayrollAccountID = @PayrollAccountID,
		AccountID = @AccountID, 
		Amount = @Amount,
		UpdatedBy = @UserID,
		UpdatedDate = GETDATE()
	WHERE DirectDepositAccountID = @ID AND SubscriberID = (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID)
   
END