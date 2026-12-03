CREATE PROCEDURE [dbo].[DirectDepositAccount_Delete]( 
   @ID INT 
)
AS
BEGIN

   
	DELETE FROM dbo.DirectDepositAccounts
	WHERE DirectDepositAccountID = @ID 
   
END 