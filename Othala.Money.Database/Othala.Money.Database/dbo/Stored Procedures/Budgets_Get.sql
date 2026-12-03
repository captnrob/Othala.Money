CREATE PROCEDURE [dbo].[Budgets_Get]( 
	@UserID INT
)
AS
BEGIN

   
	SELECT BudgetID, SubscriberID, BudgetName, IsDefault 
	From dbo.Budgets
	WHERE SubscriberID = (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID)
	ORDER BY BudgetID 

   
END