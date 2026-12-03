
CREATE PROCEDURE [dbo].[Employers_Get]( 
      @UserID INT 
)
AS
BEGIN
   SET NOCOUNT ON;
   
   SELECT e.EmployerID, 
      e.EmployerName, 
      e.PayrollURL, 
      e.NoteID, 
      e.SubscriberID, 
      ISNULL(e.AddressID,0) as AddressID, 
      e.EmployerPhone,  
      AddressStreet1, 
      AddressStreet2, 
      AddressCity, 
      AddressState, 
      AddressZip, 
     DoNotDelete, 
      n.NoteID, 
      n.NoteText 
   FROM dbo.Employers e
   LEFT JOIN dbo.Addresses a ON a.AddressID = e.AddressID 
   LEFT JOIN dbo.Notes n ON n.NoteID = e.NoteID 
   WHERE e.SubscriberID =  (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID) 
   ORDER BY e.EmployerName 

   
END

