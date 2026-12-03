



-- =============================================
-- Author:		Bibber, Robert
-- Create date: 09/28/2013
-- Description:	Returns the Customer AccountDetails records corresponding to the ID passed in
-- =============================================
CREATE PROCEDURE [dbo].[AccountDetails_Get](
	@AccountID as INT, 
	@UserID INT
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
		bc.BudgetCategory,
		bc.BudgetCategoryType,
		bc.AllocationAccountId,
		[PayeePayorAccountId],
		EscrowAmount
	FROM dbo.AccountDetail ad 
	INNER JOIN dbo.Users u on u.SubscriberID = ad.SubscriberID AND u.UserAccountID = @UserID
	LEFT JOIN dbo.BudgetCategories bc ON bc.BudgetCategoryID = ad.BudgetCategoryID 
	LEFT JOIN dbo.Notes n on n.NoteID = ad.NoteID 
	WHERE ad.AccountID = @AccountID 
	ORDER BY TransactionDate, AccountDetailID

END




