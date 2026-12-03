



CREATE PROCEDURE [dbo].[SubscriberAsset_Update](
   @ID INT, 
   @UserID INT, 
      @AssetValue MONEY, 
      @AssetName VARCHAR(50) = ''
)
AS
BEGIN
   SET NOCOUNT ON;


	UPDATE dbo.SubscriberAssets 
	SET  
		AssetValue = @AssetValue, 
		AssetName = @AssetName, 
		UpdatedBy = @UserID, 
		UpdatedDate = GETDATE()
	WHERE AssetID = @ID AND SubscriberID = (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID)




END
