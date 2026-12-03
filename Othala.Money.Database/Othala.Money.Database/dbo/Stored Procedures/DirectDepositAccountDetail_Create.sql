CREATE PROCEDURE [dbo].[DirectDepositAccountDetail_Create]( 
   @UserID INT, 
   @AccountID INT, 
   @Amount DECIMAL, 
   @DirectDepositAccountID INT
)
AS
BEGIN

   
	INSERT INTO dbo.DirectDepositAccountDetail(SubscriberID, AccountID, Amount, DirectDepositAccountID, CreatedBy, CreatedDate, UpdatedBy, UpdatedDate)
	SELECT dda.SubscriberID, @AccountID, @Amount, dda.DirectDepositAccountID,@UserID, GETDATE(),@UserID,GETDATE() 
	FROM dbo.DirectDepositAccounts dda 
	WHERE dda.DirectDepositAccountID = @DirectDepositAccountID 
		AND dda.SubscriberID = (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID) 
	
END 