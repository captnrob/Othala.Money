CREATE TABLE [dbo].[BudgetCategories] (
    [BudgetCategoryID] INT          IDENTITY (100, 1) NOT NULL,
    [BudgetCategory]   VARCHAR (50) NOT NULL,
    [SubscriberID]     INT          NOT NULL,
    [CreatedBy]        INT          NULL,
    [CreatedDate]      DATETIME     NULL,
    [UpdatedBy]        INT          NULL,
    [UpdatedDate]      DATETIME     NULL,
    [BudgetCategoryType] INT NULL, 
    [AllocationAccountId] INT NULL, 
    CONSTRAINT [PK_BudgetCategories] PRIMARY KEY CLUSTERED ([BudgetCategoryID] ASC),
    CONSTRAINT [FK_BudgetCategories_CustomerAccounts] FOREIGN KEY ([SubscriberID]) REFERENCES [dbo].[Subscribers] ([SubscriberID])
);


GO
CREATE NONCLUSTERED INDEX [IX_BudgetCategories]
    ON [dbo].[BudgetCategories]([SubscriberID] ASC);

