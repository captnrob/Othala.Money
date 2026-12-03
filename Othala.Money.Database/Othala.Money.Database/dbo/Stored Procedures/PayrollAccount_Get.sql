


-- =============================================
-- Author:		Bibber, Robert
-- Create date: 09/28/2013
-- Description:	Returns the Customer Account records corresponding to the ID passed in
-- =============================================
CREATE PROCEDURE [dbo].[PayrollAccount_Get](
	@ID as INT
)
AS
BEGIN
	SET NOCOUNT ON;

	SELECT 
		pa.PayrollAccountID as ID, 
		pa.PayrollScheduleID, 
		ps.EmployerID,
		ps.PayrollScheduleDesc,
		ps.ScheduleTypeID, 
		ps.PayrollBaseDate, 
		pa.EmployeeID,
		pa.BaseWage,
		pa.BaseWageTypeID,
		pa.Exemptions,
		pa.SubscriberID 
	FROM dbo.PayrollAccounts pa 
	INNER JOIN dbo.PayrollSchedule ps ON ps.PayrollScheduleID = pa.PayrollScheduleID AND ps.SubscriberID = pa.SubscriberID 
	WHERE pa.payrollAccountID = @ID 

END



