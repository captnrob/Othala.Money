



CREATE PROCEDURE [dbo].[Notification_Get](
   @ID INT 
)
AS
BEGIN

      SELECT n.NotificationID
		, n.NotificationDate
		, n.NotificationText
		, n.UserId
		, n.IsRead 
   FROM dbo.Notifications n
   WHERE  NotificationID = @ID 

END