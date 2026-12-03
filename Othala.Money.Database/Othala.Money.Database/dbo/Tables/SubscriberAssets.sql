CREATE TABLE [dbo].[SubscriberAssets] (
    [AssetID]      INT          IDENTITY (100, 1) NOT NULL,
    [SubscriberID] INT          NOT NULL,
    [AssetValue]   MONEY        DEFAULT ((0.0)) NOT NULL,
    [AssetName]    VARCHAR (50) NOT NULL,
    [CreatedBy]    INT          NULL,
    [CreatedDate]  DATETIME     NULL,
    [UpdatedBy]    INT          NULL,
    [UpdatedDate]  DATETIME     NULL,
    CONSTRAINT [PK_SubscriberAssets] PRIMARY KEY CLUSTERED ([AssetID] ASC)
);

