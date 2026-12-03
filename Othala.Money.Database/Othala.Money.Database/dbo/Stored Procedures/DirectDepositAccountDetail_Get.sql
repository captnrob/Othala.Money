CREATE PROCEDURE [dbo].[DirectDepositAccountDetail_Get]( 
   @ID INT 
)
AS
BEGIN

   
	SELECT DirectDepositAccountDetailID, SubscriberID, AccountID, Amount, DirectDepositAccountID 
	FROM dbo.DirectDepositAccountDetail
	WHERE DirectDepositAccountDetailID = @ID 
   
END 