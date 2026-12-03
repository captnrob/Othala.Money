

CREATE PROCEDURE [dbo].[SubscriberOption_Delete](
	@ID INT 
)
AS
BEGIN
   SET NOCOUNT ON;


	DELETE FROM dbo.SubscriberOptions
	WHERE SubscriberOptionID = @ID 

END
