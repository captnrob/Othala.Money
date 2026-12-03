




CREATE PROCEDURE [dbo].[AllocationAccount_Create](
		@BudgetCategoryID INT=null,
		@AllocationAccountName VARCHAR(25), 
		@UserID INT
)
AS
BEGIN

	INSERT INTO [dbo].[AllocationAccounts]
           ([SubscriberID]
           ,[AllocationAccountName]
           ,[CreatedBy]
           ,[CreatedDate]
           ,[UpdatedBy]
           ,[UpdatedDate])
     VALUES
           ((SELECT SubscriberID FROM dbo.Users WHERE USerAccountID = @UserID)
           ,@AllocationAccountName
           ,@UserID
           ,GETDATE()
           ,@UserID
           ,GETDATE())

	RETURN @@IDENTITY

END






