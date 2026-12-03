

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces

<Serializable()>
Public Class DirectDepositAccountDetails
    Inherits Core.Library.OthalaBusinessListBase
    Implements IDirectDepositAccountDetails



    Private _DirectDepositAccountID As Integer
    Private _UserID As Integer

    Public Sub New(iUserId As Integer)
        MyBase.New()
        _loadSpName = "DirectDepositAccountDetails_Get"
        _UserID = iUserId
    End Sub

    Public Overrides ReadOnly Property Item(ByVal index As Integer) As Othala.Core.Interfaces.IOthalaBusinessBase
        Get
            Return CType(MyBase.Item(index), IDirectDepositAccountDetail)
        End Get
    End Property

    Public Overloads Overrides Sub DataSaved(ds As System.Data.DataSet)
        If ds.Tables.Count > 0 Then
            For Each r As DataRow In ds.Tables(0).Rows
                AddItem(New DirectDepositAccountDetail(r, _UserID))
            Next
        End If
    End Sub

    Public Overloads Overrides Sub DataSaved(dr As System.Data.IDataReader)
        Dim lr As DirectDepositAccountDetail
        Dim iRecordCount As Integer = 0
        While dr.Read
            If Me._id = 0 Then Me._id = dr.Item("DirectDepositAccountDetailID")
            lr = Me.FindByID(dr.Item("DirectDepositAccountDetailID"))
            If lr IsNot Nothing Then
                lr.DataSaved(dr.Item("DirectDepositAccountDetailID"))
            End If
            iRecordCount += 1
        End While
        Me._isDirty = False
        Me._isNew = False
        If iRecordCount = 0 Then
            Throw New Exception("Error in DirectDepositAccountDetails_DataSaved: No data returned")
        End If
    End Sub

    Public Overloads Overrides Sub LoadData(ds As System.Data.DataSet)
        Dim acct As DirectDepositAccountDetail
        If ds.Tables.Count > 0 AndAlso ds.Tables(0).Rows.Count > 0 Then

            For Each dr As DataRow In ds.Tables(0).Rows
                acct = New DirectDepositAccountDetail(_UserID)
                acct.LoadData(dr)
                Me.AddItem(acct)
            Next
            'Else
            '    Throw New Exception("Error in DirectDepositAccountDetails_LoadData: No data to load.")
        End If
    End Sub

    Public Sub SetDirectDepositAccountID(iDirectDepositAccountID As Integer) Implements Interfaces.IDirectDepositAccountDetails.SetDirectDepositAccountID
        _DirectDepositAccountID = iDirectDepositAccountID
    End Sub

    Public ReadOnly Property DirectDepositAccountID As Object Implements Interfaces.IDirectDepositAccountDetails.DirectDepositAccountID
        Get
            Return _DirectDepositAccountID
        End Get
    End Property
    Public Overrides ReadOnly Property LoadParameters As System.Collections.Generic.List(Of Core.Interfaces.IOthalaDataParameter)
        Get
            Dim lstParams As New List(Of IOthalaDataParameter)

            lstParams.Add(New Othala.Common.OthalaDataParameter("@DirectDepositAccountID", _DirectDepositAccountID))



            Return lstParams
        End Get
    End Property

End Class
