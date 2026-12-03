CREATE TABLE [dbo].[Xref_TransactionTypes_By_AccountType](
	[TransactionTypeId] [int] NOT NULL,
	[AccountTypeId] [int] NOT NULL,
 CONSTRAINT [PK_Xref_TransactionTypes_By_AccountType] PRIMARY KEY CLUSTERED 
(
	[TransactionTypeId] ASC,
	[AccountTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO