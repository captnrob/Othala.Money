CREATE TABLE [dbo].[AccountDetail] (
    [AccountDetailID]   INT           IDENTITY (100, 1) NOT NULL,
    [AccountID]         INT           NOT NULL,
    [TransactionDate]   DATE          NOT NULL,
    [CheckNumber]       INT           NULL,
	[PayeePayorName]	VARCHAR(255)  NULL,
    [Description]       VARCHAR (255) NULL,
    [TransactionTypeID] INT           NOT NULL,
    [BudgetCategoryID]  INT           NULL,
    [ReconcileCodeID]   INT           NOT NULL,
    [NoteID]            INT           NULL,
    [SubscriberID]      INT           NOT NULL,
    [Amount]            MONEY         NOT NULL DEFAULT 0,
    [InterestAmount]    MONEY         NOT NULL DEFAULT 0,
    [AllocationAccountId] INT NULL, 
    [CreatedBy]         INT           NULL,
    [CreatedDate]       DATETIME      NULL,
    [UpdatedBy]         INT           NULL,
    [UpdatedDate]       DATETIME      NULL,
    [PayeePayorAccountId] INT NULL, 
    [EscrowAmount] MONEY NOT NULL DEFAULT 0, 
    CONSTRAINT [PK_AccountDetail] PRIMARY KEY CLUSTERED ([AccountDetailID] ASC),
    CONSTRAINT [FK_AccountDetail_Account] FOREIGN KEY ([AccountID]) REFERENCES [dbo].[Accounts] ([AccountID]),
    CONSTRAINT [FK_AccountDetail_CustomerAccount] FOREIGN KEY ([SubscriberID]) REFERENCES [dbo].[Subscribers] ([SubscriberID]),
    CONSTRAINT [FK_AccountDetail_Note] FOREIGN KEY ([NoteID]) REFERENCES [dbo].[Notes] ([NoteID]),
    CONSTRAINT [FK_AccountDetail_ReconcileCode] FOREIGN KEY ([ReconcileCodeID]) REFERENCES [dbo].[LU_ReconcileCodes] ([ReconcileCodeID]),
    CONSTRAINT [FK_AccountDetail_TransactionType] FOREIGN KEY ([TransactionTypeID]) REFERENCES [dbo].[LU_TransactionTypes] ([TransactionTypeID])
);


GO
CREATE NONCLUSTERED INDEX [IX_AccountDetail]
    ON [dbo].[AccountDetail]([SubscriberID] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_AccountDetail_1]
    ON [dbo].[AccountDetail]([AccountID] ASC);

