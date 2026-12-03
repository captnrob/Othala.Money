



CREATE PROCEDURE [dbo].[Notifications_Get](
   @UserID INT 
   ,@NotificationUserID INT 
   ,@NotificationDate DATE = NULL 
   ,@IsRead BIT = NULL
)
AS
BEGIN

   SELECT n.NotificationID
		, n.NotificationDate
		, n.NotificationText
		, n.UserId
		, n.IsRead 
   FROM dbo.Notifications n
   WHERE UserId = @NotificationUserID AND 
	(@NotificationDate IS NULL OR NotificationDate = @NotificationDate ) AND 
	(@IsRead IS NULL OR IsRead = @IsRead) 
	ORDER BY NotificationDate
		, IsRead 

END