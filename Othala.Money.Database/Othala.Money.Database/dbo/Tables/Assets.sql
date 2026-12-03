CREATE TABLE [dbo].[Assets] (
    [AssetID]      INT          IDENTITY (100, 1) NOT NULL,
    [SubscriberID] INT          NOT NULL,
    [AssetName]    VARCHAR (50) NOT NULL,
    [AssetValue]   MONEY        NOT NULL,
    [CreatedBy]    INT          NULL,
    [CreatedDate]  DATETIME     NULL,
    [UpdatedBy]    INT          NULL,
    [UpdatedDate]  DATETIME     NULL,
    CONSTRAINT [PK_Assets] PRIMARY KEY CLUSTERED ([AssetID] ASC),
    CONSTRAINT [FK_Assets_CustomeAccount] FOREIGN KEY ([SubscriberID]) REFERENCES [dbo].[Subscribers] ([SubscriberID])
);

