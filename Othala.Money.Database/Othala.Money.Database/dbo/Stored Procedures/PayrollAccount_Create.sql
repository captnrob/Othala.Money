


-- =============================================
-- Author:		Bibber, Robert
-- Create date: 09/28/2013
-- Description:	Returns the Customer Account records corresponding to the ID passed in
-- =============================================
CREATE PROCEDURE [dbo].[PayrollAccount_Create](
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

	 
		 
	INSERT INTO dbo.PayrollAccounts (
		PayrollScheduleID, 
		EmployeeID,
		BaseWage,
		BaseWageTypeID,
		Exemptions,
		SubscriberID,
		CreatedBy, 
		CreatedDate, 
		UpdatedBy,
		UpdatedDate)
	VALUES(
		@PayrollScheduleID, 
		@EmployeeID,
		@BaseWage,
		@BaseWageTypeID,
		@Exemptions,
		(SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID),
		@UserID, 
		GETDATE(), 
		@UserID, 
		GETDATE()
	)
	

END



