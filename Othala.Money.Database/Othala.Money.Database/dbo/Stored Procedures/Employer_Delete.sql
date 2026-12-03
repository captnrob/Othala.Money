
CREATE PROCEDURE [dbo].[Employer_Delete]( 
      @ID INT 
)
AS
BEGIN
   SET NOCOUNT ON;
   

   
   DELETE 
   FROM dbo.Employers 
   WHERE EmployerID = @ID 



END