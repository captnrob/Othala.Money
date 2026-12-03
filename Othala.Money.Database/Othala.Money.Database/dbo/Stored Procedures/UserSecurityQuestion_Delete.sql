

--select * from LU_SecurityQuestions 


CREATE PROCEDURE [dbo].[UserSecurityQuestion_Delete](
	@ID INT

)
AS
BEGIN

   DELETE FROM dbo.UserSecurityQuestions
	WHERE UserSecurityQuestionID = @ID

END
