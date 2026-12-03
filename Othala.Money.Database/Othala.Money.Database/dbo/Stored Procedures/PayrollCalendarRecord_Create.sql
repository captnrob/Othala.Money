
CREATE PROCEDURE [dbo].[PayrollCalendarRecord_Create](
   @UserID INT,
   @PayrollScheduleID INT,
   @PayrollPeriodStart DATETIME, 
   @PayrollPeriodEnd DATETIME, 
   @PayrollDate DATETIME 
)
AS
BEGIN
   SET NOCOUNT ON;

   
	INSERT INTO 
		dbo.PayrollCalendar(SubscriberID,
						  PayrollScheduleID,
						  PayrollPeriodStart, 
						  PayrollPeriodEnd, 
						  PayrollDate,
						  CreatedBy,
						  CreatedDate,
						  UpdatedBy,
						  UpdatedDate)
	VALUES((SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID),
		  @PayrollScheduleID,
		  @PayrollPeriodStart, 
		  @PayrollPeriodEnd, 
		  @PayrollDate,
		  @UserID,
		  GETDATE(),
		  @UserID,
		  GETDATE())


END