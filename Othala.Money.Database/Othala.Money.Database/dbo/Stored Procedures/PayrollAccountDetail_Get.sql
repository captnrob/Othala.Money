



-- =============================================
-- Author:		Bibber, Robert
-- Create date: 09/28/2013
-- Description:	Returns the Customer Account records corresponding to the ID passed in
-- =============================================
CREATE PROCEDURE [dbo].[PayrollAccountDetail_Get](
		@ID INT 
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
		  ,[CreatedBy]
		  ,[CreatedDate]
		  ,[UpdatedBy]
		  ,[UpdatedDate]
	  FROM [dbo].[PayrollAccountDetail]
		WHERE PayrollAccountDetailID = @ID 

	

END




