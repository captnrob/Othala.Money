CREATE PROCEDURE [dbo].[DirectDepositAccount_Get]( 
   @ID INT
)
AS
BEGIN

   
   SELECT dda.DirectDepositAccountID, dda.SubscriberID, dda.PayrollAccountID, dda.AccountID, dda.Amount 
   From dbo.DirectDepositAccounts dda
   WHERE dda.DirectDepositAccountID = @ID


   
END