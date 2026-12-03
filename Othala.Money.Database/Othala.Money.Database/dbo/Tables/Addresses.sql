CREATE TABLE [dbo].[Addresses] (
    [AddressID]      BIGINT        IDENTITY (100, 1) NOT NULL,
    [AddressStreet1] VARCHAR (100) NULL,
    [AddressStreet2] VARCHAR (100) NULL,
    [AddressCity]    VARCHAR (50)  NULL,
    [AddressState]   CHAR (2)      NULL,
    [AddressZip]     CHAR (5)      NULL,
    [DoNotDelete]    BIT           DEFAULT ((0)) NOT NULL,
    [CreatedBy]      INT           NULL,
    [CreatedDate]    DATETIME      NULL,
    [UpdatedBy]      INT           NULL,
    [UpdatedDate]    DATETIME      NULL,
    CONSTRAINT [PK_Addresses] PRIMARY KEY CLUSTERED ([AddressID] ASC)
);

