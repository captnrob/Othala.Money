
CREATE PROCEDURE [dbo].[SubscriberAssets_Get](
   @UserID as INT
)
AS
BEGIN
   SET NOCOUNT ON;

	DECLARE @TotalAssets MONEY 
	
	SELECT @TotalAssets = SUM(AssetValue) FROM dbo.SubscriberAssets WHERE SubscriberID = (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID)  

   SELECT 
      s.AssetID, 
      s.SubscriberID, 
      s.AssetValue, 
      s.AssetName, 
      @TotalAssets AS TotalAssets 
   FROM dbo.SubscriberAssets s 
   WHERE s.SubscriberID = (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID) 
   ORDER BY s.AssetID 

END