

CREATE PROCEDURE [dbo].[Address_Update](
	@ID							INT, 
	@AddressStreet1				VARCHAR(255),
	@AddressStreet2				VARCHAR(255), 
	@AddressCity				VARCHAR(100), 
	@AddressState				CHAR(2), 
	@AddressZip					VARCHAR(5),
    @DoNotDelete                BIT = 0,
	@UserID						INT
)
AS
BEGIN

	UPDATE dbo.Addresses 
	SET AddressStreet1 = @AddressStreet1,
		AddressStreet2 = @AddressStreet2, 
		AddressCity = @AddressCity, 
		AddressState = @AddressState, 
		AddressZip = @AddressZip, 
        DoNotDelete = @DoNotDelete,
		UpdatedBy = @UserID, 
		UpdatedDate = GETDATE() 					
	WHERE AddressID = @ID 

	RETURN @@IDENTITY

END



