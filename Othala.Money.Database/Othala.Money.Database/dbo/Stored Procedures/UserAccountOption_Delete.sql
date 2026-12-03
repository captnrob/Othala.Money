CREATE PROCEDURE [dbo].[UserAccountOption_Delete](
   @ID INT 
)
AS
BEGIN
   SET NOCOUNT ON;


   DELETE FROM dbo.[UserOptions]
   WHERE UserAccountOptionID = @ID 

END