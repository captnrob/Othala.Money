


-- =============================================
-- Author:		Bibber, Robert
-- Create date: 09/28/2013
-- Description:	Returns the Customer Account records corresponding to the ID passed in
-- =============================================
CREATE PROCEDURE [dbo].[PayrollAccount_Update](
		@ID INT,
		@PayrollScheduleID INT, 
		@EmployeeID INT,
		@BaseWage MONEY,
		@BaseWageTypeID INT,
		@Exemptions INT,
		@UserID INT
)
AS
BEGIN
	SET NOCOUNT ON;

	 
		 
	UPDATE dbo.PayrollAccounts 
	SET
		PayrollScheduleID = @PayrollScheduleID, 
		EmployeeID = @EmployeeID,
		BaseWage = @BaseWage,
		BaseWageTypeID = @BaseWageTypeID,
		Exemptions = @Exemptions,
		UpdatedBy = @UserID,
		UpdatedDate = GETDATE()
	WHERE PayrollAccountID = @ID AND SubscriberID = (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID)
	

	

END



