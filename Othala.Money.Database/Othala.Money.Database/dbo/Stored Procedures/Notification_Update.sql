



CREATE PROCEDURE [dbo].[Notification_Update](
    @ID INT
   ,@UserID INT 
   ,@NotificationUserID INT 
   ,@NotificationText VARCHAR(250)
   ,@NotificationDate DATE  
   ,@IsRead BIT = 0
)
AS
BEGIN

   UPDATE dbo.Notifications 
   SET NotificationDate = @NotificationDate 
	, NotificationText = @NotificationText 
	,UserId = @NotificationUserID 
	,IsRead = @IsRead 
	,UpdatedBy=@UserId 
	,UpdatedDate=GETDATE()
   WHERE NotificationID = @ID 

END