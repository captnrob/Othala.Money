

--select * from LU_SecurityQuestions 


CREATE PROCEDURE [dbo].[UserSecurityQuestions_Get](
	@UserAccountID INT

)
AS
BEGIN

	SELECT UserSecurityQuestionID, UserAccountID, SecurityQuestionID, Answer  
    FROM dbo.UserSecurityQuestions 
	WHERE UserAccountID = @UserAccountID 
	ORDER BY UserSecurityQuestionID 

END
