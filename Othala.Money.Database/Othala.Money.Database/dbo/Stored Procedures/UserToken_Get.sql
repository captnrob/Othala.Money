

CREATE PROCEDURE [dbo].[UserToken_Get]( 
      @ID INT 
)
AS
BEGIN
   SET NOCOUNT ON;
   
   DECLARE @Timeout INT 

   SELECT @Timeout = ss.SettingValue FROM SystemSettings ss WHERE SettingName = 'SessionTimeout'

   SELECT TokenID, UserID as UserAccountID, TokenDate, ExpiresDate, @Timeout as SessionTimeout FROM UserTokens WHERE TokenID = @ID

END

