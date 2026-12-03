CREATE PROCEDURE [dbo].[BudgetDetail_Update]( 
	@ID INT, 
	@BudgetID INT, 
	@UserID INT, 
	@PayrollCalendarID INT, 
	@BudgetCategoryID INT, 
	@BudgetedAmount MONEY 
)
AS
BEGIN

	
	UPDATE dbo.BudgetDetail  
	SET 
		BudgetID = @BudgetID, 
		PayrollCalendarID = @PayrollCalendarID, 
		BudgetCategoryID = @BudgetCategoryID, 
		BudgetedAmount = @BudgetedAmount,
		UpdatedBy = @UserID, 
		UpdatedDate = GETDATE()
	WHERE BudgetDetailID = @ID AND SubscriberID = (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID)


   
END   
