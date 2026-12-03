

-- =============================================
-- Author:		Bibber, Robert
-- Create date: 09/28/2013
-- Description:	Returns the Customer Account records corresponding to the ID passed in
-- =============================================
CREATE PROCEDURE [dbo].[Account_Get](
		@ID as INT = NULL
	,@AccountTypeId AS INT = NULL
	,@SubscriberId AS INT = NULL
)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE 
		@ReconciledBalance AS MONEY, 
		@OutstandingBalance AS MONEY,
		@PendingBalance AS MONEY ,
		@CurrentYearTransactions As MONEY,
		@ContributionsThisYear as MONEY

	SELECT @ReconciledBalance = ISNULL(SUM(Amount),0) 
	FROM AccountDetail ad 
	WHERE ad.AccountID = @Id AND 
		ad.ReconcileCodeID = (
			SELECT ReconcileCodeID 
			FROM LU_ReconcileCodes 
			WHERE ReconcileCode = 'R')

	SELECT @OutstandingBalance = ISNULL(SUM(Amount),0) 
	FROM AccountDetail ad 
	WHERE ad.AccountID = @Id AND 
		ad.ReconcileCodeID = (
			SELECT ReconcileCodeID 
			FROM LU_ReconcileCodes 
			WHERE ReconcileCode = 'O')

			
	SELECT @PendingBalance = ISNULL(SUM(Amount),0) 
	FROM AccountDetail ad 
	WHERE ad.AccountID = @Id AND 
		ad.ReconcileCodeID = (
			SELECT ReconcileCodeID 
			FROM LU_ReconcileCodes 
			WHERE ReconcileCode = 'P')

	SELECT @CurrentYearTransactions = ISNULL(SUM(Amount),0) 
	FROM AccountDetail ad 
	WHERE ad.AccountID = @Id AND 
	YEAR(ad.TransactionDate)=YEAR(GETDATE()) AND PayeePayorName NOT LIKE 'Bal%F%w%d'

			SELECT @ContributionsThisYear = ISNULL(sum(amount),0) 
		  FROM AccountDetail ad 
		  where ad.accountid=@Id and [Description] LIKE '%Contribution%' AND 
		  YEAR(TransactionDate)=YEAR(GETDATE())


	SELECT TOP 1
		a.AccountID as ID, 
		a.AccountName, 
		a.AccountNumber, 
		a.AccountOpenDate,
		a.AccountCloseDate, 
		a.AccountTypeID, 
		a.AllocationAccountID as AllocationAccountId, 
		a.APR,
		a.CreditLimit,
		SUM(ad.Amount) as AccountBalance, 
		SUM(ad.EscrowAmount) as EscrowBalance, 
		@ReconciledBalance AS ReconciledBalance,
		@OutstandingBalance AS OutstandingBalance,
		@PendingBalance AS PendingBalance,
		a.EntityID, 
		a.NoteID, 
		a.PaymentAmount,
		a.ReconcileAvlbBalance, 
		a.ReconcileBalance, 
		a.SubscriberID, 
		a.AccountStatus,
		n.NoteText,
		a.AccountGroupId,
		a.IncludeInNetWorth,
		a.IncludePendingInBalance,
		a.IsPrimary,
		a.EscrowPayment,
		a.NextDueDate,
		a.[Periods],
		a.PeriodType,
		ISNULL((SELECT MAX(TransactionDate) FROM AccountDetail WHERE AccountId = a.AccountId),a.AccountOpenDate) as LastPaymentDate,
		ISNULL((SELECT MIN(TransactionDate) FROM AccountDetail WHERE AccountId = a.AccountId and (amount+InterestAmount+EscrowAmount) >0),a.AccountOpenDate) as FirstPaymentDate,
		a.[NextStatementDate],
		SUM(ad.Amount)- @CurrentYearTransactions as CarryOver,
		@ContributionsThisYear as ContributionsThisYear
	FROM Accounts a 
	INNER JOIN dbo.LU_AccountStatus ac ON ac.AccountStatusId = a.AccountStatus
	LEFT JOIN AccountDetail ad ON ad.AccountID = a.AccountID
	LEFT JOIN dbo.Notes n on n.NoteID = a.NoteID AND n.SubscriberID = a.SubscriberID 
	WHERE (@ID IS NULL OR  a.AccountID = @ID) AND 
			(@AccountTypeId IS NULL OR 
				(AccountTypeID = @AccountTypeId AND a.SubscriberId=@SubscriberId AND ac.AccountStatusDesc='Active') ) 
	GROUP BY a.AccountId,
		a.AccountName, 
		a.AccountNumber, 
		a.AccountOpenDate,
		a.AccountCloseDate, 
		a.AccountTypeID, 
		a.AllocationAccountID, 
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
		a.IncludeInNetWorth,
		a.IncludePendingInBalance,
		a.IsPrimary,
		a.EscrowPayment,
		a.NextDueDate,
		a.[Periods],
		a.PeriodType,
		a.[NextStatementDate]
END