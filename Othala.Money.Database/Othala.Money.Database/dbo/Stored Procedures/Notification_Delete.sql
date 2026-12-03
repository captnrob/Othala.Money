



CREATE PROCEDURE [dbo].[Notifications_Delete](
   @ID INT 
)
AS
BEGIN

   DELETE
   FROM dbo.Notifications 
   WHERE NotificationID = @ID 

END