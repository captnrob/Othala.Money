CREATE PROCEDURE [dbo].[BudgetDetails_Get]( 
	@BudgetID INT, 
	@UserID INT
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
	WHERE BudgetID = @BudgetID and SubscriberID = (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID)


   
END   
