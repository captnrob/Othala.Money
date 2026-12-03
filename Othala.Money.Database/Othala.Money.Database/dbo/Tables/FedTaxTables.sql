CREATE TABLE [dbo].[FedTaxTables] (
    [FedTaxTableID]   INT             IDENTITY (100, 1) NOT NULL,
    [TaxYear]         INT             NOT NULL,
    [FilingStatusID]  INT             NOT NULL,
    [IncomeFrom]      MONEY           NOT NULL,
    [IncomeTo]        MONEY           NOT NULL,
    [TaxPercentage]   DECIMAL (18, 4) NOT NULL,
    [ExemptionAmount] MONEY           NOT NULL,
    CONSTRAINT [PK_FedTaxTables] PRIMARY KEY CLUSTERED ([FedTaxTableID] ASC),
    CONSTRAINT [FK_FedTaxTables_FilingStatus] FOREIGN KEY ([FilingStatusID]) REFERENCES [dbo].[LU_FilingStatuses] ([FilingStatusID])
);

