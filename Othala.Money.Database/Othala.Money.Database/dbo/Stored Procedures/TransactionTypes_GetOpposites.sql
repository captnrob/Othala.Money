CREATE PROCEDURE [dbo].[TransactionTypes_GetOpposites](
	@TransactionTypeId INT, 
	@AccountTypeId INT 
)
AS
BEGIN

	SELECT 
		tt.TransactionTypeID, 
		tt.TransactionTypeDesc
	FROM dbo.Xref_TransactionType_Opposites xo 
	INNER JOIN dbo.LU_TransactionTypes tt 
		ON tt.TransactionTypeId = xo.OppositeTransactionTypeId
	INNER JOIN [dbo].[Xref_TransactionTypes_By_AccountType] xref 
		ON xref.TransactionTypeId = tt.TransactionTypeID AND 
			xref.AccountTypeId = @AccountTypeId 
	WHERE xo.TransactionTypeId = @TransactionTypeId 
	ORDER BY xo.OppositeTransactionTypeId
END
