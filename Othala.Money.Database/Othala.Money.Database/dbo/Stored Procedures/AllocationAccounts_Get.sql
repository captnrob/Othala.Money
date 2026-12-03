




CREATE PROCEDURE [dbo].[AllocationAccounts_Get](
		@UserID INT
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
	 WHERE aa.SubscriberID = (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID)			
	 GROUP BY 
		aa.AllocationAccountID,
		aa.SubscriberID,
		aa.AllocationAccountName
	 ORDER BY aa.AllocationAccountName

END






