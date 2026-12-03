



-- =============================================
-- Author:		Bibber, Robert
-- Create date: 09/28/2013
-- Description:	Returns the Customer Account records corresponding to the ID passed in
-- =============================================
CREATE PROCEDURE dbo.PayrollAccountDetail_Delete(
		@ID INT 
)
AS
BEGIN
	SET NOCOUNT ON;

	 
		 
	DELETE FROM [dbo].[PayrollAccountDetail]
	WHERE PayrollAccountDetailID = @ID 

	

END




