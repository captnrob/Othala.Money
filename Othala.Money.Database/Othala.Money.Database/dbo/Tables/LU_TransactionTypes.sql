CREATE TABLE [dbo].[LU_TransactionTypes](
	[TransactionTypeID] [int] IDENTITY(100,1) NOT NULL,
	[TransactionTypeDesc] [varchar](50) NOT NULL,
	[IsDebit] [bit] NOT NULL,
 CONSTRAINT [PK_LU_TransactionTypes] PRIMARY KEY CLUSTERED 
(
	[TransactionTypeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[LU_TransactionTypes] ADD  CONSTRAINT [DF_LU_TransactionTypes_IsDebit]  DEFAULT ((0)) FOR [IsDebit]
GO

