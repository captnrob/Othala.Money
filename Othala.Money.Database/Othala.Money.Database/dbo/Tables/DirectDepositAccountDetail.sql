CREATE TABLE [dbo].[DirectDepositAccountDetail] (
    [DirectDepositAccountDetailID] INT          IDENTITY (100, 1) NOT NULL,
    [SubscriberID]                 INT          NOT NULL,
    [AccountID]                    INT          NOT NULL,
    [Amount]                       DECIMAL (18) DEFAULT ((0)) NOT NULL,
    [DirectDepositAccountID]       INT          NOT NULL,
    [CreatedBy]                    INT          NULL,
    [CreatedDate]                  DATETIME     NULL,
    [UpdatedBy]                    INT          NULL,
    [UpdatedDate]                  DATETIME     NULL,
    CONSTRAINT [PK_DirectDepositAccountDetail] PRIMARY KEY CLUSTERED ([DirectDepositAccountDetailID] ASC)
);

