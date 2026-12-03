CREATE PROCEDURE [dbo].[UserAccountOptions_Get](
   @UserAccountID as INT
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
   WHERE s.UserAccountID = @UserAccountID 
   ORDER BY s.UserAccountOptionID 

END