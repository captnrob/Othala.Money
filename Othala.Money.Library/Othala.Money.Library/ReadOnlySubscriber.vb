

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class ReadOnlySubscriber
    Inherits OthalaReadOnlyBusinessBase
    Implements IReadOnlySubscriber




    Private _FirstName As String
    Private _LastName As String
    Private WithEvents _Address As ReadOnlyAddress
    Private _AccountCreatedDate As Date
    Private _AccountClosedDate As Date
    Private _SubscriptionLevel As SubscriptionLevels
    Private _UserID As Integer

    Public Sub New()
        MyBase.New()

        Me._loadSpName = "Subscriber_Get"

        _FirstName = ""
        _LastName = ""
        _Address = New ReadOnlyAddress(_UserID)
        _AccountCreatedDate = Date.MinValue
        _AccountClosedDate = Date.MinValue
        _SubscriptionLevel = 0

    End Sub
    Public Sub New(ByVal dr As DataRow)
        MyBase.New()


        _FirstName = ""
        _LastName = ""
        _Address = New ReadOnlyAddress(_UserID)
        _AccountCreatedDate = Date.MinValue
        _AccountClosedDate = Date.MinValue
        _SubscriptionLevel = SubscriptionLevels.NotSet


        Me._loadSpName = "Subscriber_Get"
        LoadData(dr)
    End Sub
    Public Sub New(ByVal ds As DataSet)
        MyBase.New()

        _FirstName = ""
        _LastName = ""
        _Address = New ReadOnlyAddress(_UserID)
        _AccountCreatedDate = Date.MinValue
        _AccountClosedDate = Date.MinValue
        _SubscriptionLevel = SubscriptionLevels.NotSet

        Me._loadSpName = "Subscriber_Get"
        LoadData(ds)
    End Sub

    Public ReadOnly Property SubscriberID() As Integer Implements Interfaces.IReadOnlySubscriber.SubscriberID
        Get
            Return _id
        End Get
    End Property

    Public ReadOnly Property FirstName() As String Implements Interfaces.IReadOnlySubscriber.FirstName
        Get
            Return _FirstName
        End Get
    End Property

    Public ReadOnly Property LastName() As String Implements Interfaces.IReadOnlySubscriber.LastName
        Get
            Return _LastName
        End Get
    End Property

    Public ReadOnly Property Address() As IReadOnlyAddress Implements Interfaces.IReadOnlySubscriber.Address
        Get
            Return _Address
        End Get
    End Property

    Public ReadOnly Property AccountCreatedDate() As Date Implements Interfaces.IReadOnlySubscriber.AccountCreatedDate
        Get
            Return _AccountCreatedDate
        End Get
    End Property

    Public ReadOnly Property AccountClosedDate() As Date Implements Interfaces.IReadOnlySubscriber.AccountClosedDate
        Get
            Return _AccountClosedDate
        End Get
    End Property

    Public ReadOnly Property SubscriptionLevel() As SubscriptionLevels Implements Interfaces.IReadOnlySubscriber.SubscriptionLevel
        Get
            Return _SubscriptionLevel
        End Get
    End Property



    Public Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
        If ds.Tables.Count > 0 Then
            For Each dr As DataRow In ds.Tables(0).Rows
                If Not IsDBNull(dr.Item("SubscriberId")) Then
                    If Me._id = 0 Then
                        LoadData(dr)
                    End If

                End If
            Next
        End If

    End Sub
    Public Overrides Sub LoadData(ByVal dr As System.Data.DataRow)

        If Not IsDBNull(dr.Item("SubscriberID")) Then _id = CType(dr.Item("SubscriberID"), Integer)

        If Not IsDBNull(dr.Item("FirstName")) Then _FirstName = dr.Item("FirstName").ToString

        If Not IsDBNull(dr.Item("LastName")) Then _LastName = dr.Item("LastName").ToString

        Me._Address.LoadData(dr)

        If Not IsDBNull(dr.Item("AccountCreatedDate")) Then _AccountCreatedDate = CType(dr.Item("AccountCreatedDate"), Date)

        If Not IsDBNull(dr.Item("AccountClosedDate")) Then _AccountClosedDate = CType(dr.Item("AccountClosedDate"), Date)

        If Not IsDBNull(dr.Item("SubscriptionLevelID")) Then _SubscriptionLevel = CType(dr.Item("SubscriptionLevelID"), SubscriptionLevels)



    End Sub


End Class
