CREATE TABLE [dbo].[AllocationAccountDetail] (
    [AllocationAccountDetailID] INT      IDENTITY (100, 1) NOT NULL,
    [AllocationAccountID]       INT      NOT NULL,
    [SubscriberID]              INT      NOT NULL,
    [AllocationDate]            DATE     NOT NULL,
    [AllocationAmount]          MONEY    NOT NULL,
    [CreatedBy]                 INT      NULL,
    [CreatedDate]               DATETIME NULL,
    [UpdatedBy]                 INT      NULL,
    [UpdatedDate]               DATETIME NULL,
    CONSTRAINT [PK_AllocationAccountDetail] PRIMARY KEY CLUSTERED ([AllocationAccountDetailID] ASC),
    CONSTRAINT [FK_AllocationAccountDetail_AllocationAccount] FOREIGN KEY ([AllocationAccountID]) REFERENCES [dbo].[AllocationAccounts] ([AllocationAccountID]),
    CONSTRAINT [FK_AllocationAccountDetail_CustomerAccount] FOREIGN KEY ([SubscriberID]) REFERENCES [dbo].[Subscribers] ([SubscriberID])
);


GO
CREATE NONCLUSTERED INDEX [IX_AllocationAccountDetail]
    ON [dbo].[AllocationAccountDetail]([AllocationAccountID] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_AllocationAccountDetail_1]
    ON [dbo].[AllocationAccountDetail]([SubscriberID] ASC);


GO


