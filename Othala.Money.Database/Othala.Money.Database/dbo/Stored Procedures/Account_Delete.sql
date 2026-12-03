



CREATE PROCEDURE [dbo].[Account_Delete](
	@ID							INT
)
AS
BEGIN

	DELETE FROM Accounts WHERE AccountID = @ID 

END





