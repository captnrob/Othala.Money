
CREATE PROCEDURE [dbo].[PayrollCalendarRecord_Update](
	@ID INT, 
	@UserID INT,
	@PayrollScheduleID INT,
	@PayrollPeriodStart DATETIME, 
	@PayrollPeriodEnd DATETIME, 
	@PayrollDate DATETIME 
)
AS
BEGIN
   SET NOCOUNT ON;

   
	UPDATE
		dbo.PayrollCalendar 
	SET 
	  PayrollScheduleID = @PayrollScheduleID,
	  PayrollPeriodStart = @PayrollPeriodStart, 
	  PayrollPeriodEnd = @PayrollPeriodEnd, 
	  PayrollDate = @PayrollDate,
	  UpdatedBy = @UserID,
	  UpdatedDate = GETDATE() 
	WHERE PayrollCalendarID = @ID AND 
		SubscriberID = (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID) 


END