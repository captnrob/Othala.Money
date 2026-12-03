Public Module OthalaMoney
	'Global Constants
	Public CONST CURRENCYFORMAT_NOSIGN As String = "###,###,##0.00;(###,###,##0.00)"
	Public CONST CURRENCYFORMAT_SIGN As String = "$ ###,###,##0.00;($ ###,###,##0.00)"

	'Global Declarations
	Public AuthUser As Othala.Money.Interfaces.IReadOnlyUser
	Public CurrentForm As String = "Home"
	Public SessionActive As Boolean = False 
End Module
