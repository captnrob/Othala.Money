



-- =============================================
-- Author:		Bibber, Robert
-- Create date: 09/28/2013
-- Description:	Returns the Customer Account records corresponding to the ID passed in
-- =============================================
CREATE PROCEDURE dbo.PayrollAccountDetail_Create(
		@PayrollAccountID int,
			@PayrollCalendarID int,
			@HoursWorked decimal(18,4),
			@Rate money,
			@BaseWageTypeID int,
			@GrossWages money,
			@PreTaxDeductions money,
			@AdjGrossWages money,
			@Exemptions int,
			@FedTax money,
			@SSTax money,
			@MedTax money,
			@StateTax money,
			@OtherTax money,
			@OtherWithHolding money,
			@PayAdvance money,
			@NetPay money,
		@UserID INT
)
AS
BEGIN
	SET NOCOUNT ON;

	 
		 
	INSERT INTO dbo.PayrollAccountDetail (
			PayrollAccountID
           ,SubscriberID
           ,PayrollCalendarID
           ,HoursWorked
           ,Rate
           ,BaseWageTypeID
           ,GrossWages
           ,PreTaxDeductions
           ,AdjGrossWages
           ,Exemptions
           ,FedTax
           ,SSTax
           ,MedTax
           ,StateTax
           ,OtherTax
           ,OtherWithHolding
           ,PayAdvance
           ,NetPay
           ,CreatedBy
           ,CreatedDate
           ,UpdatedBy
           ,UpdatedDate)
	VALUES(
			@PayrollAccountID,
			(SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID),
			@PayrollCalendarID,
			@HoursWorked,
			@Rate,
			@BaseWageTypeID,
			@GrossWages,
			@PreTaxDeductions,
			@AdjGrossWages,
			@Exemptions,
			@FedTax,
			@SSTax,
			@MedTax,
			@StateTax,
			@OtherTax,
			@OtherWithHolding,
			@PayAdvance,
			@NetPay,
			@UserID, 
			GETDATE(), 
			@UserID, 
			GETDATE()
	)
	

END




