CREATE TABLE [dbo].[DirectDepositAccounts] (
    [DirectDepositAccountID] INT          IDENTITY (100, 1) NOT NULL,
    [SubscriberID]           INT          NOT NULL,
    [PayrollAccountID]       INT          NOT NULL,
    [AccountID]              INT          NOT NULL,
    [Amount]                 DECIMAL (18) DEFAULT ((0)) NOT NULL,
    [CreatedBy]              INT          NULL,
    [CreatedDate]            DATETIME     NULL,
    [UpdatedBy]              INT          NULL,
    [UpdatedDate]            DATETIME     NULL,
    CONSTRAINT [PK_DirectDepositAccounts] PRIMARY KEY CLUSTERED ([DirectDepositAccountID] ASC)
);

