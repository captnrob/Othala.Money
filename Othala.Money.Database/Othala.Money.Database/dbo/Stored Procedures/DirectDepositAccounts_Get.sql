CREATE PROCEDURE [dbo].[DirectDepositAccounts_Get]( 
   @UserID INT
)
AS
BEGIN

   
   SELECT dda.DirectDepositAccountID, dda.SubscriberID, dda.PayrollAccountID, dda.AccountID, dda.Amount 
   From dbo.DirectDepositAccounts dda
   WHERE dda.SubscriberID = (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID)
	ORDER BY dda.DirectDepositAccountID 

   
END