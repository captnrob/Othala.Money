<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class OthalaMoneyHome
	Inherits System.Windows.Forms.Form

	'Form overrides dispose to clean up the component list.
	<System.Diagnostics.DebuggerNonUserCode()> _
	Protected Overrides Sub Dispose(ByVal disposing As Boolean)
		Try
			If disposing AndAlso components IsNot Nothing Then
				components.Dispose()
			End If
		Finally
			MyBase.Dispose(disposing)
		End Try
	End Sub

	'Required by the Windows Form Designer
	Private components As System.ComponentModel.IContainer

	'NOTE: The following procedure is required by the Windows Form Designer
	'It can be modified using the Windows Form Designer.  
	'Do not modify it using the code editor.
	<System.Diagnostics.DebuggerStepThrough()> _
	Private Sub InitializeComponent()
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(OthalaMoneyHome))
		Me.CashAssetsList = New System.Windows.Forms.ListView()
		Me.ColumnHeader1 = CType(New System.Windows.Forms.ColumnHeader(),System.Windows.Forms.ColumnHeader)
		Me.ColumnHeader2 = CType(New System.Windows.Forms.ColumnHeader(),System.Windows.Forms.ColumnHeader)
		Me.CashAssetsPanel = New MetroFramework.Controls.MetroPanel()
		Me.CashAssetsPanelInner = New System.Windows.Forms.Panel()
		Me.TotalCashLabel = New System.Windows.Forms.Label()
		Me.TotalLabel = New System.Windows.Forms.Label()
		Me.Label1 = New System.Windows.Forms.Label()
		Me.PhysicalAssetsPanel = New MetroFramework.Controls.MetroPanel()
		Me.PhysicalAssetsInnerPanel = New System.Windows.Forms.Panel()
		Me.TotalAssetsLabel = New System.Windows.Forms.Label()
		Me.TotalLabel2 = New System.Windows.Forms.Label()
		Me.PhysicalAssetsList = New System.Windows.Forms.ListView()
		Me.ColumnHeader3 = CType(New System.Windows.Forms.ColumnHeader(),System.Windows.Forms.ColumnHeader)
		Me.ColumnHeader4 = CType(New System.Windows.Forms.ColumnHeader(),System.Windows.Forms.ColumnHeader)
		Me.Label4 = New System.Windows.Forms.Label()
		Me.CashAssetsPanel.SuspendLayout
		Me.CashAssetsPanelInner.SuspendLayout
		Me.PhysicalAssetsPanel.SuspendLayout
		Me.PhysicalAssetsInnerPanel.SuspendLayout
		Me.SuspendLayout
		'
		'CashAssetsList
		'
		Me.CashAssetsList.Activation = System.Windows.Forms.ItemActivation.OneClick
		Me.CashAssetsList.AutoArrange = false
		Me.CashAssetsList.BorderStyle = System.Windows.Forms.BorderStyle.None
		Me.CashAssetsList.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnHeader1, Me.ColumnHeader2})
		Me.CashAssetsList.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None
		Me.CashAssetsList.HideSelection = false
		Me.CashAssetsList.HoverSelection = true
		Me.CashAssetsList.LabelWrap = false
		Me.CashAssetsList.Location = New System.Drawing.Point(19, 40)
		Me.CashAssetsList.MultiSelect = false
		Me.CashAssetsList.Name = "CashAssetsList"
		Me.CashAssetsList.Scrollable = false
		Me.CashAssetsList.ShowGroups = false
		Me.CashAssetsList.Size = New System.Drawing.Size(166, 48)
		Me.CashAssetsList.TabIndex = 3
		Me.CashAssetsList.UseCompatibleStateImageBehavior = false
		Me.CashAssetsList.View = System.Windows.Forms.View.Details
		'
		'ColumnHeader1
		'
		Me.ColumnHeader1.Text = ""
		Me.ColumnHeader1.Width = 120
		'
		'ColumnHeader2
		'
		Me.ColumnHeader2.Text = ""
		Me.ColumnHeader2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
		Me.ColumnHeader2.Width = 120
		'
		'CashAssetsPanel
		'
		Me.CashAssetsPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
		Me.CashAssetsPanel.Controls.Add(Me.CashAssetsPanelInner)
		Me.CashAssetsPanel.Controls.Add(Me.CashAssetsList)
		Me.CashAssetsPanel.Controls.Add(Me.Label1)
		Me.CashAssetsPanel.HorizontalScrollbarBarColor = true
		Me.CashAssetsPanel.HorizontalScrollbarHighlightOnWheel = false
		Me.CashAssetsPanel.HorizontalScrollbarSize = 10
		Me.CashAssetsPanel.Location = New System.Drawing.Point(20, 20)
		Me.CashAssetsPanel.Name = "CashAssetsPanel"
		Me.CashAssetsPanel.Size = New System.Drawing.Size(204, 220)
		Me.CashAssetsPanel.TabIndex = 0
		Me.CashAssetsPanel.VerticalScrollbarBarColor = true
		Me.CashAssetsPanel.VerticalScrollbarHighlightOnWheel = false
		Me.CashAssetsPanel.VerticalScrollbarSize = 10
		'
		'CashAssetsPanelInner
		'
		Me.CashAssetsPanelInner.BackColor = System.Drawing.Color.Transparent
		Me.CashAssetsPanelInner.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
		Me.CashAssetsPanelInner.Controls.Add(Me.TotalCashLabel)
		Me.CashAssetsPanelInner.Controls.Add(Me.TotalLabel)
		Me.CashAssetsPanelInner.Location = New System.Drawing.Point(0, 194)
		Me.CashAssetsPanelInner.Name = "CashAssetsPanelInner"
		Me.CashAssetsPanelInner.Size = New System.Drawing.Size(199, 25)
		Me.CashAssetsPanelInner.TabIndex = 6
		'
		'TotalCashLabel
		'
		Me.TotalCashLabel.AutoSize = true
		Me.TotalCashLabel.BackColor = System.Drawing.Color.Transparent
		Me.TotalCashLabel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
		Me.TotalCashLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9!, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.TotalCashLabel.Location = New System.Drawing.Point(116, 0)
		Me.TotalCashLabel.Name = "TotalCashLabel"
		Me.TotalCashLabel.Size = New System.Drawing.Size(41, 15)
		Me.TotalCashLabel.TabIndex = 5
		Me.TotalCashLabel.Text = "$ 0.00"
		'
		'TotalLabel
		'
		Me.TotalLabel.AutoSize = true
		Me.TotalLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.TotalLabel.Location = New System.Drawing.Point(36, 0)
		Me.TotalLabel.Name = "TotalLabel"
		Me.TotalLabel.Size = New System.Drawing.Size(43, 15)
		Me.TotalLabel.TabIndex = 4
		Me.TotalLabel.Text = "Total:"
		'
		'Label1
		'
		Me.Label1.BackColor = System.Drawing.SystemColors.ControlDark
		Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
		Me.Label1.CausesValidation = false
		Me.Label1.Dock = System.Windows.Forms.DockStyle.Top
		Me.Label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
		Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.Label1.Location = New System.Drawing.Point(0, 0)
		Me.Label1.Name = "Label1"
		Me.Label1.Size = New System.Drawing.Size(202, 23)
		Me.Label1.TabIndex = 2
		Me.Label1.Text = "Cash Assets"
		Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		'
		'PhysicalAssetsPanel
		'
		Me.PhysicalAssetsPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
		Me.PhysicalAssetsPanel.Controls.Add(Me.PhysicalAssetsInnerPanel)
		Me.PhysicalAssetsPanel.Controls.Add(Me.PhysicalAssetsList)
		Me.PhysicalAssetsPanel.Controls.Add(Me.Label4)
		Me.PhysicalAssetsPanel.HorizontalScrollbarBarColor = true
		Me.PhysicalAssetsPanel.HorizontalScrollbarHighlightOnWheel = false
		Me.PhysicalAssetsPanel.HorizontalScrollbarSize = 10
		Me.PhysicalAssetsPanel.Location = New System.Drawing.Point(21, 256)
		Me.PhysicalAssetsPanel.Name = "PhysicalAssetsPanel"
		Me.PhysicalAssetsPanel.Size = New System.Drawing.Size(204, 220)
		Me.PhysicalAssetsPanel.TabIndex = 1
		Me.PhysicalAssetsPanel.VerticalScrollbarBarColor = true
		Me.PhysicalAssetsPanel.VerticalScrollbarHighlightOnWheel = false
		Me.PhysicalAssetsPanel.VerticalScrollbarSize = 10
		'
		'PhysicalAssetsInnerPanel
		'
		Me.PhysicalAssetsInnerPanel.BackColor = System.Drawing.Color.Transparent
		Me.PhysicalAssetsInnerPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
		Me.PhysicalAssetsInnerPanel.Controls.Add(Me.TotalAssetsLabel)
		Me.PhysicalAssetsInnerPanel.Controls.Add(Me.TotalLabel2)
		Me.PhysicalAssetsInnerPanel.Location = New System.Drawing.Point(0, 194)
		Me.PhysicalAssetsInnerPanel.Name = "PhysicalAssetsInnerPanel"
		Me.PhysicalAssetsInnerPanel.Size = New System.Drawing.Size(199, 25)
		Me.PhysicalAssetsInnerPanel.TabIndex = 6
		'
		'TotalAssetsLabel
		'
		Me.TotalAssetsLabel.AutoSize = true
		Me.TotalAssetsLabel.BackColor = System.Drawing.Color.Transparent
		Me.TotalAssetsLabel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
		Me.TotalAssetsLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 9!, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.TotalAssetsLabel.Location = New System.Drawing.Point(116, 0)
		Me.TotalAssetsLabel.Name = "TotalAssetsLabel"
		Me.TotalAssetsLabel.Size = New System.Drawing.Size(41, 15)
		Me.TotalAssetsLabel.TabIndex = 5
		Me.TotalAssetsLabel.Text = "$ 0.00"
		'
		'TotalLabel2
		'
		Me.TotalLabel2.AutoSize = true
		Me.TotalLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.TotalLabel2.Location = New System.Drawing.Point(36, 0)
		Me.TotalLabel2.Name = "TotalLabel2"
		Me.TotalLabel2.Size = New System.Drawing.Size(43, 15)
		Me.TotalLabel2.TabIndex = 4
		Me.TotalLabel2.Text = "Total:"
		'
		'PhysicalAssetsList
		'
		Me.PhysicalAssetsList.AutoArrange = false
		Me.PhysicalAssetsList.BorderStyle = System.Windows.Forms.BorderStyle.None
		Me.PhysicalAssetsList.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnHeader3, Me.ColumnHeader4})
		Me.PhysicalAssetsList.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None
		Me.PhysicalAssetsList.LabelWrap = false
		Me.PhysicalAssetsList.Location = New System.Drawing.Point(19, 40)
		Me.PhysicalAssetsList.MultiSelect = false
		Me.PhysicalAssetsList.Name = "PhysicalAssetsList"
		Me.PhysicalAssetsList.Scrollable = false
		Me.PhysicalAssetsList.ShowGroups = false
		Me.PhysicalAssetsList.Size = New System.Drawing.Size(166, 48)
		Me.PhysicalAssetsList.TabIndex = 3
		Me.PhysicalAssetsList.TabStop = false
		Me.PhysicalAssetsList.UseCompatibleStateImageBehavior = false
		Me.PhysicalAssetsList.View = System.Windows.Forms.View.Details
		'
		'ColumnHeader3
		'
		Me.ColumnHeader3.Text = ""
		Me.ColumnHeader3.Width = 120
		'
		'ColumnHeader4
		'
		Me.ColumnHeader4.Text = ""
		Me.ColumnHeader4.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
		Me.ColumnHeader4.Width = 120
		'
		'Label4
		'
		Me.Label4.BackColor = System.Drawing.SystemColors.ControlDark
		Me.Label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
		Me.Label4.CausesValidation = false
		Me.Label4.Dock = System.Windows.Forms.DockStyle.Top
		Me.Label4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
		Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 12!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.Label4.Location = New System.Drawing.Point(0, 0)
		Me.Label4.Name = "Label4"
		Me.Label4.Size = New System.Drawing.Size(202, 23)
		Me.Label4.TabIndex = 2
		Me.Label4.Text = "Physical Assets"
		Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		'
		'OthalaMoneyHome
		'
		Me.AllowDrop = true
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.AutoScroll = true
		Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"),System.Drawing.Image)
		Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
		Me.ClientSize = New System.Drawing.Size(918, 673)
		Me.ControlBox = false
		Me.Controls.Add(Me.PhysicalAssetsPanel)
		Me.Controls.Add(Me.CashAssetsPanel)
		Me.DoubleBuffered = true
		Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
		Me.Name = "OthalaMoneyHome"
		Me.ShowIcon = false
		Me.ShowInTaskbar = false
		Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
		Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
		Me.CashAssetsPanel.ResumeLayout(false)
		Me.CashAssetsPanelInner.ResumeLayout(false)
		Me.CashAssetsPanelInner.PerformLayout
		Me.PhysicalAssetsPanel.ResumeLayout(false)
		Me.PhysicalAssetsInnerPanel.ResumeLayout(false)
		Me.PhysicalAssetsInnerPanel.PerformLayout
		Me.ResumeLayout(false)

End Sub

	Friend WithEvents CashAssetsPanel As MetroFramework.Controls.MetroPanel
	Friend WithEvents Label1 As Label
	Friend WithEvents ColumnHeader1 As ColumnHeader
	Friend WithEvents ColumnHeader2 As ColumnHeader
	Friend WithEvents TotalCashLabel As Label
	Friend WithEvents TotalLabel As Label
	Friend WithEvents CashAssetsPanelInner As Panel
	Friend WithEvents CashAssetsList As ListView
	Friend WithEvents PhysicalAssetsPanel As MetroFramework.Controls.MetroPanel
	Friend WithEvents PhysicalAssetsInnerPanel As Panel
	Friend WithEvents TotalAssetsLabel As Label
	Friend WithEvents TotalLabel2 As Label
	Friend WithEvents PhysicalAssetsList As ListView
	Friend WithEvents ColumnHeader3 As ColumnHeader
	Friend WithEvents ColumnHeader4 As ColumnHeader
	Friend WithEvents Label4 As Label
End Class
