CREATE PROCEDURE [dbo].[UserAccountOption_Create](
   @UserAccountID as INT, 
   @OptionName VARCHAR(25), 
   @OptionSetting INT 
)
AS
BEGIN
   SET NOCOUNT ON;


   INSERT INTO dbo.[UserOptions](UserAccountID, OptionName, OptionSetting)
   VALUES(@UserAccountID, @OptionName, @OptionSetting)

END