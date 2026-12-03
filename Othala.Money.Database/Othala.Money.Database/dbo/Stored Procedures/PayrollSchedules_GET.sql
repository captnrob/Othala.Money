CREATE PROCEDURE [dbo].[PayrollSchedules_GET](
	@EmployerID INT, 
	@UserID INT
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
	WHERE ps.EmployerID = @EmployerID AND ps.SubscriberID = (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID)

END

