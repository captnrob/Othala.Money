CREATE PROCEDURE [dbo].[TransactionSchedules_Get]( 
   @UserID INT 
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
		NextScheduleDate,
		CreditBudgetCategoryId, 
		CreditAllocationAccountId ,
		DebitBudgetCategoryId, 
		DebitAllocationAccountId 
	FROM dbo.TransactionSchedule 
	WHERE SubscriberID = (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID)  
	ORDER BY TransactionScheduleID 
   
END