CREATE PROCEDURE [dbo].[User_Update]( 
	  @ID INT,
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
   
   UPDATE dbo.Users 
   SET UserAccountName = @UserAccountName, 
	  UserFirstName = @UserFirstName, 
	  UserLastName = @UserLastName, 
	  UserLoginName = @UserLoginName, 
	  userPassword = @UserPassword, 
	  UserAccountStatusID = @UserAccountStatusID,  
	  UserRoleID = @UserRoleID, 
	  UserEmailAddress = @UserEmailAddress,
	  MustChangePassword = @MustChangePassword 
   WHERE UserAccountID = @ID 
   
END