

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class ReadOnlyUserAccountOption
    Inherits OthalaReadOnlyBusinessBase
    Implements IReadOnlyUserAccountOption




    Private _UserAccountID As Integer
    Private _OptionName As String
    Private _OptionSetting As Integer


    Public Sub New()
        MyBase.New()

        Me._loadSpName = "UserAccountOption_Get"


        _UserAccountID = 0
        _OptionName = ""
        _OptionSetting = 0

    End Sub
    Public Sub New(ByVal dr As DataRow)
        MyBase.New()


        _UserAccountID = 0
        _OptionName = ""
        _OptionSetting = 0


        Me._loadSpName = "UserAccountOption_Get"
        LoadData(dr)
    End Sub
    Public Sub New(ByVal ds As DataSet)
        MyBase.New()

        _UserAccountID = 0
        _OptionName = ""
        _OptionSetting = 0

        Me._loadSpName = "UserAccountOption_Get"
        LoadData(ds)
    End Sub

    Public ReadOnly Property UserAccountOptionID() As Integer Implements Interfaces.IReadOnlyUserAccountOption.UserAccountOptionID
        Get
            Return _id
        End Get
    End Property

    Public ReadOnly Property UserAccountID() As String Implements Interfaces.IReadOnlyUserAccountOption.UserAccountID
        Get
            Return _UserAccountID
        End Get
    End Property

    Public ReadOnly Property OptionName() As String Implements Interfaces.IReadOnlyUserAccountOption.OptionName
        Get
            Return _OptionName
        End Get
    End Property

    Public ReadOnly Property OptionSetting() As Integer Implements Interfaces.IReadOnlyUserAccountOption.OptionSetting
        Get
            Return _OptionSetting
        End Get
    End Property



    Public Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
        If ds.Tables.Count > 0 Then
            For Each dr As DataRow In ds.Tables(0).Rows
                If Not IsDBNull(dr.Item("UserAccountOptionId")) Then
                    If Me._id = 0 Then
                        LoadData(dr)
                    End If

                End If
            Next
        End If

    End Sub
    Public Overrides Sub LoadData(ByVal dr As System.Data.DataRow)

        If Not IsDBNull(dr.Item("UserAccountOptionID")) Then _id = CType(dr.Item("UserAccountOptionID"), Integer)

        If Not IsDBNull(dr.Item("UserAccountID")) Then _UserAccountID = dr.Item("UserAccountID").ToString

        If Not IsDBNull(dr.Item("OptionName")) Then _OptionName = dr.Item("OptionName").ToString

        If Not IsDBNull(dr.Item("OptionSetting")) Then _OptionSetting = CType(dr.Item("OptionSetting"), Integer)



    End Sub


End Class
