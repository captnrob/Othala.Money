

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces

<Serializable()>
Public Class ReadOnlyPayrollAccountDetails
    Inherits OthalaReadOnlyBusinessListBase
    Implements IReadOnlyPayrollAccountDetails

    Private _UserID As Integer
    Private _PayrollAccountID As Integer

    Public Sub New(iUserId As Integer)
        MyBase.New()
        _UserID = iUserId
        _PayrollAccountID = 0
        _loadSpName = "PayrollAccountDetails_Get"
    End Sub



    Public Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
        If ds.Tables.Count > 0 AndAlso ds.Tables(0).Rows.Count > 0 Then
            For Each dr As DataRow In ds.Tables(0).Rows

                Me._readOnlylist.Add(New ReadOnlyPayrollAccountDetail(dr, _UserID))
            Next
        End If
    End Sub


    Private Shared Function SortByID(ByVal x As IOthalaReadOnlyBusinessBase, ByVal y As IOthalaReadOnlyBusinessBase) As Integer
        Return CType(x, Othala.Money.Interfaces.IReadOnlyPayrollAccountDetail).PayrollAccountDetailID.CompareTo(CType(y, Othala.Money.Interfaces.IReadOnlyPayrollAccountDetail).PayrollAccountDetailID)
    End Function

    Private Shared Function SortByIDDesc(ByVal x As IOthalaReadOnlyBusinessBase, ByVal y As IOthalaReadOnlyBusinessBase) As Integer
        Return CType(y, Othala.Money.Interfaces.IReadOnlyPayrollAccountDetail).PayrollAccountDetailID.CompareTo(CType(x, Othala.Money.Interfaces.IReadOnlyPayrollAccountDetail).PayrollAccountDetailID)
    End Function

    Public Property PayrollAccountID() As Integer Implements Othala.Money.Interfaces.IReadOnlyPayrollAccountDetails.PayrollAccountID
        Get
            Return _PayrollAccountID
        End Get
        Set(value As Integer)
            _PayrollAccountID = value
        End Set
    End Property


    Public Overrides ReadOnly Property Item(ByVal index As Integer) As Othala.Core.Interfaces.IOthalaReadOnlyBusinessBase
        Get
            Return CType(MyBase.Item(index), IReadOnlyPayrollAccountDetail)
        End Get
    End Property



    Public Overrides ReadOnly Property LoadParameters As System.Collections.Generic.List(Of Core.Interfaces.IOthalaDataParameter)
        Get
            Dim lstParams As New List(Of IOthalaDataParameter)

            lstParams.Add(New Othala.Common.OthalaDataParameter("@PayrollAccountID", _PayrollAccountID))
            lstParams.Add(New Othala.Common.OthalaDataParameter("@UserID", _UserID))



            Return lstParams
        End Get
    End Property

End Class
