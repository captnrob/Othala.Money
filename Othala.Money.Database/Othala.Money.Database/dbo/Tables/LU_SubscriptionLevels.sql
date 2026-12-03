CREATE TABLE [dbo].[LU_SubscriptionLevels] (
    [SubscriptionLevelID]   INT          IDENTITY (1, 1) NOT NULL,
    [SubscriptionLevelDesc] VARCHAR (25) NULL,
    CONSTRAINT [PK_LU_SubscriptionLevels] PRIMARY KEY CLUSTERED ([SubscriptionLevelID] ASC)
);

