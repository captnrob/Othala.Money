Imports Othala.Money.Interfaces
Imports Othala.Money.Server
Imports Othala.Common


Public Class Login
	Public Event Authenticated

	Private Sub Login_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
		grpLogin.Left = (Me.Width/2) - (grpLogin.Width/2)
		grpLogin.Top = (Me.Height/2) - (grpLogin.Height/2)
	End Sub

	Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
		Try

			AuthUser = ObjectFactory.AuthenticateUser(
				txtUserName.Text,
				txtPassword.Text)

			If Not AuthUser.IsAuthenticated Then
				MessageBox.Show(
					Me,
					"Incorrect user name or password.",
					"Login Failed", 
					MessageBoxButtons.OK, 
					MessageBoxIcon.Stop)
			Else
				If AuthUser.MustChangePassword Then
				
					ChangePassword
				Else
					RaiseEvent Authenticated
					Me.Hide  
				End If
			End If
		Catch sqlEx As DBConnectionException
			MessageBox.Show(
				"Error connecting to database. Please check your Internet connection.",
				"Unable to Connect",
				MessageBoxButtons.OK,
				MessageBoxIcon.Error)
		Catch ex As Exception
			MessageBox.Show(
				ex.Message,
				ex.Source,
				MessageBoxButtons.OK,
				MessageBoxIcon.Error)
		End Try
	End Sub

	Private Sub ChangePassword
		grpChangePassword.Location = grpLogin.Location 
		grpLogin.Visible = False
		grpChangePassword.Visible = True

	End Sub

	Private Sub btnChangePassword_Click(sender As Object, e As EventArgs) Handles btnChangePassword.Click
		Try
			If txtNewPassword.Text = txtConfirmPassword.Text Then
				Dim User As IUser = ObjectFactory.GetLoadedBusinessObject(
					ObjectFactory.BusinessObjectType.User,
					AuthUser.UserAccountID,
					AuthUser.UserToken)

				User.ChangePassword(txtNewPassword.Text)

				If User.IsValid Then
					ObjectFactory.SaveBusinessObject(
						User, 
						AuthUser.UserToken)

					RaiseEvent Authenticated
					Me.Hide
				else
					MessageBox.Show(
						User.ValidationErrors,
						"Invalid Password",
						MessageBoxButtons.OK, 
						MessageBoxIcon.Information)

					txtNewPassword.Text=""
					txtConfirmPassword.Text=""
					txtNewPassword.Select
				End If

				User = Nothing
			
			Else
				MessageBox.Show(
					"Passwords do not match.",
					"Invalid Entry",
					MessageBoxButtons.OK, 
					MessageBoxIcon.Information)

				txtNewPassword.Text=""
				txtConfirmPassword.Text=""
				txtNewPassword.Select
			End If
		Catch sqlEx As DBConnectionException
			MessageBox.Show(
				"Error connecting to database. Please check your Internet connection.",
				"Unable to Connect",
				MessageBoxButtons.OK,
				MessageBoxIcon.Error)
		Catch ex As Exception
			MessageBox.Show(
				ex.Message,
				ex.Source,
				MessageBoxButtons.OK,
				MessageBoxIcon.Error)
		End Try
	End Sub
End Class