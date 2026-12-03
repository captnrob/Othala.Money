CREATE PROCEDURE [dbo].[BudgetCategory_Update]( 
    @ID INT, 
	@BudgetCategory VARCHAR(50),
	@UserID INT
	,@BudgetCategoryType INT
	,@AllocationAccountId INT
)
AS
BEGIN
   SET NOCOUNT ON;
   
   UPDATE dbo.BudgetCategories
   SET       
      BudgetCategory = @BudgetCategory 
	  ,BudgetCategoryType = @BudgetCategoryType 
	  ,AllocationAccountId = @AllocationAccountId
	  ,UpdatedBy=@UserID
	  ,UpdatedDate=GETDATE()
   WHERE BudgetCategoryID = @ID AND SubscriberID = (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID)

   
END