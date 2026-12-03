

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces

<Serializable()>
Public Class ReadOnlyDirectDepositAccountDetails
    Inherits OthalaReadOnlyBusinessListBase
    Implements IReadOnlyDirectDepositAccountDetails

    Private _DirectDepositAccountID As Integer
    Private _UserID As Integer

    Public Sub New(iUserId As Integer)
        MyBase.New()
        _UserID = iUserId
        _loadSpName = "DirectDepositAccountDetails_Get"
    End Sub



    Public Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
        If ds.Tables.Count > 0 AndAlso ds.Tables(0).Rows.Count > 0 Then
            For Each dr As DataRow In ds.Tables(0).Rows

                Me._readOnlylist.Add(New ReadOnlyDirectDepositAccountDetail(dr, _UserID))
            Next
        End If
    End Sub


    Private Shared Function SortByID(ByVal x As IOthalaReadOnlyBusinessBase, ByVal y As IOthalaReadOnlyBusinessBase) As Integer
        Return CType(x, Othala.Money.Interfaces.IReadOnlyDirectDepositAccountDetail).DirectDepositAccountDetailID.CompareTo(CType(y, Othala.Money.Interfaces.IReadOnlyDirectDepositAccountDetail).DirectDepositAccountDetailID)
    End Function

    Private Shared Function SortByIDDesc(ByVal x As IOthalaReadOnlyBusinessBase, ByVal y As IOthalaReadOnlyBusinessBase) As Integer
        Return CType(y, Othala.Money.Interfaces.IReadOnlyDirectDepositAccountDetail).DirectDepositAccountDetailID.CompareTo(CType(x, Othala.Money.Interfaces.IReadOnlyDirectDepositAccountDetail).DirectDepositAccountDetailID)
    End Function



    Public Overrides ReadOnly Property Item(ByVal index As Integer) As Othala.Core.Interfaces.IOthalaReadOnlyBusinessBase
        Get
            Return CType(MyBase.Item(index), IReadOnlyDirectDepositAccountDetail)
        End Get
    End Property


    Public Sub SetDirectDepositAccountID(iDirectDepositAccountID As Integer) Implements Interfaces.IReadOnlyDirectDepositAccountDetails.SetDirectDepositAccountID
        _DirectDepositAccountID = iDirectDepositAccountID
    End Sub

    Public ReadOnly Property DirectDepositAccountID As Object Implements Interfaces.IReadOnlyDirectDepositAccountDetails.DirectDepositAccountID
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
