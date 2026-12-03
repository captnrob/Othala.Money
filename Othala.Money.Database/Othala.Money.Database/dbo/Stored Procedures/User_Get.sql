


CREATE PROCEDURE [dbo].[User_Get](
   @ID as INT
)
AS
BEGIN
   SET NOCOUNT ON;

   SELECT 
      u.UserAccountID AS ID, 
      u.UserAccountID,
      u.SubscriberID, 
      u.UserAccountName, 
      u.UserFirstName, 
      u.UserLastName, 
      u.AccountCreatedDate AS AccountCreated, 
      u.UserLoginName, 
      u.UserPassword, 
      u.UserAccountStatusID, 
      u.LastLoginDate, 
      u.UserRoleID, 
      u.UserEmailAddress, 
      u.MustChangePassword, 
	  ISNULL(ut.TokenID,0) AS TokenID, 
	  ISNULL(ut.TokenDate,GETDATE()) AS TokenDate, 
	  ISNULL(ut.ExpiresDate,GETDATE()) AS ExpiresDate,
	  ISNULL(ss.SettingValue,20) AS SessionTimeout, 
      luas.UserAccountStatusDescr, 
      lur.UserRoleDesc 
   FROM Users u 
   INNER JOIN dbo.LU_UserAccountStatuses luas ON luas.UserAccountStatusID = u.UserAccountStatusID 
   INNER JOIN dbo.LU_UserRoles lur ON lur.UserRoleID = u.UserRoleID
   LEFT JOIN dbo.UserTokens ut on ut.UserID = u.UserAccountID 
   LEFT JOIN dbo.SystemSettings ss on ss.SettingName = 'SessionTimeout' 
   WHERE u.UserAccountID = @ID

END

