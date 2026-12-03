CREATE PROCEDURE [dbo].[Address_Get](
	@ID as INT
)
AS
BEGIN
	SET NOCOUNT ON;

	SELECT  
		a.AddressID, 
		a.AddressStreet1, 
		a.AddressStreet2, 
		a.AddressCity, 
		a.AddressState, 
		a.AddressZip, 
        a.DoNotDelete 
	FROM Addresses a 
	WHERE a.AddressID = @ID

END


