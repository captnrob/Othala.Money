CREATE TABLE [dbo].[UserOptions] (
    [UserAccountOptionID] INT          IDENTITY (100, 1) NOT NULL,
    [UserAccountID]       INT          NOT NULL,
    [OptionName]          VARCHAR (50) NOT NULL,
    [OptionSetting]       INT          NOT NULL,
    [CreatedBy]           INT          NULL,
    [CreatedDate]         DATETIME     NULL,
    [UpdatedBy]           INT          NULL,
    [UpdatedDate]         DATETIME     NULL,
    CONSTRAINT [PK_UserAccountOptions] PRIMARY KEY CLUSTERED ([UserAccountOptionID] ASC)
);


GO
CREATE NONCLUSTERED INDEX [IX_UserAccountOptions]
    ON [dbo].[UserOptions]([UserAccountID] ASC);

