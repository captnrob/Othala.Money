
CREATE PROCEDURE [dbo].[Subscriber_Update](
	@ID						INT, 
	@FirstName				VARCHAR(50),
	@LastName				VARCHAR(50), 
        @AddressID                              INT = NULL, 
	@SubscriptionLevelID	INT
)
AS
BEGIN

	UPDATE dbo.Subscribers 
	SET FirstName = @FirstName, 
		LastName = @LastName, 
		SubscriptionLevelID = @SubscriptionLevelID, 
                AddressID = @AddressID 
	WHERE SubscriberID = @ID

	RETURN @@IDENTITY

END


