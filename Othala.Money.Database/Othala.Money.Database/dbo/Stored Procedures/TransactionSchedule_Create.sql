CREATE PROCEDURE [dbo].[TransactionSchedule_Create]( 
   @UserID INT, 
   @CreditAccountID INT, 
   @DebitAccountID INT, 
   @TransactionAmount MONEY, 
   @TransactionTypeID INT, 
   @ScheduleTypeID INT, 
   @ScheduleValue INT,
   @NextScheduleDate Date,
   @CreditBudgetCategoryId INT = NULL,
   @CreditAllocationAccountId INT = NULL,
   @DebitBudgetCategoryId INT = NULL,
   @DebitAllocationAccountId INT = NULL,
   @TransactionDescription VARCHAR(100) = NULL
)
AS
BEGIN

	   
	INSERT INTO dbo.TransactionSchedule(
			SubscriberID
			, CreditAccountID
			, DebitAccountID
			, TransactionAmount
			, TransactionTypeID
			, TransactionDescription 
			, ScheduleTypeID
			, ScheduleValue
			, CreatedBy
			, CreatedDate
			, UpdatedBy
			, UpdatedDate
			,NextScheduleDate
			,CreditBudgetCategoryId
			,CreditAllocationAccountId
			,DebitBudgetCategoryId
			,DebitAllocationAccountId)
	VALUES((SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID) , 
		   @CreditAccountID, 
		   @DebitAccountID, 
		   @TransactionAmount, 
		   @TransactionTypeID, 
		   @TransactionDescription,
		   @ScheduleTypeID, 
		   @ScheduleValue,
		   @UserID, 
		   GETDATE(),
		   @UserID, 
		   GETDATE(),
		   @NextScheduleDate,
		   @CreditBudgetCategoryId,
		   @CreditAllocationAccountId,
		   @DebitBudgetCategoryId,
		   @DebitAllocationAccountId)
   
END