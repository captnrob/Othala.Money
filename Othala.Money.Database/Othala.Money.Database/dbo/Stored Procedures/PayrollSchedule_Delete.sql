CREATE PROCEDURE [dbo].[PayrollSchedule_Delete](
	@ID INT 
)
AS 
BEGIN

    
	DELETE FROM dbo.PayrollSchedule 
	WHERE PayrollScheduleID = @ID

END

