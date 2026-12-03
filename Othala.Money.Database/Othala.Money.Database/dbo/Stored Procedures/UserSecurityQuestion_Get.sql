

--select * from LU_SecurityQuestions 


CREATE PROCEDURE [dbo].[UserSecurityQuestion_Get](
	@ID INT

)
AS
BEGIN

	SELECT UserSecurityQuestionID, UserAccountID, SecurityQuestionID, Answer  
    FROM dbo.UserSecurityQuestions
	WHERE UserSecurityQuestionID = @ID

END
