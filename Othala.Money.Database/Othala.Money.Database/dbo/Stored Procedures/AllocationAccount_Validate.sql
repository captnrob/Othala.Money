




CREATE PROCEDURE [dbo].[AllocationAccount_Validate](
		@ID INT=0,
		@AllocationAccountName VARCHAR(25), 
		@UserID INT
)
AS
BEGIN
BEGIN TRY

		if exists(Select AllocationAccountId FROM dbo.AllocationAccounts a 
			WHERE a.AllocationAccountID <> @ID AND 
			AllocationAccountName=@AllocationAccountName AND 
			SubscriberID=(SELECT SubscriberId FROM dbo.Users u WHERE u.UserAccountID=@UserId))
		BEGIN
			DECLARE @message varchar(100)='Validation Exception: Allocation account ' + @AllocationAccountName + ' already exists'
			RAISERROR(@message, 16,1)

		END


	END TRY
BEGIN CATCH
    DECLARE @ErrorMessage NVARCHAR(4000);
    DECLARE @ErrorSeverity INT;
    DECLARE @ErrorState INT;

    SELECT 
        @ErrorMessage = ERROR_MESSAGE(),
        @ErrorSeverity = ERROR_SEVERITY(),
        @ErrorState = ERROR_STATE();

    -- Use RAISERROR inside the CATCH block to return error
    -- information about the original error that caused
    -- execution to jump to the CATCH block.
    RAISERROR (@ErrorMessage, -- Message text.
               @ErrorSeverity, -- Severity.
               @ErrorState -- State.
               );
END CATCH;

END






