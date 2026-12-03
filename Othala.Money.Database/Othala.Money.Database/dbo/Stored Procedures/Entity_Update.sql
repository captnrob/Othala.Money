CREATE PROCEDURE [dbo].[Entity_Update]( 
	  @ID INT, 
	  @EntityName VARCHAR(50), 
	  @EntityURL VARCHAR(255), 
	  @NoteID INT = NULL, 
	  @EntityTypeID INT, 
	  @UserID INT, 
	  @AddressID INT = NULL, 
	  @EntityPhone VARCHAR(20), 
	  @EntityFax VARCHAR(20),
	  @ContactEmail VARCHAR(100), 
	  @RoutingNumber VARCHAR(20)
)
AS
BEGIN
   SET NOCOUNT ON;
   
   UPDATE dbo.Entities
   SET       
		EntityName = @EntityName, 
	  EntityURL = @EntityURL, 
	  NoteID = @NoteID, 
	  EntityTypeID = @EntityTypeID, 
	  AddressID = @AddressID, 
	  EntityPhone = @EntityPhone, 
	  FaxNumber = @EntityFax,
	  ContactEmail = @ContactEmail, 
	  RoutingNumber = @RoutingNumber,
	  UpdatedBy = @UserID, 
	  UpdatedDate = GETDATE()
   WHERE EntityID = @ID AND SubscriberID = (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID)  

   
END