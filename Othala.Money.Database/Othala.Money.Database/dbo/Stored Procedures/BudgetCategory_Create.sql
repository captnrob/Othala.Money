CREATE PROCEDURE [dbo].[BudgetCategory_Create]( 
	@BudgetCategory VARCHAR(50),
	@UserID INT 
	,@BudgetCategoryType INT
	,@AllocationAccountId INT
)
AS
BEGIN
   SET NOCOUNT ON;
   
   INSERT INTO dbo.BudgetCategories(
	 BudgetCategory
	, SubscriberID
	, CreatedBy
	, CreatedDate
	, BudgetCategoryType
	,AllocationAccountId)
   VALUES(@BudgetCategory
   , (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID)
   , @UserID
   , GETDATE()
   ,@BudgetCategoryType
   ,@AllocationAccountId) 


   
END