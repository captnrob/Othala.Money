CREATE TABLE [dbo].[Budgets] (
    [BudgetID]     INT          IDENTITY (100, 1) NOT NULL,
    [SubscriberID] INT          NOT NULL,
    [BudgetName]   VARCHAR (50) NOT NULL,
    [IsDefault]    BIT          CONSTRAINT [DF_Budgets_IsDefault] DEFAULT ((0)) NOT NULL,
    [CreatedBy]    INT          NULL,
    [CreatedDate]  DATETIME     NULL,
    [UpdatedBy]    INT          NULL,
    [UpdatedDate]  DATETIME     NULL,
    CONSTRAINT [PK_Budgets] PRIMARY KEY CLUSTERED ([BudgetID] ASC),
    CONSTRAINT [FK_Budgets_CustomerAccounts] FOREIGN KEY ([SubscriberID]) REFERENCES [dbo].[Subscribers] ([SubscriberID])
);


GO
CREATE NONCLUSTERED INDEX [IX_Budgets]
    ON [dbo].[Budgets]([SubscriberID] ASC);

