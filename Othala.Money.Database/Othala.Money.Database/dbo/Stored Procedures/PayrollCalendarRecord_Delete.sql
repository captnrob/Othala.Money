
CREATE PROCEDURE [dbo].[PayrollCalendarRecord_Delete](
	@ID INT 
)
AS
BEGIN
   SET NOCOUNT ON;

   
	DELETE FROM
		dbo.PayrollCalendar 
	WHERE PayrollCalendarID = @ID


END