CREATE PROCEDURE [dbo].[TransactionSchedule_Update]( 
   @ID INT, 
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

	   
	UPDATE dbo.TransactionSchedule 
	SET 
		CreditAccountID = @CreditAccountID, 
		DebitAccountID = @DebitAccountID, 
		TransactionAmount = @TransactionAmount, 
		TransactionTypeID = @TransactionTypeID, 
		[TransactionDescription] = @TransactionDescription,
		ScheduleTypeID = @ScheduleTypeID, 
		ScheduleValue = @ScheduleValue, 
		UpdatedBy = @UserID, 
		UpdatedDate = GETDATE(),
		NextScheduleDate=@NextScheduleDate ,
		CreditBudgetCategoryId = @CreditBudgetCategoryId ,
		CreditAllocationAccountId = @CreditAllocationAccountId ,
		DebitBudgetCategoryId = @DebitBudgetCategoryId ,
		DebitAllocationAccountId = @DebitAllocationAccountId 
	WHERE TransactionScheduleID = @ID AND SubscriberID = (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID)  
   
END