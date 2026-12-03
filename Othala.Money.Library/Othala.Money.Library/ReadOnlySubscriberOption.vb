

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class ReadOnlySubscriberOption
    Inherits OthalaReadOnlyBusinessBase
    Implements IReadOnlySubscriberOption




    Private _UserID As Integer
    Private _OptionName As String
    Private _OptionSetting As Integer


    Public Sub New(iUserId As Integer)
        MyBase.New()
        _UserID = iUserId
        Me._loadSpName = "SubscriberOption_Get"



        _OptionName = ""
        _OptionSetting = 0

    End Sub
    Public Sub New(ByVal dr As DataRow, iUserId As Integer)
        MyBase.New()
        _UserID = iUserId

        _OptionName = ""
        _OptionSetting = 0


        Me._loadSpName = "SubscriberOption_Get"
        LoadData(dr)
    End Sub
    Public Sub New(ByVal ds As DataSet, iUserId As Integer)
        MyBase.New()
        _UserID = iUserId


        _OptionName = ""
        _OptionSetting = 0

        Me._loadSpName = "SubscriberOption_Get"
        LoadData(ds)
    End Sub

    Public ReadOnly Property SubscriberOptionID() As Integer Implements Interfaces.IReadOnlySubscriberOption.SubscriberOptionID
        Get
            Return _id
        End Get
    End Property


    Public ReadOnly Property OptionName() As String Implements Interfaces.IReadOnlySubscriberOption.OptionName
        Get
            Return _OptionName
        End Get
    End Property

    Public ReadOnly Property OptionSetting() As Integer Implements Interfaces.IReadOnlySubscriberOption.OptionSetting
        Get
            Return _OptionSetting
        End Get
    End Property



    Public Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
        If ds.Tables.Count > 0 Then
            For Each dr As DataRow In ds.Tables(0).Rows
                If Not IsDBNull(dr.Item("SubscriberOptionId")) Then
                    If Me._id = 0 Then
                        LoadData(dr)
                    End If

                End If
            Next
        End If

    End Sub
    Public Overrides Sub LoadData(ByVal dr As System.Data.DataRow)

        If Not IsDBNull(dr.Item("SubscriberOptionID")) Then _id = CType(dr.Item("SubscriberOptionID"), Integer)

        If Not IsDBNull(dr.Item("OptionName")) Then _OptionName = dr.Item("OptionName").ToString

        If Not IsDBNull(dr.Item("OptionSetting")) Then _OptionSetting = CType(dr.Item("OptionSetting"), Integer)



    End Sub


End Class
