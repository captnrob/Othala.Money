

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class ReadOnlyEntity
    Inherits OthalaReadOnlyBusinessBase
    Implements IReadOnlyEntity




    Private _EntityName As String
    Private _EntityPhone As String
    Private _EntityURL As String
    Private _EntityType As EntityTypes
    Private _Note As IReadOnlyNote
    Private _RoutingNumber As String
    Private _Address As IReadOnlyAddress
    Private _EntityFax As String
    Private _ContactEmail As String
    Private _UserID As Integer

    Public Sub New(iUserId As Integer)
        MyBase.New()
        _UserID = iUserId
        Me._loadSpName = "Entity_Get"


        _EntityName = ""
        _EntityPhone = ""
        _EntityURL = ""
        _EntityType = 0
        _Note = New ReadOnlyNote(_UserID)
        _RoutingNumber = ""
        _Address = New ReadOnlyAddress(_UserID)
        _EntityFax = ""
        _ContactEmail = ""

    End Sub
    Public Sub New(ByVal dr As DataRow, iUserId As Integer)
        MyBase.New()

        _UserID = iUserId
        _EntityName = ""
        _EntityPhone = ""
        _EntityURL = ""
        _EntityType = Interfaces.EntityTypes.Other
        _Note = New ReadOnlyNote(_UserID)
        _RoutingNumber = ""
        _Address = New ReadOnlyAddress(_UserID)
        _EntityFax = ""
        _ContactEmail = ""


        Me._loadSpName = "Entity_Get"
        LoadData(dr)
    End Sub
    Public Sub New(ByVal ds As DataSet, iUserId As Integer)
        MyBase.New()
        _UserID = iUserId
        _EntityName = ""
        _EntityPhone = ""
        _EntityURL = ""
        _EntityType = Interfaces.EntityTypes.Other
        _Note = New ReadOnlyNote(_UserID)
        _RoutingNumber = ""
        _Address = New ReadOnlyAddress(_UserID)
        _EntityFax = ""
        _ContactEmail = ""

        Me._loadSpName = "Entity_Get"
        LoadData(ds)
    End Sub

    Public ReadOnly Property EntityID() As Integer Implements Interfaces.IReadOnlyEntity.EntityID
        Get
            Return _id
        End Get
    End Property

    Public ReadOnly Property EntityName() As String Implements Interfaces.IReadOnlyEntity.EntityName
        Get
            Return _EntityName
        End Get
    End Property

    Public ReadOnly Property EntityPhone() As String Implements Interfaces.IReadOnlyEntity.EntityPhone
        Get
            Return _EntityPhone
        End Get
    End Property

    Public ReadOnly Property EntityURL() As String Implements Interfaces.IReadOnlyEntity.EntityURL
        Get
            Return _EntityURL
        End Get
    End Property

    Public ReadOnly Property EntityType() As EntityTypes Implements Interfaces.IReadOnlyEntity.EntityType
        Get
            Return _EntityType
        End Get
    End Property

    Public ReadOnly Property Note() As IReadOnlyNote Implements Interfaces.IReadOnlyEntity.Note
        Get
            Return _Note
        End Get
    End Property

    Public ReadOnly Property RoutingNumber() As String Implements Interfaces.IReadOnlyEntity.RoutingNumber
        Get
            Return _RoutingNumber
        End Get
    End Property

    Public ReadOnly Property Address() As IReadOnlyAddress Implements Interfaces.IReadOnlyEntity.Address
        Get
            Return _Address
        End Get
    End Property

    Public ReadOnly Property EntityFax() As String Implements Interfaces.IReadOnlyEntity.EntityFax
        Get
            Return _EntityFax
        End Get
    End Property

    Public ReadOnly Property ContactEmail() As String Implements Interfaces.IReadOnlyEntity.ContactEmail
        Get
            Return _ContactEmail
        End Get
    End Property


    Public Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
        If ds.Tables.Count > 0 Then
            For Each dr As DataRow In ds.Tables(0).Rows
                If Not IsDBNull(dr.Item("EntityId")) Then
                    If Me._id = 0 Then
                        LoadData(dr)
                    End If

                End If
            Next
        End If

    End Sub
    Public Overrides Sub LoadData(ByVal dr As System.Data.DataRow)

        If Not IsDBNull(dr.Item("EntityID")) Then _id = CType(dr.Item("EntityID"), Integer)

        If Not IsDBNull(dr.Item("EntityName")) Then _EntityName = dr.Item("EntityName").ToString

        If Not IsDBNull(dr.Item("EntityPhone")) Then _EntityPhone = dr.Item("EntityPhone").ToString

        If Not IsDBNull(dr.Item("EntityURL")) Then _EntityURL = dr.Item("EntityURL").ToString

        If Not IsDBNull(dr.Item("EntityTypeID")) Then _EntityType = CType(dr.Item("EntityTypeID"), EntityTypes)

        Me._Note.LoadData(dr)

        If Not IsDBNull(dr.Item("RoutingNumber")) Then _RoutingNumber = dr.Item("RoutingNumber").ToString

        Me._Address.LoadData(dr)

        If Not IsDBNull(dr.Item("FaxNumber")) Then _EntityFax = dr.Item("FaxNumber").ToString

        If Not IsDBNull(dr.Item("ContactEmail")) Then _ContactEmail = dr.Item("ContactEmail").ToString




    End Sub


End Class
