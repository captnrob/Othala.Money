CREATE TABLE [dbo].[TransactionSchedule] (
    [TransactionScheduleID] INT      IDENTITY (100, 1) NOT NULL,
    [SubscriberID]          INT      NOT NULL,
    [CreditAccountID]       INT      NULL,
    [DebitAccountID]        INT      NULL,
    [TransactionAmount]     MONEY    NOT NULL,
    [TransactionTypeID]     INT      NOT NULL,
	[TransactionDescription] VARCHAR(100) NULL, 
    [ScheduleTypeID]        INT      NOT NULL,
    [ScheduleValue]         INT      NULL,
    [NextScheduleDate]      DATE     NULL,
    [CreatedBy]             INT      NULL,
    [CreatedDate]           DATETIME NULL,
    [UpdatedBy]             INT      NULL,
    [UpdatedDate]           DATETIME NULL,
    [DebitBudgetCategoryId] INT NULL, 
    [CreditAllocationAccountId] INT NULL, 
    [DebitAllocationAccountId] INT NULL, 
    [CreditBudgetCategoryId] INT NULL, 
    CONSTRAINT [PK_TransactionSchedule] PRIMARY KEY CLUSTERED ([TransactionScheduleID] ASC),
    CONSTRAINT [FK_TransactionSchedule_CreditAccount] FOREIGN KEY ([CreditAccountID]) REFERENCES [dbo].[Accounts] ([AccountID]),
    CONSTRAINT [FK_TransactionSchedule_CustomerAccount] FOREIGN KEY ([SubscriberID]) REFERENCES [dbo].[Subscribers] ([SubscriberID]),
    CONSTRAINT [FK_TransactionSchedule_DebitAccount] FOREIGN KEY ([DebitAccountID]) REFERENCES [dbo].[Accounts] ([AccountID])
);


GO
CREATE NONCLUSTERED INDEX [IX_TransactionSchedule]
    ON [dbo].[TransactionSchedule]([SubscriberID] ASC);

