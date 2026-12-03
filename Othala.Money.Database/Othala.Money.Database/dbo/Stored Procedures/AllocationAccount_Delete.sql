




CREATE PROCEDURE [dbo].[AllocationAccount_Delete](
		@ID INT
)
AS
BEGIN

	UPDATE BudgetCategories 
	SET AllocationAccountId = 0 
	WHERE AllocationAccountId = @ID

	DELETE FROM dbo.AllocationAccountDetail 
	 WHERE AllocationAccountID = @ID 		


	DELETE FROM dbo.AllocationAccounts 
	 WHERE AllocationAccountID = @ID 		

END






