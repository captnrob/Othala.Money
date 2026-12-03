CREATE PROCEDURE [dbo].[PayrollSchedule_GET](
	@ID INT 
)
AS 
BEGIN


    
	SELECT ps.PayrollScheduleID, 
		ps.SubscriberID, 
		ps.EmployerID, 
		ps.PayrollScheduleDesc, 
		ps.ScheduleTypeID, 
		ps.PayrollBaseDate, 
		st.ScheduleTypeDesc    
	FROM dbo.PayrollSchedule ps
	INNER JOIN dbo.LU_ScheduleTypes st ON st.ScheduleTypeID = ps.ScheduleTypeID 
	WHERE PayrollScheduleID = @ID

END

