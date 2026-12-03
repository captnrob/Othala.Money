CREATE PROCEDURE [dbo].[BudgetCategory_Get]( 
	@ID INT
)
AS
BEGIN

   
   SELECT BudgetCategoryID
   , BudgetCategory
   , SubscriberID
   , BudgetCategoryType 
	,AllocationAccountId 
   From dbo.BudgetCategories
   WHERE BudgetCategoryID = @ID


   
END