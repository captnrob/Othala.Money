CREATE PROCEDURE [dbo].[PayrollSchedule_Update](
	@ID INT, 
	@UserID INT, 
	@EmployerID INT, 
	@PayrollScheduleDesc VARCHAR(50),
	@ScheduletypeID INT, 
	@PayrollBaseDate DATE 
)
AS 
BEGIN
    
    SET NOCOUNT ON;
    
	UPDATE dbo.PayrollSchedule
	SET  
		EmployerID = @EmployerID, 
		Payrollscheduledesc = @Payrollscheduledesc,
		scheduletypeID = @scheduletypeID, 
		PayrollBaseDate = @PayrollBaseDate ,
	  UpdatedBy = @UserID,
	  UpdatedDate = GETDATE()
	WHERE PayrollScheduleID = @ID AND 
		SubscriberID = (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID)

END

