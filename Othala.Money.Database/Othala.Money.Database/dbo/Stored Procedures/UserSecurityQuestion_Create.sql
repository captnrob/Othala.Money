

--select * from LU_SecurityQuestions 


CREATE PROCEDURE [dbo].[UserSecurityQuestion_Create](
	@UserAccountID			INT,
	@SecurityQuestionID		INT,
	@Answer VARCHAR(50)

)
AS
BEGIN

   INSERT INTO dbo.UserSecurityQuestions(UserAccountID, SecurityQuestionID, Answer)
   VALUES( 
		@UserAccountID,
		@SecurityQuestionID,
		@Answer )


END
