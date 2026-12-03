



CREATE PROCEDURE [dbo].[Note_Get](
   @ID INT 
)
AS
BEGIN

   SELECT NoteID, NoteTExt, SubscriberID 
   FROM dbo.Notes 
   WHERE NoteID = @ID 

END