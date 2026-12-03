

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces

<Serializable()>
Public Class ReadOnlyUserAccountOptions
    Inherits OthalaReadOnlyBusinessListBase
    Implements IReadOnlyUserAccountOptions

    Private _UserAccountID As Integer

    Public Sub New()
        MyBase.New()
        _loadSpName = "UserAccountOptions_Get"
    End Sub

    Public Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
        If ds.Tables.Count > 0 AndAlso ds.Tables(0).Rows.Count > 0 Then
            For Each dr As DataRow In ds.Tables(0).Rows

                Me._readOnlylist.Add(New ReadOnlyUserAccountOption(dr))
            Next
        End If
    End Sub


    Private Shared Function SortByID(ByVal x As IOthalaReadOnlyBusinessBase, ByVal y As IOthalaReadOnlyBusinessBase) As Integer
        Return CType(x, Othala.Money.Interfaces.IReadOnlyUserAccountOption).UserAccountOptionID.CompareTo(CType(y, Othala.Money.Interfaces.IReadOnlyUserAccountOption).UserAccountOptionID)
    End Function

    Private Shared Function SortByIDDesc(ByVal x As IOthalaReadOnlyBusinessBase, ByVal y As IOthalaReadOnlyBusinessBase) As Integer
        Return CType(y, Othala.Money.Interfaces.IReadOnlyUserAccountOption).UserAccountOptionID.CompareTo(CType(x, Othala.Money.Interfaces.IReadOnlyUserAccountOption).UserAccountOptionID)
    End Function



    Public Overrides ReadOnly Property Item(ByVal index As Integer) As Othala.Core.Interfaces.IOthalaReadOnlyBusinessBase
        Get
            Return CType(MyBase.Item(index), IReadOnlyUserAccountOption)
        End Get
    End Property


    Public Sub SetUserAccountID(iUserAccountID As Integer) Implements Interfaces.IReadOnlyUserAccountOptions.SetUserAccountID
        _UserAccountID = iUserAccountID
    End Sub

    Public ReadOnly Property UserAccountID As Object Implements Interfaces.IReadOnlyUserAccountOptions.UserAccountID
        Get
            Return _UserAccountID
        End Get
    End Property
    Public Overrides ReadOnly Property LoadParameters As System.Collections.Generic.List(Of Core.Interfaces.IOthalaDataParameter)
        Get
            Dim lstParams As New List(Of IOthalaDataParameter)

            lstParams.Add(New Othala.Common.OthalaDataParameter("@UserAccountID", _UserAccountID))



            Return lstParams
        End Get
    End Property

End Class
