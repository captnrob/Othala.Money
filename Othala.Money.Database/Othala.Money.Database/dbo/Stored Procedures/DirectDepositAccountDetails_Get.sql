CREATE PROCEDURE [dbo].[DirectDepositAccountDetails_Get]( 
   @DirectDepositAccountID INT 
)
AS
BEGIN

   
	SELECT DirectDepositAccountDetailID, SubscriberID, AccountID, Amount, DirectDepositAccountID 
	FROM dbo.DirectDepositAccountDetail
	WHERE DirectDepositAccountID = @DirectDepositAccountID
	ORDER BY DirectDepositAccountDetailID 
	
END 