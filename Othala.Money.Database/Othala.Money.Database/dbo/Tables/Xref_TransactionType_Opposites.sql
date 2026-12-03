CREATE TABLE [dbo].[Xref_TransactionType_Opposites]
(
	[TransactionTypeId] INT NOT NULL, 
    [OppositeTransactionTypeId] INT NOT NULL, 
    CONSTRAINT [PK_Xref_TransactionType_Opposites] PRIMARY KEY ([TransactionTypeId], [OppositeTransactionTypeId])
)
