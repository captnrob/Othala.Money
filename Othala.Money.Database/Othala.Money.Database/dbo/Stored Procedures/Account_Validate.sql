

-- =============================================
-- Author:		Bibber, Robert
-- Create date: 09/28/2013
-- Description:	Returns the Customer Account records corresponding to the ID passed in
-- =============================================
CREATE PROCEDURE [dbo].[Account_Validate](
		@ID INT=0,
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
		@EscrowPayment money=null,
		@NextDueDate date=null,
		@Periods int=null,
		@PeriodType int = null,
		@NextStatementDate DATE = NULL
)
AS
BEGIN
	SET NOCOUNT ON;
	BEGIN TRY

		if @IsPrimary=1 and @AccountTypeID=(Select accountTypeId FROM LU_AccountTypes WHERE AccountTypeDesc = 'Checking') AND 
			exists(Select AccountId FROM dbo.Accounts a WHERE a.AccountID <> @ID AND IsPrimary=1 AND SubscriberID=(SELECT SubscriberId FROM dbo.Users u WHERE u.UserAccountID=@UserId))
		BEGIN
			RAISERROR('Validation Exception: Primary Checking account already exists', 16,1)

		END

	END TRY
BEGIN CATCH
    DECLARE @ErrorMessage NVARCHAR(4000);
    DECLARE @ErrorSeverity INT;
    DECLARE @ErrorState INT;

    SELECT 
        @ErrorMessage = ERROR_MESSAGE(),
        @ErrorSeverity = ERROR_SEVERITY(),
        @ErrorState = ERROR_STATE();

    -- Use RAISERROR inside the CATCH block to return error
    -- information about the original error that caused
    -- execution to jump to the CATCH block.
    RAISERROR (@ErrorMessage, -- Message text.
               @ErrorSeverity, -- Severity.
               @ErrorState -- State.
               );
END CATCH;

END