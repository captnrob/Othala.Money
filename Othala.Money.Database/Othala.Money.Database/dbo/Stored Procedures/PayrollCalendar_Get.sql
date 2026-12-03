
CREATE PROCEDURE [dbo].[PayrollCalendar_Get](
   @PayrollScheduleID as INT, 
   @UserID INT,
   @StartDate DATETIME = NULL, 
   @EndDate DATETIME = NULL 
)
AS
BEGIN
   SET NOCOUNT ON;
		
		

   SELECT 
      PayrollCalendarID, 
      SubscriberID,
      PayrollScheduleID,
      PayrollPeriodStart, 
      PayrollPeriodEnd, 
      PayrollDate
   FROM dbo.PayrollCalendar  
   WHERE PayrollScheduleID = @PayrollScheduleID AND
    (@StartDate IS NULL OR PayrollDate BETWEEN @StartDate AND ISNULL(@EndDate, GETDATE())) AND 
	SubscriberID = (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID)
   ORDER BY PayrollDate

END