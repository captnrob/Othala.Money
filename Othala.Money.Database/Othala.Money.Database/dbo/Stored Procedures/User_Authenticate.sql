-- =============================================
-- Starts a session for a user whose password the APPLICATION has already verified
-- (see ObjectFactory.AuthenticateUser / PasswordHasher). Creates the session token, records the
-- login time and returns the user row. It neither checks nor returns the password.
-- =============================================
CREATE PROCEDURE [dbo].[User_Authenticate](
	  @UserID INT, @TokenDate DATETIME
)
AS
BEGIN
	SET NOCOUNT ON;

	-- Re-check the account is still open (it may have been closed since the credentials were read).
	IF NOT EXISTS (
		SELECT 1 FROM dbo.Users u
		WHERE u.UserAccountID = @UserID
		AND u.UserAccountStatusID < (
			SELECT UserAccountStatusID
			FROM dbo.LU_UserAccountStatuses
			WHERE UserAccountStatusDescr = 'Closed'))
	BEGIN
		RETURN
	END

	--Create Token (UserToken_Create replaces any previous token for the user)
	EXEC UserToken_Create @UserID, @TokenDate

	UPDATE dbo.Users
	SET LastLoginDate = GETDATE()
	WHERE UseraccountId = @UserID

	SELECT
		u.UserAccountID AS ID,
		u.UserAccountID,
		u.SubscriberID,
		u.UserAccountName,
		u.UserFirstName,
		u.UserLastName,
		u.AccountCreatedDate AS AccountCreated,
		u.UserLoginName,
		u.UserAccountStatusID,
		u.LastLoginDate,
		u.UserRoleID,
		u.UserEmailAddress,
		u.MustChangePassword,
		ut.TokenID,
		ut.TokenDate,
		ut.ExpiresDate,
		ss.SettingValue as SessionTimeout,
		luas.UserAccountStatusDescr,
		lur.UserRoleDesc
	FROM Users u
	INNER JOIN UserTokens ut ON ut.UserID = u.UserAccountID
	INNER JOIN dbo.LU_UserAccountStatuses luas ON luas.UserAccountStatusID = u.UserAccountStatusID
	INNER JOIN dbo.LU_UserRoles lur ON lur.UserRoleID = u.UserRoleID
	INNER JOIN dbo.SystemSettings ss ON ss.SettingName = 'SessionTimeout'
	WHERE UseraccountId = @UserID

END
