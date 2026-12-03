CREATE PROCEDURE [dbo].[TransactionSchedule_Get]( 
   @ID INT 
)
AS
BEGIN

	SELECT TransactionScheduleID, 
		SubscriberID, 
		CreditAccountID, 
		DebitAccountID, 
		TransactionAmount, 
		TransactionTypeID, 
		[TransactionDescription],
		ScheduleTypeID, 
		ScheduleValue, 
		NextScheduleDate ,
		CreditBudgetCategoryId, 
		CreditAllocationAccountId ,
		DebitBudgetCategoryId, 
		DebitAllocationAccountId 
	FROM dbo.TransactionSchedule 
	WHERE TransactionScheduleID = @ID 
   
END