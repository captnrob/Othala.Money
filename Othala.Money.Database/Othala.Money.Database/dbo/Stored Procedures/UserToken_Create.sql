
CREATE PROCEDURE [dbo].[UserToken_Create]( 
	  @UserAccountID INT, 
	  @TokenDate DATETIME,
	  @ExpiresDate DATETIME = NULL
)
AS
BEGIN
   SET NOCOUNT ON;
   
   DECLARE @Timeout INT 

   SELECT @Timeout = ss.SettingValue FROM SystemSettings ss WHERE SettingName = 'SessionTimeout'

   IF @ExpiresDate IS NULL
   BEGIN
		SELECT @ExpiresDate = DATEADD(minute,@Timeout,@TokenDate)
   END

   DELETE FROM UserTokens WHERE UserID = @UserAccountID

   INSERT INTO dbo.UserTokens(UserID, TokenDate, ExpiresDate) 
   VALUES (@UserAccountID, @TokenDate, @ExpiresDate)


  RETURN @@Identity
END
