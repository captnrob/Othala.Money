

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces

<Serializable()>
Public Class PayrollAccountDetails
    Inherits Core.Library.OthalaBusinessListBase
    Implements IPayrollAccountDetails



    Private _UserID As Integer
    Private _PayrollAccountID As Integer

    Public Sub New(iUserId As Integer)
        MyBase.New()
        _UserID = iUserId
        _PayrollAccountID = 0
        _loadSpName = "PayrollAccountDetails_Get"
    End Sub

    Public Property PayrollAccountID As Integer Implements Interfaces.IPayrollAccountDetails.PayrollAccountID
        Get
            Return _PayrollAccountID
        End Get
        Set(value As Integer)
            _PayrollAccountID = value
        End Set
    End Property

    Public Overrides ReadOnly Property Item(ByVal index As Integer) As Othala.Core.Interfaces.IOthalaBusinessBase
        Get
            Return CType(MyBase.Item(index), IPayrollAccountDetail)
        End Get
    End Property

    Public Overloads Overrides Sub DataSaved(ds As System.Data.DataSet)
        If ds.Tables.Count > 0 Then
            For Each r As DataRow In ds.Tables(0).Rows
                AddItem(New PayrollAccountDetail(r, _UserID))
            Next
        End If
    End Sub

    Public Overloads Overrides Sub DataSaved(dr As System.Data.IDataReader)
        Dim lr As PayrollAccountDetail
        Dim iRecordCount As Integer = 0
        While dr.Read
            If Me._id = 0 Then Me._id = dr.Item("PayrollAccountDetailID")
            lr = Me.FindByID(dr.Item("PayrollAccountDetailID"))
            If lr IsNot Nothing Then
                lr.DataSaved(dr.Item("PayrollAccountDetailID"))
            End If
            iRecordCount += 1
        End While
        Me._isDirty = False
        Me._isNew = False

    End Sub

    Public Overloads Overrides Sub LoadData(ds As System.Data.DataSet)
        Dim acct As PayrollAccountDetail
        If ds.Tables.Count > 0 AndAlso ds.Tables(0).Rows.Count > 0 Then

            For Each dr As DataRow In ds.Tables(0).Rows
                acct = New PayrollAccountDetail(_UserID)
                acct.LoadData(dr)
                Me.AddItem(acct)
            Next

        End If
    End Sub


    Public Overrides ReadOnly Property LoadParameters As System.Collections.Generic.List(Of Core.Interfaces.IOthalaDataParameter)
        Get
            Dim lstParams As New List(Of IOthalaDataParameter)

            lstParams.Add(New Othala.Common.OthalaDataParameter("@PayrollAccountID", _PayrollAccountID))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@UserID", _UserID))


            Return lstParams
        End Get
    End Property

End Class
