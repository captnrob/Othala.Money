



-- =============================================
-- Author:		Bibber, Robert
-- Create date: 09/28/2013
-- Description:	Returns the Customer Account records corresponding to the ID passed in
-- =============================================
CREATE PROCEDURE dbo.PayrollAccountDetail_Update(
		@ID INT,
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

	 
		 
	UPDATE [dbo].[PayrollAccountDetail]
    SET PayrollCalendarID = @PayrollCalendarID
           ,HoursWorked = @HoursWorked
           ,Rate = @Rate
           ,BaseWageTypeID = @BaseWageTypeID
           ,GrossWages = @GrossWages
           ,PreTaxDeductions = @PreTaxDeductions
           ,AdjGrossWages = @AdjGrossWages
           ,Exemptions = @Exemptions
           ,FedTax = @FedTax
           ,SSTax = @SSTax
           ,MedTax = @MedTax
           ,StateTax = @StateTax
           ,OtherTax = @OtherTax
           ,OtherWithHolding = @OtherWithHolding
           ,PayAdvance = @PayAdvance
           ,NetPay = @NetPay
           ,UpdatedBy = @UserID
           ,UpdatedDate = GETDATE()
	WHERE PayrollAccountDetailID = @ID AND 
		SubscriberID = (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID) AND 
		PayrollAccountID = @PayrollAccountID

	

END




