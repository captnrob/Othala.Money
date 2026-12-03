CREATE TABLE [dbo].[PayrollAccounts] (
    [PayrollAccountID]  INT      IDENTITY (100, 1) NOT NULL,
    [PayrollScheduleID] INT      NOT NULL,
    [EmployeeID]        INT      NOT NULL,
    [SubscriberID]      INT      NOT NULL,
    [BaseWage]          MONEY    NOT NULL,
    [BaseWageTypeID]    INT      NOT NULL,
    [Exemptions]        INT      NOT NULL,
    [CreatedBy]         INT      NULL,
    [CreatedDate]       DATETIME NULL,
    [UpdatedBy]         INT      NULL,
    [UpdatedDate]       DATETIME NULL,
    CONSTRAINT [PK_PayrollAccounts] PRIMARY KEY CLUSTERED ([PayrollAccountID] ASC),
    CONSTRAINT [FK_PayrollAccounts_CustomerAccounts] FOREIGN KEY ([SubscriberID]) REFERENCES [dbo].[Subscribers] ([SubscriberID]),
    CONSTRAINT [FK_PayrollAccounts_Employees] FOREIGN KEY ([EmployeeID]) REFERENCES [dbo].[Employees] ([EmployeeID]),
    CONSTRAINT [FK_PayrollAccounts_LU_BaseWageTypes] FOREIGN KEY ([BaseWageTypeID]) REFERENCES [dbo].[LU_BaseWageTypes] ([BaseWageTypeID]),
    CONSTRAINT [FK_PayrollAccounts_PayrollSchedule] FOREIGN KEY ([PayrollScheduleID]) REFERENCES [dbo].[PayrollSchedule] ([PayrollScheduleID])
);


GO
CREATE NONCLUSTERED INDEX [IX_PayrollAccounts]
    ON [dbo].[PayrollAccounts]([SubscriberID] ASC, [EmployeeID] ASC);

