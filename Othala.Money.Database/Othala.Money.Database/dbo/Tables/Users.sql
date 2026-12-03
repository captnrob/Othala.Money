CREATE TABLE [dbo].[Users] (
    [UserAccountID]       INT             IDENTITY (100, 1) NOT NULL,
    [SubscriberID]        INT             NOT NULL,
    [UserAccountName]     VARCHAR (50)    NOT NULL,
    [UserFirstName]       VARCHAR (50)    NULL,
    [UserLastName]        VARCHAR (50)    NULL,
    [AccountCreatedDate]  DATE            NOT NULL,
    [UserLoginName]       VARCHAR (50)    NOT NULL,
    [userPassword]        NVARCHAR (1000) NOT NULL,
    [UserAccountStatusID] INT             NOT NULL,
    [LastLoginDate]       DATE            NULL,
    [UserRoleID]          INT             NOT NULL,
    [UserEmailAddress]    VARCHAR (100)   NOT NULL,
    [MustChangePassword]  BIT             CONSTRAINT [DF_UserAccounts_MustChangePassword] DEFAULT ((0)) NOT NULL,
    CONSTRAINT [PK_UserAccounts] PRIMARY KEY CLUSTERED ([UserAccountID] ASC),
    CONSTRAINT [FK_UserAccounts_CustomerAccount] FOREIGN KEY ([SubscriberID]) REFERENCES [dbo].[Subscribers] ([SubscriberID]),
    CONSTRAINT [FK_UserAccounts_LU_UserAccountStatuses] FOREIGN KEY ([UserAccountStatusID]) REFERENCES [dbo].[LU_UserAccountStatuses] ([UserAccountStatusID]),
    CONSTRAINT [FK_UserAccounts_UserRoles] FOREIGN KEY ([UserRoleID]) REFERENCES [dbo].[LU_UserRoles] ([UserRoleID])
);


GO
CREATE NONCLUSTERED INDEX [IX_UserAccounts_1]
    ON [dbo].[Users]([SubscriberID] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_UserAccounts]
    ON [dbo].[Users]([UserLoginName] ASC);


GO
CREATE NONCLUSTERED INDEX [IX_UserAccounts_2]
    ON [dbo].[Users]([UserEmailAddress] ASC);

