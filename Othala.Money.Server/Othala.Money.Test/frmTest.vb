Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Money.Server

Public Class frmTest

	Private _token As IUserToken

	Private Sub Log(strMsg As String)
		txtTestResults.Text += strMsg + vbCrLf
		txtTestResults.SelectionStart = txtTestResults.Text.Length
		txtTestResults.ScrollToCaret()
		Me.Refresh()
	End Sub

	Private Function TestUser() As Boolean
		Dim u As IUser
		Dim intUserID As Integer
		Dim bSuccess As Boolean = True

		Try


			Log("Start User test:")

			'Create a user
			Log("Create a new user")
			u = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.User, _token)

			u.SubscriberID = 1000
			u.UserAccountName = "TestUserAccount"
			u.UserAccountStatusID = UserAccountStatus.Active
			u.UserEmailAddress = "TESTEST.COM"
			u.UserFirstName = "Testy"
			u.UserLastName = "Tester"

			Log("Attempt to save the new user with invalid data")

			If u.IsValid Then
				u = ObjectFactory.SaveBusinessObject(u, _token)
				Log("New user saved")
				bSuccess = False
			Else
				Log("Failed validation: " & vbCrLf & u.ValidationErrors)
			End If
			u.UserEmailAddress = "TEST@TEST.COM"
			u.UserLoginName = "ttester"
			u.ChangePassword("T3stP@ssword")
			u.UserRoleID = SecurityRoles.User



			Log("Save the new user with valid data")
			If u.IsValid Then
				u = ObjectFactory.SaveBusinessObject(u, _token)
				Log("New user saved")
				intUserID = u.ID
			Else
				Log("Failed validation: " & vbCrLf & u.ValidationErrors)
				bSuccess = False
			End If


			u = Nothing

			If intUserID > 0 Then
				'retreive an existing user
				Log("Retrieve an existing user")
				u = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.User, intUserID, _token)

				If u IsNot Nothing AndAlso u.UserAccountName = "TestUserAccount" Then
					Log("Correct user successfully retrieved")
				Else
					Log("Test failed, user not retrieved")
					bSuccess = False
				End If

				Log("Edit some properties and undo")
				u.UserAccountName = "TestUndo"
				u.Undo()

				If u.UserAccountName = "TestUndo" Then
					Log("undo failed")
					bSuccess = False
				End If
				u.UserAccountName = "TestUser"
				u.UserAccountStatusID = UserAccountStatus.InActive

				Log("test save after updating properties")
				u = ObjectFactory.SaveBusinessObject(u, _token)

				u = Nothing

				'retreive an existing readonly user
				Log("Retrieve readOnlyUser")
				Dim rou As IReadOnlyUser = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.User, intUserID, _token)

				If rou.ID <> intUserID Then
					Log("Retrieve readOnlyUser failed")
					bSuccess = False
				End If
				If rou.UserAccountName <> "TestUser" Then
					Log("UseraccountName is wrong: " & u.UserAccountName)
					bSuccess = False
				End If

				rou = Nothing

				'Test authentication
				Log("Test user authentication:")

				If ObjectFactory.AuthenticateUser("ttester", "WrongPassword").IsAuthenticated Then
					Log("FAILED: Authenticate with incorrect password")

					bSuccess = False
				End If

				If ObjectFactory.AuthenticateUser("WrongUser", "T3stP@ssword").IsAuthenticated Then
					Log("FAILED: Authenticate with incorrect username")

					bSuccess = False
				End If

				If Not ObjectFactory.AuthenticateUser("ttester", "T3stP@ssword").IsAuthenticated Then
					Log("FAILED: Authenticate with correct credentials")

					bSuccess = False
				End If


				'Test change Password
				Log("Change password")
				u = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.User, intUserID, _token)
				u.ChangePassword("N3wP@ssword")
				Log("Save changed password")
				u = ObjectFactory.SaveBusinessObject(u, _token)

				u = Nothing
				Log("Authenticate with changed password")
				If ObjectFactory.AuthenticateUser("ttester", "T3stP@ssword").IsAuthenticated Then 'this Should now fail
					Log("FAILED: Authenticate with old credentials")

					bSuccess = False
				End If

				If Not ObjectFactory.AuthenticateUser("ttester", "N3wP@ssword").IsAuthenticated Then 'this should not fail
					Log("FAILED: Authenticate with new credentials")

					bSuccess = False
				End If
			Else
				Log("User not created, unable to proceed")
				bSuccess = False
			End If
			u = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.User, 101, _token)
			u.ChangePassword("L0bstah1")
			u = ObjectFactory.SaveBusinessObject(u, _token)
			u = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestUser: " & ex.Message)
		Finally
			If intUserID > 0 Then

				Try
					'delete an existing user
					Log("Delete the user")
					u = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.User, intUserID, _token)

					u.Delete()

					u = ObjectFactory.SaveBusinessObject(u, _token)

					u = Nothing
					Log("User deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting user: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function

	Private Function TestUsers() As Boolean
		Dim bSuccess As Boolean = True
		Dim us As IUsers
		Dim rus As IReadOnlyUsers
		Dim u As IUser
		Dim ru As IReadOnlyUser
		Try
			Log("Get NEW Users List")
			us = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.Users, _token)
			Log("Set the subscriberID to 1000")
			us.SetSubscriberID(1000)
			Log("Load the list")
			us = ObjectFactory.LoadBusinessListObject(us, _token)
			If us.Count > 0 Then
				Log("List loaded")
			Else
				Log("List not loaded")
				bSuccess = False
			End If

			u = us.Item(0)
			If u.UserLoginName <> "rbibber" Then
				Log("Wrong user loaded: " & u.UserLoginName)
				bSuccess = False
			End If
			u = Nothing
			us = Nothing

			Log("Get NEW ReadOnly Users List")
			rus = ObjectFactory.CreateNewReadOnlyBusinessListObject(ObjectFactory.BusinessListObjectType.Users, _token)
			Log("Set the subscriberID to 1000")
			rus.SetSubscriberID(1000)
			Log("Load the list")
			rus = ObjectFactory.LoadReadOnlyBusinessListObject(rus, _token)
			If rus.Count > 0 Then
				Log("List loaded")
			Else
				Log("List not loaded")
				bSuccess = False
			End If

			ru = rus.Item(0)
			If ru.UserLoginName <> "rbibber" Then
				Log("Wrong user loaded: " & ru.UserLoginName)
				bSuccess = False
			End If
			ru = Nothing
			rus = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestUsers: " & ex.Message)
		Finally
			'Cleanup

		End Try

		Return bSuccess
	End Function

	Private Function TestAddress() As Boolean
		Dim a As IAddress
		Dim intAddressID As Integer
		Dim bSuccess As Boolean = True
		Dim ra As IReadOnlyAddress

		Try
			Log("Start Address test:")

			Log("Create New Address")
			a = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.Address, _token)
			a.AddressStreet1 = "1000 Eureux Cir"
			a.AddressStreet2 = ""
			a.AddressCity = "Bellevue"
			a.AddressZip = "asdertg0"
			Log("Attempt to save invalid data")
			a = ObjectFactory.SaveBusinessObject(a, _token)
			If a.ID > 0 Then
				Log("FAILED: Invalid Address saved")
				bSuccess = False
			Else
				Log("Invalid data:" & vbCrLf & a.ValidationErrors)
			End If
			a.AddressState = "NE"
			a.AddressZip = "68123"
			If a.IsValid Then
				a = ObjectFactory.SaveBusinessObject(a, _token)
			End If
			If a.ID = 0 Then
				Log("FAILED: valid Address not saved")
				bSuccess = False
			Else
				Log("Address Saved")
				intAddressID = a.ID
			End If
			a = Nothing

			Log("Retrieve existing address")
			a = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.Address, intAddressID, _token)
			If a IsNot Nothing AndAlso a.ID = intAddressID Then
				Log("Address successfully retrieved")
			Else
				bSuccess = False
				Log("Failed to retrieve address")
			End If
			Log("Edit City")
			a.AddressCity = "dfgadfgadfg"
			Log("test Undo")
			a.Undo()
			If a.AddressCity = "Bellevue" Then
				Log("Undo successful")
			Else
				Log("Undo failed")
				bSuccess = False
			End If
			Log("Edit address")
			a.AddressStreet1 = "1005 Eureux Cir"
			Log("Save edited address")
			a = ObjectFactory.SaveBusinessObject(a, _token)
			a = Nothing
			Log("Reload object")
			a = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.Address, intAddressID, _token)
			If a IsNot Nothing AndAlso a.ID = intAddressID Then
				Log("Address successfully retrieved")
			Else
				bSuccess = False
				Log("Failed to retrieve address")
			End If
			If a.AddressStreet1 <> "1005 Eureux Cir" Then
				bSuccess = False
				Log("Failed to save edited data")
			End If
			a = Nothing

			ra = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.Address, intAddressID, _token)
			If ra IsNot Nothing AndAlso ra.ID = intAddressID Then
				Log("Read only address retrieved")
			Else
				bSuccess = False
				Log("Read only address not retrieved")
			End If
			ra = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestAddress: " & ex.Message)
		Finally
			If intAddressID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the Address")
					a = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.Address, intAddressID, _token)

					a.Delete()

					a = ObjectFactory.SaveBusinessObject(a, _token)

					a = Nothing
					Log("Address deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting Address: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function

	Private Function TestEmployer() As Boolean
		Dim e As IEmployer
		Dim intEmployerID As Integer
		Dim bSuccess As Boolean = True
		Dim re As IReadOnlyEmployer
		Try


			Log("Start Employer test:")

			Log("Create new employer")
			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.Employer, _token)

			e.Address.AddressStreet1 = "Test street"
			e.Address.AddressCity = "Omaha"
			e.Address.AddressState = "NE"
			e.Address.AddressZip = "68122"
			e.EmployerName = "Test Employer 1"
			e.EmployerPhone = "1aswer"

			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsNew Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)
			End If

			e.EmployerPhone = "4021231234"
			Log("test undo")
			For x As Integer = 1 To 100
				'wait
			Next x
			e.Note.NoteText = "Test Note to undo"
			e.Undo()

			If e.Note.NoteText = "Test Note to undo" Then
				bSuccess = False
				Log("Undo failed")
			Else
				e.Note.NoteText = "Test Note"

			End If
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If e.ID > 0 Then
				Log("Save successful")
				intEmployerID = e.ID
			Else
				Log("Save failed")
				bSuccess = False
			End If

			If e.Address.ID = 0 Then
				Log("Address save failed")
				bSuccess = False
			End If

			If e.Note.ID = 0 Then
				Log("Note save failed")
				bSuccess = False
			End If

			e = Nothing

			Log("retrieve saved employer")
			e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.Employer, intEmployerID, _token)
			If e IsNot Nothing AndAlso e.ID = intEmployerID Then
				Log("Employer retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If
			Log("edit data")
			e.PayrollURL = "TestInvalidURL"
			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsDirty Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)
			End If

			e.PayrollURL = "http://www.yahoo.com"

			Log("Attempt to save with valid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)
			If e.IsDirty Then
				Log("Unable to save: ")
				Log(e.ValidationErrors)
				bSuccess = False
			Else
				Log("Save successful")
			End If

			e = Nothing

			re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.Employer, intEmployerID, _token)
			If re IsNot Nothing AndAlso re.ID = intEmployerID Then
				Log("Readonly Employer retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If

			re = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestEmployer: " & ex.Message)
		Finally
			If intEmployerID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the Employer")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.Employer, intEmployerID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("Employer deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting Employer: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function


	Private Function TestEmployers() As Boolean
		Dim es As IEmployers
		Dim e As IEmployer
		Dim bSuccess As Boolean = True
		Dim intEmpID As Integer
		Dim res As IReadOnlyEmployers
		Dim re As IReadOnlyEmployer

		Try
			Log("Start Employers test:")
			'test create list 
			Log("Create new empty Employers list")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.Employers, _token)

			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.Employer, _token)

			e.EmployerName = "Test Employer 2"
			e.PayrollURL = "http://www.OthalaSolutions.com"
			e.Note.NoteText = "TEst Note2"
			e.Address.AddressStreet1 = "Test st"
			e.Address.AddressCity = "TestCity"
			e.Address.AddressState = "NE"
			e.Address.AddressZip = "12345"
			e.EmployerPhone = "2078720655"
			Log("Add new unsaved Employer")
			es.AddItem(e)
			Log("Add existing employer")
			If e.IsValid Then


				es.AddItem(ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.Employer, 119, _token))


				e = Nothing
				Log("Save list")
				es = ObjectFactory.SaveBusinessListObject(es, _token)

				Log("Check first item in list")
				If es.Item(0).ID = 0 Then
					Log("Failed: employer not saved ")
					bSuccess = False
				ElseIf es.Item(0).ID > 119 Then
					intEmpID = es.Item(0).ID


					Log("Sort list on ID")
					es.Sort(SortType.Ascending) '119 should be 1st now
					If es.Item(0).ID > 119 Then
						Log("Sort ascending Failed")
						bSuccess = False
					End If

					es.Sort(SortType.Descending)
					If es.Item(0).ID <> intEmpID Then
						Log("Sort descending Failed")
						bSuccess = False
					End If


					Log("Clear the list")
					es.ClearItems()

					es = Nothing

				Else
					Log("Failed: Incorrect employer in position 0")
					bSuccess = False
				End If
			Else

				Log(e.ValidationErrors)
				bSuccess = False
			End If

			es = Nothing

			Log("Load new Employers list from DB")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.Employers, _token)

			es = ObjectFactory.LoadBusinessListObject(es, _token)

			If es.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.Employer, 119, _token)

				If Not es.Contains(e) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					es.Sort(SortType.Ascending)
					If es.IndexOf(e) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			e = Nothing
			es = Nothing


			Log("Load new ReadOnly Employers list from DB")
			res = ObjectFactory.CreateNewReadOnlyBusinessListObject(ObjectFactory.BusinessListObjectType.Employers, _token)

			res = ObjectFactory.LoadReadOnlyBusinessListObject(res, _token)

			If res.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.Employer, 119, _token)

				If Not res.Contains(re) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					res.Sort(SortType.Ascending)
					If res.IndexOf(re) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			re = Nothing
			res = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestEmployers: " & ex.Message)
		Finally
			If intEmpID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the created Employer")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.Employer, intEmpID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("Employer deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting Employer: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function

	Private Function TestEmployee() As Boolean
		Dim e As IEmployee
		Dim intEmployeeID As Integer
		Dim bSuccess As Boolean = True
		Dim re As IReadOnlyEmployee
		Try


			Log("Start Employee test:")

			Log("Create new Employee")
			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.Employee, _token)


			e.EmployeeFirstName = "Test"
			e.EmployeeLastName = "Employee1"

			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsNew Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)
			End If

			Log("test undo")
			For x As Integer = 1 To 100
				'wait
			Next x
			e.DateOfHire = "01/01/2012"
			e.Undo()

			If e.DateOfHire = "01/01/2012" Then
				bSuccess = False
				Log("Undo failed")
			Else
				e.DateOfHire = "01/01/2012"
			End If
			e.EmployerID = 119
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If e.ID > 0 Then
				Log("Save successful")
				intEmployeeID = e.ID
			Else
				Log("Save failed")
				bSuccess = False
			End If



			e = Nothing

			Log("retrieve saved Employee")
			e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.Employee, intEmployeeID, _token)
			If e IsNot Nothing AndAlso e.ID = intEmployeeID Then
				Log("Employee retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If
			Log("edit data")
			e.DateOfHire = Date.MinValue
			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsDirty Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)
			End If

			e.DateOfHire = "01/01/2012"

			Log("Attempt to save with valid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)
			If e.IsDirty Then
				Log("Unable to save: ")
				Log(e.ValidationErrors)
				bSuccess = False
			Else
				Log("Save successful")
			End If

			e = Nothing

			re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.Employee, intEmployeeID, _token)
			If re IsNot Nothing AndAlso re.ID = intEmployeeID Then
				Log("Readonly Employee retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If

			re = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestEmployee: " & ex.Message)
		Finally
			If intEmployeeID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the Employee")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.Employee, intEmployeeID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("Employee deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting Employee: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function


	Private Function TestEmployees() As Boolean
		Dim es As IEmployees
		Dim e As IEmployee
		Dim bSuccess As Boolean = True
		Dim intEmpID As Integer
		Dim res As IReadOnlyEmployees
		Dim re As IReadOnlyEmployee

		Try
			Log("Start Employees test:")
			'test create list 
			Log("Create new empty Employees list")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.Employees, _token)
			es.SetEmployerID(119)
			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.Employee, _token)

			e.EmployerID = es.EmployerID
			e.EmployeeFirstName = "Test"
			e.EmployeeLastName = "Employee2"
			e.DateOfHire = "01/01/2014"

			Log("Add new unsaved Employee")
			es.AddItem(e)
			Log("Add existing Employee")
			If e.IsValid Then


				es.AddItem(ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.Employee, 100, _token))


				e = Nothing
				Log("Save list")
				es = ObjectFactory.SaveBusinessListObject(es, _token)

				Log("Check first item in list")
				If es.Item(0).ID = 0 Then
					Log("Failed: Employee not saved ")
					bSuccess = False
				ElseIf es.Item(0).ID > 100 Then
					intEmpID = es.Item(0).ID


					Log("Sort list on ID")
					es.Sort(SortType.Ascending) '100 should be 1st now
					If es.Item(0).ID > 100 Then
						Log("Sort ascending Failed")
						bSuccess = False
					End If

					es.Sort(SortType.Descending)
					If es.Item(0).ID <> intEmpID Then
						Log("Sort descending Failed")
						bSuccess = False
					End If


					Log("Clear the list")
					es.ClearItems()

					es = Nothing

				Else
					Log("Failed: Incorrect Employee in position 0")
					bSuccess = False
				End If
			Else

				Log(e.ValidationErrors)
				bSuccess = False
			End If

			es = Nothing

			Log("Load new Employees list from DB")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.Employees, _token)
			es.SetEmployerID(119)
			es = ObjectFactory.LoadBusinessListObject(es, _token)

			If es.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.Employee, 100, _token)

				If Not es.Contains(e) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					es.Sort(SortType.Ascending)
					If es.IndexOf(e) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			e = Nothing
			es = Nothing


			Log("Load new ReadOnly Employees list from DB")
			res = ObjectFactory.CreateNewReadOnlyBusinessListObject(ObjectFactory.BusinessListObjectType.Employees, _token)
			res.SetEmployerID(119)
			res = ObjectFactory.LoadReadOnlyBusinessListObject(res, _token)

			If res.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.Employee, 100, _token)

				If Not res.Contains(re) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					res.Sort(SortType.Ascending)
					If res.IndexOf(re) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			re = Nothing
			res = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestEmployees: " & ex.Message)
		Finally
			If intEmpID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the created Employee")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.Employee, intEmpID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("Employee deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting Employee: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function
	Private Function TestInstitution() As Boolean
		Dim e As IInstitution
		Dim intInstitutionID As Integer
		Dim bSuccess As Boolean = True
		Dim re As IReadOnlyInstitution
		Try


			Log("Start Institution test:")

			Log("Create new Institution")
			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.Institution, _token)

			e.Address.AddressStreet1 = "Test street"
			e.Address.AddressCity = "Omaha"
			e.Address.AddressState = "NE"
			e.Address.AddressZip = "68122"
			e.InstitutionName = "Test Institution 1"
			e.InstitutionPhone = "1aswer"

			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsNew Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)
			End If

			e.InstitutionPhone = "4024903928"
			Log("test undo")
			For x As Integer = 1 To 100
				'wait
			Next x
			e.Note.NoteText = "Test Note to undo"
			e.Undo()

			If e.Note.NoteText = "Test Note to undo" Then
				bSuccess = False
				Log("Undo failed")
			Else
				e.Note.NoteText = "Test Note"
			End If
			e.InstitutionType = InstitutionType.Bank
			e.RoutingNumber = "211274450"
			e.ContactEmail = "rbibber@gmail.com"
			If Not e.IsValid Then
				Log("Invaild data: " & e.ValidationErrors)
				bSuccess = False
			End If
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If e.ID > 0 Then
				Log("Save successful")
				intInstitutionID = e.ID
			Else
				Log("Save failed")
				bSuccess = False
			End If

			If e.Address.ID = 0 Then
				Log("Address save failed")
				bSuccess = False
			End If

			If e.Note.ID = 0 Then
				Log("Note save failed")
				bSuccess = False
			End If

			e = Nothing

			Log("retrieve saved Institution")
			e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.Institution, intInstitutionID, _token)
			If e IsNot Nothing AndAlso e.ID = intInstitutionID Then
				Log("Institution retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If
			Log("edit data")
			e.InstitutionURL = "TestInvalidURL"
			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsDirty Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)
			End If

			e.InstitutionURL = "http://www.yahoo.com"

			Log("Attempt to save with valid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)
			If e.IsDirty Then
				Log("Unable to save: ")
				Log(e.ValidationErrors)
				bSuccess = False
			Else
				Log("Save successful")
			End If

			e = Nothing

			re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.Institution, intInstitutionID, _token)
			If re IsNot Nothing AndAlso re.ID = intInstitutionID Then
				Log("Readonly Institution retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If

			re = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestInstitution: " & ex.Message)
		Finally
			If intInstitutionID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the Institution")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.Institution, intInstitutionID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("Institution deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting Institution: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function


	Private Function TestInstitutions() As Boolean
		Dim es As IInstitutions
		Dim e As IInstitution
		Dim bSuccess As Boolean = True
		Dim intEmpID As Integer
		Dim res As IReadOnlyInstitutions
		Dim re As IReadOnlyInstitution

		Try
			Log("Start Institutions test:")
			'test create list 
			Log("Create new empty Institutions list")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.Institutions, _token)

			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.Institution, _token)

			e.InstitutionName = "Test Institution 2"
			e.InstitutionURL = "http://www.OthalaSolutions.com"
			e.Note.NoteText = "TEst Note2"
			e.Address.AddressStreet1 = "Test st"
			e.Address.AddressCity = "TestCity"
			e.Address.AddressState = "NE"
			e.Address.AddressZip = "12345"
			e.InstitutionPhone = "2078720655"
			e.InstitutionType = InstitutionType.Bank
			Log("Add new unsaved Institution")
			es.AddItem(e)
			Log("Add existing Institution")
			If e.IsValid Then


				es.AddItem(ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.Institution, 1000, _token))


				e = Nothing
				Log("Save list")
				es = ObjectFactory.SaveBusinessListObject(es, _token)

				Log("Check first item in list")
				If es.Item(0).ID = 0 Then
					Log("Failed: Institution not saved ")
					bSuccess = False
				ElseIf es.Item(0).ID > 1000 Then
					intEmpID = es.Item(0).ID


					Log("Sort list on ID")
					es.Sort(SortType.Ascending) '1000 should be 1st now
					If es.Item(0).ID > 1000 Then
						Log("Sort ascending Failed")
						bSuccess = False
					End If

					es.Sort(SortType.Descending)
					If es.Item(0).ID <> intEmpID Then
						Log("Sort descending Failed")
						bSuccess = False
					End If


					Log("Clear the list")
					es.ClearItems()

					es = Nothing

				Else
					Log("Failed: Incorrect Institution in position 0")
					bSuccess = False
				End If
			Else

				Log(e.ValidationErrors)
				bSuccess = False
			End If

			es = Nothing

			Log("Load new Institutions list from DB")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.Institutions, _token)

			es = ObjectFactory.LoadBusinessListObject(es, _token)

			If es.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.Institution, 1000, _token)

				If Not es.Contains(e) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					es.Sort(SortType.Ascending)
					If es.IndexOf(e) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			e = Nothing
			es = Nothing


			Log("Load new ReadOnly Institutions list from DB")
			res = ObjectFactory.CreateNewReadOnlyBusinessListObject(ObjectFactory.BusinessListObjectType.Institutions, _token)

			res = ObjectFactory.LoadReadOnlyBusinessListObject(res, _token)

			If res.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.Institution, 1000, _token)

				If Not res.Contains(re) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					res.Sort(SortType.Ascending)
					If res.IndexOf(re) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			re = Nothing
			res = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestInstitutions: " & ex.Message)
		Finally
			If intEmpID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the created Institution")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.Institution, intEmpID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("Institution deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting Institution: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function

	Private Function TestSubscriber() As Boolean
		Dim e As ISubscriber
		Dim intSubscriberID As Integer
		Dim bSuccess As Boolean = True
		Dim re As IReadOnlySubscriber
		Try


			Log("Start Subscriber test:")

			Log("Create new Subscriber")
			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.Subscriber, _token)

			e.Address.AddressStreet1 = "Test street1"
			e.Address.AddressCity = "Omaha"
			e.Address.AddressState = "NE"
			e.Address.AddressZip = "68122"
			e.FirstName = "Test"
			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsNew Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)
			End If
			e.LastName = "Tester1"
			e.SubscriptionLevel = SubscriptionLevels.Basic

			Log("test undo")
			For x As Integer = 1 To 100
				'wait
			Next x
			e.Address.AddressStreet1 = "Test street2"
			e.Undo()

			If e.Address.AddressStreet1 = "Test street2" Then
				bSuccess = False
				Log("Undo failed")
			Else
				e.Address.AddressStreet1 = "Test street1"
			End If
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If e.ID > 0 Then
				Log("Save successful")
				intSubscriberID = e.ID
			Else
				Log("Save failed")
				bSuccess = False
			End If

			If e.Address.ID = 0 Then
				Log("Address save failed")
				bSuccess = False
			End If



			e = Nothing

			Log("retrieve saved Subscriber")
			e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.Subscriber, intSubscriberID, _token)
			If e IsNot Nothing AndAlso e.ID = intSubscriberID Then
				Log("Subscriber retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If
			Log("edit data")
			e.LastName = ""
			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsDirty Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)

			End If


			e.LastName = "Tester1"

			Log("Attempt to save with valid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)
			If e.IsDirty Then
				Log("Unable to save: ")
				Log(e.ValidationErrors)
				bSuccess = False
			Else
				Log("Save successful")
			End If

			e = Nothing

			re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.Subscriber, intSubscriberID, _token)
			If re IsNot Nothing AndAlso re.ID = intSubscriberID Then
				Log("Readonly Subscriber retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If

			re = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestSubscriber: " & ex.Message)
		Finally
			If intSubscriberID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the Subscriber")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.Subscriber, intSubscriberID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("Subscriber deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting Subscriber: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function

	Private Function TestSubscriberOption() As Boolean
		Dim e As ISubscriberOption
		Dim intSubscriberOptionID As Integer
		Dim bSuccess As Boolean = True
		Dim re As IReadOnlySubscriberOption
		Try


			Log("Start SubscriberOption test:")

			Log("Create new SubscriberOption")
			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.SubscriberOption, _token)


			e.OptionName = "Test"
			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsNew Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)
			End If

			Log("test undo")
			For x As Integer = 1 To 100
				'wait
			Next x
			e.OptionSetting = 100

			e.Undo()

			If e.OptionSetting = 100 Then
				bSuccess = False
				Log("Undo failed")
			Else
				e.OptionSetting = 1
			End If
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If e.ID > 0 Then
				Log("Save successful")
				intSubscriberOptionID = e.ID
			Else
				Log("Save failed")
				bSuccess = False
			End If




			e = Nothing

			Log("retrieve saved SubscriberOption")
			e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.SubscriberOption, intSubscriberOptionID, _token)
			If e IsNot Nothing AndAlso e.ID = intSubscriberOptionID Then
				Log("SubscriberOption retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If
			Log("edit data")
			e.OptionName = ""
			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsDirty Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)

			End If


			e.OptionName = "Test Option"

			Log("Attempt to save with valid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)
			If e.IsDirty Then
				Log("Unable to save: ")
				Log(e.ValidationErrors)
				bSuccess = False
			Else
				Log("Save successful")
			End If

			e = Nothing

			re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.SubscriberOption, intSubscriberOptionID, _token)
			If re IsNot Nothing AndAlso re.ID = intSubscriberOptionID Then
				Log("Readonly SubscriberOption retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If

			re = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestSubscriberOption: " & ex.Message)
		Finally
			If intSubscriberOptionID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the SubscriberOption")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.SubscriberOption, intSubscriberOptionID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("SubscriberOption deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting SubscriberOption: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function

	Private Function TestSubscriberOptions() As Boolean
		Dim es As ISubscriberOptions
		Dim e As ISubscriberOption
		Dim bSuccess As Boolean = True
		Dim intEmpID As Integer
		Dim res As IReadOnlySubscriberOptions
		Dim re As IReadOnlySubscriberOption

		Try
			Log("Start SubscriberOptions test:")
			'test create list 
			Log("Create new empty SubscriberOptions list")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.SubscriberOptions, _token)

			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.SubscriberOption, _token)

			e.OptionName = "TempOption1"
			e.OptionSetting = 100
			Log("Add new unsaved SubscriberOption")
			es.AddItem(e)
			Log("Add existing SubscriberOption")
			If e.IsValid Then


				es.AddItem(ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.SubscriberOption, 106, _token))


				e = Nothing
				Log("Save list")
				es = ObjectFactory.SaveBusinessListObject(es, _token)

				Log("Check first item in list")
				If es.Item(0).ID = 0 Then
					Log("Failed: SubscriberOption not saved ")
					bSuccess = False
				ElseIf es.Item(0).ID > 106 Then
					intEmpID = es.Item(0).ID


					Log("Sort list on ID")
					es.Sort(SortType.Ascending) '106 should be 1st now
					If es.Item(0).ID > 106 Then
						Log("Sort ascending Failed")
						bSuccess = False
					End If

					es.Sort(SortType.Descending)
					If es.Item(0).ID <> intEmpID Then
						Log("Sort descending Failed")
						bSuccess = False
					End If


					Log("Clear the list")
					es.ClearItems()

					es = Nothing

				Else
					Log("Failed: Incorrect SubscriberOption in position 0")
					bSuccess = False
				End If
			Else

				Log(e.ValidationErrors)
				bSuccess = False
			End If

			es = Nothing

			Log("Load new SubscriberOptions list from DB")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.SubscriberOptions, _token)

			es = ObjectFactory.LoadBusinessListObject(es, _token)

			If es.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.SubscriberOption, 106, _token)

				If Not es.Contains(e) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					es.Sort(SortType.Ascending)
					If es.IndexOf(e) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			e = Nothing
			es = Nothing


			Log("Load new ReadOnly SubscriberOptions list from DB")
			res = ObjectFactory.CreateNewReadOnlyBusinessListObject(ObjectFactory.BusinessListObjectType.SubscriberOptions, _token)

			res = ObjectFactory.LoadReadOnlyBusinessListObject(res, _token)

			If res.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.SubscriberOption, 106, _token)

				If Not res.Contains(re) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					res.Sort(SortType.Ascending)
					If res.IndexOf(re) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			re = Nothing
			res = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestSubscriberOptions: " & ex.Message)
		Finally
			If intEmpID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the created SubscriberOption")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.SubscriberOption, intEmpID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("SubscriberOption deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting SubscriberOption: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function

	Private Function TestUserAccountOption() As Boolean
		Dim e As IUserAccountOption
		Dim intUserAccountOptionID As Integer
		Dim bSuccess As Boolean = True
		Dim re As IReadOnlyUserAccountOption
		Try


			Log("Start UserAccountOption test:")

			Log("Create new UserAccountOption")
			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.UserAccountOption, _token)


			e.OptionName = "Test"
			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsNew Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)
			End If
			e.UserAccountID = 1000
			Log("test undo")
			For x As Integer = 1 To 100
				'wait
			Next x
			e.OptionSetting = 100

			e.Undo()

			If e.OptionSetting = 100 Then
				bSuccess = False
				Log("Undo failed")
			Else
				e.OptionSetting = 1
			End If
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If e.ID > 0 Then
				Log("Save successful")
				intUserAccountOptionID = e.ID
			Else
				Log("Save failed")
				bSuccess = False
			End If




			e = Nothing

			Log("retrieve saved UserAccountOption")
			e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.UserAccountOption, intUserAccountOptionID, _token)
			If e IsNot Nothing AndAlso e.ID = intUserAccountOptionID Then
				Log("UserAccountOption retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If
			Log("edit data")
			e.OptionName = ""
			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsDirty Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)

			End If


			e.OptionName = "Test Option"

			Log("Attempt to save with valid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)
			If e.IsDirty Then
				Log("Unable to save: ")
				Log(e.ValidationErrors)
				bSuccess = False
			Else
				Log("Save successful")
			End If

			e = Nothing

			re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.UserAccountOption, intUserAccountOptionID, _token)
			If re IsNot Nothing AndAlso re.ID = intUserAccountOptionID Then
				Log("Readonly UserAccountOption retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If

			re = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestUserAccountOption: " & ex.Message)
		Finally
			If intUserAccountOptionID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the UserAccountOption")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.UserAccountOption, intUserAccountOptionID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("UserAccountOption deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting UserAccountOption: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function

	Private Function TestUserAccountOptions() As Boolean
		Dim es As IUserAccountOptions
		Dim e As IUserAccountOption
		Dim bSuccess As Boolean = True
		Dim intEmpID As Integer
		Dim res As IReadOnlyUserAccountOptions
		Dim re As IReadOnlyUserAccountOption

		Try
			Log("Start UserAccountOptions test:")
			'test create list 
			Log("Create new empty UserAccountOptions list")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.UserAccountOptions, _token)
			es.SetUserAccountID(101)
			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.UserAccountOption, _token)
			e.UserAccountID = es.UserAccountID
			e.OptionName = "TempOption1"
			e.OptionSetting = 100
			Log("Add new unsaved UserAccountOption")
			es.AddItem(e)
			Log("Add existing UserAccountOption")
			If e.IsValid Then


				es.AddItem(ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.UserAccountOption, 102, _token))


				e = Nothing
				Log("Save list")
				es = ObjectFactory.SaveBusinessListObject(es, _token)

				Log("Check first item in list")
				If es.Item(0).ID = 0 Then
					Log("Failed: UserAccountOption not saved ")
					bSuccess = False
				ElseIf es.Item(0).ID > 102 Then
					intEmpID = es.Item(0).ID


					Log("Sort list on ID")
					es.Sort(SortType.Ascending) '106 should be 1st now
					If es.Item(0).ID > 102 Then
						Log("Sort ascending Failed")
						bSuccess = False
					End If

					es.Sort(SortType.Descending)
					If es.Item(0).ID <> intEmpID Then
						Log("Sort descending Failed")
						bSuccess = False
					End If


					Log("Clear the list")
					es.ClearItems()

					es = Nothing

				Else
					Log("Failed: Incorrect UserAccountOption in position 0")
					bSuccess = False
				End If
			Else

				Log(e.ValidationErrors)
				bSuccess = False
			End If

			es = Nothing

			Log("Load new UserAccountOptions list from DB")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.UserAccountOptions, _token)
			es.SetUserAccountID(101)
			es = ObjectFactory.LoadBusinessListObject(es, _token)

			If es.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.UserAccountOption, 102, _token)

				If Not es.Contains(e) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					es.Sort(SortType.Ascending)
					If es.IndexOf(e) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			e = Nothing
			es = Nothing


			Log("Load new ReadOnly UserAccountOptions list from DB")
			res = ObjectFactory.CreateNewReadOnlyBusinessListObject(ObjectFactory.BusinessListObjectType.UserAccountOptions, _token)
			res.SetUserAccountID(101)
			res = ObjectFactory.LoadReadOnlyBusinessListObject(res, _token)

			If res.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.UserAccountOption, 102, _token)

				If Not res.Contains(re) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					res.Sort(SortType.Ascending)
					If res.IndexOf(re) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			re = Nothing
			res = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestUserAccountOptions: " & ex.Message)
		Finally
			If intEmpID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the created UserAccountOption")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.UserAccountOption, intEmpID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("UserAccountOption deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting UserAccountOption: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function

	Private Function TestPayrollSchedule() As Boolean
		Dim p As IPayrollSchedule
		Dim intPayrollScheduleID As Integer
		Dim bSuccess As Boolean = True
		Dim rp As IReadOnlyPayrollSchedule
		Try
			Log("Start PayrollSchedule test:")
			Log("Create new PayrollSchedule")
			p = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.PayrollSchedule, _token)


			p.PayrollScheduleDesc = "New Test Schedule"

			p.EmployerID = 119
			p.PayrollBaseDate = "09/05/2015"
			Log("Attempt to save with invalid data")
			p = ObjectFactory.SaveBusinessObject(p, _token)

			If Not p.IsNew Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(p.ValidationErrors)
			End If
			p.PayrollBaseDate = "09/05/2014"

			Log("test undo")
			For x As Integer = 1 To 100
				'wait
			Next x
			p.PayrollScheduleDesc = "Undo test"

			p.Undo()

			If p.PayrollScheduleDesc = "Undo test" Then
				bSuccess = False
				Log("Undo failed")
			Else
				p.PayrollScheduleDesc = "New Test Schedule"
				p.ScheduleTypeID = ScheduleType.SemiMonthly
			End If
			p = ObjectFactory.SaveBusinessObject(p, _token)

			If p.ID > 0 Then
				Log("Save successful")
				intPayrollScheduleID = p.ID
			Else
				Log("Save failed")
				Log(p.ValidationErrors)
				bSuccess = False
			End If




			p = Nothing

			Log("retrieve saved PayrollSchedule")
			p = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.PayrollSchedule, intPayrollScheduleID, _token)
			If p IsNot Nothing AndAlso p.ID = intPayrollScheduleID Then
				Log("PayrollSchedule retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If
			Log("edit data")
			p.PayrollBaseDate = "09/05/2020"


			Log("Attempt to save with invalid data")
			p = ObjectFactory.SaveBusinessObject(p, _token)

			If Not p.IsDirty Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(p.ValidationErrors)

			End If


			p.PayrollBaseDate = "09/05/2014"

			Log("Attempt to save with valid data")
			p = ObjectFactory.SaveBusinessObject(p, _token)
			If p.IsDirty Then
				Log("Unable to save: ")
				Log(p.ValidationErrors)
				bSuccess = False
			Else
				Log("Save successful")
			End If

			p = Nothing

			rp = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.PayrollSchedule, intPayrollScheduleID, _token)
			If rp IsNot Nothing AndAlso rp.ID = intPayrollScheduleID Then
				Log("Readonly PayrollSchedule retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If

			rp = Nothing



		Catch ex As Exception
			bSuccess = False
			Log("Error in TestPayrollSchedule: " & ex.Message)
		Finally
			If intPayrollScheduleID > 0 Then
				Try
					'delete an existing PayrollSchedule
					Log("Delete the PayrollSchedule")
					p = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.PayrollSchedule, intPayrollScheduleID, _token)

					p.Delete()

					p = ObjectFactory.SaveBusinessObject(p, _token)

					p = Nothing
					Log("PayrollSchedule deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting PayrollSchedule: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function

	Private Function TestPayrollSchedules() As Boolean
		Dim es As IPayrollSchedules
		Dim e As IPayrollSchedule
		Dim bSuccess As Boolean = True
		Dim intEmpID As Integer
		Dim res As IReadOnlyPayrollSchedules
		Dim re As IReadOnlyPayrollSchedule

		Try
			Log("Start PayrollSchedules test:")
			'test create list 
			Log("Create new empty PayrollSchedules list")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.PayrollSchedules, _token)
			es.SetEmployerID(119)
			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.PayrollSchedule, _token)
			e.EmployerID = es.EmployerID

			e.PayrollScheduleDesc = "Test2"
			e.PayrollBaseDate = "09/05/2014"
			e.ScheduleTypeID = ScheduleType.Quarterly

			Log("Add new unsaved PayrollSchedule")
			es.AddItem(e)
			Log("Add existing PayrollSchedule")
			If e.IsValid Then


				es.AddItem(ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.PayrollSchedule, 101, _token))


				e = Nothing
				Log("Save list")
				es = ObjectFactory.SaveBusinessListObject(es, _token)

				Log("Check first item in list")
				If es.Item(0).ID = 0 Then
					Log("Failed: PayrollSchedule not saved ")
					bSuccess = False
				ElseIf es.Item(0).ID > 101 Then
					intEmpID = es.Item(0).ID


					Log("Sort list on ID")
					es.Sort(SortType.Ascending) '106 should be 1st now
					If es.Item(0).ID > 101 Then
						Log("Sort ascending Failed")
						bSuccess = False
					End If

					es.Sort(SortType.Descending)
					If es.Item(0).ID <> intEmpID Then
						Log("Sort descending Failed")
						bSuccess = False
					End If


					Log("Clear the list")
					es.ClearItems()

					es = Nothing

				Else
					Log("Failed: Incorrect PayrollSchedule in position 0")
					bSuccess = False
				End If
			Else

				Log(e.ValidationErrors)
				bSuccess = False
			End If

			es = Nothing

			Log("Load new PayrollSchedules list from DB")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.PayrollSchedules, _token)
			es.SetEmployerID(119)
			es = ObjectFactory.LoadBusinessListObject(es, _token)

			If es.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.PayrollSchedule, 100, _token)

				If Not es.Contains(e) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					es.Sort(SortType.Ascending)
					If es.IndexOf(e) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			e = Nothing
			es = Nothing


			Log("Load new ReadOnly PayrollSchedules list from DB")
			res = ObjectFactory.CreateNewReadOnlyBusinessListObject(ObjectFactory.BusinessListObjectType.PayrollSchedules, _token)
			res.SetEmployerID(119)
			res = ObjectFactory.LoadReadOnlyBusinessListObject(res, _token)

			If res.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.PayrollSchedule, 100, _token)

				If Not res.Contains(re) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					res.Sort(SortType.Ascending)
					If res.IndexOf(re) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			re = Nothing
			res = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestPayrollSchedules: " & ex.Message)
		Finally
			If intEmpID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the created PayrollSchedule")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.PayrollSchedule, intEmpID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("PayrollSchedule deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting PayrollSchedule: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function

	Private Function TestSubscriberAsset() As Boolean
		Dim p As ISubscriberAsset
		Dim intSubscriberAssetID As Integer
		Dim bSuccess As Boolean = True
		Dim rp As IReadOnlySubscriberAsset
		Try
			Log("Start SubscriberAsset test:")
			Log("Create new SubscriberAsset")
			p = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.SubscriberAsset, _token)


			p.AssetValue = 1000
			Log("Attempt to save with invalid data")
			p = ObjectFactory.SaveBusinessObject(p, _token)

			If Not p.IsNew Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(p.ValidationErrors)
			End If


			Log("test undo")
			For x As Integer = 1 To 100
				'wait
			Next x
			p.AssetName = "undoTestAsset1"

			p.Undo()

			If p.AssetName = "undoTestAsset1" Then
				bSuccess = False
				Log("Undo failed")
			Else
				p.AssetName = "TestAsset1"
			End If
			p = ObjectFactory.SaveBusinessObject(p, _token)

			If p.ID > 0 Then
				Log("Save successful")
				intSubscriberAssetID = p.ID
			Else
				Log("Save failed")
				Log(p.ValidationErrors)
				bSuccess = False
			End If




			p = Nothing

			Log("retrieve saved SubscriberAsset")
			p = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.SubscriberAsset, intSubscriberAssetID, _token)
			If p IsNot Nothing AndAlso p.ID = intSubscriberAssetID Then
				Log("SubscriberAsset retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If
			Log("edit data")
			p.AssetName = ""
			Log("Attempt to save with invalid data")
			p = ObjectFactory.SaveBusinessObject(p, _token)

			If Not p.IsDirty Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(p.ValidationErrors)

			End If


			p.AssetName = "undoTestAsset1"

			Log("Attempt to save with valid data")
			p = ObjectFactory.SaveBusinessObject(p, _token)
			If p.IsDirty Then
				Log("Unable to save: ")
				Log(p.ValidationErrors)
				bSuccess = False
			Else
				Log("Save successful")
			End If

			p = Nothing

			rp = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.SubscriberAsset, intSubscriberAssetID, _token)
			If rp IsNot Nothing AndAlso rp.ID = intSubscriberAssetID Then
				Log("Readonly SubscriberAsset retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If

			rp = Nothing



		Catch ex As Exception
			bSuccess = False
			Log("Error in TestSubscriberAsset: " & ex.Message)
		Finally
			If intSubscriberAssetID > 0 Then
				Try
					'delete an existing SubscriberAsset
					Log("Delete the SubscriberAsset")
					p = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.SubscriberAsset, intSubscriberAssetID, _token)

					p.Delete()

					p = ObjectFactory.SaveBusinessObject(p, _token)

					p = Nothing
					Log("SubscriberAsset deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting SubscriberAsset: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function

	Private Function TestSubscriberAssets() As Boolean
		Dim es As ISubscriberAssets
		Dim e As ISubscriberAsset
		Dim bSuccess As Boolean = True
		Dim intAssetID As Integer
		Dim res As IReadOnlySubscriberAssets
		Dim re As IReadOnlySubscriberAsset

		Try
			Log("Start SubscriberAssets test:")
			'test create list 
			Log("Create new empty SubscriberAssets list")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.SubscriberAssets, _token)

			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.SubscriberAsset, _token)

			e.AssetName = "TestAsset2"
			e.AssetValue = 100


			Log("Add new unsaved SubscriberAsset")
			es.AddItem(e)
			Log("Add existing SubscriberAsset")
			If e.IsValid Then


				es.AddItem(ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.SubscriberAsset, 100, _token))

				If es.TotalAssets < 1100 Then
					Log("TotalAssets is wrong")
					bSuccess = False
				End If

				e = Nothing
				Log("Save list")
				es = ObjectFactory.SaveBusinessListObject(es, _token)


				If es.TotalAssets < 1100 Then
					Log("TotalAssets is wrong")
					bSuccess = False
				End If

				Log("Check first item in list")
				If es.Item(0).ID = 0 Then
					Log("Failed: SubscriberAsset not saved ")
					bSuccess = False
				ElseIf es.Item(0).ID > 100 Then
					intAssetID = es.Item(0).ID


					Log("Sort list on ID")
					es.Sort(SortType.Ascending) '106 should be 1st now
					If es.Item(0).ID > 100 Then
						Log("Sort ascending Failed")
						bSuccess = False
					End If

					es.Sort(SortType.Descending)
					If es.Item(0).ID <> intAssetID Then
						Log("Sort descending Failed")
						bSuccess = False
					End If


					Log("Clear the list")
					es.ClearItems()

					es = Nothing

				Else
					Log("Failed: Incorrect SubscriberAsset in position 0")
					bSuccess = False
				End If
			Else

				Log(e.ValidationErrors)
				bSuccess = False
			End If

			es = Nothing

			Log("Load new SubscriberAssets list from DB")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.SubscriberAssets, _token)

			es = ObjectFactory.LoadBusinessListObject(es, _token)

			If es.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.SubscriberAsset, 100, _token)

				If Not es.Contains(e) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					es.Sort(SortType.Ascending)
					If es.IndexOf(e) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			e = Nothing
			es = Nothing


			Log("Load new ReadOnly SubscriberAssets list from DB")
			res = ObjectFactory.CreateNewReadOnlyBusinessListObject(ObjectFactory.BusinessListObjectType.SubscriberAssets, _token)

			res = ObjectFactory.LoadReadOnlyBusinessListObject(res, _token)

			If res.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.SubscriberAsset, 100, _token)

				If Not res.Contains(re) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					res.Sort(SortType.Ascending)
					If res.IndexOf(re) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			re = Nothing
			res = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestSubscriberAssets: " & ex.Message)
		Finally
			If intAssetID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the created SubscriberAsset")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.SubscriberAsset, intAssetID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("SubscriberAsset deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting SubscriberAsset: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function

	Private Function TestPayrollCalendarRecord() As Boolean
		Dim p As IPayrollCalendarRecord
		Dim intPayrollCalendarID As Integer
		Dim bSuccess As Boolean = True
		Dim rp As IReadOnlyPayrollCalendarRecord
		Try
			Log("Start PayrollCalendarRecord test:")
			Log("Create new PayrollCalendarRecord")
			p = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.PayrollCalendarRecord, _token)

			p.PayrollScheduleID = 101
			Log("Attempt to save with invalid data")
			p = ObjectFactory.SaveBusinessObject(p, _token)

			If Not p.IsNew Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(p.ValidationErrors)
			End If
			p.PayrollPeriodStart = "08/16/2015"
			p.PayrollPeriodEnd = "08/30/2015"
			Log("test undo")
			For x As Integer = 1 To 100
				'wait
			Next x
			p.PayrollDate = "09/05/2015"

			p.Undo()

			If p.PayrollDate = "09/05/2015" Then
				bSuccess = False
				Log("Undo failed")
			Else
				p.PayrollDate = "09/05/2015"
			End If
			p = ObjectFactory.SaveBusinessObject(p, _token)

			If p.ID > 0 Then
				Log("Save successful")
				intPayrollCalendarID = p.ID
			Else
				Log("Save failed")
				Log(p.ValidationErrors)
				bSuccess = False
			End If




			p = Nothing

			Log("retrieve saved PayrollCalendarRecord")
			p = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.PayrollCalendarRecord, intPayrollCalendarID, _token)
			If p IsNot Nothing AndAlso p.ID = intPayrollCalendarID Then
				Log("PayrollCalendarRecord retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If
			Log("edit data")
			p.PayrollDate = Date.MinValue
			Log("Attempt to save with invalid data")
			p = ObjectFactory.SaveBusinessObject(p, _token)

			If Not p.IsDirty Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(p.ValidationErrors)

			End If


			p.PayrollDate = "09/05/2015"

			Log("Attempt to save with valid data")
			p = ObjectFactory.SaveBusinessObject(p, _token)
			If p.IsDirty Then
				Log("Unable to save: ")
				Log(p.ValidationErrors)
				bSuccess = False
			Else
				Log("Save successful")
			End If

			p = Nothing

			rp = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.PayrollCalendarRecord, intPayrollCalendarID, _token)
			If rp IsNot Nothing AndAlso rp.ID = intPayrollCalendarID Then
				Log("Readonly PayrollCalendarRecord retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If

			rp = Nothing



		Catch ex As Exception
			bSuccess = False
			Log("Error in TestPayrollCalendarRecord: " & ex.Message)
		Finally
			If intPayrollCalendarID > 0 Then
				Try
					'delete an existing PayrollCalendarRecord
					Log("Delete the PayrollCalendarRecord")
					p = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.PayrollCalendarRecord, intPayrollCalendarID, _token)

					p.Delete()

					p = ObjectFactory.SaveBusinessObject(p, _token)

					p = Nothing
					Log("PayrollCalendarRecord deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting PayrollCalendarRecord: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function

	Private Function TestPayrollCalendar() As Boolean
		Dim es As IPayrollCalendar
		Dim e As IPayrollCalendarRecord
		Dim bSuccess As Boolean = True
		Dim intAssetID As Integer
		Dim res As IReadOnlyPayrollCalendar
		Dim re As IReadOnlyPayrollCalendarRecord

		Try
			Log("Start PayrollCalendar test:")
			'test create list 
			Log("Create new empty PayrollCalendar list")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.PayrollCalendar, _token)
			es.SetPayrollScheduleID(100)
			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.PayrollCalendarRecord, _token)
			e.PayrollScheduleID = es.PayrollScheduleID
			e.PayrollDate = "09/05/2014"

			e.PayrollPeriodStart = "08/16/2015"
			e.PayrollPeriodEnd = "08/30/2015"

			Log("Add new unsaved PayrollCalendarRecord")
			es.AddItem(e)
			Log("Add existing PayrollCalendarRecord")
			If e.IsValid Then


				es.AddItem(ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.PayrollCalendarRecord, 100, _token))



				e = Nothing
				Log("Save list")
				es = ObjectFactory.SaveBusinessListObject(es, _token)



				Log("Check first item in list")
				If es.Item(0).ID = 0 Then
					Log("Failed: PayrollCalendarRecord not saved ")
					bSuccess = False
				ElseIf es.Item(0).ID > 100 Then
					intAssetID = es.Item(0).ID


					Log("Sort list on ID")
					es.Sort(SortType.Ascending) '106 should be 1st now
					If es.Item(0).ID > 100 Then
						Log("Sort ascending Failed")
						bSuccess = False
					End If

					es.Sort(SortType.Descending)
					If es.Item(0).ID <> intAssetID Then
						Log("Sort descending Failed")
						bSuccess = False
					End If


					Log("Clear the list")
					es.ClearItems()

					es = Nothing

				Else
					Log("Failed: Incorrect PayrollCalendarRecord in position 0")
					bSuccess = False
				End If
			Else

				Log(e.ValidationErrors)
				bSuccess = False
			End If

			es = Nothing

			Log("Load new PayrollCalendar list from DB")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.PayrollCalendar, _token)
			es.SetPayrollScheduleID(100)
			es = ObjectFactory.LoadBusinessListObject(es, _token)

			If es.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Sort By Date")
				es.SortByPayrollDate(SortType.Descending)
				If CType(es.Item(0), IPayrollCalendarRecord).PayrollDate < CType(es.Item(es.Count - 1), IPayrollCalendarRecord).PayrollDate Then
					Log("Sort By Date Failed")
					bSuccess = False
				End If
				es.SortByPayrollDate(SortType.Ascending)
				Log("Test Contains")
				e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.PayrollCalendarRecord, 100, _token)

				If Not es.Contains(e) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					es.Sort(SortType.Ascending)
					If es.IndexOf(e) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			e = Nothing
			es = Nothing


			Log("Load new ReadOnly PayrollCalendar list from DB")
			res = ObjectFactory.CreateNewReadOnlyBusinessListObject(ObjectFactory.BusinessListObjectType.PayrollCalendar, _token)
			res.SetPayrollScheduleID(100)
			res = ObjectFactory.LoadReadOnlyBusinessListObject(res, _token)

			If res.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Sort By Date")
				res.SortByPayrollDate(SortType.Descending)
				If CType(res.Item(0), IReadOnlyPayrollCalendarRecord).PayrollDate < CType(res.Item(res.Count - 1), IReadOnlyPayrollCalendarRecord).PayrollDate Then
					Log("Sort By Date Failed")
					bSuccess = False
				End If
				res.SortByPayrollDate(SortType.Ascending)

				Log("Test Contains")
				re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.PayrollCalendarRecord, 100, _token)

				If Not res.Contains(re) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					res.Sort(SortType.Ascending)
					If res.IndexOf(re) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			re = Nothing
			res = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestPayrollCalendar: " & ex.Message)
		Finally
			If intAssetID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the created PayrollCalendarRecord")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.PayrollCalendarRecord, intAssetID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("PayrollCalendarRecord deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting PayrollCalendarRecord: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function

	Private Function TestBudgetCategory() As Boolean
		Dim e As IBudgetCategory
		Dim intBudgetCategoryID As Integer
		Dim bSuccess As Boolean = True
		Dim re As IReadOnlyBudgetCategory
		Try


			Log("Start BudgetCategory test:")

			Log("Create new BudgetCategory")
			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.BudgetCategory, _token)


			e.BudgetCategoryDesc = ""


			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsNew Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)
			End If

			Log("test undo")
			For x As Integer = 1 To 100
				'wait
			Next x
			e.BudgetCategoryDesc = "Undo Category"
			e.Undo()

			If e.BudgetCategoryDesc = "Undo Category" Then
				bSuccess = False
				Log("Undo failed")
			Else
				e.BudgetCategoryDesc = "Test Category"
			End If

			e = ObjectFactory.SaveBusinessObject(e, _token)

			If e.ID > 0 Then
				Log("Save successful")
				intBudgetCategoryID = e.ID
			Else
				Log("Save failed")
				bSuccess = False
			End If



			e = Nothing

			Log("retrieve saved BudgetCategory")
			e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.BudgetCategory, intBudgetCategoryID, _token)
			If e IsNot Nothing AndAlso e.ID = intBudgetCategoryID Then
				Log("BudgetCategory retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If
			Log("edit data")
			e.BudgetCategoryDesc = ""
			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsDirty Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)
			End If

			e.BudgetCategoryDesc = "Test Category"

			Log("Attempt to save with valid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)
			If e.IsDirty Then
				Log("Unable to save: ")
				Log(e.ValidationErrors)
				bSuccess = False
			Else
				Log("Save successful")
			End If

			e = Nothing

			re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.BudgetCategory, intBudgetCategoryID, _token)
			If re IsNot Nothing AndAlso re.ID = intBudgetCategoryID Then
				Log("Readonly BudgetCategory retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If

			re = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestBudgetCategory: " & ex.Message)
		Finally
			If intBudgetCategoryID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the BudgetCategory")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.BudgetCategory, intBudgetCategoryID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("BudgetCategory deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting BudgetCategory: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function


	Private Function TestBudgetCategories() As Boolean
		Dim es As IBudgetCategories
		Dim e As IBudgetCategory
		Dim bSuccess As Boolean = True
		Dim intEmpID As Integer
		Dim res As IReadOnlyBudgetCategories
		Dim re As IReadOnlyBudgetCategory

		Try
			Log("Start BudgetCategories test:")
			'test create list 
			Log("Create new empty BudgetCategories list")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.BudgetCategories, _token)

			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.BudgetCategory, _token)

			e.BudgetCategoryDesc = "Test Category2"

			Log("Add new unsaved BudgetCategory")
			es.AddItem(e)
			Log("Add existing BudgetCategory")
			If e.IsValid Then


				es.AddItem(ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.BudgetCategory, 100, _token))


				e = Nothing
				Log("Save list")
				es = ObjectFactory.SaveBusinessListObject(es, _token)

				Log("Check first item in list")
				If es.Item(0).ID = 0 Then
					Log("Failed: BudgetCategory not saved ")
					bSuccess = False
				ElseIf es.Item(0).ID > 100 Then
					intEmpID = es.Item(0).ID


					Log("Sort list on ID")
					es.Sort(SortType.Ascending) '100 should be 1st now
					If es.Item(0).ID > 100 Then
						Log("Sort ascending Failed")
						bSuccess = False
					End If

					es.Sort(SortType.Descending)
					If es.Item(0).ID <> intEmpID Then
						Log("Sort descending Failed")
						bSuccess = False
					End If


					Log("Clear the list")
					es.ClearItems()

					es = Nothing

				Else
					Log("Failed: Incorrect BudgetCategory in position 0")
					bSuccess = False
				End If
			Else

				Log(e.ValidationErrors)
				bSuccess = False
			End If

			es = Nothing

			Log("Load new BudgetCategories list from DB")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.BudgetCategories, _token)

			es = ObjectFactory.LoadBusinessListObject(es, _token)

			If es.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.BudgetCategory, 100, _token)

				If Not es.Contains(e) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					es.Sort(SortType.Ascending)
					If es.IndexOf(e) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			e = Nothing
			es = Nothing


			Log("Load new ReadOnly BudgetCategories list from DB")
			res = ObjectFactory.CreateNewReadOnlyBusinessListObject(ObjectFactory.BusinessListObjectType.BudgetCategories, _token)

			res = ObjectFactory.LoadReadOnlyBusinessListObject(res, _token)

			If res.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.BudgetCategory, 100, _token)

				If Not res.Contains(re) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					res.Sort(SortType.Ascending)
					If res.IndexOf(re) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			re = Nothing
			res = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestBudgetCategories: " & ex.Message)
		Finally
			If intEmpID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the created BudgetCategory")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.BudgetCategory, intEmpID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("BudgetCategory deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting BudgetCategory: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function

	Private Function TestBudget() As Boolean
		Dim e As IBudget
		Dim intBudgetID As Integer
		Dim bSuccess As Boolean = True
		Dim re As IReadOnlyBudget
		Try


			Log("Start Budget test:")

			Log("Create new Budget")
			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.Budget, _token)

			e.BudgetName = ""


			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsNew Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)
			End If

			Log("test undo")
			For x As Integer = 1 To 100
				'wait
			Next x
			e.BudgetName = "Undo Category"
			e.Undo()

			If e.BudgetName = "Undo Category" Then
				bSuccess = False
				Log("Undo failed")
			Else
				e.BudgetName = "Test Category"
			End If

			e = ObjectFactory.SaveBusinessObject(e, _token)

			If e.ID > 0 Then
				Log("Save successful")
				intBudgetID = e.ID
			Else
				Log("Save failed")
				bSuccess = False
			End If



			e = Nothing

			Log("retrieve saved Budget")
			e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.Budget, intBudgetID, _token)
			If e IsNot Nothing AndAlso e.ID = intBudgetID Then
				Log("Budget retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If
			Log("edit data")
			e.BudgetName = ""
			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsDirty Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)
			End If

			e.BudgetName = "Test Category"

			Log("Attempt to save with valid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)
			If e.IsDirty Then
				Log("Unable to save: ")
				Log(e.ValidationErrors)
				bSuccess = False
			Else
				Log("Save successful")
			End If

			e = Nothing

			re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.Budget, intBudgetID, _token)
			If re IsNot Nothing AndAlso re.ID = intBudgetID Then
				Log("Readonly Budget retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If

			re = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestBudget: " & ex.Message)
		Finally
			If intBudgetID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the Budget")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.Budget, intBudgetID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("Budget deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting Budget: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function


	Private Function TestBudgets() As Boolean
		Dim es As IBudgets
		Dim e As IBudget
		Dim bSuccess As Boolean = True
		Dim intEmpID As Integer
		Dim res As IReadOnlyBudgets
		Dim re As IReadOnlyBudget

		Try
			Log("Start Budgets test:")
			'test create list 
			Log("Create new empty Budgets list")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.Budgets, _token)

			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.Budget, _token)

			e.BudgetName = "Test Category2"

			Log("Add new unsaved Budget")
			es.AddItem(e)
			Log("Add existing Budget")
			If e.IsValid Then


				es.AddItem(ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.Budget, 100, _token))


				e = Nothing
				Log("Save list")
				es = ObjectFactory.SaveBusinessListObject(es, _token)

				Log("Check first item in list")
				If es.Item(0).ID = 0 Then
					Log("Failed: Budget not saved ")
					bSuccess = False
				ElseIf es.Item(0).ID > 100 Then
					intEmpID = es.Item(0).ID


					Log("Sort list on ID")
					es.Sort(SortType.Ascending) '100 should be 1st now
					If es.Item(0).ID > 100 Then
						Log("Sort ascending Failed")
						bSuccess = False
					End If

					es.Sort(SortType.Descending)
					If es.Item(0).ID <> intEmpID Then
						Log("Sort descending Failed")
						bSuccess = False
					End If


					Log("Clear the list")
					es.ClearItems()

					es = Nothing

				Else
					Log("Failed: Incorrect Budget in position 0")
					bSuccess = False
				End If
			Else

				Log(e.ValidationErrors)
				bSuccess = False
			End If

			es = Nothing

			Log("Load new Budgets list from DB")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.Budgets, _token)

			es = ObjectFactory.LoadBusinessListObject(es, _token)

			If es.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.Budget, 100, _token)

				If Not es.Contains(e) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					es.Sort(SortType.Ascending)
					If es.IndexOf(e) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			e = Nothing
			es = Nothing


			Log("Load new ReadOnly Budgets list from DB")
			res = ObjectFactory.CreateNewReadOnlyBusinessListObject(ObjectFactory.BusinessListObjectType.Budgets, _token)

			res = ObjectFactory.LoadReadOnlyBusinessListObject(res, _token)

			If res.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.Budget, 100, _token)

				If Not res.Contains(re) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					res.Sort(SortType.Ascending)
					If res.IndexOf(re) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			re = Nothing
			res = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestBudgets: " & ex.Message)
		Finally
			If intEmpID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the created Budget")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.Budget, intEmpID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("Budget deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting Budget: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function

	Private Function TestBudgetDetail() As Boolean
		Dim e As IBudgetDetail
		Dim intBudgetDetailID As Integer
		Dim bSuccess As Boolean = True
		Dim re As IReadOnlyBudgetDetail
		Try


			Log("Start BudgetDetail test:")

			Log("Create new BudgetDetail")
			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.BudgetDetail, _token)
			e.BudgetID = 100

			e.PayrollCalendarID = 126



			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsNew Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)
			End If

			Log("test undo")
			For x As Integer = 1 To 100
				'wait
			Next x
			e.BudgetCategoryID = 150
			e.Undo()

			If e.BudgetCategoryID = 150 Then
				bSuccess = False
				Log("Undo failed")
			Else
				e.BudgetCategoryID = 150
			End If

			e = ObjectFactory.SaveBusinessObject(e, _token)

			If e.ID > 0 Then
				Log("Save successful")
				intBudgetDetailID = e.ID
			Else
				Log("Save failed")
				bSuccess = False
			End If



			e = Nothing

			Log("retrieve saved BudgetDetail")
			e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.BudgetDetail, intBudgetDetailID, _token)
			If e IsNot Nothing AndAlso e.ID = intBudgetDetailID Then
				Log("BudgetDetail retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If
			Log("edit data")
			e.BudgetCategoryID = 0
			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsDirty Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)
			End If

			e.BudgetCategoryID = 150

			Log("Attempt to save with valid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)
			If e.IsDirty Then
				Log("Unable to save: ")
				Log(e.ValidationErrors)
				bSuccess = False
			Else
				Log("Save successful")
			End If

			e = Nothing

			re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.BudgetDetail, intBudgetDetailID, _token)
			If re IsNot Nothing AndAlso re.ID = intBudgetDetailID Then
				Log("Readonly BudgetDetail retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If

			re = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestBudgetDetail: " & ex.Message)
		Finally
			If intBudgetDetailID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the BudgetDetail")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.BudgetDetail, intBudgetDetailID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("BudgetDetail deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting BudgetDetail: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function


	Private Function TestBudgetDetails() As Boolean
		Dim es As IBudgetDetails
		Dim e As IBudgetDetail
		Dim bSuccess As Boolean = True
		Dim intEmpID As Integer
		Dim res As IReadOnlyBudgetDetails
		Dim re As IReadOnlyBudgetDetail

		Try
			Log("Start BudgetDetails test:")
			'test create list 
			Log("Create new empty BudgetDetails list")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.BudgetDetails, _token)
			es.SetBudgetID(100)
			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.BudgetDetail, _token)
			e.BudgetCategoryID = 150
			e.BudgetID = es.BudgetID
			e.BudgetedAmount = 50
			e.PayrollCalendarID = 126
			Log("Add new unsaved BudgetDetail")
			es.AddItem(e)
			Log("Add existing BudgetDetail")
			If e.IsValid Then


				es.AddItem(ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.BudgetDetail, 100, _token))


				e = Nothing
				Log("Save list")
				es = ObjectFactory.SaveBusinessListObject(es, _token)

				Log("Check first item in list")
				If es.Item(0).ID = 0 Then
					Log("Failed: BudgetDetail not saved ")
					bSuccess = False
				ElseIf es.Item(0).ID > 100 Then
					intEmpID = es.Item(0).ID


					Log("Sort list on ID")
					es.Sort(SortType.Ascending) '100 should be 1st now
					If es.Item(0).ID > 100 Then
						Log("Sort ascending Failed")
						bSuccess = False
					End If

					es.Sort(SortType.Descending)
					If es.Item(0).ID <> intEmpID Then
						Log("Sort descending Failed")
						bSuccess = False
					End If


					Log("Clear the list")
					es.ClearItems()

					es = Nothing

				Else
					Log("Failed: Incorrect BudgetDetail in position 0")
					bSuccess = False
				End If
			Else

				Log(e.ValidationErrors)
				bSuccess = False
			End If

			es = Nothing

			Log("Load new BudgetDetails list from DB")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.BudgetDetails, _token)
			es.SetBudgetID(100)
			es = ObjectFactory.LoadBusinessListObject(es, _token)

			If es.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.BudgetDetail, 100, _token)

				If Not es.Contains(e) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					es.Sort(SortType.Ascending)
					If es.IndexOf(e) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			e = Nothing
			es = Nothing


			Log("Load new ReadOnly BudgetDetails list from DB")
			res = ObjectFactory.CreateNewReadOnlyBusinessListObject(ObjectFactory.BusinessListObjectType.BudgetDetails, _token)
			res.SetBudgetID(100)
			res = ObjectFactory.LoadReadOnlyBusinessListObject(res, _token)

			If res.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.BudgetDetail, 100, _token)

				If Not res.Contains(re) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					res.Sort(SortType.Ascending)
					If res.IndexOf(re) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			re = Nothing
			res = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestBudgetDetails: " & ex.Message)
		Finally
			If intEmpID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the created BudgetDetail")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.BudgetDetail, intEmpID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("BudgetDetail deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting BudgetDetail: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function

	Private Function TestUserSecurityQuestion() As Boolean
		Dim e As IUserSecurityQuestion
		Dim intUserSecurityQuestionID As Integer
		Dim bSuccess As Boolean = True
		Dim re As IReadOnlyUserSecurityQuestion
		Try


			Log("Start UserSecurityQuestion test:")

			Log("Create new UserSecurityQuestion")
			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.UserSecurityQuestion, _token)
			e.UserAccountID = 101
			e.SecurityQuestionID = 100





			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsNew Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)
			End If

			Log("test undo")
			For x As Integer = 1 To 100
				'wait
			Next x
			e.Answer = "Undo Answer"
			e.Undo()

			If e.Answer = "Undo Answer" Then
				bSuccess = False
				Log("Undo failed")
			Else
				e.Answer = "Test Answer"
			End If

			e = ObjectFactory.SaveBusinessObject(e, _token)

			If e.ID > 0 Then
				Log("Save successful")
				intUserSecurityQuestionID = e.ID
			Else
				Log("Save failed")
				bSuccess = False
			End If



			e = Nothing

			Log("retrieve saved UserSecurityQuestion")
			e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.UserSecurityQuestion, intUserSecurityQuestionID, _token)
			If e IsNot Nothing AndAlso e.ID = intUserSecurityQuestionID Then
				Log("UserSecurityQuestion retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If
			Log("edit data")
			e.Answer = ""
			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsDirty Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)
			End If

			e.Answer = "Test Answer"

			Log("Attempt to save with valid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)
			If e.IsDirty Then
				Log("Unable to save: ")
				Log(e.ValidationErrors)
				bSuccess = False
			Else
				Log("Save successful")
			End If

			e = Nothing

			re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.UserSecurityQuestion, intUserSecurityQuestionID, _token)
			If re IsNot Nothing AndAlso re.ID = intUserSecurityQuestionID Then
				Log("Readonly UserSecurityQuestion retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If

			re = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestUserSecurityQuestion: " & ex.Message)
		Finally
			If intUserSecurityQuestionID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the UserSecurityQuestion")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.UserSecurityQuestion, intUserSecurityQuestionID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("UserSecurityQuestion deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting UserSecurityQuestion: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function


	Private Function TestUserSecurityQuestions() As Boolean
		Dim es As IUserSecurityQuestions
		Dim e As IUserSecurityQuestion
		Dim bSuccess As Boolean = True
		Dim intEmpID As Integer
		Dim res As IReadOnlyUserSecurityQuestions
		Dim re As IReadOnlyUserSecurityQuestion

		Try
			Log("Start UserSecurityQuestions test:")
			'test create list 
			Log("Create new empty UserSecurityQuestions list")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.UserSecurityQuestions, _token)
			es.SetUserAccountID(101)
			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.UserSecurityQuestion, _token)
			e.UserAccountID = es.UserAccountID
			e.SecurityQuestionID = 101
			e.Answer = "Test Answer 2"
			Log("Add new unsaved UserSecurityQuestion")
			es.AddItem(e)
			Log("Add existing UserSecurityQuestion")
			If e.IsValid Then


				es.AddItem(ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.UserSecurityQuestion, 100, _token))


				e = Nothing
				Log("Save list")
				es = ObjectFactory.SaveBusinessListObject(es, _token)

				Log("Check first item in list")
				If es.Item(0).ID = 0 Then
					Log("Failed: UserSecurityQuestion not saved ")
					bSuccess = False
				ElseIf es.Item(0).ID > 100 Then
					intEmpID = es.Item(0).ID


					Log("Sort list on ID")
					es.Sort(SortType.Ascending) '100 should be 1st now
					If es.Item(0).ID > 100 Then
						Log("Sort ascending Failed")
						bSuccess = False
					End If

					es.Sort(SortType.Descending)
					If es.Item(0).ID <> intEmpID Then
						Log("Sort descending Failed")
						bSuccess = False
					End If


					Log("Clear the list")
					es.ClearItems()

					es = Nothing

				Else
					Log("Failed: Incorrect UserSecurityQuestion in position 0")
					bSuccess = False
				End If
			Else

				Log(e.ValidationErrors)
				bSuccess = False
			End If

			es = Nothing

			Log("Load new UserSecurityQuestions list from DB")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.UserSecurityQuestions, _token)
			es.SetUserAccountID(101)
			es = ObjectFactory.LoadBusinessListObject(es, _token)

			If es.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.UserSecurityQuestion, 100, _token)

				If Not es.Contains(e) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					es.Sort(SortType.Ascending)
					If es.IndexOf(e) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			e = Nothing
			es = Nothing


			Log("Load new ReadOnly UserSecurityQuestions list from DB")
			res = ObjectFactory.CreateNewReadOnlyBusinessListObject(ObjectFactory.BusinessListObjectType.UserSecurityQuestions, _token)
			res.SetUserAccountID(101)
			res = ObjectFactory.LoadReadOnlyBusinessListObject(res, _token)

			If res.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.UserSecurityQuestion, 100, _token)

				If Not res.Contains(re) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					res.Sort(SortType.Ascending)
					If res.IndexOf(re) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			re = Nothing
			res = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestUserSecurityQuestions: " & ex.Message)
		Finally
			If intEmpID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the created UserSecurityQuestion")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.UserSecurityQuestion, intEmpID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("UserSecurityQuestion deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting UserSecurityQuestion: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function

	Private Function TestDirectDepositAccount() As Boolean
		Dim e As IDirectDepositAccount
		Dim intDirectDepositAccountID As Integer
		Dim bSuccess As Boolean = True
		Dim re As IReadOnlyDirectDepositAccount
		Try


			Log("Start DirectDepositAccount test:")

			Log("Create new DirectDepositAccount")
			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.DirectDepositAccount, _token)

			e.Amount = 1000
			e.PayrollAccountID = 100





			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsNew Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)
			End If

			Log("test undo")
			For x As Integer = 1 To 100
				'wait
			Next x
			e.AccountID = 100
			e.Undo()

			If e.AccountID = 100 Then
				bSuccess = False
				Log("Undo failed")
			Else
				e.AccountID = 101
			End If

			e = ObjectFactory.SaveBusinessObject(e, _token)

			If e.ID > 0 Then
				Log("Save successful")
				intDirectDepositAccountID = e.ID
			Else
				Log("Save failed")
				bSuccess = False
			End If



			e = Nothing

			Log("retrieve saved DirectDepositAccount")
			e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.DirectDepositAccount, intDirectDepositAccountID, _token)
			If e IsNot Nothing AndAlso e.ID = intDirectDepositAccountID Then
				Log("DirectDepositAccount retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If
			Log("edit data")
			e.AccountID = 0
			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsDirty Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)
			End If

			e.AccountID = 101

			Log("Attempt to save with valid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)
			If e.IsDirty Then
				Log("Unable to save: ")
				Log(e.ValidationErrors)
				bSuccess = False
			Else
				Log("Save successful")
			End If

			e = Nothing

			re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.DirectDepositAccount, intDirectDepositAccountID, _token)
			If re IsNot Nothing AndAlso re.ID = intDirectDepositAccountID Then
				Log("Readonly DirectDepositAccount retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If

			re = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestDirectDepositAccount: " & ex.Message)
		Finally
			If intDirectDepositAccountID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the DirectDepositAccount")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.DirectDepositAccount, intDirectDepositAccountID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("DirectDepositAccount deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting DirectDepositAccount: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function


	Private Function TestDirectDepositAccounts() As Boolean
		Dim es As IDirectDepositAccounts
		Dim e As IDirectDepositAccount
		Dim bSuccess As Boolean = True
		Dim intEmpID As Integer
		Dim res As IReadOnlyDirectDepositAccounts
		Dim re As IReadOnlyDirectDepositAccount

		Try
			Log("Start DirectDepositAccounts test:")
			'test create list 
			Log("Create new empty DirectDepositAccounts list")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.DirectDepositAccounts, _token)

			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.DirectDepositAccount, _token)

			e.PayrollAccountID = 100
			e.AccountID = 102
			e.Amount = 200
			Log("Add new unsaved DirectDepositAccount")
			es.AddItem(e)
			Log("Add existing DirectDepositAccount")
			If e.IsValid Then


				es.AddItem(ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.DirectDepositAccount, 100, _token))


				e = Nothing
				Log("Save list")
				es = ObjectFactory.SaveBusinessListObject(es, _token)

				Log("Check first item in list")
				If es.Item(0).ID = 0 Then
					Log("Failed: DirectDepositAccount not saved ")
					bSuccess = False
				ElseIf es.Item(0).ID > 100 Then
					intEmpID = es.Item(0).ID


					Log("Sort list on ID")
					es.Sort(SortType.Ascending) '100 should be 1st now
					If es.Item(0).ID > 100 Then
						Log("Sort ascending Failed")
						bSuccess = False
					End If

					es.Sort(SortType.Descending)
					If es.Item(0).ID <> intEmpID Then
						Log("Sort descending Failed")
						bSuccess = False
					End If


					Log("Clear the list")
					es.ClearItems()

					es = Nothing

				Else
					Log("Failed: Incorrect DirectDepositAccount in position 0")
					bSuccess = False
				End If
			Else

				Log(e.ValidationErrors)
				bSuccess = False
			End If

			es = Nothing

			Log("Load new DirectDepositAccounts list from DB")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.DirectDepositAccounts, _token)

			es = ObjectFactory.LoadBusinessListObject(es, _token)

			If es.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.DirectDepositAccount, 100, _token)

				If Not es.Contains(e) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					es.Sort(SortType.Ascending)
					If es.IndexOf(e) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			e = Nothing
			es = Nothing


			Log("Load new ReadOnly DirectDepositAccounts list from DB")
			res = ObjectFactory.CreateNewReadOnlyBusinessListObject(ObjectFactory.BusinessListObjectType.DirectDepositAccounts, _token)

			res = ObjectFactory.LoadReadOnlyBusinessListObject(res, _token)

			If res.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.DirectDepositAccount, 100, _token)

				If Not res.Contains(re) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					res.Sort(SortType.Ascending)
					If res.IndexOf(re) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			re = Nothing
			res = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestDirectDepositAccounts: " & ex.Message)
		Finally
			If intEmpID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the created DirectDepositAccount")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.DirectDepositAccount, intEmpID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("DirectDepositAccount deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting DirectDepositAccount: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function
	Private Function TestDirectDepositAccountDetail() As Boolean
		Dim e As IDirectDepositAccountDetail
		Dim intDirectDepositAccountDetailID As Integer
		Dim bSuccess As Boolean = True
		Dim re As IReadOnlyDirectDepositAccountDetail
		Try


			Log("Start DirectDepositAccountDetail test:")

			Log("Create new DirectDepositAccountDetail")
			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.DirectDepositAccountDetail, _token)

			e.Amount = 1000
			e.DirectDepositAccountID = 100






			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsNew Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)
			End If

			Log("test undo")
			For x As Integer = 1 To 500
				'wait
			Next x
			e.AccountID = 100
			e.Undo()

			If e.AccountID = 100 Then
				bSuccess = False
				Log("Undo failed")
			Else
				e.AccountID = 101
			End If

			e = ObjectFactory.SaveBusinessObject(e, _token)

			If e.ID > 0 Then
				Log("Save successful")
				intDirectDepositAccountDetailID = e.ID
			Else
				Log("Save failed")
				bSuccess = False
			End If



			e = Nothing

			Log("retrieve saved DirectDepositAccountDetail")
			e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.DirectDepositAccountDetail, intDirectDepositAccountDetailID, _token)
			If e IsNot Nothing AndAlso e.ID = intDirectDepositAccountDetailID Then
				Log("DirectDepositAccountDetail retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If
			Log("edit data")
			e.AccountID = 0
			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsDirty Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)
			End If

			e.AccountID = 101

			Log("Attempt to save with valid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)
			If e.IsDirty Then
				Log("Unable to save: ")
				Log(e.ValidationErrors)
				bSuccess = False
			Else
				Log("Save successful")
			End If

			e = Nothing

			re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.DirectDepositAccountDetail, intDirectDepositAccountDetailID, _token)
			If re IsNot Nothing AndAlso re.ID = intDirectDepositAccountDetailID Then
				Log("Readonly DirectDepositAccountDetail retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If

			re = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestDirectDepositAccountDetail: " & ex.Message)
		Finally
			If intDirectDepositAccountDetailID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the DirectDepositAccountDetail")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.DirectDepositAccountDetail, intDirectDepositAccountDetailID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("DirectDepositAccountDetail deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting DirectDepositAccountDetail: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function


	Private Function TestDirectDepositAccountDetails() As Boolean
		Dim es As IDirectDepositAccountDetails
		Dim e As IDirectDepositAccountDetail
		Dim bSuccess As Boolean = True
		Dim intEmpID As Integer
		Dim res As IReadOnlyDirectDepositAccountDetails
		Dim re As IReadOnlyDirectDepositAccountDetail

		Try
			Log("Start DirectDepositAccountDetails test:")
			'test create list 
			Log("Create new empty DirectDepositAccountDetails list")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.DirectDepositAccountDetails, _token)

			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.DirectDepositAccountDetail, _token)

			e.DirectDepositAccountID = 100
			e.AccountID = 102
			e.Amount = 200
			Log("Add new unsaved DirectDepositAccountDetail")
			es.AddItem(e)
			Log("Add existing DirectDepositAccountDetail")
			If e.IsValid Then


				es.AddItem(ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.DirectDepositAccountDetail, 106, _token))


				e = Nothing
				Log("Save list")
				es = ObjectFactory.SaveBusinessListObject(es, _token)

				Log("Check first item in list")
				If es.Item(0).ID = 0 Then
					Log("Failed: DirectDepositAccountDetail not saved ")
					bSuccess = False
				ElseIf es.Item(0).ID > 106 Then
					intEmpID = es.Item(0).ID


					Log("Sort list on ID")
					es.Sort(SortType.Ascending) '100 should be 1st now
					If es.Item(0).ID > 106 Then
						Log("Sort ascending Failed")
						bSuccess = False
					End If

					es.Sort(SortType.Descending)
					If es.Item(0).ID <> intEmpID Then
						Log("Sort descending Failed")
						bSuccess = False
					End If


					Log("Clear the list")
					es.ClearItems()

					es = Nothing

				Else
					Log("Failed: Incorrect DirectDepositAccountDetail in position 0")
					bSuccess = False
				End If
			Else

				Log(e.ValidationErrors)
				bSuccess = False
			End If

			es = Nothing

			Log("Load new DirectDepositAccountDetails list from DB")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.DirectDepositAccountDetails, _token)
			es.SetDirectDepositAccountID(100)
			es = ObjectFactory.LoadBusinessListObject(es, _token)

			If es.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.DirectDepositAccountDetail, 106, _token)

				If Not es.Contains(e) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					es.Sort(SortType.Ascending)
					If es.IndexOf(e) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			e = Nothing
			es = Nothing


			Log("Load new ReadOnly DirectDepositAccountDetails list from DB")
			res = ObjectFactory.CreateNewReadOnlyBusinessListObject(ObjectFactory.BusinessListObjectType.DirectDepositAccountDetails, _token)
			res.SetDirectDepositAccountID(100)

			res = ObjectFactory.LoadReadOnlyBusinessListObject(res, _token)

			If res.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.DirectDepositAccountDetail, 106, _token)

				If Not res.Contains(re) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					res.Sort(SortType.Ascending)
					If res.IndexOf(re) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			re = Nothing
			res = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestDirectDepositAccountDetails: " & ex.Message)
		Finally
			If intEmpID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the created DirectDepositAccountDetail")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.DirectDepositAccountDetail, intEmpID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("DirectDepositAccountDetail deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting DirectDepositAccountDetail: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function


	Private Function TestTransactionSchedule() As Boolean
		Dim e As ITransactionSchedule
		Dim intTransactionScheduleID As Integer
		Dim bSuccess As Boolean = True
		Dim re As IReadOnlyTransactionSchedule
		Try


			Log("Start TransactionSchedule test:")

			Log("Create new TransactionSchedule")
			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.TransactionSchedule, _token)


			e.CreditAccountID = 103
			e.DebitAccountID = 101

			e.TransactionTypeID = TransactionTypes.Debit


			e.ScheduleType = ScheduleType.Monthly


			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsNew Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)
			End If

			Log("test undo")
			For x As Integer = 1 To 500
				'wait
			Next x
			e.TransactionAmount = 1000
			e.Undo()

			If e.TransactionAmount = 1000 Then
				bSuccess = False
				Log("Undo failed")
			Else
				e.TransactionAmount = 100
			End If

			e = ObjectFactory.SaveBusinessObject(e, _token)

			If e.ID > 0 Then
				Log("Save successful")
				intTransactionScheduleID = e.ID
			Else
				Log("Save failed")
				bSuccess = False
			End If



			e = Nothing

			Log("retrieve saved TransactionSchedule")
			e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.TransactionSchedule, intTransactionScheduleID, _token)
			If e IsNot Nothing AndAlso e.ID = intTransactionScheduleID Then
				Log("TransactionSchedule retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If
			Log("edit data")
			e.TransactionAmount = 0
			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsDirty Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)
			End If

			e.TransactionAmount = 100

			Log("Attempt to save with valid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)
			If e.IsDirty Then
				Log("Unable to save: ")
				Log(e.ValidationErrors)
				bSuccess = False
			Else
				Log("Save successful")
			End If

			e = Nothing

			re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.TransactionSchedule, intTransactionScheduleID, _token)
			If re IsNot Nothing AndAlso re.ID = intTransactionScheduleID Then
				Log("Readonly TransactionSchedule retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If

			re = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestTransactionSchedule: " & ex.Message)
		Finally
			If intTransactionScheduleID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the TransactionSchedule")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.TransactionSchedule, intTransactionScheduleID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("TransactionSchedule deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting TransactionSchedule: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function


	Private Function TestTransactionSchedules() As Boolean
		Dim es As ITransactionSchedules
		Dim e As ITransactionSchedule
		Dim bSuccess As Boolean = True
		Dim intEmpID As Integer
		Dim res As IReadOnlyTransactionSchedules
		Dim re As IReadOnlyTransactionSchedule

		Try
			Log("Start TransactionSchedules test:")
			'test create list 
			Log("Create new empty TransactionSchedules list")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.TransactionSchedules, _token)

			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.TransactionSchedule, _token)


			e.CreditAccountID = 103
			e.DebitAccountID = 101

			e.TransactionTypeID = TransactionTypes.Debit


			e.ScheduleType = ScheduleType.Monthly
			e.TransactionAmount = 100

			Log("Add new unsaved TransactionSchedule")
			es.AddItem(e)
			Log("Add existing TransactionSchedule")
			If e.IsValid Then


				es.AddItem(ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.TransactionSchedule, 100, _token))


				e = Nothing
				Log("Save list")
				es = ObjectFactory.SaveBusinessListObject(es, _token)

				Log("Check first item in list")
				If es.Item(0).ID = 0 Then
					Log("Failed: TransactionSchedule not saved ")
					bSuccess = False
				ElseIf es.Item(0).ID > 100 Then
					intEmpID = es.Item(0).ID


					Log("Sort list on ID")
					es.Sort(SortType.Ascending) '100 should be 1st now
					If es.Item(0).ID > 100 Then
						Log("Sort ascending Failed")
						bSuccess = False
					End If

					es.Sort(SortType.Descending)
					If es.Item(0).ID <> intEmpID Then
						Log("Sort descending Failed")
						bSuccess = False
					End If


					Log("Clear the list")
					es.ClearItems()

					es = Nothing

				Else
					Log("Failed: Incorrect TransactionSchedule in position 0")
					bSuccess = False
				End If
			Else

				Log(e.ValidationErrors)
				bSuccess = False
			End If

			es = Nothing

			Log("Load new TransactionSchedules list from DB")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.TransactionSchedules, _token)

			es = ObjectFactory.LoadBusinessListObject(es, _token)

			If es.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.TransactionSchedule, 100, _token)

				If Not es.Contains(e) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					es.Sort(SortType.Ascending)
					If es.IndexOf(e) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			e = Nothing
			es = Nothing


			Log("Load new ReadOnly TransactionSchedules list from DB")
			res = ObjectFactory.CreateNewReadOnlyBusinessListObject(ObjectFactory.BusinessListObjectType.TransactionSchedules, _token)

			res = ObjectFactory.LoadReadOnlyBusinessListObject(res, _token)

			If res.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.TransactionSchedule, 100, _token)

				If Not res.Contains(re) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					res.Sort(SortType.Ascending)
					If res.IndexOf(re) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			re = Nothing
			res = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestTransactionSchedules: " & ex.Message)
		Finally
			If intEmpID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the created TransactionSchedule")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.TransactionSchedule, intEmpID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("TransactionSchedule deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting TransactionSchedule: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function


	Private Function TestAccount() As Boolean
		Dim e As IAccount
		Dim intAccountID As Integer
		Dim bSuccess As Boolean = True
		Dim re As IReadOnlyAccount
		Try


			Log("Start Account test:")

			Log("Create new Account")
			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.Account, _token)



			e.InstitutionID = 1

			e.AccountName = ""
			e.AccountNumber = "12345-123"
			e.AccountOpenDate = Date.Today.AddDays(-1)
			e.AccountTypeID = AccountTypes.Savings








			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsNew Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)
			End If

			Log("test undo")
			For x As Integer = 1 To 100
				'wait
			Next x
			e.AccountName = "Test Account1"
			e.Undo()

			If e.AccountName = "Test Account1" Then
				bSuccess = False
				Log("Undo failed")
			Else
				e.AccountName = "Test Account"
			End If

			e.Note.NoteText = "Test Note"

			e = ObjectFactory.SaveBusinessObject(e, _token)

			If e.ID > 0 Then
				Log("Save successful")
				intAccountID = e.ID
			Else
				Log("Save failed")
				bSuccess = False
			End If



			e = Nothing

			Log("retrieve saved Account")
			e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.Account, intAccountID, _token)
			If e IsNot Nothing AndAlso e.ID = intAccountID Then
				Log("Account retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If
			Log("edit data")
			e.AccountName = ""
			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsDirty Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)
			End If

			e.AccountName = "Test Account"

			Log("Attempt to save with valid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)
			If e.IsDirty Then
				Log("Unable to save: ")
				Log(e.ValidationErrors)
				bSuccess = False
			Else
				Log("Save successful")
			End If

			e = Nothing

			re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.Account, intAccountID, _token)
			If re IsNot Nothing AndAlso re.ID = intAccountID Then
				Log("Readonly Account retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If

			re = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestAccount: " & ex.Message)
		Finally
			If intAccountID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the Account")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.Account, intAccountID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("Account deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting Account: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function


	Private Function TestAccounts() As Boolean
		Dim es As IAccounts
		Dim e As IAccount
		Dim bSuccess As Boolean = True
		Dim intEmpID As Integer
		Dim res As IReadOnlyAccounts
		Dim re As IReadOnlyAccount

		Try
			Log("Start Accounts test:")
			'test create list 
			Log("Create new empty Accounts list")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.Accounts, _token)

			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.Account, _token)

			e.InstitutionID = 1000

			e.AccountNumber = "12345-123"
			e.AccountOpenDate = Date.Today.AddDays(-1)
			e.AccountTypeID = AccountTypes.Checking


			e.AccountName = "test Account 2"

			Log("Add new unsaved Account")
			es.AddItem(e)
			Log("Add existing Account")
			If e.IsValid Then


				es.AddItem(ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.Account, 101, _token))


				e = Nothing
				Log("Save list")
				es = ObjectFactory.SaveBusinessListObject(es, _token)

				Log("Check first item in list")
				If es.Item(0).ID = 0 Then
					Log("Failed: Account not saved ")
					bSuccess = False
				ElseIf es.Item(0).ID > 101 Then
					intEmpID = es.Item(0).ID


					Log("Sort list on ID")
					es.Sort(SortType.Ascending) '100 should be 1st now
					If es.Item(0).ID > 101 Then
						Log("Sort ascending Failed")
						bSuccess = False
					End If

					es.Sort(SortType.Descending)
					If es.Item(0).ID <> intEmpID Then
						Log("Sort descending Failed")
						bSuccess = False
					End If


					Log("Clear the list")
					es.ClearItems()

					es = Nothing

				Else
					Log("Failed: Incorrect Account in position 0")
					bSuccess = False
				End If
			Else

				Log(e.ValidationErrors)
				bSuccess = False
			End If

			es = Nothing

			Log("Load new Accounts list from DB")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.Accounts, _token)

			es = ObjectFactory.LoadBusinessListObject(es, _token)

			If es.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.Account, 100, _token)

				If Not es.Contains(e) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					es.Sort(SortType.Ascending)
					If es.IndexOf(e) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			e = Nothing
			es = Nothing


			Log("Load new ReadOnly Accounts list from DB")
			res = ObjectFactory.CreateNewReadOnlyBusinessListObject(ObjectFactory.BusinessListObjectType.Accounts, _token)

			res = ObjectFactory.LoadReadOnlyBusinessListObject(res, _token)

			If res.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.Account, 100, _token)

				If Not res.Contains(re) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					res.Sort(SortType.Ascending)
					If res.IndexOf(re) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			re = Nothing
			res = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestAccounts: " & ex.Message)
		Finally
			If intEmpID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the created Account")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.Account, intEmpID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("Account deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting Account: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function


	Private Function TestAllocationAccount() As Boolean
		Dim e As IAllocationAccount
		Dim intAllocationAccountID As Integer
		Dim bSuccess As Boolean = True
		Dim re As IReadOnlyAllocationAccount
		Try


			Log("Start AllocationAccount test:")

			Log("Create new AllocationAccount")
			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.AllocationAccount, _token)



			e.BudgetCategoryID = 100










			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsNew Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)
			End If

			Log("test undo")
			For x As Integer = 1 To 100
				'wait
			Next x
			e.AllocationAccountName = "Test AllocationAccount1"
			e.Undo()

			If e.AllocationAccountName = "Test AllocationAccount1" Then
				bSuccess = False
				Log("Undo failed")
			Else
				e.AllocationAccountName = "Test AllocationAccount"
			End If



			e = ObjectFactory.SaveBusinessObject(e, _token)

			If e.ID > 0 Then
				Log("Save successful")
				intAllocationAccountID = e.ID
			Else
				Log("Save failed")
				bSuccess = False
			End If



			e = Nothing

			Log("retrieve saved AllocationAccount")
			e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.AllocationAccount, intAllocationAccountID, _token)
			If e IsNot Nothing AndAlso e.ID = intAllocationAccountID Then
				Log("AllocationAccount retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If
			Log("edit data")
			e.AllocationAccountName = ""
			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsDirty Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)
			End If

			e.AllocationAccountName = "Test AllocationAccount"

			Log("Attempt to save with valid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)
			If e.IsDirty Then
				Log("Unable to save: ")
				Log(e.ValidationErrors)
				bSuccess = False
			Else
				Log("Save successful")
			End If

			e = Nothing

			re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.AllocationAccount, intAllocationAccountID, _token)
			If re IsNot Nothing AndAlso re.ID = intAllocationAccountID Then
				Log("Readonly AllocationAccount retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If

			re = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestAllocationAccount: " & ex.Message)
		Finally
			If intAllocationAccountID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the AllocationAccount")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.AllocationAccount, intAllocationAccountID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("AllocationAccount deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting AllocationAccount: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function


	Private Function TestAllocationAccounts() As Boolean
		Dim es As IAllocationAccounts
		Dim e As IAllocationAccount
		Dim bSuccess As Boolean = True
		Dim intEmpID As Integer
		Dim res As IReadOnlyAllocationAccounts
		Dim re As IReadOnlyAllocationAccount

		Try
			Log("Start AllocationAccounts test:")
			'test create list 
			Log("Create new empty AllocationAccounts list")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.AllocationAccounts, _token)

			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.AllocationAccount, _token)

			e.BudgetCategoryID = 100


			e.AllocationAccountName = "test AllocationAccount 2"

			Log("Add new unsaved AllocationAccount")
			es.AddItem(e)
			Log("Add existing AllocationAccount")
			If e.IsValid Then


				es.AddItem(ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.AllocationAccount, 100, _token))


				e = Nothing
				Log("Save list")
				es = ObjectFactory.SaveBusinessListObject(es, _token)

				Log("Check first item in list")
				If es.Item(0).ID = 0 Then
					Log("Failed: AllocationAccount not saved ")
					bSuccess = False
				ElseIf es.Item(0).ID > 100 Then
					intEmpID = es.Item(0).ID


					Log("Sort list on ID")
					es.Sort(SortType.Ascending) '100 should be 1st now
					If es.Item(0).ID > 100 Then
						Log("Sort ascending Failed")
						bSuccess = False
					End If

					es.Sort(SortType.Descending)
					If es.Item(0).ID <> intEmpID Then
						Log("Sort descending Failed")
						bSuccess = False
					End If


					Log("Clear the list")
					es.ClearItems()

					es = Nothing

				Else
					Log("Failed: Incorrect AllocationAccount in position 0")
					bSuccess = False
				End If
			Else

				Log(e.ValidationErrors)
				bSuccess = False
			End If

			es = Nothing

			Log("Load new AllocationAccounts list from DB")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.AllocationAccounts, _token)

			es = ObjectFactory.LoadBusinessListObject(es, _token)

			If es.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.AllocationAccount, 100, _token)

				If Not es.Contains(e) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					es.Sort(SortType.Ascending)
					If es.IndexOf(e) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			e = Nothing
			es = Nothing


			Log("Load new ReadOnly AllocationAccounts list from DB")
			res = ObjectFactory.CreateNewReadOnlyBusinessListObject(ObjectFactory.BusinessListObjectType.AllocationAccounts, _token)

			res = ObjectFactory.LoadReadOnlyBusinessListObject(res, _token)

			If res.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.AllocationAccount, 100, _token)

				If Not res.Contains(re) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					res.Sort(SortType.Ascending)
					If res.IndexOf(re) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			re = Nothing
			res = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestAllocationAccounts: " & ex.Message)
		Finally
			If intEmpID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the created AllocationAccount")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.AllocationAccount, intEmpID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("AllocationAccount deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting AllocationAccount: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function


	Private Function TestAccountDetail() As Boolean
		Dim e As IAccountDetail
		Dim intAccountDetailID As Integer
		Dim bSuccess As Boolean = True
		Dim re As IReadOnlyAccountDetail
		Try


			Log("Start AccountDetail test:")

			Log("Create new AccountDetail")
			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.AccountDetail, _token)



			e.AccountID = 101

			e.Amount = 10.5

			e.Description = "Test Detail"
			e.ReconcileCode = ReconcileCode.Outstanding

			e.TransactionDate = Date.Today
			e.TransactionType = TransactionTypes.Debit


			e.BudgetCategory = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.BudgetCategory, 101, _token)






			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsNew Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)
			End If

			Log("test undo")
			For x As Integer = 1 To 100
				'wait
			Next x
			e.TransactionID = 743
			e.Undo()

			If e.TransactionID = 743 Then
				bSuccess = False
				Log("Undo failed")
			Else
				e.TransactionID = 743
			End If

			e.Note.NoteText = "Test Note"

			e = ObjectFactory.SaveBusinessObject(e, _token)

			If e.ID > 0 Then
				Log("Save successful")
				intAccountDetailID = e.ID
			Else
				Log("Save failed")
				bSuccess = False
			End If



			e = Nothing

			Log("retrieve saved AccountDetail")
			e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.AccountDetail, intAccountDetailID, _token)
			If e IsNot Nothing AndAlso e.ID = intAccountDetailID Then
				Log("AccountDetail retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If
			Log("edit data")
			e.TransactionID = 0
			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsDirty Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)
			End If

			e.TransactionID = 743

			Log("Attempt to save with valid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)
			If e.IsDirty Then
				Log("Unable to save: ")
				Log(e.ValidationErrors)
				bSuccess = False
			Else
				Log("Save successful")
			End If

			e = Nothing

			re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.AccountDetail, intAccountDetailID, _token)
			If re IsNot Nothing AndAlso re.ID = intAccountDetailID Then
				Log("Readonly AccountDetail retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If

			re = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestAccountDetail: " & ex.Message)
		Finally
			If intAccountDetailID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the AccountDetail")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.AccountDetail, intAccountDetailID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("AccountDetail deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting AccountDetail: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function


	Private Function TestAccountDetails() As Boolean
		Dim es As IAccountDetails
		Dim e As IAccountDetail
		Dim bSuccess As Boolean = True
		Dim intEmpID As Integer
		Dim res As IReadOnlyAccountDetails
		Dim re As IReadOnlyAccountDetail

		Try
			Log("Start AccountDetails test:")
			'test create list 
			Log("Create new empty AccountDetails list")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.AccountDetails, _token)
			es.SetAccountID(101)
			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.AccountDetail, _token)



			e.AccountID = es.AccountID


			e.Amount = 10.5

			e.Description = "Test Desc"
			e.ReconcileCode = ReconcileCode.Outstanding

			e.TransactionDate = Date.Today
			e.TransactionType = TransactionTypes.Debit
			e.TransactionID = 744

			e.BudgetCategory = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.BudgetCategory, 114, _token)

			Log("Add new unsaved AccountDetail")
			es.AddItem(e)
			Log("Add existing AccountDetail")
			If e.IsValid Then


				es.AddItem(ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.AccountDetail, 114, _token))


				e = Nothing
				Log("Save list")
				es = ObjectFactory.SaveBusinessListObject(es, _token)

				Log("Check first item in list")
				If es.Item(0).ID = 0 Then
					Log("Failed: AccountDetail not saved ")
					bSuccess = False
				ElseIf es.Item(0).ID > 114 Then
					intEmpID = es.Item(0).ID


					Log("Sort list on ID")
					es.Sort(SortType.Ascending) '100 should be 1st now
					If es.Item(0).ID > 114 Then
						Log("Sort ascending Failed")
						bSuccess = False
					End If

					es.Sort(SortType.Descending)
					If es.Item(0).ID <> intEmpID Then
						Log("Sort descending Failed")
						bSuccess = False
					End If


					Log("Clear the list")
					es.ClearItems()

					es = Nothing

				Else
					Log("Failed: Incorrect AccountDetail in position 0")
					bSuccess = False
				End If
			Else

				Log(e.ValidationErrors)
				bSuccess = False
			End If

			es = Nothing

			Log("Load new AccountDetails list from DB")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.AccountDetails, _token)
			es.SetAccountID(101)
			es = ObjectFactory.LoadBusinessListObject(es, _token)

			If es.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.AccountDetail, 114, _token)

				If Not es.Contains(e) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					es.Sort(SortType.Ascending)
					If es.IndexOf(e) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			e = Nothing
			es = Nothing


			Log("Load new ReadOnly AccountDetails list from DB")
			res = ObjectFactory.CreateNewReadOnlyBusinessListObject(ObjectFactory.BusinessListObjectType.AccountDetails, _token)
			res.SetAccountID(101)
			res = ObjectFactory.LoadReadOnlyBusinessListObject(res, _token)

			If res.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.AccountDetail, 114, _token)

				If Not res.Contains(re) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					res.Sort(SortType.Ascending)
					If res.IndexOf(re) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			re = Nothing
			res = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestAccountDetails: " & ex.Message)
		Finally
			If intEmpID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the created AccountDetail")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.AccountDetail, intEmpID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("AccountDetail deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting AccountDetail: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function



	Private Function TestAllocationAccountDetail() As Boolean
		Dim e As IAllocationAccountDetail
		Dim intAllocationAccountDetailID As Integer
		Dim bSuccess As Boolean = True
		Dim re As IReadOnlyAllocationAccountDetail
		Try


			Log("Start AllocationAccountDetail test:")

			Log("Create new AllocationAccountDetail")
			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.AllocationAccountDetail, _token)



			e.AllocationAccountID = 100
			e.AllocationDate = Today.Date
			e.AllocationAmount = 50



			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsNew Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)
			End If

			Log("test undo")
			For x As Integer = 1 To 100
				'wait
			Next x
			e.TransactionID = 744
			e.Undo()

			If e.TransactionID = 744 Then
				bSuccess = False
				Log("Undo failed")
			Else
				e.TransactionID = 744
			End If



			e = ObjectFactory.SaveBusinessObject(e, _token)

			If e.ID > 0 Then
				Log("Save successful")
				intAllocationAccountDetailID = e.ID
			Else
				Log("Save failed")
				bSuccess = False
			End If



			e = Nothing

			Log("retrieve saved AllocationAccountDetail")
			e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.AllocationAccountDetail, intAllocationAccountDetailID, _token)
			If e IsNot Nothing AndAlso e.ID = intAllocationAccountDetailID Then
				Log("AllocationAccountDetail retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If
			Log("edit data")
			e.TransactionID = 0
			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsDirty Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)
			End If

			e.TransactionID = 744

			Log("Attempt to save with valid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)
			If e.IsDirty Then
				Log("Unable to save: ")
				Log(e.ValidationErrors)
				bSuccess = False
			Else
				Log("Save successful")
			End If

			e = Nothing

			re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.AllocationAccountDetail, intAllocationAccountDetailID, _token)
			If re IsNot Nothing AndAlso re.ID = intAllocationAccountDetailID Then
				Log("Readonly AllocationAccountDetail retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If

			re = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestAllocationAccountDetail: " & ex.Message)
		Finally
			If intAllocationAccountDetailID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the AllocationAccountDetail")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.AllocationAccountDetail, intAllocationAccountDetailID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("AllocationAccountDetail deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting AllocationAccountDetail: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function


	Private Function TestAllocationAccountDetails() As Boolean
		Dim es As IAllocationAccountDetails
		Dim e As IAllocationAccountDetail
		Dim bSuccess As Boolean = True
		Dim intEmpID As Integer
		Dim res As IReadOnlyAllocationAccountDetails
		Dim re As IReadOnlyAllocationAccountDetail

		Try
			Log("Start AllocationAccountDetails test:")
			'test create list 
			Log("Create new empty AllocationAccountDetails list")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.AllocationAccountDetails, _token)

			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.AllocationAccountDetail, _token)

			e.TransactionID = 744


			e.AllocationAccountID = 100
			e.AllocationDate = Date.Today
			e.AllocationAmount = -25

			Log("Add new unsaved AllocationAccountDetail")
			es.AddItem(e)
			Log("Add existing AllocationAccountDetail")
			If e.IsValid Then


				es.AddItem(ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.AllocationAccountDetail, 103, _token))


				e = Nothing
				Log("Save list")
				es = ObjectFactory.SaveBusinessListObject(es, _token)

				Log("Check first item in list")
				If es.Item(0).ID = 0 Then
					Log("Failed: AllocationAccountDetail not saved ")
					bSuccess = False
				ElseIf es.Item(0).ID > 103 Then
					intEmpID = es.Item(0).ID


					Log("Sort list on ID")
					es.Sort(SortType.Ascending) '100 should be 1st now
					If es.Item(0).ID > 103 Then
						Log("Sort ascending Failed")
						bSuccess = False
					End If

					es.Sort(SortType.Descending)
					If es.Item(0).ID <> intEmpID Then
						Log("Sort descending Failed")
						bSuccess = False
					End If


					Log("Clear the list")
					es.ClearItems()

					es = Nothing

				Else
					Log("Failed: Incorrect AllocationAccountDetail in position 0")
					bSuccess = False
				End If
			Else

				Log(e.ValidationErrors)
				bSuccess = False
			End If

			es = Nothing

			Log("Load new AllocationAccountDetails list from DB")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.AllocationAccountDetails, _token)
			es.AllocationAccountID = 100
			es = ObjectFactory.LoadBusinessListObject(es, _token)

			If es.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.AllocationAccountDetail, 103, _token)

				If Not es.Contains(e) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					es.Sort(SortType.Ascending)
					If es.IndexOf(e) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			e = Nothing
			es = Nothing


			Log("Load new ReadOnly AllocationAccountDetails list from DB")
			res = ObjectFactory.CreateNewReadOnlyBusinessListObject(ObjectFactory.BusinessListObjectType.AllocationAccountDetails, _token)
			res.AllocationAccountID = 100
			res = ObjectFactory.LoadReadOnlyBusinessListObject(res, _token)

			If res.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.AllocationAccountDetail, 103, _token)

				If Not res.Contains(re) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					res.Sort(SortType.Ascending)
					If res.IndexOf(re) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			re = Nothing
			res = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestAllocationAccountDetails: " & ex.Message)
		Finally
			If intEmpID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the created AllocationAccountDetail")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.AllocationAccountDetail, intEmpID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("AllocationAccountDetail deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting AllocationAccountDetail: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function



	Private Function TestPayrollAccount() As Boolean
		Dim e As IPayrollAccount
		Dim intPayrollAccountID As Integer
		Dim bSuccess As Boolean = True
		Dim re As IReadOnlyPayrollAccount
		Try


			Log("Start PayrollAccount test:")

			Log("Create new PayrollAccount")
			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.PayrollAccount, _token)


			e.BaseWage = 80000
			e.BaseWageType = BaseWageTypes.Salary
			e.PayrollSchedule = ObjectFactory.LoadBusinessObject(e.PayrollSchedule, 100, _token)



			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsNew Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)
			End If

			Log("test undo")
			For x As Integer = 1 To 100
				'wait
			Next x
			e.EmployeeID = 100
			e.Undo()

			If e.EmployeeID = 100 Then
				bSuccess = False
				Log("Undo failed")
			Else
				e.EmployeeID = 100
			End If



			e = ObjectFactory.SaveBusinessObject(e, _token)

			If e.ID > 0 Then
				Log("Save successful")
				intPayrollAccountID = e.ID
			Else
				Log("Save failed")
				bSuccess = False
			End If



			e = Nothing

			Log("retrieve saved PayrollAccount")
			e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.PayrollAccount, intPayrollAccountID, _token)
			If e IsNot Nothing AndAlso e.ID = intPayrollAccountID Then
				Log("PayrollAccount retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If
			Log("edit data")
			e.EmployeeID = 0
			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsDirty Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)
			End If

			e.EmployeeID = 100

			Log("Attempt to save with valid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)
			If e.IsDirty Then
				Log("Unable to save: ")
				Log(e.ValidationErrors)
				bSuccess = False
			Else
				Log("Save successful")
			End If

			e = Nothing

			re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.PayrollAccount, intPayrollAccountID, _token)
			If re IsNot Nothing AndAlso re.ID = intPayrollAccountID Then
				Log("Readonly PayrollAccount retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If

			re = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestPayrollAccount: " & ex.Message)
		Finally
			If intPayrollAccountID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the PayrollAccount")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.PayrollAccount, intPayrollAccountID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("PayrollAccount deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting PayrollAccount: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function


	Private Function TestPayrollAccounts() As Boolean
		Dim es As IPayrollAccounts
		Dim e As IPayrollAccount
		Dim bSuccess As Boolean = True
		Dim intEmpID As Integer
		Dim res As IReadOnlyPayrollAccounts
		Dim re As IReadOnlyPayrollAccount

		Try
			Log("Start PayrollAccounts test:")
			'test create list 
			Log("Create new empty PayrollAccounts list")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.PayrollAccounts, _token)

			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.PayrollAccount, _token)

			e.BaseWage = 25
			e.BaseWageType = BaseWageTypes.Hourly
			e.PayrollSchedule = ObjectFactory.LoadBusinessObject(e.PayrollSchedule, 100, _token)
			e.EmployeeID = 100

			Log("Add new unsaved PayrollAccount")
			es.AddItem(e)
			Log("Add existing PayrollAccount")
			If e.IsValid Then


				es.AddItem(ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.PayrollAccount, 100, _token))


				e = Nothing
				Log("Save list")
				es = ObjectFactory.SaveBusinessListObject(es, _token)

				Log("Check first item in list")
				If es.Item(0).ID = 0 Then
					Log("Failed: PayrollAccount not saved ")
					bSuccess = False
				ElseIf es.Item(0).ID > 100 Then
					intEmpID = es.Item(0).ID


					Log("Sort list on ID")
					es.Sort(SortType.Ascending) '100 should be 1st now
					If es.Item(0).ID > 100 Then
						Log("Sort ascending Failed")
						bSuccess = False
					End If

					es.Sort(SortType.Descending)
					If es.Item(0).ID <> intEmpID Then
						Log("Sort descending Failed")
						bSuccess = False
					End If


					Log("Clear the list")
					es.ClearItems()

					es = Nothing

				Else
					Log("Failed: Incorrect PayrollAccount in position 0")
					bSuccess = False
				End If
			Else

				Log(e.ValidationErrors)
				bSuccess = False
			End If

			es = Nothing

			Log("Load new PayrollAccounts list from DB")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.PayrollAccounts, _token)

			es = ObjectFactory.LoadBusinessListObject(es, _token)

			If es.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.PayrollAccount, 100, _token)

				If Not es.Contains(e) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					es.Sort(SortType.Ascending)
					If es.IndexOf(e) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			e = Nothing
			es = Nothing


			Log("Load new ReadOnly PayrollAccounts list from DB")
			res = ObjectFactory.CreateNewReadOnlyBusinessListObject(ObjectFactory.BusinessListObjectType.PayrollAccounts, _token)

			res = ObjectFactory.LoadReadOnlyBusinessListObject(res, _token)

			If res.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.PayrollAccount, 100, _token)

				If Not res.Contains(re) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					res.Sort(SortType.Ascending)
					If res.IndexOf(re) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			re = Nothing
			res = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestPayrollAccounts: " & ex.Message)
		Finally
			If intEmpID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the created PayrollAccount")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.PayrollAccount, intEmpID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("PayrollAccount deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting PayrollAccount: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function


	Private Function TestPayrollAccountDetail() As Boolean
		Dim e As IPayrollAccountDetail
		Dim intPayrollAccountDetailID As Integer
		Dim bSuccess As Boolean = True
		Dim re As IReadOnlyPayrollAccountDetail
		Try


			Log("Start PayrollAccountDetail test:")

			Log("Create new PayrollAccountDetail")
			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.PayrollAccountDetail, _token)



			e.BaseWageTypeID = BaseWageTypes.Salary
			e.Exemptions = 7
			e.Rate = 46
			e.HoursWorked = 80
			e.GrossWages = e.HoursWorked * e.Rate
			e.PreTaxDeductions = -400
			e.AdjGrossWages = 0
			e.FedTax = -221
			e.SSTax = -200
			e.MedTax = -45
			e.StateTax = -145
			e.PayAdvance = 0
			e.PayrollCalendarID = 121
			e.OtherTax = 0
			e.OtherWithholding = 0
			e.NetPay = e.AdjGrossWages + e.FedTax + e.SSTax + e.MedTax + e.StateTax + e.PayAdvance + e.OtherTax + e.OtherWithholding


			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsNew Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)
			End If

			Log("test undo")
			For x As Integer = 1 To 100
				'wait
			Next x
			e.PayrollAccountID = 100
			e.Undo()

			If e.PayrollAccountID = 100 Then
				bSuccess = False
				Log("Undo failed")
			Else
				e.PayrollAccountID = 100
			End If



			e = ObjectFactory.SaveBusinessObject(e, _token)

			If e.ID > 0 Then
				Log("Save successful")
				intPayrollAccountDetailID = e.ID
			Else
				Log("Save failed")
				bSuccess = False
			End If



			e = Nothing

			Log("retrieve saved PayrollAccountDetail")
			e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.PayrollAccountDetail, intPayrollAccountDetailID, _token)
			If e IsNot Nothing AndAlso e.ID = intPayrollAccountDetailID Then
				Log("PayrollAccountDetail retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If
			Log("edit data")
			e.PayrollAccountID = 0
			Log("Attempt to save with invalid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)

			If Not e.IsDirty Then
				Log("Test failed, able to save with invalid data")
				bSuccess = False
			Else
				Log(e.ValidationErrors)
			End If

			e.PayrollAccountID = 100

			Log("Attempt to save with valid data")
			e = ObjectFactory.SaveBusinessObject(e, _token)
			If e.IsDirty Then
				Log("Unable to save: ")
				Log(e.ValidationErrors)
				bSuccess = False
			Else
				Log("Save successful")
			End If

			e = Nothing

			re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.PayrollAccountDetail, intPayrollAccountDetailID, _token)
			If re IsNot Nothing AndAlso re.ID = intPayrollAccountDetailID Then
				Log("Readonly PayrollAccountDetail retrieved")
			Else
				bSuccess = False
				Log("Retrieve failed")
			End If

			re = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestPayrollAccountDetail: " & ex.Message)
		Finally
			If intPayrollAccountDetailID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the PayrollAccountDetail")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.PayrollAccountDetail, intPayrollAccountDetailID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("PayrollAccountDetail deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting PayrollAccountDetail: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function


	Private Function TestPayrollAccountDetails() As Boolean
		Dim es As IPayrollAccountDetails
		Dim e As IPayrollAccountDetail
		Dim bSuccess As Boolean = True
		Dim intEmpID As Integer
		Dim res As IReadOnlyPayrollAccountDetails
		Dim re As IReadOnlyPayrollAccountDetail

		Try
			Log("Start PayrollAccountDetails test:")
			'test create list 
			Log("Create new empty PayrollAccountDetails list")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.PayrollAccountDetails, _token)
			es.PayrollAccountID = 100
			e = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.PayrollAccountDetail, _token)

			e.PayrollAccountID = 100
			e.BaseWageTypeID = BaseWageTypes.Hourly
			e.Exemptions = 7
			e.Rate = 46
			e.HoursWorked = 80
			e.GrossWages = e.HoursWorked * e.Rate
			e.PreTaxDeductions = -400
			e.AdjGrossWages = 0
			e.FedTax = -221
			e.SSTax = -200
			e.MedTax = -45
			e.StateTax = -145
			e.PayAdvance = 0
			e.PayrollCalendarID = 122
			e.OtherTax = 0
			e.OtherWithholding = 0
			e.NetPay = e.AdjGrossWages + e.FedTax + e.SSTax + e.MedTax + e.StateTax + e.PayAdvance + e.OtherTax + e.OtherWithholding


			Log("Add new unsaved PayrollAccountDetail")
			es.AddItem(e)
			Log("Add existing PayrollAccountDetail")
			If e.IsValid Then


				es.AddItem(ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.PayrollAccountDetail, 100, _token))


				e = Nothing
				Log("Save list")
				es = ObjectFactory.SaveBusinessListObject(es, _token)

				Log("Check first item in list")
				If es.Item(0).ID = 0 Then
					Log("Failed: PayrollAccountDetail not saved ")
					bSuccess = False
				ElseIf es.Item(0).ID > 100 Then
					intEmpID = es.Item(0).ID


					Log("Sort list on ID")
					es.Sort(SortType.Ascending) '100 should be 1st now
					If es.Item(0).ID > 100 Then
						Log("Sort ascending Failed")
						bSuccess = False
					End If

					es.Sort(SortType.Descending)
					If es.Item(0).ID <> intEmpID Then
						Log("Sort descending Failed")
						bSuccess = False
					End If


					Log("Clear the list")
					es.ClearItems()

					es = Nothing

				Else
					Log("Failed: Incorrect PayrollAccountDetail in position 0")
					bSuccess = False
				End If
			Else

				Log(e.ValidationErrors)
				bSuccess = False
			End If

			es = Nothing

			Log("Load new PayrollAccountDetails list from DB")
			es = ObjectFactory.CreateNewBusinessListObject(ObjectFactory.BusinessListObjectType.PayrollAccountDetails, _token)
			es.PayrollAccountID = 100
			es = ObjectFactory.LoadBusinessListObject(es, _token)

			If es.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.PayrollAccountDetail, 100, _token)

				If Not es.Contains(e) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					es.Sort(SortType.Ascending)
					If es.IndexOf(e) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			e = Nothing
			es = Nothing


			Log("Load new ReadOnly PayrollAccountDetails list from DB")
			res = ObjectFactory.CreateNewReadOnlyBusinessListObject(ObjectFactory.BusinessListObjectType.PayrollAccountDetails, _token)
			res.PayrollAccountID = 100
			res = ObjectFactory.LoadReadOnlyBusinessListObject(res, _token)

			If res.Count = 0 Then
				Log("Load failed")
				bSuccess = False
			Else
				Log("Test Contains")
				re = ObjectFactory.GetLoadedReadOnlyBusinessObject(ObjectFactory.BusinessObjectType.PayrollAccountDetail, 100, _token)

				If Not res.Contains(re) Then
					Log("Contains test failed")
					bSuccess = False
				Else
					Log("Test IndexOf")
					res.Sort(SortType.Ascending)
					If res.IndexOf(re) <> 0 Then
						Log("test failed - Either sort or IndexOf is wrong")
						bSuccess = False
					End If
				End If
			End If
			re = Nothing
			res = Nothing

		Catch ex As Exception
			bSuccess = False
			Log("Error in TestPayrollAccountDetails: " & ex.Message)
		Finally
			If intEmpID > 0 Then
				Try
					'delete an existing Address
					Log("Delete the created PayrollAccountDetail")
					e = ObjectFactory.GetLoadedBusinessObject(ObjectFactory.BusinessObjectType.PayrollAccountDetail, intEmpID, _token)

					e.Delete()

					e = ObjectFactory.SaveBusinessObject(e, _token)

					e = Nothing
					Log("PayrollAccountDetail deleted")
				Catch ex As Exception
					bSuccess = False
					Log("Error deleting PayrollAccountDetail: " & ex.Message)
				End Try
			End If
			If bSuccess Then
				Log("Test complete. All tests passed.")
			Else
				Log("Test complete. One or more tests failed.")
			End If
		End Try
		Return bSuccess
	End Function

	'Private Function Test[UNIT]() As Boolean
	'    Dim u As I[UNIT]
	'    Dim int[UNIT]ID As Integer
	'    Dim bSuccess As Boolean = True

	'    Try


	'        Log("Start User test:")


	'    Catch ex As Exception
	'        bSuccess = False
	'        Log("Error in Test[UNIT]: " & ex.Message)
	'    Finally

	'        If bSuccess Then
	'            Log("Test complete. All tests passed.")
	'        Else
	'            Log("Test complete. One or more tests failed.")
	'        End If
	'    End Try
	'    Return bSuccess
	'End Function

	Private Sub Button2_Click(sender As System.Object, e As System.EventArgs) Handles Button2.Click
		txtTestResults.Clear()
		If Not TestUser() Then
			If Not (MessageBox.Show("User tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
				Exit Sub
			End If
			Button1.BackColor = Color.Red
		Else
			Button1.BackColor = Color.Green

		End If
		Log("--------------------------------------------------------------")
		If Not TestUsers() Then
			'If Not (MessageBox.Show("Users tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button3.BackColor = Color.Red
		Else
			Button3.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestAddress() Then
			'If Not (MessageBox.Show("Address tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button4.BackColor = Color.Red
		Else
			Button4.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestEmployer() Then
			'If Not (MessageBox.Show("Employer tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button5.BackColor = Color.Red
		Else
			Button5.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestEmployers() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button6.BackColor = Color.Red
		Else
			Button6.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestInstitution() Then
			'If Not (MessageBox.Show("Employer tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button7.BackColor = Color.Red
		Else
			Button7.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestInstitutions() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button8.BackColor = Color.Red
		Else
			Button8.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestSubscriber() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button9.BackColor = Color.Red
		Else
			Button9.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestSubscriberOption() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button10.BackColor = Color.Red
		Else
			Button10.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestSubscriberOptions() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button11.BackColor = Color.Red
		Else
			Button11.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestUserAccountOption() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button13.BackColor = Color.Red
		Else
			Button13.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestUserAccountOptions() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button12.BackColor = Color.Red
		Else
			Button12.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestPayrollSchedule() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button14.BackColor = Color.Red
		Else
			Button14.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestPayrollSchedules() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button15.BackColor = Color.Red
		Else
			Button15.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestSubscriberAsset() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button17.BackColor = Color.Red
		Else
			Button17.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestSubscriberAssets() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button16.BackColor = Color.Red
		Else
			Button16.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestPayrollCalendarRecord() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button18.BackColor = Color.Red
		Else
			Button18.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestPayrollCalendar() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button19.BackColor = Color.Red
		Else
			Button19.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestEmployee() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button20.BackColor = Color.Red
		Else
			Button20.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestEmployees() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button21.BackColor = Color.Red
		Else
			Button21.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestBudgetCategory() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button22.BackColor = Color.Red
		Else
			Button22.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestBudgetCategories() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button23.BackColor = Color.Red
		Else
			Button23.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestBudget() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button24.BackColor = Color.Red
		Else
			Button24.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestBudgets() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button25.BackColor = Color.Red
		Else
			Button25.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestBudgetDetail() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button26.BackColor = Color.Red
		Else
			Button26.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestBudgetDetails() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button27.BackColor = Color.Red
		Else
			Button27.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestUserSecurityQuestion() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button28.BackColor = Color.Red
		Else
			Button28.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestUserSecurityQuestions() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button29.BackColor = Color.Red
		Else
			Button29.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestDirectDepositAccount() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button30.BackColor = Color.Red
		Else
			Button30.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestDirectDepositAccounts() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button31.BackColor = Color.Red
		Else
			Button31.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestDirectDepositAccountDetail() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button32.BackColor = Color.Red
		Else
			Button32.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestDirectDepositAccountDetails() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button33.BackColor = Color.Red
		Else
			Button33.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestTransactionSchedule() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button34.BackColor = Color.Red
		Else
			Button34.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestTransactionSchedules() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button35.BackColor = Color.Red
		Else
			Button35.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestAccount() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			btnTestAccount.BackColor = Color.Red
		Else
			btnTestAccount.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestAccounts() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			btnTestAccounts.BackColor = Color.Red
		Else
			btnTestAccounts.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestAccountDetail() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button37.BackColor = Color.Red
		Else
			Button37.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestAccountDetails() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button36.BackColor = Color.Red
		Else
			Button36.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestAllocationAccount() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button39.BackColor = Color.Red
		Else
			Button39.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestAllocationAccounts() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button38.BackColor = Color.Red
		Else
			Button38.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestAllocationAccountDetail() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button40.BackColor = Color.Red
		Else
			Button40.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestAllocationAccountDetails() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button41.BackColor = Color.Red
		Else
			Button41.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestPayrollAccount() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button42.BackColor = Color.Red
		Else
			Button42.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestPayrollAccounts() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button43.BackColor = Color.Red
		Else
			Button43.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestPayrollAccountDetail() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button44.BackColor = Color.Red
		Else
			Button44.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")
		If Not TestPayrollAccountDetails() Then
			'If Not (MessageBox.Show("Employers tests failed. Continue?", "Continue", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes) Then
			'    Exit Sub
			'End If
			Button45.BackColor = Color.Red
		Else
			Button45.BackColor = Color.Green
		End If
		Log("--------------------------------------------------------------")


	End Sub


	Private Sub Button1_Click(sender As System.Object, e As System.EventArgs) Handles Button1.Click
		txtTestResults.Clear()
		If TestUser() Then
			Button1.BackColor = Color.Green
		Else
			Button1.BackColor = Color.Red
		End If

	End Sub
	Private Sub Button3_Click(sender As System.Object, e As System.EventArgs) Handles Button3.Click
		txtTestResults.Clear()
		If TestUsers() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If

	End Sub

	Private Sub Button4_Click(sender As System.Object, e As System.EventArgs) Handles Button4.Click
		txtTestResults.Clear()
		If TestAddress() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button5_Click(sender As System.Object, e As System.EventArgs) Handles Button5.Click
		txtTestResults.Clear()
		If TestEmployer() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button6_Click(sender As System.Object, e As System.EventArgs) Handles Button6.Click
		txtTestResults.Clear()
		If TestEmployers() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button7_Click(sender As System.Object, e As System.EventArgs) Handles Button7.Click
		txtTestResults.Clear()
		If TestInstitution() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button8_Click(sender As System.Object, e As System.EventArgs) Handles Button8.Click
		txtTestResults.Clear()
		If TestInstitutions() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button9_Click(sender As System.Object, e As System.EventArgs) Handles Button9.Click
		txtTestResults.Clear()
		If TestSubscriber() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button10_Click(sender As System.Object, e As System.EventArgs) Handles Button10.Click
		txtTestResults.Clear()
		If TestSubscriberOption() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button11_Click(sender As System.Object, e As System.EventArgs) Handles Button11.Click
		txtTestResults.Clear()
		If TestSubscriberOptions() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button13_Click(sender As System.Object, e As System.EventArgs) Handles Button13.Click
		txtTestResults.Clear()
		If TestUserAccountOption() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button12_Click(sender As System.Object, e As System.EventArgs) Handles Button12.Click
		txtTestResults.Clear()
		If TestUserAccountOptions() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button14_Click(sender As System.Object, e As System.EventArgs) Handles Button14.Click
		txtTestResults.Clear()
		If TestPayrollSchedule() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button15_Click(sender As System.Object, e As System.EventArgs) Handles Button15.Click
		txtTestResults.Clear()
		If TestPayrollSchedules() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button17_Click(sender As System.Object, e As System.EventArgs) Handles Button17.Click
		txtTestResults.Clear()
		If TestSubscriberAsset() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button16_Click(sender As System.Object, e As System.EventArgs) Handles Button16.Click
		txtTestResults.Clear()
		If TestSubscriberAssets() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button18_Click(sender As System.Object, e As System.EventArgs) Handles Button18.Click
		txtTestResults.Clear()
		If TestPayrollCalendarRecord() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button19_Click(sender As System.Object, e As System.EventArgs) Handles Button19.Click
		txtTestResults.Clear()
		If TestPayrollCalendar() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button20_Click(sender As System.Object, e As System.EventArgs) Handles Button20.Click
		txtTestResults.Clear()
		If TestEmployee() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button21_Click(sender As System.Object, e As System.EventArgs) Handles Button21.Click
		txtTestResults.Clear()
		If TestEmployees() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button22_Click(sender As System.Object, e As System.EventArgs) Handles Button22.Click
		txtTestResults.Clear()
		If TestBudgetCategory() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button23_Click(sender As System.Object, e As System.EventArgs) Handles Button23.Click
		txtTestResults.Clear()
		If TestBudgetCategories() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button24_Click(sender As System.Object, e As System.EventArgs) Handles Button24.Click
		txtTestResults.Clear()
		If TestBudget() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button25_Click(sender As System.Object, e As System.EventArgs) Handles Button25.Click
		txtTestResults.Clear()
		If TestBudgets() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button26_Click(sender As System.Object, e As System.EventArgs) Handles Button26.Click
		txtTestResults.Clear()
		If TestBudgetDetail() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button27_Click(sender As System.Object, e As System.EventArgs) Handles Button27.Click
		txtTestResults.Clear()
		If TestBudgetDetails() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button28_Click(sender As System.Object, e As System.EventArgs) Handles Button28.Click
		txtTestResults.Clear()
		If TestUserSecurityQuestion() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button29_Click(sender As System.Object, e As System.EventArgs) Handles Button29.Click
		txtTestResults.Clear()
		If TestUserSecurityQuestions() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button30_Click(sender As System.Object, e As System.EventArgs) Handles Button30.Click
		txtTestResults.Clear()
		If TestDirectDepositAccount() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button31_Click(sender As System.Object, e As System.EventArgs) Handles Button31.Click
		txtTestResults.Clear()
		If TestDirectDepositAccounts() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button32_Click(sender As System.Object, e As System.EventArgs) Handles Button32.Click
		txtTestResults.Clear()
		If TestDirectDepositAccountDetail() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button33_Click(sender As System.Object, e As System.EventArgs) Handles Button33.Click
		txtTestResults.Clear()
		If TestDirectDepositAccountDetails() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button34_Click(sender As System.Object, e As System.EventArgs) Handles Button34.Click
		txtTestResults.Clear()
		If TestTransactionSchedule() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button35_Click(sender As System.Object, e As System.EventArgs) Handles Button35.Click
		txtTestResults.Clear()
		If TestTransactionSchedules() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub btnTestAccount_Click(sender As System.Object, e As System.EventArgs) Handles btnTestAccount.Click
		txtTestResults.Clear()
		If TestAccount() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub btnTestAccounts_Click(sender As System.Object, e As System.EventArgs) Handles btnTestAccounts.Click
		txtTestResults.Clear()
		If TestAccounts() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub



	Private Sub frmTest_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
		Dim u As IReadOnlyUser = ObjectFactory.AuthenticateUser("rbibber", "L0bstah1")
		_token = u.UserToken

	End Sub

	Private Sub Button37_Click(sender As System.Object, e As System.EventArgs) Handles Button37.Click
		txtTestResults.Clear()
		If TestAccountDetail() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button36_Click(sender As System.Object, e As System.EventArgs) Handles Button36.Click
		txtTestResults.Clear()
		If TestAccountDetails() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button39_Click(sender As System.Object, e As System.EventArgs) Handles Button39.Click
		txtTestResults.Clear()
		If TestAllocationAccount() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button38_Click(sender As System.Object, e As System.EventArgs) Handles Button38.Click
		txtTestResults.Clear()
		If TestAllocationAccounts() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button40_Click(sender As System.Object, e As System.EventArgs) Handles Button40.Click
		txtTestResults.Clear()
		If TestAllocationAccountDetail() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button41_Click(sender As System.Object, e As System.EventArgs) Handles Button41.Click
		txtTestResults.Clear()
		If TestAllocationAccountDetails() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button42_Click(sender As System.Object, e As System.EventArgs) Handles Button42.Click
		txtTestResults.Clear()
		If TestPayrollAccount() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button43_Click(sender As System.Object, e As System.EventArgs) Handles Button43.Click
		txtTestResults.Clear()
		If TestPayrollAccounts() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button44_Click(sender As System.Object, e As System.EventArgs) Handles Button44.Click
		txtTestResults.Clear()
		If TestPayrollAccountDetail() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub

	Private Sub Button45_Click(sender As System.Object, e As System.EventArgs) Handles Button45.Click
		txtTestResults.Clear()
		If TestPayrollAccountDetails() Then
			sender.BackColor = Color.Green
		Else
			sender.BackColor = Color.Red
		End If
	End Sub
End Class
