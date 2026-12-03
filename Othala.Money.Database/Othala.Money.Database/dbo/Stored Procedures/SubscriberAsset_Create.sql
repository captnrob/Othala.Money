



CREATE PROCEDURE [dbo].[SubscriberAsset_Create](
   @UserID INT, 
      @AssetValue MONEY, 
      @AssetName VARCHAR(50) = ''
)
AS
BEGIN
   SET NOCOUNT ON;


	INSERT INTO dbo.SubscriberAssets(
		SubscriberID, 
		AssetValue, 
		AssetName,
		CreatedBy, 
		CreatedDate, 
		UpdatedBy, 
		UpdatedDate) 
	VALUES(
		(SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID), 
		@AssetValue, 
		@AssetName,
		@UserID, 
		GETDATE(), 
		@UserID, 
		GETDATE()) 



END
