





CREATE PROCEDURE [dbo].[AllocationAccountDetail_Create](
		@AllocationAccountID INT,
		@AllocationDate DATETIME, 
		@AllocationAmount money,
		@UserID INT
)
AS
BEGIN

	INSERT INTO [dbo].[AllocationAccountDetail]
		([SubscriberID]
		,AllocationAccountID 
		,[AllocationDate]
		,[AllocationAmount]
		,[CreatedBy]
		,[CreatedDate]
		,[UpdatedBy]
		,[UpdatedDate])
	 VALUES
		((SELECT SubscriberID FROM dbo.Users WHERE USerAccountID = @UserID)
		,@AllocationAccountID
		,@AllocationDate
		,@AllocationAmount
		,@UserID
		,GETDATE()
		,@UserID
		,GETDATE())

	RETURN @@IDENTITY

END







