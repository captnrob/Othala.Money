

CREATE PROCEDURE [dbo].[SubscriberOption_Get](
   @ID as INT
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
   WHERE s.SubscriberOptionID = @ID 


END
