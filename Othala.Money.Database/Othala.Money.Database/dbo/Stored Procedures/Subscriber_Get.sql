-- =============================================
-- Author:		Bibber, Robert
-- Create date: 09/28/2013
-- Description:	Returns the Subscriber Account records corresponding to the ID passed in
-- =============================================
CREATE PROCEDURE [dbo].[Subscriber_Get](
	@ID as INT
)
AS
BEGIN
	SET NOCOUNT ON;

	SELECT 
		s.SubscriberID, 
		s.FirstName, 
		s.LastName, 
		s.AccountCreatedDate, 
		s.AccountClosedDate, 
		s.AddressID, 
		a.AddressStreet1, 
		a.AddressStreet2, 
		a.AddressCity, 
		a.AddressState, 
		a.AddressZip, 
                a.DoNotDelete, 
		s.SubscriptionLevelID, 
		sl.SubscriptionLevelDesc 
	FROM Subscribers s 
	Left Join Addresses a 
		ON a.AddressID = s.AddressID 
	INNER JOIN LU_SubscriptionLevels sl 
		ON sl.SubscriptionLevelID = s.SubscriptionLevelID 
	WHERE s.SubscriberID = @ID AND sl.SubscriptionLevelDesc <> 'Deleted' 


END

