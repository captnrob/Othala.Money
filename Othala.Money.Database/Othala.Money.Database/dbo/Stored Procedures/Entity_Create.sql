CREATE PROCEDURE [dbo].[Entity_Create]( 
	  @EntityName VARCHAR(50), 
	  @EntityPhone VARCHAR(20),
	  @EntityURL VARCHAR(255), 
	  @NoteID INT = NULL, 
	  @EntityTypeID INT, 
	  @UserID INT, 
	  @AddressID INT = NULL,  
	  @EntityFax VARCHAR(20),
	  @ContactEmail VARCHAR(100), 
	  @RoutingNumber VARCHAR(20)
)
AS
BEGIN

   
   INSERT INTO dbo.Entities(
		[EntityName],
		[EntityPhone],
		[EntityURL],
		[EntityTypeID],
		[NoteID],
		[RoutingNumber],
		[AddressID],
		[FaxNumber],
		[ContactEmail],
		[SubscriberID],
		[CreatedBy],
		[CreatedDate],
		[UpdatedBy],
		[UpdatedDate]) 
   VALUES(
		@EntityName,
		@EntityPhone,
		@EntityURL, 
		@EntityTypeID,
		@NoteID,  
		@RoutingNumber,
		@AddressID,
		@EntityFax,
		@ContactEmail,
		(SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID),  
		@UserID, 
		GETDATE(),
		@UserID,
		GETDATE())

   RETURN @@IDENTITY
   
END