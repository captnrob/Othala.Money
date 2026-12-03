

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces

<Serializable()>
Public Class UserAccountOptions
    Inherits Core.Library.OthalaBusinessListBase
    Implements IUserAccountOptions

    Private _UserAccountID As Integer


    Public Sub New()
        MyBase.New()
        _loadSpName = "UserAccountOptions_Get"
    End Sub


    Public Overrides ReadOnly Property Item(ByVal index As Integer) As Othala.Core.Interfaces.IOthalaBusinessBase
        Get
            Return CType(MyBase.Item(index), IUserAccountOption)
        End Get
    End Property

    Public Overloads Overrides Sub DataSaved(ds As System.Data.DataSet)
        If ds.Tables.Count > 0 Then
            For Each r As DataRow In ds.Tables(0).Rows
                AddItem(New UserAccountOption(r))
            Next
        End If
    End Sub

    Public Overloads Overrides Sub DataSaved(dr As System.Data.IDataReader)
        Dim lr As UserAccountOption
        Dim iRecordCount As Integer = 0
        While dr.Read
            If Me._id = 0 Then Me._id = dr.Item("UserAccountOptionID")
            lr = Me.FindByID(dr.Item("UserAccountOptionID"))
            If lr IsNot Nothing Then
                lr.DataSaved(dr.Item("UserAccountOptionID"))
            End If
            iRecordCount += 1
        End While
        Me._isDirty = False
        Me._isNew = False
        If iRecordCount = 0 Then
            Throw New Exception("Error in UserAccountOptions_DataSaved: No data returned")
        End If
    End Sub

    Public Overloads Overrides Sub LoadData(ds As System.Data.DataSet)
        Dim acct As UserAccountOption
        If ds.Tables.Count > 0 AndAlso ds.Tables(0).Rows.Count > 0 Then

            For Each dr As DataRow In ds.Tables(0).Rows
                acct = New UserAccountOption()
                acct.LoadData(dr)
                Me.AddItem(acct)
            Next
            'Else
            '    Throw New Exception("Error in UserAccountOptions_LoadData: No data to load.")
        End If
    End Sub


    Public Sub SetUserAccountID(iUserAccountID As Integer) Implements Interfaces.IUserAccountOptions.SetUserAccountID
        _UserAccountID = iUserAccountID
    End Sub

    Public ReadOnly Property UserAccountD As Object Implements Interfaces.IUserAccountOptions.UserAccountID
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
