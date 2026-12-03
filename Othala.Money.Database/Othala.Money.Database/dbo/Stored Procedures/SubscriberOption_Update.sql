

CREATE PROCEDURE [dbo].[SubscriberOption_Update](
	@ID INT, 
	@UserID as INT, 
	@OptionName VARCHAR(25), 
	@OptionSetting INT 
)
AS
BEGIN
   SET NOCOUNT ON;


	UPDATE dbo.SubscriberOptions
	SET OptionName = @OptionName, OptionSetting = @OptionSetting, UpdatedBy = @UserID, UpdatedDate = GETDATE()
	WHERE SubscriberOptionID = @ID AND SubscriberID = (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID)

END
