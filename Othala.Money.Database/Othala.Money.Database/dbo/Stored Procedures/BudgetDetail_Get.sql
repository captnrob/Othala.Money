CREATE PROCEDURE [dbo].[BudgetDetail_Get]( 
	@ID INT
)
AS
BEGIN

	
	SELECT 
		BudgetDetailID,
		BudgetID,
		SubscriberID,
		PayrollCalendarID,
		BudgetCategoryID,
		BudgetedAmount 
	FROM dbo.BudgetDetail 
	WHERE BudgetDetailID = @ID


   
END   
