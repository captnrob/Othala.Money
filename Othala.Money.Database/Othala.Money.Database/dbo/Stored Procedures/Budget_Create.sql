CREATE PROCEDURE [dbo].[Budget_Create]( 
	@UserID INT, 
	@BudgetName VARCHAR(25), 
	@IsDefault BIT
)
AS
BEGIN
	--Can only have one default at a time
	IF @IsDefault = 1 
	BEGIN
		UPDATE dbo.Budgets SET IsDefault = 0, UpdatedBy = @UserID, UpdatedDate = GETDATE()
		WHERE SubscriberID = (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID)
	END
	
	INSERT INTO dbo.Budgets(SubscriberID, BudgetName, IsDefault, CreatedBy, CreatedDate, UpdatedBy, UpdatedDate) 
	VALUES((SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID), @BudgetName, @IsDefault, @UserID,GETDATE(),  @UserID, GETDATE())


   
END   