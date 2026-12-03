CREATE TABLE [dbo].[SubscriberOptions] (
    [SubscriberOptionID] INT          IDENTITY (100, 1) NOT NULL,
    [SubscriberID]       INT          NOT NULL,
    [OptionName]         VARCHAR (50) NOT NULL,
    [OptionSetting]      INT          NOT NULL,
    [CreatedBy]          INT          NULL,
    [CreatedDate]        DATETIME     NULL,
    [UpdatedBy]          INT          NULL,
    [UpdatedDate]        DATETIME     NULL,
    CONSTRAINT [PK_CustomerAccountOptions] PRIMARY KEY CLUSTERED ([SubscriberOptionID] ASC)
);

