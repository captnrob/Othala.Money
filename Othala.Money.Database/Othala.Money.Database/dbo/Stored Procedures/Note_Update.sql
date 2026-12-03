



CREATE PROCEDURE [dbo].[Note_Update](
   @ID INT,
   @NoteText VARCHAR(255),
   @UserID INT 
)
AS
BEGIN

   UPDATE dbo.Notes 
   SET NoteText = @NoteText, UpdatedBy = @UserID, UpdatedDate = GETDATE()
   WHERE NoteID = @ID AND SubscriberID = (SELECT SubscriberID FROM dbo.Users WHERE USerAccountID = @UserID)

END