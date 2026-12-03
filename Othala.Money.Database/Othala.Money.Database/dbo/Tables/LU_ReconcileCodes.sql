CREATE TABLE [dbo].[LU_ReconcileCodes] (
    [ReconcileCodeID]    INT          IDENTITY (100, 1) NOT NULL,
    [ReconcileCodeDescr] VARCHAR (20) NOT NULL,
    [ReconcileCode]      CHAR (1)     NOT NULL,
    CONSTRAINT [PK_LU_ReconcileCodes] PRIMARY KEY CLUSTERED ([ReconcileCodeID] ASC)
);

