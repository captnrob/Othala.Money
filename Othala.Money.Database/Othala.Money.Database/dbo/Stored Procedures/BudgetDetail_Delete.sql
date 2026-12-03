CREATE PROCEDURE [dbo].[BudgetDetail_Delete]( 
	@ID INT
)
AS
BEGIN

	
	DELETE FROM dbo.BudgetDetail 
	WHERE BudgetDetailID = @ID


   
END   
