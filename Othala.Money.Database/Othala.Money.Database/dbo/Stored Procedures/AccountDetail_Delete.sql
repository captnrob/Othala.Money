


-- =============================================
-- Author:		Bibber, Robert
-- Create date: 09/28/2013
-- Description:	Returns the Customer AccountDetails records corresponding to the ID passed in
-- =============================================
CREATE PROCEDURE [dbo].[AccountDetail_Delete](
		@ID INT 
)
AS
BEGIN
	SET NOCOUNT ON;

	DELETE FROM dbo.AccountDetail
	WHERE AccountDetailID=@ID 


END



