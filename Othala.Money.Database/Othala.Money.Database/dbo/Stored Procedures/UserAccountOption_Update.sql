CREATE PROCEDURE [dbo].[UserAccountOption_Update](
   @ID INT, 
   @UserAccountID as INT, 
   @OptionName VARCHAR(25), 
   @OptionSetting INT 
)
AS
BEGIN
   SET NOCOUNT ON;


   UPDATE dbo.[UserOptions]
   SET UserAccountID = @UserAccountID, OptionName = @OptionName, OptionSetting = @OptionSetting 
   WHERE UserAccountOptionID = @ID 

END