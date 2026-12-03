





CREATE PROCEDURE [dbo].[AllocationAccountDetails_Get](
		@UserID INT,
		@AllocationAccountID INT
)
AS
BEGIN

	

		SELECT [AllocationAccountDetailID] 
			  ,[AllocationAccountID]
			  ,[SubscriberID]
			  ,[AllocationDate]
			  ,[AllocationAmount]
			  ,[CreatedBy]
			  ,[CreatedDate]
			  ,[UpdatedBy]
			  ,[UpdatedDate]
		FROM [dbo].[AllocationAccountDetail]
		WHERE [AllocationAccountID] = @AllocationAccountID AND  
			SubscriberID = (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID)


END







