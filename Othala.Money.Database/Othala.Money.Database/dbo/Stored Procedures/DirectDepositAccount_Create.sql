CREATE PROCEDURE [dbo].[DirectDepositAccount_Create]( 
   @UserID INT, 
   @PayrollAccountID INT, 
   @AccountID INT, 
   @Amount DECIMAL 
)
AS
BEGIN

   
   INSERT INTO  dbo.DirectDepositAccounts(SubscriberID, PayrollAccountID, AccountID, Amount, CreatedBy, CreatedDate, UpdatedBy, UpdatedDate )
   VALUES ((SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID), @PayrollAccountID, @AccountID, @Amount, @UserID, GETDATE(), @UserID, GETDATE())

   
END