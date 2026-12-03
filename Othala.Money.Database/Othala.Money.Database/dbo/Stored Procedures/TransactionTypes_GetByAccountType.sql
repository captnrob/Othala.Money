CREATE PROCEDURE [dbo].[TransactionTypes_GetByAccountType](  
   @AccountTypeId INT
)
AS
BEGIN

	SELECT 
		tt.TransactionTypeID, 
		tt.TransactionTypeDesc
	FROM dbo.LU_TransactionTypes tt 
	INNER JOIN [dbo].[Xref_TransactionTypes_By_AccountType] xref 
		ON xref.TransactionTypeId = tt.TransactionTypeID AND 
			xref.AccountTypeId = @AccountTypeId 
	ORDER BY tt.TransactionTypeID 
   
END