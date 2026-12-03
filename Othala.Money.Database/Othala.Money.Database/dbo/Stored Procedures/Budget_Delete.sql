CREATE PROCEDURE [dbo].[Budget_Delete]( 
	@ID INT
)
AS
BEGIN

	DELETE FROM dbo.Budgets WHERE BudgetID = @ID


   
END  