-- =============================================
-- Replaces a user's stored password hash. Used to upgrade legacy/older hashes after a successful login
-- and by the one-off migration. @ExpectedCurrent guards against overwriting a password that changed
-- in the meantime (pass NULL to skip the check).
-- =============================================
CREATE PROCEDURE [dbo].[User_SetPasswordHash](
	@ID INT,
	@PasswordHash NVARCHAR(1000),
	@ExpectedCurrent NVARCHAR(1000) = NULL
)
AS
BEGIN
	SET NOCOUNT ON;

	UPDATE dbo.Users
	SET userPassword = @PasswordHash
	WHERE UserAccountID = @ID
	AND (@ExpectedCurrent IS NULL OR userPassword = @ExpectedCurrent)

	SELECT @@ROWCOUNT AS RowsUpdated
END
