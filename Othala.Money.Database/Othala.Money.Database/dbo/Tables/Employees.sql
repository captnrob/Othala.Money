CREATE TABLE [dbo].[Employees] (
    [EmployeeID]        INT          IDENTITY (100, 1) NOT NULL,
    [SubscriberID]      INT          NOT NULL,
    [EmployeeFirstName] VARCHAR (50) NOT NULL,
    [EmployeeLastName]  VARCHAR (50) NOT NULL,
    [DateOfHire]        DATE         NOT NULL,
    [DateTerminated]    DATE         NULL,
    [EmployerID]        INT          NOT NULL,
    [CreatedBy]         INT          NULL,
    [CreatedDate]       DATETIME     NULL,
    [UpdatedBy]         INT          NULL,
    [UpdatedDate]       DATETIME     NULL,
    CONSTRAINT [PK_Employees] PRIMARY KEY CLUSTERED ([EmployeeID] ASC),
    CONSTRAINT [FK_Employees_CustomerAccount] FOREIGN KEY ([SubscriberID]) REFERENCES [dbo].[Subscribers] ([SubscriberID]),
    CONSTRAINT [FK_Employees_Employers] FOREIGN KEY ([EmployerID]) REFERENCES [dbo].[Employers] ([EmployerID])
);


GO
CREATE NONCLUSTERED INDEX [IX_Employees]
    ON [dbo].[Employees]([SubscriberID] ASC);

