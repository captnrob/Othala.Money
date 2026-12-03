CREATE TABLE [dbo].[LU_UserRoles] (
    [UserRoleID]   INT          IDENTITY (100, 1) NOT NULL,
    [UserRoleDesc] VARCHAR (50) NOT NULL,
    CONSTRAINT [PK_LU_UserRoles] PRIMARY KEY CLUSTERED ([UserRoleID] ASC)
);

