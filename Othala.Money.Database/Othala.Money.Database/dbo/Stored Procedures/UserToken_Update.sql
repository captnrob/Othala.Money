
CREATE PROCEDURE [dbo].[UserToken_Update]( 
      @ID INT, 
	  @TokenDate DATETIME,
	  @ExpiresDate DATETIME
)
AS
BEGIN
   SET NOCOUNT ON;
   


   UPDATE dbo.UserTokens 
   SET ExpiresDate = @ExpiresDate 
   WHERE TokenID = @ID

END
