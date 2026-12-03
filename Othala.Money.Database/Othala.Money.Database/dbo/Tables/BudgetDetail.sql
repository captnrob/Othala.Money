CREATE TABLE [dbo].[BudgetDetail] (
    [BudgetDetailID]    INT      IDENTITY (100, 1) NOT NULL,
    [BudgetID]          INT      NOT NULL,
    [SubscriberID]      INT      NOT NULL,
    [PayrollCalendarID] INT      NOT NULL,
    [BudgetCategoryID]  INT      NOT NULL,
    [BudgetedAmount]    MONEY    NOT NULL,
    [CreatedBy]         INT      NULL,
    [CreatedDate]       DATETIME NULL,
    [UpdatedBy]         INT      NULL,
    [UpdatedDate]       DATETIME NULL,
    CONSTRAINT [PK_BudgetDetail] PRIMARY KEY CLUSTERED ([BudgetDetailID] ASC),
    CONSTRAINT [FK_BudgetDetail_BudgetCategories] FOREIGN KEY ([BudgetCategoryID]) REFERENCES [dbo].[BudgetCategories] ([BudgetCategoryID]),
    CONSTRAINT [FK_BudgetDetail_Budgets] FOREIGN KEY ([BudgetID]) REFERENCES [dbo].[Budgets] ([BudgetID]),
    CONSTRAINT [FK_BudgetDetail_CustomerAccounts] FOREIGN KEY ([SubscriberID]) REFERENCES [dbo].[Subscribers] ([SubscriberID]),
    CONSTRAINT [FK_BudgetDetail_PayrollCalendar] FOREIGN KEY ([PayrollCalendarID]) REFERENCES [dbo].[PayrollCalendar] ([PayrollCalendarID])
);


GO
CREATE NONCLUSTERED INDEX [IX_BudgetDetail]
    ON [dbo].[BudgetDetail]([SubscriberID] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_BudgetDetail_1]
    ON [dbo].[BudgetDetail]([PayrollCalendarID] ASC);

