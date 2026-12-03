CREATE PROCEDURE [dbo].[PayrollSchedule_Create](
	@UserID INT, 
	@EmployerID INT, 
	@PayrollScheduleDesc VARCHAR(50),
	@ScheduletypeID INT, 
	@PayrollBaseDate DATE 
)
AS 
BEGIN
    
    SET NOCOUNT ON;
    
	INSERT INTO dbo.PayrollSchedule(
			SubscriberID, 
			EmployerID, 
			Payrollscheduledesc,
			scheduletypeID, 
			PayrollBaseDate,
			CreatedBy,
			CreatedDate,
			UpdatedBy,
			UpdatedDate)
	VALUES(
			(SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID), 
			@EmployerID, 
			@Payrollscheduledesc,
			@scheduletypeID, 
			@PayrollBaseDate,
			@UserID,
			GETDATE(),
			@UserID,
			GETDATE()) 

END

