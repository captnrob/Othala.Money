CREATE PROCEDURE [dbo].[Entity_Get]( 
      @ID INT 
)
AS
BEGIN
   SET NOCOUNT ON;
   
   SELECT i.EntityID, 
      i.EntityName, 
      i.EntityURL, 
      i.EntityTypeID, 
      i.RoutingNumber, 
      i.SubscriberID, 
      ISNULL(i.AddressID,0) as AddressID, 
      i.EntityPhone,  
      i.FaxNumber,  
      i.ContactEmail,  
      AddressStreet1, 
      AddressStreet2, 
      AddressCity, 
      AddressState, 
      AddressZip, 
      DoNotDelete, 
      n.NoteID, 
      n.NoteText 
   FROM dbo.Entities i
   LEFT JOIN dbo.Addresses a ON a.AddressID = i.AddressID 
   LEFT JOIN dbo.Notes n ON n.NoteID = i.NoteID 
   WHERE i.EntityID = @ID 

   
END