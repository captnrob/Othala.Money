Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Common
Imports Othala.Money.Interfaces
Imports Othala.Money.Library
'Imports DataFactory
'Imports System.Runtime.Remoting


Public Class ObjectFactory
	Inherits MarshalByRefObject


	Public Enum BusinessObjectType
		User
		Address
		Subscriber
		Entity
		Employer
		UserAccountOption
		SubscriberOption
		Note
		PayrollSchedule
		SubscriberAsset
		PayrollCalendarRecord
		Employee
		BudgetCategory
		Budget
		BudgetDetail
		UserSecurityQuestion
		DirectDepositAccount
		DirectDepositAccountDetail
		TransactionSchedule
		Account
		AccountDetail
		AllocationAccount
		AllocationAccountDetail
		PayrollAccount
		PayrollAccountDetail
	End Enum

	Public Enum BusinessListObjectType
		LookupList
		Users
		Subscribers
		Employers
		Entities
		UserAccountOptions
		SubscriberOptions
		PayrollSchedules
		SubscriberAssets
		PayrollCalendar
		Employees
		BudgetCategories
		Budgets
		BudgetDetails
		UserSecurityQuestions
		DirectDepositAccounts
		DirectDepositAccountDetails
		TransactionSchedules
		Accounts
		AccountDetails
		AllocationAccounts
		AllocationAccountDetails
		PayrollAccounts
		PayrollAccountDetails
	End Enum

	Private Sub New()
		'
	End Sub



	''' <summary>
	''' Verifies the user's credentials and, if they are valid, starts a session.
	''' </summary>
	''' <returns>The user; check IsAuthenticated. An unknown user name and a wrong password look the same.</returns>
	''' <remarks>
	''' The password is verified here against the stored salted hash (PasswordHasher), never in SQL.
	''' A legacy or weaker stored value is replaced with a current hash after a successful login.
	''' </remarks>
	Public Shared Function AuthenticateUser(ByVal sUserName As String, ByVal sPassword As String) As IReadOnlyUser
		Dim u As New ReadOnlyUser()
		If String.IsNullOrEmpty(sUserName) OrElse String.IsNullOrEmpty(sPassword) Then Return u

		' 1. Look up the stored hash for an active login
		Dim credentials As New OthalaProcess("User_GetLoginCredentials",
			New List(Of IOthalaDataParameter) From {New OthalaDataParameter("@UserName", sUserName)})
		DataFactory.DataFactory.ExecuteProcessForDataSet(credentials)
		If credentials.ReturnData.Tables.Count = 0 OrElse credentials.ReturnData.Tables(0).Rows.Count = 0 Then
			PasswordHasher.VerifyAgainstDummy(sPassword)   'same cost as a real check: don't reveal which user names exist
			Return u
		End If
		Dim row As DataRow = credentials.ReturnData.Tables(0).Rows(0)
		Dim userId As Integer = CInt(row("UserAccountID"))
		Dim storedHash As String = If(IsDBNull(row("PasswordHash")), String.Empty, CStr(row("PasswordHash")))

		' 2. Verify the password
		Dim result As PasswordVerificationResult = PasswordHasher.Verify(sPassword, storedHash)
		If result = PasswordVerificationResult.Failed Then Return u

		' 3. Upgrade a legacy/weaker stored value now that we have the plaintext
		If result = PasswordVerificationResult.SuccessRehashNeeded Then
			Dim upgrade As New OthalaProcess("User_SetPasswordHash", New List(Of IOthalaDataParameter) From {
				New OthalaDataParameter("@ID", userId),
				New OthalaDataParameter("@PasswordHash", PasswordHasher.Hash(sPassword)),
				New OthalaDataParameter("@ExpectedCurrent", storedHash)})
			DataFactory.DataFactory.ExecuteProcessForDataSet(upgrade)
		End If

		' 4. Start the session (token + last-login time) and load the user
		Dim login As New OthalaProcess("User_Authenticate", New List(Of IOthalaDataParameter) From {
			New OthalaDataParameter("@UserID", userId),
			New OthalaDataParameter("@TokenDate", Date.Now)})
		DataFactory.DataFactory.ExecuteProcessForDataSet(login)
		If login.ReturnData.Tables.Count > 0 AndAlso login.ReturnData.Tables(0).Rows.Count > 0 Then
			u.LoadData(login.ReturnData.Tables(0).Rows(0))
			u.MarkAuthenticated()
		End If
		Return u
	End Function
	''' <summary>
	''' 
	''' 
	''' </summary>
	''' <returns></returns>
	Public Shared Function GetAdminToken() As IUserToken
		Dim token As New UserToken(true)
		RenewToken(token)

		Return token

	End Function

	''' <summary>
	''' Uses polymorphism to get a specific business object that inherits from IOthalaBusinessBase. Accepts BusinessObjectType parameter and returns a New object of that type.
	''' </summary>
	''' <param name="ObjType">Enum BusinessObjectType</param>
	''' <returns>IOthalaBusinessBase</returns>
	''' <remarks></remarks>
	Public Shared Function CreateNewBusinessObject(ByVal ObjType As BusinessObjectType, ByRef token As IUserToken) As IOthalaBusinessBase
		If CheckToken(token) Then
			Select Case ObjType
				Case Is = BusinessObjectType.User
					Return New User()
				Case Is = BusinessObjectType.Subscriber
					Return New Subscriber
				Case Is = BusinessObjectType.Address
					Return New Address(token.UserAccountID)
				Case Is = BusinessObjectType.Employer
					Return New Employer(token.UserAccountID)
				Case Is = BusinessObjectType.Entity
					Return New Entity(token.UserAccountID)
				Case Is = BusinessObjectType.Note
					Return New Note(token.UserAccountID)
				Case Is = BusinessObjectType.SubscriberOption
					Return New SubscriberOption(token.UserAccountID)
				Case Is = BusinessObjectType.UserAccountOption
					Return New UserAccountOption
				Case Is = BusinessObjectType.PayrollSchedule
					Return New PayrollSchedule(token.UserAccountID)
				Case Is = BusinessObjectType.SubscriberAsset
					Return New SubscriberAsset(token.UserAccountID)
				Case Is = BusinessObjectType.PayrollCalendarRecord
					Return New PayrollCalendarRecord(token.UserAccountID)
				Case Is = BusinessObjectType.Employee
					Return New Employee(token.UserAccountID)
				Case Is = BusinessObjectType.BudgetCategory
					Return New BudgetCategory(token.UserAccountID)
				Case Is = BusinessObjectType.Budget
					Return New Budget(token.UserAccountID)
				Case Is = BusinessObjectType.BudgetDetail
					Return New BudgetDetail(token.UserAccountID)
				Case Is = BusinessObjectType.UserSecurityQuestion
					Return New UserSecurityQuestion
				Case Is = BusinessObjectType.DirectDepositAccountDetail
					Return New DirectDepositAccountDetail(token.UserAccountID)
				Case Is = BusinessObjectType.DirectDepositAccount
					Return New DirectDepositAccount(token.UserAccountID)
				Case Is = BusinessObjectType.TransactionSchedule
					Return New TransactionSchedule(token.UserAccountID)
				Case Is = BusinessObjectType.Account
					Return New Account(token.UserAccountID)
				Case Is = BusinessObjectType.AccountDetail
					Return New AccountDetail(token.UserAccountID)
				Case Is = BusinessObjectType.AllocationAccount
					Return New AllocationAccount(token.UserAccountID)
				Case Is = BusinessObjectType.AllocationAccountDetail
					Return New AllocationAccountDetail(token.UserAccountID)
				Case Is = BusinessObjectType.PayrollAccount
					Return New PayrollAccount(token.UserAccountID)
				Case Is = BusinessObjectType.PayrollAccountDetail
					Return New PayrollAccountDetail(token.UserAccountID)

				Case Else
					Throw New Exception("Invalid Object type")
			End Select

		Else
			Throw New SessionException("Session is expired")
		End If
	End Function

	''' <summary>
	''' Uses polymorphism to get a specific read only business list object that inherits from IOthalaReadOnlyBusinessListBase. Accepts BusinessObjectType parameter and returns a New Read only object of that type.
	''' </summary>
	''' <param name="ObjType">Enum BusinessObjectType</param>
	''' <returns>IOthalaReadOnlyBusinessListBase</returns>
	''' <remarks></remarks>
	Public Shared Function CreateNewReadOnlyBusinessListObject(ByVal ObjType As BusinessListObjectType, ByRef token As IUserToken) As IOthalaReadOnlyBusinessListBase

		If CheckToken(token) Then
			Select Case ObjType
				Case Is = BusinessListObjectType.Users
					Return New ReadOnlyUsers
				Case Is = BusinessListObjectType.Employers
					Return New ReadOnlyEmployers(token.UserAccountID)
				Case Is = BusinessListObjectType.Entities
					Return New ReadOnlyEntities(token.UserAccountID)
				Case Is = BusinessListObjectType.UserAccountOptions
					Return New ReadOnlyUserAccountOptions
				Case Is = BusinessListObjectType.SubscriberOptions
					Return New ReadOnlySubscriberOptions(token.UserAccountID)
				Case Is = BusinessListObjectType.PayrollSchedules
					Return New ReadOnlyPayrollSchedules(token.UserAccountID)
				Case Is = BusinessListObjectType.SubscriberAssets
					Return New ReadOnlySubscriberAssets(token.UserAccountID)
				Case Is = BusinessListObjectType.PayrollCalendar
					Return New ReadOnlyPayrollCalendar(token.UserAccountID)
				Case Is = BusinessListObjectType.Employees
					Return New ReadOnlyEmployees(token.UserAccountID)
				Case Is = BusinessListObjectType.BudgetCategories
					Return New ReadOnlyBudgetCategories(token.UserAccountID)
				Case Is = BusinessListObjectType.Budgets
					Return New ReadOnlyBudgets(token.UserAccountID)
				Case Is = BusinessListObjectType.BudgetDetails
					Return New ReadOnlyBudgetDetails(token.UserAccountID)
				Case Is = BusinessListObjectType.UserSecurityQuestions
					Return New ReadOnlyUserSecurityQuestions
				Case Is = BusinessListObjectType.DirectDepositAccounts
					Return New ReadOnlyDirectDepositAccounts(token.UserAccountID)
				Case Is = BusinessListObjectType.DirectDepositAccountDetails
					Return New ReadOnlyDirectDepositAccountDetails(token.UserAccountID)
				Case Is = BusinessListObjectType.TransactionSchedules
					Return New ReadOnlyTransactionSchedules(token.UserAccountID)
				Case Is = BusinessListObjectType.Accounts
					Return New ReadOnlyAccounts(token.UserAccountID)
				Case Is = BusinessListObjectType.AccountDetails
					Return New ReadOnlyAccountDetails(token.UserAccountID)
				Case Is = BusinessListObjectType.AllocationAccounts
					Return New ReadOnlyAllocationAccounts(token.UserAccountID)
				Case Is = BusinessListObjectType.AllocationAccountDetails
					Return New ReadOnlyAllocationAccountDetails(token.UserAccountID)
				Case Is = BusinessListObjectType.PayrollAccounts
					Return New ReadOnlyPayrollAccounts(token.UserAccountID)
				Case Is = BusinessListObjectType.PayrollAccountDetails
					Return New ReadOnlyPayrollAccountDetails(token.UserAccountID)

				Case Else
					Throw New Exception("Invalid Object type")
			End Select
		Else
			Throw New SessionException("Session is expired")
		End If
	End Function

	''' <summary>
	''' Uses polymorphism to get a specific business list object that inherits from IOthalaListBase. Accepts BusinessObjectType parameter and returns a New object of that type.
	''' </summary>
	''' <param name="ObjType">Enum BusinessObjectType</param>
	''' <returns>IOthalaListBase</returns>
	''' <remarks></remarks>
	Public Shared Function CreateNewBusinessListObject(ByVal ObjType As BusinessListObjectType, ByRef token As IUserToken) As IOthalaListBase
		If CheckToken(token) Then
			Select Case ObjType
				Case Is = BusinessListObjectType.Users
					Return New Users
				Case Is = BusinessListObjectType.Employers
					Return New Employers(token.UserAccountID)
				Case Is = BusinessListObjectType.Entities
					Return New Entities(token.UserAccountID)
				Case Is = BusinessListObjectType.UserAccountOptions
					Return New UserAccountOptions
				Case Is = BusinessListObjectType.SubscriberOptions
					Return New SubscriberOptions(token.UserAccountID)
				Case Is = BusinessListObjectType.PayrollSchedules
					Return New PayrollSchedules(token.UserAccountID)
				Case Is = BusinessListObjectType.SubscriberAssets
					Return New SubscriberAssets(token.UserAccountID)
				Case Is = BusinessListObjectType.PayrollCalendar
					Return New PayrollCalendar(token.UserAccountID)
				Case Is = BusinessListObjectType.Employees
					Return New Employees(token.UserAccountID)
				Case Is = BusinessListObjectType.BudgetCategories
					Return New BudgetCategories(token.UserAccountID)
				Case Is = BusinessListObjectType.Budgets
					Return New Budgets(token.UserAccountID)
				Case Is = BusinessListObjectType.BudgetDetails
					Return New BudgetDetails(token.UserAccountID)
				Case Is = BusinessListObjectType.UserSecurityQuestions
					Return New UserSecurityQuestions
				Case Is = BusinessListObjectType.DirectDepositAccounts
					Return New DirectDepositAccounts(token.UserAccountID)
				Case Is = BusinessListObjectType.DirectDepositAccountDetails
					Return New DirectDepositAccountDetails(token.UserAccountID)
				Case Is = BusinessListObjectType.TransactionSchedules
					Return New TransactionSchedules(token.UserAccountID)
				Case Is = BusinessListObjectType.Accounts
					Return New Accounts(token.UserAccountID)
				Case Is = BusinessListObjectType.AccountDetails
					Return New AccountDetails(token.UserAccountID)
				Case Is = BusinessListObjectType.AllocationAccounts
					Return New AllocationAccounts(token.UserAccountID)
				Case Is = BusinessListObjectType.AllocationAccountDetails
					Return New AllocationAccountDetails(token.UserAccountID)
				Case Is = BusinessListObjectType.PayrollAccounts
					Return New PayrollAccounts(token.UserAccountID)
				Case Is = BusinessListObjectType.PayrollAccountDetails
					Return New PayrollAccountDetails(token.UserAccountID)
				Case Else
					Throw New Exception("Invalid Object type")
			End Select

		Else
			Throw New SessionException("Session is expired")
		End If
	End Function

	''' <summary>
	''' Uses polymorphism to get a specific read only business object that inherits from IOthalaReadOnlyBusinessBase. Accepts BusinessObjectType parameter and returns a New Read only object of that type.
	''' </summary>
	''' <param name="ObjType">Enum BusinessObjectType</param>
	''' <returns>IOthalaReadOnlyBusinessBase</returns>
	''' <remarks></remarks>
	Private Shared Function CreateNewReadOnlyBusinessObject(ByVal ObjType As BusinessObjectType, ByRef token As IUserToken) As IOthalaReadOnlyBusinessBase
		If CheckToken(token) Then
			Select Case ObjType
				Case Is = BusinessObjectType.User
					Return New ReadOnlyUser()
				Case Is = BusinessObjectType.Subscriber
					Return New ReadOnlySubscriber
				Case Is = BusinessObjectType.Address
					Return New ReadOnlyAddress(token.UserAccountID)
				Case Is = BusinessObjectType.Employer
					Return New ReadOnlyEmployer(token.UserAccountID)
				Case Is = BusinessObjectType.Entity
					Return New ReadOnlyEntity(token.UserAccountID)
				Case Is = BusinessObjectType.Note
					Return New ReadOnlyNote(token.UserAccountID)
				Case Is = BusinessObjectType.SubscriberOption
					Return New ReadOnlySubscriberOption(token.UserAccountID)
				Case Is = BusinessObjectType.UserAccountOption
					Return New ReadOnlyUserAccountOption
				Case Is = BusinessObjectType.PayrollSchedule
					Return New ReadOnlyPayrollSchedule(token.UserAccountID)
				Case Is = BusinessObjectType.SubscriberAsset
					Return New ReadOnlySubscriberAsset(token.UserAccountID)
				Case Is = BusinessObjectType.PayrollCalendarRecord
					Return New ReadOnlyPayrollCalendarRecord(token.UserAccountID)
				Case Is = BusinessObjectType.Employee
					Return New ReadOnlyEmployee(token.UserAccountID)
				Case Is = BusinessObjectType.BudgetCategory
					Return New ReadOnlyBudgetCategory(token.UserAccountID)
				Case Is = BusinessObjectType.Budget
					Return New ReadOnlyBudget(token.UserAccountID)
				Case Is = BusinessObjectType.BudgetDetail
					Return New ReadOnlyBudgetDetail(token.UserAccountID)
				Case Is = BusinessObjectType.UserSecurityQuestion
					Return New ReadOnlyUserSecurityQuestion
				Case Is = BusinessObjectType.DirectDepositAccount
					Return New ReadOnlyDirectDepositAccount(token.UserAccountID)
				Case Is = BusinessObjectType.DirectDepositAccountDetail
					Return New ReadOnlyDirectDepositAccountDetail(token.UserAccountID)
				Case Is = BusinessObjectType.TransactionSchedule
					Return New ReadOnlyTransactionSchedule(token.UserAccountID)
				Case Is = BusinessObjectType.Account
					Return New ReadOnlyAccount(token.UserAccountID)
				Case Is = BusinessObjectType.AccountDetail
					Return New ReadOnlyAccountDetail(token.UserAccountID)
				Case Is = BusinessObjectType.AllocationAccount
					Return New ReadOnlyAllocationAccount(token.UserAccountID)
				Case Is = BusinessObjectType.AllocationAccountDetail
					Return New ReadOnlyAllocationAccountDetail(token.UserAccountID)
				Case Is = BusinessObjectType.PayrollAccount
					Return New ReadOnlyPayrollAccount(token.UserAccountID)
				Case Is = BusinessObjectType.PayrollAccountDetail
					Return New ReadOnlyPayrollAccountDetail(token.UserAccountID)
				Case Else
					Throw New Exception("Invalid Object type")
			End Select

		Else
			Throw New SessionException("Session is expired")
		End If
	End Function

	''' <summary>
	''' gets a new business object of type specified, loads it with data for specified ObjectID and returns the loaded business object
	''' </summary>
	''' <param name="ObjType"></param>
	''' <param name="intObjectId"></param>
	''' <returns>IOthalaBusinessBase</returns>
	''' <remarks></remarks>
	Public Shared Function GetLoadedBusinessObject(ByVal ObjType As BusinessObjectType, ByVal intObjectId As Integer, ByRef token As IUserToken) As IOthalaBusinessBase
		Dim obj As IOthalaBusinessBase
		obj = CreateNewBusinessObject(ObjType, token)
		Return LoadBusinessObject(obj, intObjectId, token)
	End Function




	''' <summary>
	''' gets a new read only business object of type specified, loads it with data for specified ObjectID and returns the loaded read only business object
	''' </summary>
	''' <param name="ObjType"></param>
	''' <param name="intObjectId"></param>
	''' <returns>IOthalaReadOnlyBusinessBase</returns>
	''' <remarks></remarks>
	Public Shared Function GetLoadedReadOnlyBusinessObject(ByVal ObjType As BusinessObjectType, ByVal intObjectId As Integer, ByRef token As IUserToken) As IOthalaReadOnlyBusinessBase
		Dim obj As IOthalaReadOnlyBusinessBase
		obj = CreateNewReadOnlyBusinessObject(ObjType, token)
		Return LoadReadOnlyBusinessObject(obj, intObjectId, token)
	End Function

	''' <summary>
	''' takes a new business object and loads it with data for the specified ObjectID
	''' </summary>
	''' <param name="obj">NEW object to be loaded of type IOthalaBusinessBase</param>
	''' <param name="intObjectId">ID of the object to be loaded as Integer</param>
	''' <returns>IOthalaBusinessBase</returns>
	''' <remarks></remarks>
	Public Shared Function LoadBusinessObject(ByVal obj As IOthalaBusinessBase, ByVal intObjectId As Integer, ByRef token As IUserToken) As IOthalaBusinessBase
		If CheckToken(token) Then
			DataFactory.DataFactory.BusinessObjectLoad(obj, intObjectId, OwnershipCheck(token))
			Return obj

		Else
			Throw New SessionException("Session is expired")
		End If
	End Function

	Public Shared Function LoadBusinessListObject(ByVal obj As IOthalaListBase, ByRef token As IUserToken) As IOthalaListBase
		If CheckToken(token) Then
			DataFactory.DataFactory.BusinessListObjectLoad(obj, OwnershipCheck(token))
			Return obj

		Else
			Throw New SessionException("Session is expired")
		End If
	End Function


	Public Shared Function LoadReadOnlyBusinessListObject(ByVal obj As IOthalaReadOnlyBusinessListBase, ByRef token As IUserToken) As IOthalaReadOnlyBusinessListBase
		If CheckToken(token) Then
			DataFactory.DataFactory.ReadOnlyBusinessListObjectLoad(obj, obj.LoadSpName, obj.LoadParameters, OwnershipCheck(token))
			Return obj

		Else
			Throw New SessionException("Session is expired")
		End If
	End Function

	''' <summary>
	''' takes a new read only business object and loads it with data for the specified ObjectID
	''' </summary>
	''' <param name="obj">NEW read only  object to be loaded of type IOthalaReadOnlyBusinessBase</param>
	''' <param name="intObjectId">ID of the object to be loaded as Integer</param>
	''' <returns>IOthalaReadOnlyBusinessBase</returns>
	''' <remarks></remarks>
	Public Shared Function LoadReadOnlyBusinessObject(ByVal obj As IOthalaReadOnlyBusinessBase, ByVal intObjectId As Integer, ByRef token As IUserToken) As IOthalaReadOnlyBusinessBase
		If CheckToken(token) Then
			DataFactory.DataFactory.ReadOnlyBusinessObjectLoad(obj, intObjectId, OwnershipCheck(token))
			Return obj

		Else
			Throw New SessionException("Session is expired")
		End If
	End Function

	''' <summary>The row-level authorization rule applied to every load: rows must belong to the token's subscriber.</summary>
	Private Shared Function OwnershipCheck(token As IUserToken) As Action(Of DataSet)
		Return Sub(ds As DataSet) DataAuthorization.EnsureSubscriberOwnsData(ds, token)
	End Function

	''' <summary>
	''' Takes a loaded - Dirty - business object and saves the data to the database including any child objects that may be contained
	''' </summary>
	''' <param name="obj">IOthalaBusinessBase</param>
	''' <returns>IOthalaBusinessBase</returns>
	''' <remarks></remarks>
	Public Shared Function SaveBusinessObject(ByVal obj As IOthalaBusinessBase, ByRef token As IUserToken) As IOthalaBusinessBase
		If CheckToken(token) Then
			If DataFactory.DataFactory.ValidateBusinessObject(obj) Then
				If obj.IsDeleted Then
					'Delete Children first to avoid reference errors
					DataFactory.DataFactory.BusinessObjectSave(obj)
					SaveChildren(obj, token)
				Else
					SaveChildren(obj, token)
					DataFactory.DataFactory.BusinessObjectSave(obj)
				End If
			End If
			Return obj

		Else
			Throw New SessionException("Session is expired")
		End If
	End Function

	''' <summary>
	''' Takes a reference to a loaded - Dirty - business object and recursively saves the data for any child objects that may be contained
	''' </summary>
	''' <param name="obj">IOthalaBusinessBase</param>
	''' <remarks></remarks>
	Private Shared Sub SaveChildren(ByRef obj As IOthalaBusinessBase, ByRef token As IUserToken)
		If obj.IsParent Then
			For Each child As IOthalaBusinessBase In obj.Children
				If child.IsDirty Then SaveBusinessObject(child, token)
			Next
		End If
	End Sub

	''' <summary>
	''' Returns a lookup list object using the specified lookup name parameter
	''' </summary>
	''' <param name="sNewLookupName">the name of the lookup</param>
	''' <returns>Othala.Common.OthalaLookupList</returns>
	''' <remarks></remarks>
	Public Shared Function CreateNewLookup(ByVal sNewLookupName As String) As Othala.Common.OthalaLookupList

		If sNewLookupName <> "" Then
			Return New OthalaLookupList(sNewLookupName)
		Else
			Return Nothing
		End If


	End Function

	Public Shared Function LoadLookup(ByVal LUobj As OthalaLookupList, ByVal sLookupName As String) As OthalaLookupList

		Dim arrparams As New List(Of IOthalaDataParameter)
		arrparams.Add(New OthalaDataParameter("@LookupName", sLookupName))
		Dim Proc As New OthalaProcess("Lookup_Get_ByName", arrparams)
		DataFactory.DataFactory.ExecuteProcessForDataSet(Proc)

		If Proc.ReturnData.Tables.Count > 0 AndAlso Proc.ReturnData.Tables(0).Rows.Count > 0 Then
			LUobj.LoadData(Proc.ReturnData)
			Return LUobj
		Else
			Throw New Exception("Invalid Lookup Name")
		End If


	End Function

	Public Shared Function GetLoadedLookup(ByVal sLookupName As String) As OthalaLookupList
		Dim LUObj As OthalaLookupList = CreateNewLookup(sLookupName)
		Return LoadLookup(LUObj, sLookupName)
	End Function

	Public Shared Function SaveLookupList(ByVal LuObj As OthalaLookupList, ByRef token As IUserToken) As OthalaLookupList
		If CheckToken(token) Then
			DataFactory.DataFactory.BusinessListObjectSave(LuObj)
			For Each LuItem As OthalaLookupRow In LuObj
				If LuItem.IsValid AndAlso LuItem.IsDirty Then
					DataFactory.DataFactory.BusinessObjectSave(LuItem)
				End If
			Next
			Return LuObj

		Else
			Throw New SessionException("Session is expired")
		End If
	End Function
	Public Shared Function GetCustomLookup(ByVal sProcName As String, ByVal sValueField As String, ByVal sTextfield As String, ByVal sDescriptionField As String, ByVal sOrderByField As String, ByRef token As IUserToken, ByVal arrParams As List(Of OthalaDataParameter)) As OthalaLookupList
		If CheckToken(token) Then
			Dim arrParams2 As New List(Of IOthalaDataParameter)
			For Each i As OthalaDataParameter In arrParams

				arrParams2.Add(i)
			Next
			Dim LUobj As OthalaLookupList = CreateNewLookup("Custom")
			Dim Proc As New OthalaProcess(sProcName, arrParams2)
			DataFactory.DataFactory.ExecuteProcessForDataSet(Proc)


			If Proc.ReturnData.Tables.Count > 0 AndAlso Proc.ReturnData.Tables(0).Rows.Count > 0 Then
				For Each dr As DataRow In Proc.ReturnData.Tables(0).Rows
					LUobj.AddItem(New OthalaLookupRow(0, dr.Item(sValueField), dr.Item(sTextfield).ToString, dr.Item(sDescriptionField).ToString, dr.Item(sValueField), dr.Item(sOrderByField).ToString))
				Next

			End If

			Return LUobj
		Else
			Throw New SessionException("Session is expired")
		End If

	End Function
	Public Shared Function GetCustomLookup(ByVal sProcName As String, ByVal sValueField As String, ByVal sTextfield As String, ByVal sDescriptionField As String, ByVal sOrderByField As String, ByRef token As IUserToken) As OthalaLookupList
		If CheckToken(token) Then
			Dim arrParams2 As New List(Of IOthalaDataParameter)

			Dim LUobj As OthalaLookupList = CreateNewLookup("Custom")
			Dim Proc As New OthalaProcess(sProcName, arrParams2)
			DataFactory.DataFactory.ExecuteProcessForDataSet(Proc)


			If Proc.ReturnData.Tables.Count > 0 AndAlso Proc.ReturnData.Tables(0).Rows.Count > 0 Then
				For Each dr As DataRow In Proc.ReturnData.Tables(0).Rows
					LUobj.AddItem(New OthalaLookupRow(0, dr.Item(sValueField), dr.Item(sTextfield).ToString, dr.Item(sDescriptionField).ToString, dr.Item(sValueField), dr.Item(sOrderByField).ToString))
				Next

			End If

			Return LUobj
		Else
			Throw New SessionException("Session is expired")
		End If

	End Function
	Public Shared Function SaveBusinessListObject(list As IOthalaListBase, ByRef token As IUserToken) As IOthalaListBase
		If CheckToken(token) Then
			DataFactory.DataFactory.BusinessListObjectSave(list)
		Else
			Throw New SessionException("Session is expired")
		End If
		Return list
	End Function
	Private Shared Function CheckToken(ByRef token As IUserToken) As Boolean
		If token.IsExpired Then
			Return False
		Else
			RenewToken(token)
			Return True
		End If

	End Function

	Private Shared Sub RenewToken(ByRef token As IUserToken)
		Dim id As Integer = token.UserTokenID


		token.Renew()
		DataFactory.DataFactory.BusinessObjectSave(token)
		DataFactory.DataFactory.BusinessObjectLoad(token, id)


	End Sub
End Class
