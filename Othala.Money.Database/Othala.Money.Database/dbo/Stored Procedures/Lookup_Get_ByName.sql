CREATE PROCEDURE [dbo].[Lookup_Get_ByName](
		@LookupName VARCHAR(25)  
)
AS
BEGIN

DECLARE @SQLString nVARCHAR(1000)


IF @LookupName = 'StateNames'
BEGIN

	SELECT @SQLString = 'SELECT 1 as LookupId, ''' + @LookupName + ''' As LookupName, 0 as bSystemLookup, StateID As LookupValue, StateName As LookupText FROM  dbo.LU_States ORDER BY 2'

END
ELSE IF @LookupName = 'StateAbbr'
BEGIN
	SELECT @SQLString = 'SELECT 1 as LookupId, ''' + @LookupName + ''' As LookupName, 0 as bSystemLookup, StateID As LookupValue, StateAbbr As LookupText FROM  dbo.LU_States ORDER BY 2'
END
ELSE
BEGIN
	SELECT @SQLString = 'SELECT 2 as LookupId, ''' + @LookupName + ''' As LookupName, 0 as bSystemLookup, * FROM  dbo.LU_' + @LookupName + ' ORDER BY 2'
END

EXECUTE sp_executesql @SQLString

END