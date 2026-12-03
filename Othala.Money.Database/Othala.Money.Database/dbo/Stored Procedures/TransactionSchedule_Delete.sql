CREATE PROCEDURE [dbo].[TransactionSchedule_Delete]( 
   @ID INT 
)
AS
BEGIN

	DELETE 
	FROM dbo.TransactionSchedule 
	WHERE TransactionScheduleID = @ID 

   
END