CREATE PROCEDURE [dbo].[User_Create]( 
	@SubscriberID INT, 
	@UserAccountName VARCHAR(50), 
	@UserFirstName VARCHAR(50), 
	@UserLastName VARCHAR(50), 
	@UserLoginName VARCHAR(50), 
	@UserPassword nVARCHAR(1000), 
	@UserAccountStatusID INT,  
	@UserRoleID INT, 
	@UserEmailAddress VARCHAR(100),
	@MustChangePassword BIT
)
AS
BEGIN
	SET NOCOUNT ON;
   
	INSERT INTO dbo.Users(SubscriberID, UserAccountName, UserFirstName, UserLastName, AccountCreatedDate, UserLoginName, userPassword, UserAccountStatusID, 
		LastLoginDate, UserRoleID, UserEmailAddress, MustChangePassword) 
	VALUES(@SubscriberID, 
		@UserAccountName, 
		@UserFirstName, 
		@UserLastName, 
		GETDATE(),  
		@UserLoginName, 
		@UserPassword, 
		@UserAccountStatusID, 
		NULL,  
		@UserRoleID, 
		@UserEmailAddress, 
		@MustChangePassword )

	RETURN @@IDENTITY
END