

CREATE PROCEDURE [dbo].[Address_Create](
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

	INSERT INTO dbo.Addresses (AddressStreet1, AddressStreet2, AddressCity, AddressState, AddressZip, DoNotDelete,CreatedBy,CreatedDate,UpdatedBy,UpdatedDate )
	VALUES (@AddressStreet1, @AddressStreet2, @AddressCity, @AddressState, @AddressZip, @DoNotDelete,@UserID, GETDATE(),@UserID, GETDATE())

	RETURN @@IDENTITY

END



