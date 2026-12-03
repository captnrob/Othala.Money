


CREATE PROCEDURE [dbo].[UserToken_Delete]( 
      @ID INT 
)
AS
BEGIN
   SET NOCOUNT ON;
   
   DELETE FROM UserTokens WHERE TokenID = @ID

END


