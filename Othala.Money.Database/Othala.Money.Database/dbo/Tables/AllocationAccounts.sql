CREATE TABLE [dbo].[AllocationAccounts] (
    [AllocationAccountID]   INT          IDENTITY (100, 1) NOT NULL,
    [SubscriberID]          INT          NOT NULL,
    [AllocationAccountName] VARCHAR (50) NOT NULL,
    [CreatedBy]             INT          NULL,
    [CreatedDate]           DATETIME     NULL,
    [UpdatedBy]             INT          NULL,
    [UpdatedDate]           DATETIME     NULL,
    CONSTRAINT [PK_AllocationAccounts] PRIMARY KEY CLUSTERED ([AllocationAccountID] ASC),
    CONSTRAINT [FK_AllocationAccounts_CustomerAccount] FOREIGN KEY ([SubscriberID]) REFERENCES [dbo].[Subscribers] ([SubscriberID])
);

