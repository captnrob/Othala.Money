





CREATE PROCEDURE [dbo].[AllocationAccountDetail_Update](
		@ID INT,
		@AllocationAccountID INT,
		@AllocationDate DATETIME, 
		@AllocationAmount money,
		@TransactionID INT,
		@UserID INT
)
AS
BEGIN

	

		UPDATE [dbo].[AllocationAccountDetail]
		   SET [AllocationDate] = @AllocationDate
			  ,[AllocationAmount] = @AllocationAmount
			  ,[UpdatedBy] = @UserID
			  ,[UpdatedDate] = GETDATE()
		 WHERE [AllocationAccountDetailID] = @ID AND 
			[AllocationAccountID] = @AllocationAccountID AND 
			SubscriberID = (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID)


END







