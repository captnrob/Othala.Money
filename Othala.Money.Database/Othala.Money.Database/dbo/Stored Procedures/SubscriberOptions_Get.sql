

CREATE PROCEDURE [dbo].[SubscriberOptions_Get](
   @UserID as INT
)
AS
BEGIN
   SET NOCOUNT ON;



   SELECT 
		s.SubscriberOptionID, 
		s.SubscriberID, 
		s.OptionName, 
		s.OptionSetting 
   FROM SubscriberOptions s 
   WHERE s.SubscriberID = (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID) 
	ORDER BY s.SubscriberOptionID 

END
