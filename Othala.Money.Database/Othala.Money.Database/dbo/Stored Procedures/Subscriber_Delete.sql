-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE PROCEDURE Subscriber_Delete 
@ID INT
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	DECLARE @SubscriptionLevelID INT 
	
	SELECT @SubscriptionLevelID=SubscriptionLevelID FROM LU_SubscriptionLevels WHERE SubscriptionLevelDesc = 'Deleted'
	
	IF @SubscriptionLevelID > 0 
	BEGIN
	    UPDATE dbo.Subscribers 
	    SET SubscriptionLevelID = @SubscriptionLevelID, 
			AccountClosedDate = CASE 
									WHEN AccountClosedDate IS NULL THEN GETDATE() 
									ELSE AccountClosedDate 
								END 
	    WHERE SubscriberID = @ID
	END
	
END
