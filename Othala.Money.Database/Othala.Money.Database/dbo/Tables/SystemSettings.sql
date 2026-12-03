CREATE TABLE [dbo].[SystemSettings] (
    [SettingID]    INT          IDENTITY (1, 1) NOT NULL,
    [SettingName]  VARCHAR (50) NOT NULL,
    [SettingText]  VARCHAR (50) NULL,
    [SettingValue] BIGINT       NULL,
    CONSTRAINT [PK_SystemSettings] PRIMARY KEY CLUSTERED ([SettingID] ASC)
);

