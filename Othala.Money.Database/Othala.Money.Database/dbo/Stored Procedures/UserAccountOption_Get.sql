
CREATE PROCEDURE [dbo].[UserAccountOption_Get](
   @ID as INT
)
AS
BEGIN
   SET NOCOUNT ON;



   SELECT 
      s.UserAccountOptionID, 
      s.UserAccountID, 
      s.OptionName, 
      s.OptionSetting 
   FROM [UserOptions] s 
   WHERE s.UserAccountOptionID = @ID 


END