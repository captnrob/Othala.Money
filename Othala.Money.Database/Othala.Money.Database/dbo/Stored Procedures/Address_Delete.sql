

CREATE PROCEDURE [dbo].[Address_Delete](
	@ID							INT
)
AS
BEGIN

	DELETE FROM Addresses WHERE AddressID = @ID AND DoNotDelete = 0 

END



