



CREATE PROCEDURE [dbo].[SubscriberAsset_Get](
   @ID as INT
)
AS
BEGIN
   SET NOCOUNT ON;



   SELECT 
      s.AssetID, 
      s.SubscriberID, 
      s.AssetValue, 
      s.AssetNAme 
   FROM dbo.SubscriberAssets s 
   WHERE s.AssetID = @ID 


END
