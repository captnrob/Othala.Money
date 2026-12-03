CREATE PROCEDURE [dbo].[BudgetCategory_Delete]( 
	@ID INT
)
AS
BEGIN

   
   Delete From dbo.BudgetCategories
   WHERE BudgetCategoryID = @ID


   
END