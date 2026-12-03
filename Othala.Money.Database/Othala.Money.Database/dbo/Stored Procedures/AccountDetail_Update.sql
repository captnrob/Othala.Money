


-- =============================================
-- Author:		Bibber, Robert
-- Create date: 09/28/2013
-- Description:	Returns the Customer AccountDetails records corresponding to the ID passed in
-- =============================================
CREATE PROCEDURE [dbo].[AccountDetail_Update](
		 @ID INT
		,@AccountID INT 
		,@TransactionDate DATETIME
		,@CheckNumber INT 
		,@PayeePayorName VARCHAR(255)
		,@Description VARCHAR(255) 
		,@TransactionTypeID INT 
		,@BudgetCategoryID INT = null
		,@ReconcileCodeID INT 
		,@NoteID INT=null 
		,@Amount MONEY
		,@InterestAmount DECIMAL(8,4) = 0
		,@UserID INT
		,@AllocationAccountId INT = NULL
		,@PayeePayorAccountId INT = NULL
		,@EscrowAmount MONEY  = 0	
)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @SubscriberID INT

	SELECT @SubscriberID = SubscriberID FROM dbo.Users u WHERE u.UserAccountID = @UserID

	UPDATE dbo.AccountDetail
	SET CheckNumber				= @CheckNumber
		,TransactionDate		= @TransactionDate
		,TransactionTypeId		= @TransactionTypeID
		,PayeePayorName			= @PayeePayorName
		,[Description]			= @Description
		,BudgetCategoryID		= @BudgetCategoryID
		,ReconcileCodeID		= @ReconcileCodeID
		,NoteID					= @NoteID
		,Amount					= @Amount
		,InterestAmount			= @InterestAmount
		,AllocationAccountId	= @AllocationAccountId
		,PayeePayorAccountId	= @PayeePayorAccountId 
		,EscrowAmount			= @EscrowAmount
		,UpdatedBy				= @UserID
		,UpdatedDate			= GETDATE()
	WHERE AccountDetailID=@ID AND AccountID = @AccountID 
		AND SubscriberID = (SELECT SubscriberID FROM dbo.Users u WHERE u.UserAccountID = @UserID)


END



