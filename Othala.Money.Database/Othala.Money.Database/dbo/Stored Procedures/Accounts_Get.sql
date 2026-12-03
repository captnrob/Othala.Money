CREATE PROCEDURE [dbo].[Accounts_Get](
	@UserID as INT
	,@AccountGroupId INT = NULL
)
AS
BEGIN
	SET NOCOUNT ON;

	

	SELECT 
		a.AccountID as ID, 
		a.AccountName, 
		a.AccountNumber, 
		a.AccountOpenDate,
		a.AccountCloseDate, 
		a.AccountTypeID, 
		a.AllocationAccountID as AllocationAccountId, 
		a.APR, 
		a.CreditLimit,
		a.EntityID, 
		a.NoteID, 
		a.PaymentAmount,
		a.ReconcileAvlbBalance, 
		a.ReconcileBalance, 
		a.AccountStatus, 
		a.SubscriberID, 
		n.NoteText, 
		a.AccountGroupId,
		IncludeInNetWorth,
		IncludePendingInBalance,
		IsPrimary,
		ISNULL(ad.AccountBalance,0) As AccountBalance, 
		ISNULL(ad.EscrowBalance,0) As EscrowBalance, 
		(SELECT ISNULL(SUM(Amount),0) 
	FROM AccountDetail ad 
	WHERE ad.AccountID = a.AccountId AND 
		ad.ReconcileCodeID = (
			SELECT ReconcileCodeID 
			FROM LU_ReconcileCodes 
			WHERE ReconcileCode = 'R')) as ReconciledBalance, 
		(SELECT ISNULL(SUM(Amount),0) 
	FROM AccountDetail ad 
	WHERE ad.AccountID = a.AccountId AND 
		ad.ReconcileCodeID = (
			SELECT ReconcileCodeID 
			FROM LU_ReconcileCodes 
			WHERE ReconcileCode = 'O')) as OutstandingBalance,
		(SELECT ISNULL(SUM(Amount),0) 
	FROM AccountDetail ad 
	WHERE ad.AccountID = a.AccountId AND 
		ad.ReconcileCodeID = (
			SELECT ReconcileCodeID 
			FROM LU_ReconcileCodes 
			WHERE ReconcileCode = 'P')) as PendingBalance,
		a.EscrowPayment,
		a.NextDueDate,
		a.[Periods],
		a.PeriodType,
		ISNULL((SELECT MAX(TransactionDate) FROM AccountDetail WHERE AccountId = a.AccountId),a.AccountOpenDate) as LastPaymentDate,
		ISNULL((SELECT MIN(TransactionDate) FROM AccountDetail WHERE AccountId = a.AccountId and (amount+InterestAmount+EscrowAmount) >0),a.AccountOpenDate) as FirstPaymentDate,
		[NextStatementDate],
		ISNULL(ad.AccountBalance,0) - (SELECT ISNULL(SUM(Amount),0) 
						FROM AccountDetail ad 
						WHERE ad.AccountID = a.AccountID AND 
						YEAR(ad.TransactionDate)=YEAR(GETDATE()) AND PayeePayorName NOT LIKE 'Bal%F%w%d') as CarryOver,
		(SELECT ISNULL(sum(amount),0) 
		  FROM AccountDetail ad 
		  where ad.accountid=a.AccountId and [Description] LIKE '%Contribution%' AND 
		  YEAR(TransactionDate)=YEAR(GETDATE()))  as ContributionsThisYear 
	FROM Accounts a
	LEFT JOIN (SELECT AccountId, SUM(amount) As AccountBalance , SUM(EscrowAmount) As EscrowBalance 
			FROM AccountDetail 
			GROUP BY AccountId) ad 
		ON ad.AccountID = a.AccountID
	INNER JOIN dbo.Users u 
		ON u.SubscriberID = a.SubscriberID 
			AND u.UserAccountID = @UserId
	LEFT JOIN dbo.Notes n 
		ON n.NoteID = a.NoteID 
	WHERE (@AccountGroupId IS NULL OR a.AccountGroupId = @AccountGroupId) 
	ORDER BY a.AccountStatus, a.IncludeInNetWorth DESC, IsPrimary DESC,a.AccountTypeID  

END