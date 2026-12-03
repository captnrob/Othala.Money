



CREATE PROCEDURE [dbo].[Notification_Create](
   @UserID INT 
   ,@NotificationUserID INT 
   ,@NotificationText VARCHAR(250)
   ,@NotificationDate DATE   
   ,@IsRead BIT = 0
)
AS
BEGIN

   INSERT INTO dbo.Notifications 
   (	 NotificationDate
		,NotificationText
		, UserId
		, IsRead
		, CreatedBy
		,CreatedDate)
   VALUES ( @NotificationDate
		,@NotificationText
		,@UserID
		,@IsRead
		,@UserID 
		,GETDATE()
		)

   RETURN @@IDENTITY

END