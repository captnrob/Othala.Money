



-- =============================================
-- Author:		Bibber, Robert
-- Create date: 09/28/2013
-- Description:	Returns the Customer Account records corresponding to the ID passed in
-- =============================================
CREATE PROCEDURE dbo.PayrollAccountDetails_Get(
		@PayrollAccountID INT ,
		@UserID INT
)
AS
BEGIN
	SET NOCOUNT ON;

	 
		 
		SELECT [PayrollAccountDetailID]
		  ,[PayrollAccountID]
		  ,[SubscriberID]
		  ,[PayrollCalendarID]
		  ,[HoursWorked]
		  ,[Rate]
		  ,[BaseWageTypeID]
		  ,[GrossWages]
		  ,[PreTaxDeductions]
		  ,[AdjGrossWages]
		  ,[Exemptions]
		  ,[FedTax]
		  ,[SSTax]
		  ,[MedTax]
		  ,[StateTax]
		  ,[OtherTax]
		  ,[OtherWithHolding]
		  ,[PayAdvance]
		  ,[NetPay]
	  FROM [dbo].[PayrollAccountDetail] pad
		WHERE PayrollAccountID = @PayrollAccountID 
		ORDER BY pad.PayrollAccountDetailID

	

END




