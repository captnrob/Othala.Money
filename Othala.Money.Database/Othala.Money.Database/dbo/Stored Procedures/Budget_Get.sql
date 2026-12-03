CREATE PROCEDURE [dbo].[Budget_Get]( 
	@ID INT
)
AS
BEGIN

   
	SELECT BudgetID, SubscriberID, BudgetName, IsDefault 
	From dbo.Budgets
	WHERE BudgetID = @ID


   
END