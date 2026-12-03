CREATE PROCEDURE [dbo].[Entity_Delete]( 
      @ID INT
)
AS
BEGIN
   SET NOCOUNT ON;
   
   DELETE FROM dbo.Entities 
   WHERE EntityID = @ID 

   
END