


-- =============================================
-- Author:		Bibber, Robert
-- Create date: 09/28/2013
-- Description:	Returns the Customer AccountDetails records corresponding to the ID passed in
-- =============================================
CREATE PROCEDURE [dbo].[AccountDetail_Create](
		 @AccountID INT 
		,@TransactionDate DATETIME
		,@CheckNumber INT 
		,@PayeePayorName VARCHAR(255)
		,@Description VARCHAR(255) 
		,@TransactionTypeID INT 
		,@BudgetCategoryID INT =null
		,@ReconcileCodeID INT 
		,@NoteID INT=NULL 
		,@Amount MONEY
		,@InterestAmount DECIMAL(8,4) 
		,@UserID INT
		,@AllocationAccountId INT = NULL
		,@PayeePayorAccountId INT = NULL
		,@EscrowAmount MONEY  = 0	
)
AS
BEGIN
	SET NOCOUNT ON;

	INSERT INTO dbo.AccountDetail(AccountID 
		,TransactionDate
		,CheckNumber 
		,PayeePayorName
		,[Description]
		,TransactionTypeID
		,BudgetCategoryID
		,ReconcileCodeID
		,NoteID
		,Amount
		,InterestAmount
		,SubscriberID
		,AllocationAccountId
		,PayeePayorAccountId
		,EscrowAmount
		,CreatedBy
		,CreatedDate
		,UpdatedBy
		,UpdatedDate)
	VALUES(@AccountID
		,@TransactionDate
		,@CheckNumber
		,@PayeePayorName
		,@Description
		,@TransactionTypeID
		,@BudgetCategoryID 
		,@ReconcileCodeID 
		,@NoteID 
		,@Amount
		,@InterestAmount 
		,(SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID)
		,@AllocationAccountId
		,@PayeePayorAccountId
		,@EscrowAmount
		,@UserID
		,GETDATE()
		,@UserID
		,GETDATE())


		RETURN @@IDENTITY
END



