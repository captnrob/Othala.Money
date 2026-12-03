



CREATE PROCEDURE [dbo].[Account_Update](
		@ID INT,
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

	UPDATE dbo.Accounts 
	SET AccountName = @AccountName, 
		AccountNumber = @AccountNumber, 
		AccountOpenDate = @AccountOpenDate, 
		AccountCloseDate = @AccountCloseDate, 
		AccountTypeID = @AccountTypeID, 
		AllocationAccountID = @AllocationAccountID, 
		APR = @APR, 
		CreditLimit = @CreditLimit,
		EntityID = @EntityID, 
		NoteID = @NoteID, 
		PaymentAmount = @PaymentAmount,
		ReconcileAvlbBalance = @ReconcileAvlbBalance, 
		ReconcileBalance = @ReconcileBalance, 
		AccountStatus = @AccountStatus,
		AccountGroupId = @AccountGroupId,
		IncludeInNetWorth=@IncludeInNetWorth,
		IncludePendingInBalance=@IncludePendingInBalance,
		IsPrimary=@IsPrimary,
		EscrowPayment=@EscrowPayment,
		NextDueDate = @NextDueDate,
		[Periods] = @Periods,
		PeriodType = @PeriodType ,
		[NextStatementDate]=@NextStatementDate,
		UpdatedBy=@UserID, 
		UpdatedDate = GETDATE() 
	WHERE AccountID = @ID 
		AND SubscriberID = (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID)



END





