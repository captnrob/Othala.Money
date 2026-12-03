Imports Othala.Common
Imports Othala.Money.Interfaces
Imports Othala.Money.Server


Public Class OthalaMoneyHome


	Private Sub OthalaMoneyHome_Load(sender As Object, e As EventArgs) Handles MyBase.Load
		ShowCashAssetsWidget
		ShowPhysicalAssetsWidget




	End Sub

#Region "Cash Assets Widget"

	Private Sub ShowCashAssetsWidget
		Try
			'Load Cash Assets widget
			Dim AllAccounts As IReadOnlyAccounts
			Dim TotalCash As Double = 0

			AllAccounts = ObjectFactory.CreateNewReadOnlyBusinessListObject(
				ObjectFactory.BusinessListObjectType.Accounts, AuthUser.UserToken)

			AllAccounts = ObjectFactory.LoadReadOnlyBusinessListObject(AllAccounts, AuthUser.UserToken)

			Dim Query = From Acct As IReadOnlyAccount In AllAccounts
						Where (Acct.AccountTypeID = AccountTypes.Checking Or Acct.AccountTypeID = AccountTypes.Savings) And Acct.AccountStatus = AccountStatuses.Active
						Select Acct

			'Dim CashAssetsList as ListView = CashAssetsPanel.Controls.item(CashAssetsPanel.Controls.IndexOfKey("CashAssetsList"))
			Dim ListItem As ListViewItem
			Dim SubItem As ListViewItem.ListViewSubItem
			For Each a As IReadOnlyAccount In Query
				ListItem = New ListViewItem(a.AccountName)
				ListItem.Tag = a.AccountID
				SubItem = New ListViewItem.ListViewSubItem(ListItem, a.AccountBalance.ToString(CURRENCYFORMAT_NOSIGN))
				SubItem.Tag = a.AccountTypeID
				ListItem.SubItems.Add(SubItem)
				CashAssetsList.Items.Add(ListItem)
				TotalCash += a.AccountBalance

			Next a

			If CashAssetsList.Items.Count > 0 Then
				CashAssetsList.Height = (CashAssetsList.Items.Count * CashAssetsList.GetItemRect(0).Height) + 5
			End If

			CashAssetsList.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent)
			CashAssetsList.Width = CashAssetsList.Columns(0).Width + CashAssetsList.Columns(1).Width
			CashAssetsList.Left = (CashAssetsPanel.Width / 2) - (CashAssetsList.Width / 2)
			CashAssetsPanelInner.Top = CashAssetsList.Height + CashAssetsList.Top
			CashAssetsPanelInner.Left = -1
			CashAssetsPanelInner.Width = CashAssetsPanel.Width + 1
			CashAssetsPanel.Height = CashAssetsList.Height + CashAssetsList.Top + CashAssetsPanelInner.Height
			TotalCashLabel.Text = TotalCash.ToString(CURRENCYFORMAT_SIGN)
			TotalCashLabel.Left = (CashAssetsList.Left + CashAssetsList.Width) - CashAssetsList.Columns(1).Width - 10
			TotalLabel.Left = TotalCashLabel.Left - TotalLabel.Width - 5
			AllAccounts = Nothing
		Catch sqlEx As DBConnectionException
			MessageBox.Show(
				"Error connecting to database. Please check your Internet connection.",
				"Unable to Connect",
				MessageBoxButtons.OK,
				MessageBoxIcon.Error)
		Catch SessionEx As SessionException
			MessageBox.Show(
				"Session is expired. Please Log In.",
				"Session Expired",
				MessageBoxButtons.OK,
				MessageBoxIcon.Warning)

			SessionActive = False
			OthalaMoneyMain.ShowLogin
		Catch ex As Exception
			MessageBox.Show(
				ex.Message,
				ex.Source,
				MessageBoxButtons.OK,
				MessageBoxIcon.Error)
		End Try
	End Sub

	Private Sub CashAssetsList_ItemActivate(sender As Object, e As EventArgs) Handles CashAssetsList.ItemActivate

		Dim CashAssetsList As ListView = sender

		Dim li As ListViewItem = CashAssetsList.SelectedItems(0)
		Dim si As ListViewItem.ListViewSubItem = li.SubItems(1)
		OthalaMoneyMain.ShowAccount(li.Tag, si.Tag)

		CashAssetsList.SelectedItems.Clear


	End Sub
#End Region

#Region "Physical Assets Widget"

	Private Sub ShowPhysicalAssetsWidget
		Try
			'Load Cash Assets widget
			Dim Assets As IReadOnlySubscriberAssets = ObjectFactory.CreateNewReadOnlyBusinessListObject(
				ObjectFactory.BusinessListObjectType.SubscriberAssets, AuthUser.UserToken)
			Dim TotalAssets As Double = 0

			Assets = ObjectFactory.LoadReadOnlyBusinessListObject(Assets, AuthUser.UserToken)


			Dim ListItem As ListViewItem
			Dim SubItem As ListViewItem.ListViewSubItem
			For Each a As IReadOnlySubscriberAsset In Assets
				ListItem = New ListViewItem(a.AssetName)
				ListItem.Tag = a.AssetID
				SubItem = New ListViewItem.ListViewSubItem(ListItem, a.AssetValue.ToString(CURRENCYFORMAT_NOSIGN))
				ListItem.SubItems.Add(SubItem)
				PhysicalAssetsList.Items.Add(ListItem)
				TotalAssets += a.AssetValue

			Next a

			If PhysicalAssetsList.Items.Count > 0 Then
				PhysicalAssetsList.Height = (PhysicalAssetsList.Items.Count * PhysicalAssetsList.GetItemRect(0).Height) + 5
			End If

			PhysicalAssetsList.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent)
			PhysicalAssetsList.Width = PhysicalAssetsList.Columns(0).Width + PhysicalAssetsList.Columns(1).Width
			PhysicalAssetsList.Left = (PhysicalAssetsPanel.Width / 2) - (PhysicalAssetsList.Width / 2)
			PhysicalAssetsInnerPanel.Top = PhysicalAssetsList.Height + PhysicalAssetsList.Top
			PhysicalAssetsInnerPanel.Left = -1
			PhysicalAssetsInnerPanel.Width = PhysicalAssetsPanel.Width + 1
			PhysicalAssetsPanel.Height = PhysicalAssetsList.Height + PhysicalAssetsList.Top + PhysicalAssetsInnerPanel.Height
			TotalAssetsLabel.Text = TotalAssets.ToString(CURRENCYFORMAT_SIGN)
			TotalAssetsLabel.Left = (PhysicalAssetsList.Left + PhysicalAssetsList.Width) - PhysicalAssetsList.Columns(1).Width - 10
			TotalLabel2.Left = TotalAssetsLabel.Left - TotalLabel2.Width - 5
			PhysicalAssetsPanel.Top = CashAssetsPanel.Top + CashAssetsPanel.Height + 25
			Assets = Nothing
		Catch sqlEx As DBConnectionException
			MessageBox.Show(
				"Error connecting to database. Please check your Internet connection.",
				"Unable to Connect",
				MessageBoxButtons.OK,
				MessageBoxIcon.Error)
		Catch SessionEx As SessionException 
			MessageBox.Show(
				"Session is expired. Please Log In.",
				"Session Expired",
				MessageBoxButtons.OK,
				MessageBoxIcon.Warning)
			
			SessionActive = False 
			OthalaMoneyMain.ShowLogin 
		Catch ex As Exception
			MessageBox.Show(
				ex.Message,
				ex.Source,
				MessageBoxButtons.OK,
				MessageBoxIcon.Error)
		End Try
	End Sub

#End Region

End Class