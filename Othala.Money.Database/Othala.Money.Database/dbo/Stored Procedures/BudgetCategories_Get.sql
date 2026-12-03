CREATE PROCEDURE [dbo].[BudgetCategories_Get]( 
	@UserID INT
	,@BudgetCategoryType INT =0 
)
AS
BEGIN

   
	SELECT 
		  BudgetCategoryID
		, BudgetCategory
		, SubscriberID 
	    , BudgetCategoryType 
		,AllocationAccountId 
	From dbo.BudgetCategories
	WHERE SubscriberID = (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID) AND 
		(@BudgetCategoryType = 0 OR BudgetCategoryType = @BudgetCategoryType)
	ORDER BY BudgetCategoryID 

   
END