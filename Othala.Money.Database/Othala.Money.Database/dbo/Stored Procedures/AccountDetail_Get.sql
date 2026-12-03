


-- =============================================
-- Author:		Bibber, Robert
-- Create date: 09/28/2013
-- Description:	Returns the Customer AccountDetails records corresponding to the ID passed in
-- =============================================
CREATE PROCEDURE [dbo].[AccountDetail_Get](
	@ID as INT
)
AS
BEGIN
	SET NOCOUNT ON;

	SELECT 
		ad.AccountDetailID, 
		ad.AccountID, 
		ad.TransactionDate,
		ad.CheckNumber, 
		ad.PayeePayorName,
		ad.[Description], 
		ad.TransactionTypeID, 
		ad.BudgetCategoryID, 
		ad.ReconcileCodeID, 
		ad.NoteID, 
		ad.Amount,
		ad.InterestAmount, 
		ad.SubscriberID, 
		ad.AllocationAccountId,
		n.NoteText, 
		bc.BudgetCategory ,
		bc.BudgetCategoryType,
		bc.AllocationAccountId,
		[PayeePayorAccountId],
		EscrowAmount
	FROM dbo.AccountDetail ad 
	LEFT JOIN dbo.BudgetCategories bc ON bc.BudgetCategoryID = ad.BudgetCategoryID 
	LEFT JOIN dbo.Notes n ON n.NoteID = ad.NoteID and n.SubscriberID = ad.SubscriberID
	WHERE ad.AccountDetailID = @ID

END



