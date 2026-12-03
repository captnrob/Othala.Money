Imports Othala.Money.Interfaces
Imports Othala.Money.Server
Imports Othala.Common
Imports Othala.Core.Interfaces.Enumerations

Public Class SignUp
	Inherits HomeBasePage

	Private _Users As IReadOnlyUsers


	Protected Sub Page_Load(ByVal sender As Object, ByVal e As EventArgs) Handles Me.Load

		Try
			Dim navbutton As HtmlGenericControl = Master.FindControl("SignUpNavButton")

			navbutton.Visible = False

			If AuthUser IsNot Nothing Then
				Response.Redirect("~/Summary", False)
				Context.ApplicationInstance.CompleteRequest()
				Return
			End If

			If Not IsPostBack Then
				LoadStatesDropdown()

			End If
			GetUsers()
		Catch sessionExpired As SessionException
			Response.Redirect("~/SessionIsExpired", False)
		Catch ex As Exception
			System.Diagnostics.Trace.TraceError("Sign-up page load error: {0}", ex)
			ShowErrorMessage(Me.result_msg, "The sign-up page couldn't be loaded. Please try again in a few minutes.")

		End Try

	End Sub

	Private Sub GetUsers()
		Dim token As IUserToken = ObjectFactory.GetAdminToken()
		_Users = ObjectFactory.CreateNewReadOnlyBusinessListObject(ObjectFactory.BusinessListObjectType.Users, token)
		_Users = ObjectFactory.LoadReadOnlyBusinessListObject(_Users, token)

	End Sub

	Protected Sub btnSignup_Click(ByVal sender As Object, ByVal e As System.EventArgs)
		Try
			If Page.IsValid Then


				Dim token As IUserToken = ObjectFactory.GetAdminToken()

				Dim objSubscriber As ISubscriber = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.Subscriber, token)
				Dim objUser As IUser = ObjectFactory.CreateNewBusinessObject(ObjectFactory.BusinessObjectType.User, token)

				With objSubscriber
					.Address.AddressStreet1 = txtAddress1.Text
					.Address.AddressStreet2 = txtAddress2.Text
					.Address.AddressCity = txtCity.Text
					.Address.AddressState = ddlState.SelectedItem.Text
					.Address.AddressZip = txtZipCode.Text
					.FirstName = txtFirstName.Text
					.LastName = txtLastName.Text
					.SubscriptionLevel = SubscriptionLevels.Trial

				End With

				If objSubscriber.IsValid Then
					objSubscriber = ObjectFactory.SaveBusinessObject(objSubscriber, token)
					With objUser
						.UserEmailAddress = txtEmailAddress.Text
						.UserAccountName = txtUserName.Text
						.UserFirstName = objSubscriber.FirstName
						.UserLastName = objSubscriber.LastName
						.UserRoleID = UserRoles.Owner
						.SubscriberID = objSubscriber.Id
						.UserLoginName = txtUserName.Text

					End With

					objUser.ChangePassword(txtPassword.Text)

					If objUser.IsValid Then
						objUser = ObjectFactory.SaveBusinessObject(objUser, token)
						ShowInfoMessage(Me.result_msg, "Subscriber info saved")
						'todo: send user a confirmation email with login link
						SendEmail()
					Else
						ShowErrorMessage(Me.result_msg, String.Format("Invalid User Data: {0}", objUser.ValidationErrors))
					End If
				Else
					ShowErrorMessage(Me.result_msg, String.Format("Invalid Subscriber Data: {0}", objSubscriber.ValidationErrors))
				End If
			End If
		Catch sessionExpired As SessionException
			Response.Redirect("SessionExpired.aspx", False)
		Catch ex As Exception
			ShowErrorMessage(Me.result_msg, String.Format("An Error Occurred during sign up: {0}", ex.Message))
		End Try
	End Sub

	Private Sub LoadStatesDropdown()
		Dim StatesLookup As OthalaLookupList = ObjectFactory.GetLoadedLookup("StateAbbr")

		If StatesLookup IsNot Nothing Then
			StatesLookup.sortOnText(SortType.Ascending)

			For Each r As OthalaLookupRow In StatesLookup

				Dim li As New ListItem(r.LookupText, r.LookupValue)
				ddlState.Items.Add(li)
			Next
		End If

	End Sub

	Public Sub ShowErrorMessage(ctrl As Label, message As String)
		ctrl.Visible = True
		ctrl.CssClass = "label label-danger"
		ctrl.Text = message
	End Sub
	Public Sub ClearMessage(ctrl As Label)

		ctrl.Visible = False
		ctrl.CssClass = ""
		ctrl.Text = String.Empty
	End Sub
	Public Sub ShowInfoMessage(ctrl As Label, message As String)
		ctrl.Visible = True
		ctrl.CssClass = "label label-info"
		ctrl.Text = message
	End Sub

	Protected Sub CustomValidator1_ServerValidate(source As Object, args As ServerValidateEventArgs)
		args.IsValid = (_Users.FindByUserName(args.Value) Is Nothing)
	End Sub

	Protected Sub CustomValidator3_ServerValidate(source As Object, args As ServerValidateEventArgs)
		args.IsValid = (_Users.FindByEmailAddress(args.Value) Is Nothing)
	End Sub

	Protected Sub SendEmail()
		Try
			CommonFunctions.SendMail("rbibber@gmail.com", "noreply@othalasolutions.com", "test", "test")

		Catch ex As Exception
			System.Diagnostics.Trace.TraceError("Sign-up email error: {0}", ex)
			ShowErrorMessage(result_msg, "The confirmation email couldn't be sent.")
		End Try

	End Sub
End Class