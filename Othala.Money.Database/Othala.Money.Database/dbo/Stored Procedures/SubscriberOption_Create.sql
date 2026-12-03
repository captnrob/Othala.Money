

CREATE PROCEDURE [dbo].[SubscriberOption_Create](
	@UserID as INT, 
	@OptionName VARCHAR(25), 
	@OptionSetting INT 
)
AS
BEGIN
   SET NOCOUNT ON;


	INSERT INTO dbo.SubscriberOptions(SubscriberID, OptionName, OptionSetting, CreatedBy, CreatedDate, UpdatedBy, UpdatedDate)
	VALUES((SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID), @OptionName, @OptionSetting,@UserID, GETDATE(),@UserID, GETDATE())

END
