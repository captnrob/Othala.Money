CREATE TABLE [dbo].[PayrollAccountDetail] (
    [PayrollAccountDetailID] INT             IDENTITY (100, 1) NOT NULL,
    [PayrollAccountID]       INT             NOT NULL,
    [SubscriberID]           INT             NOT NULL,
    [PayrollCalendarID]      INT             NOT NULL,
    [HoursWorked]            DECIMAL (18, 4) NOT NULL,
    [Rate]                   MONEY           NOT NULL,
    [BaseWageTypeID]         INT             NOT NULL,
    [GrossWages]             MONEY           NOT NULL,
    [PreTaxDeductions]       MONEY           NOT NULL,
    [AdjGrossWages]          MONEY           NOT NULL,
    [Exemptions]             INT             NOT NULL,
    [FedTax]                 MONEY           NOT NULL,
    [SSTax]                  MONEY           NOT NULL,
    [MedTax]                 MONEY           NOT NULL,
    [StateTax]               MONEY           NOT NULL,
    [OtherTax]               MONEY           NOT NULL,
    [OtherWithHolding]       MONEY           NOT NULL,
    [PayAdvance]             MONEY           NOT NULL,
    [NetPay]                 MONEY           NOT NULL,
    [CreatedBy]              INT             NULL,
    [CreatedDate]            DATETIME        NULL,
    [UpdatedBy]              INT             NULL,
    [UpdatedDate]            DATETIME        NULL,
    CONSTRAINT [PK_PayrollAccountDetail] PRIMARY KEY CLUSTERED ([PayrollAccountDetailID] ASC),
    CONSTRAINT [FK_PayrollAccountDetail_CustomerAccounts] FOREIGN KEY ([SubscriberID]) REFERENCES [dbo].[Subscribers] ([SubscriberID]),
    CONSTRAINT [FK_PayrollAccountDetail_LU_BaseWageTypes] FOREIGN KEY ([BaseWageTypeID]) REFERENCES [dbo].[LU_BaseWageTypes] ([BaseWageTypeID]),
    CONSTRAINT [FK_PayrollAccountDetail_PayrollAccounts] FOREIGN KEY ([PayrollAccountID]) REFERENCES [dbo].[PayrollAccounts] ([PayrollAccountID]),
    CONSTRAINT [FK_PayrollAccountDetail_PayrollCalendar] FOREIGN KEY ([PayrollCalendarID]) REFERENCES [dbo].[PayrollCalendar] ([PayrollCalendarID])
);


GO
CREATE NONCLUSTERED INDEX [IX_PayrollAccountDetail]
    ON [dbo].[PayrollAccountDetail]([SubscriberID] ASC, [PayrollAccountID] ASC, [PayrollCalendarID] ASC);

