



CREATE PROCEDURE [dbo].[Note_Delete](
   @ID INT 
)
AS
BEGIN

   DELETE
   FROM dbo.Notes 
   WHERE NoteID = @ID 

END