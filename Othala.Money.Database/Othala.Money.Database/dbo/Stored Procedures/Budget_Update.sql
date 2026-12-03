CREATE PROCEDURE [dbo].[Budget_Update]( 
	@ID INT,  
	@BudgetName VARCHAR(25), 
	@IsDefault BIT, 
	@USerID INT
)
AS
BEGIN
	--Can only have one default at a time
	IF @IsDefault = 1 
	BEGIN
		UPDATE dbo.Budgets 
		SET IsDefault = 0, UpdatedBy = @UserID, UpdatedDate = GETDATE() 
		WHERE BudgetID <> @ID AND IsDefault = 1 
			AND SubscriberID = (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID) 
	END
	
	UPDATE dbo.Budgets 
	SET 
		BudgetName = @BudgetName, IsDefault = @IsDefault, UpdatedBy = @UserID, UpdatedDate = GETDATE()
	WHERE BudgetID = @ID and SubscriberID = (SELECT SubscriberID FROM dbo.Users WHERE UserAccountID = @UserID)


   
END   
