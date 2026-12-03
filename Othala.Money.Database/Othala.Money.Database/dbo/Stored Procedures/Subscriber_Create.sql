

CREATE PROCEDURE [dbo].[Subscriber_Create](
	@FirstName				VARCHAR(50),
	@LastName				VARCHAR(50), 
	@AddressID				INT, 
	@SubscriptionLevelID	INT
)
AS
BEGIN

	INSERT INTO dbo.Subscribers (FirstName, LastName, AccountCreatedDate, AddressID, SubscriptionLevelID )
	VALUES (@FirstName, @LastName, GETDATE(), @AddressID, @SubscriptionLevelID)

	RETURN @@IDENTITY

END


