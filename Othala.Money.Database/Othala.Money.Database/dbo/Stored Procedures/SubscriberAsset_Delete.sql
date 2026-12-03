



CREATE PROCEDURE [dbo].[SubscriberAsset_Delete](
   @ID INT 
)
AS
BEGIN
   SET NOCOUNT ON;


	DELETE FROM dbo.SubscriberAssets 
	WHERE AssetID = @ID




END
