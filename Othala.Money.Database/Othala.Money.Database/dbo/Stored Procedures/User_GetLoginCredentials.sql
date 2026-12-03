-- =============================================
-- Returns the stored password hash for an active (not closed) login, so the application can verify
-- the password. Returns no row when the login doesn't exist or is closed.
-- =============================================
CREATE PROCEDURE [dbo].[User_GetLoginCredentials](
	@UserName VARCHAR(50)
)
AS
BEGIN
	SET NOCOUNT ON;

	SELECT u.UserAccountID, u.userPassword AS PasswordHash
	FROM dbo.Users u
	WHERE u.UserLoginName = @UserName
	AND u.UserAccountStatusID < (
		SELECT UserAccountStatusID
		FROM dbo.LU_UserAccountStatuses
		WHERE UserAccountStatusDescr = 'Closed')
END
