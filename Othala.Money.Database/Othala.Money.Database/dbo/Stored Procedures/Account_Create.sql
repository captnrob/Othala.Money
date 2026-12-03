



CREATE PROCEDURE [dbo].[Account_Create](
		@AccountName VARCHAR(25), 
		@AccountNumber VARCHAR(25), 
		@AccountOpenDate DATETIME,
		@AccountCloseDate DATETIME = NULL, 
		@AccountTypeID INT, 
		@AllocationAccountID INT, 
		@APR DECIMAL(8,4), 
		@CreditLimit DECIMAL(18,4),
		@EntityID INT, 
		@NoteID INT=NULL, 
		@PaymentAmount MONEY,
		@ReconcileAvlbBalance MONEY,
		@ReconcileBalance MONEY, 
		@AccountStatus INT,
		@UserID INT,
		@AccountGroupId INT,
		@IncludeInNetWorth BIT,
		@IncludePendingInBalance BIT,
		@IsPrimary BIT,
		@EscrowPayment money,
		@NextDueDate date = null,
		@Periods int,
		@PeriodType int,
		@NextStatementDate DATE = NULL
)
AS
BEGIN

	INSERT INTO dbo.Accounts (
		AccountName, 
		AccountNumber, 
		AccountOpenDate,
		AccountCloseDate, 
		AccountTypeID, 
		AllocationAccountID, 
		APR, 
		CreditLimit,
		EntityID, 
		NoteID, 
		PaymentAmount,
		ReconcileAvlbBalance, 
		ReconcileBalance, 
		AccountStatus,
		SubscriberID,
		AccountGroupId,
		IncludeInNetWorth,
		IncludePendingInBalance,
		IsPrimary,
		EscrowPayment,
		NextDueDate,
		[Periods],
		PeriodType,		
		[NextStatementDate],
		CreatedBy, 
		CreatedDate)
	VALUES (
		@AccountName, 
		@AccountNumber, 
		@AccountOpenDate,
		@AccountCloseDate, 
		@AccountTypeID, 
		@AllocationAccountID, 
		@APR, 
		@CreditLimit,
		@EntityID, 
		@NoteID, 
		@PaymentAmount,
		@ReconcileAvlbBalance, 
		@ReconcileBalance, 
		@AccountStatus,
		(SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID), 
		@AccountGroupID,
		@IncludeInNetWorth,
		@IncludePendingInBalance,
		@IsPrimary,
		@EscrowPayment,
		@NextDueDate,
		@Periods,
		@PeriodType,
		@NextStatementDate,
		@UserID, 
		GETDATE())

	RETURN @@IDENTITY

END





