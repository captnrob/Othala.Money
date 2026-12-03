CREATE TABLE [dbo].[Subscribers] (
    [SubscriberID]        INT          IDENTITY (1000, 1) NOT NULL,
    [FirstName]           VARCHAR (50) NOT NULL,
    [LastName]            VARCHAR (50) NOT NULL,
    [AccountCreatedDate]  DATE         NOT NULL,
    [AccountClosedDate]   DATE         CONSTRAINT [DF_CustomerAccounts_AccountClosedDate] DEFAULT (NULL) NULL,
    [AddressID]           BIGINT       CONSTRAINT [DF_CustomerAccounts_AddressID] DEFAULT ((0)) NOT NULL,
    [SubscriptionLevelID] INT          CONSTRAINT [DF_CustomerAccounts_SubscriptionLevelID] DEFAULT ((1)) NOT NULL,
    CONSTRAINT [PK_CustomerAccounts] PRIMARY KEY CLUSTERED ([SubscriberID] ASC),
    CONSTRAINT [FK_CustomerAccounts_Addresses] FOREIGN KEY ([AddressID]) REFERENCES [dbo].[Addresses] ([AddressID]),
    CONSTRAINT [FK_CustomerAccounts_LU_SubscriptionLevels] FOREIGN KEY ([SubscriptionLevelID]) REFERENCES [dbo].[LU_SubscriptionLevels] ([SubscriptionLevelID])
);


GO
ALTER TABLE [dbo].[Subscribers] SET (LOCK_ESCALATION = AUTO);

