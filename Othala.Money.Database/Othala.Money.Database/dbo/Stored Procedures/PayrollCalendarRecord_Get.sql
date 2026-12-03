
CREATE PROCEDURE [dbo].[PayrollCalendarRecord_Get](
   @ID as INT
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
   WHERE PayrollCalendarID = @ID  


END