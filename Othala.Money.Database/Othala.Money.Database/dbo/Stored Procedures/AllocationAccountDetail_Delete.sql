





CREATE PROCEDURE [dbo].[AllocationAccountDetail_Delete](
		@ID INT
)
AS
BEGIN

	

		DELETE FROM [dbo].[AllocationAccountDetail]
		 WHERE [AllocationAccountDetailID] = @ID 


END







