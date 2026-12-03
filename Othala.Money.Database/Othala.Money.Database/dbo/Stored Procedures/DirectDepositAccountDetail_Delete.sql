CREATE PROCEDURE [dbo].[DirectDepositAccountDetail_Delete]( 
   @ID INT 
)
AS
BEGIN

   
	DELETE FROM dbo.DirectDepositAccountDetail
	WHERE DirectDepositAccountDetailID = @ID 
   
END 