

--select * from LU_SecurityQuestions 


CREATE PROCEDURE [dbo].[UserSecurityQuestion_Update](
	@ID                     INT, 
	@UserAccountID			INT,
	@SecurityQuestionID		INT,
	@Answer VARCHAR(50)

)
AS
BEGIN

   UPDATE dbo.UserSecurityQuestions 
   SET 
		UserAccountID = @UserAccountID,
		SecurityQuestionID = @SecurityQuestionID,
		Answer = @Answer 
   WHERE UserSecurityQuestionID = @ID

   RETURN @@IDENTITY

END
