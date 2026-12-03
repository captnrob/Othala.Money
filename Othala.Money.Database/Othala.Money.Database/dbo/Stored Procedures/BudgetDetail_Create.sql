CREATE PROCEDURE [dbo].[BudgetDetail_Create]( 
	@BudgetID INT, 
	@UserID INT, 
	@PayrollCalendarID INT, 
	@BudgetCategoryID INT, 
	@BudgetedAmount MONEY 
)
AS
BEGIN

	
	INSERT INTO dbo.BudgetDetail(
		BudgetID, 
		SubscriberID, 
		PayrollCalendarID, 
		BudgetCategoryID, 
		BudgetedAmount,
		CreatedBy,
		CreatedDate,
		UpdatedBy,
		UpdatedDate)
	VALUES(
		@BudgetID, 
		(SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID), 
		@PayrollCalendarID, 
		@BudgetCategoryID, 
		@BudgetedAmount,
		@UserID,
		GETDATE(),
		@UserID,
		GETDATE())


   
END   
