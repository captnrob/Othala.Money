





CREATE PROCEDURE [dbo].[AllocationAccountDetail_Get](
		@ID INT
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
		WHERE [AllocationAccountDetailID] = @ID 


END







