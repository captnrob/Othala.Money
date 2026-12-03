

CREATE PROCEDURE [dbo].[User_Delete]( 
		@ID INT
)
AS
BEGIN
	SET NOCOUNT ON;
	
	DELETE FROM dbo.Users 
	WHERE UserAccountID = @ID 
	
END

