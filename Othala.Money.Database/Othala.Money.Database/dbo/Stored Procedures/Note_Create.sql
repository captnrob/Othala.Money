



CREATE PROCEDURE [dbo].[Note_Create](
   @NoteText            VARCHAR(255),
   @USerID INT 
)
AS
BEGIN

   INSERT INTO dbo.Notes (NoteText, SubscriberID, CreatedBy,CreatedDate,UpdatedBy,UpdatedDate)
   VALUES (@NoteText, (SELECT SubscriberID FROM dbo.Users WHERE USerAccountID = @UserID), @USerID, GETDATE(),@UserId, GETDATE())

   RETURN @@IDENTITY

END