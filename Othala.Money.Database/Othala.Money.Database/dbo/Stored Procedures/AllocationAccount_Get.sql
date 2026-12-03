




CREATE PROCEDURE [dbo].[AllocationAccount_Get](
		@ID INT
)
AS
BEGIN

	SELECT 
		aa.AllocationAccountID,
		aa.SubscriberID,
		aa.AllocationAccountName,
		SUM(ISNULL(aad.AllocationAmount,0)) as AllocationAccountBalance
	FROM [dbo].[AllocationAccounts] aa 
	LEFT JOIN AllocationAccountDetail aad 
		ON aad.AllocationAccountId = aa.AllocationAccountID
	 WHERE aa.AllocationAccountID = @ID 		
	 GROUP BY 
		aa.AllocationAccountID,
		aa.SubscriberID,
		aa.AllocationAccountName
END







