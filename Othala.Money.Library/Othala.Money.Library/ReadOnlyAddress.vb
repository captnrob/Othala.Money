

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class ReadOnlyAddress
    Inherits OthalaReadOnlyBusinessBase
    Implements IReadOnlyAddress



    Private _AddressStreet1 As String
    Private _AddressStreet2 As String
    Private _AddressCity As String
    Private _AddressState As String
    Private _AddressZip As String
    Private _DoNotDelete As Boolean
    Private _UserID As Integer

    Public Sub New(iUserId As Integer)
        MyBase.New()

        Me._loadSpName = "Address_Get"

        _AddressStreet1 = ""
        _AddressStreet2 = ""
        _AddressCity = ""
        _AddressState = ""
        _AddressZip = ""
        _DoNotDelete = False
        _UserID = iUserId
    End Sub
    Public Sub New(ByVal dr As DataRow, iUserId As Integer)
        MyBase.New()

        _AddressStreet1 = ""
        _AddressStreet2 = ""
        _AddressCity = ""
        _AddressState = ""
        _AddressZip = ""
        _DoNotDelete = False
        _UserID = iUserId

        Me._loadSpName = "Address_Get"
        LoadData(dr)
    End Sub
    Public Sub New(ByVal ds As DataSet, iUserId As Integer)
        MyBase.New()
        _AddressStreet1 = ""
        _AddressStreet2 = ""
        _AddressCity = ""
        _AddressState = ""
        _AddressZip = ""
        _DoNotDelete = False
        _UserID = iUserId
        Me._loadSpName = "Address_Get"
        LoadData(ds)
    End Sub

    Public ReadOnly Property AddressStreet1() As String Implements Interfaces.IReadOnlyAddress.AddressStreet1
        Get
            Return _AddressStreet1
        End Get
    End Property

    Public ReadOnly Property AddressStreet2() As String Implements Interfaces.IReadOnlyAddress.AddressStreet2
        Get
            Return _AddressStreet2
        End Get
    End Property

    Public ReadOnly Property AddressCity() As String Implements Interfaces.IReadOnlyAddress.AddressCity
        Get
            Return _AddressCity
        End Get
    End Property

    Public ReadOnly Property AddressState() As String Implements Interfaces.IReadOnlyAddress.AddressState
        Get
            Return _AddressState
        End Get
    End Property

    Public ReadOnly Property AddressZip() As String Implements Interfaces.IReadOnlyAddress.AddressZip
        Get
            Return _AddressZip
        End Get
    End Property

    Public ReadOnly Property DoNotDelete() As Boolean Implements Interfaces.IReadOnlyAddress.DoNotDelete
        Get
            Return _DoNotDelete
        End Get
    End Property


    Public Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
        If ds.Tables.Count > 0 Then
            For Each dr As DataRow In ds.Tables(0).Rows
                If Not IsDBNull(dr.Item("AddressId")) Then
                    If Me._id = 0 Then
                        LoadData(dr)
                    End If

                End If
            Next
        End If

    End Sub
    Public Overrides Sub LoadData(ByVal dr As System.Data.DataRow)

        If Not IsDBNull(dr.Item("AddressID")) Then _id = dr.Item("AddressID").ToString
        If Not IsDBNull(dr.Item("AddressStreet1")) Then _AddressStreet1 = dr.Item("AddressStreet1").ToString

        If Not IsDBNull(dr.Item("AddressStreet2")) Then _AddressStreet2 = dr.Item("AddressStreet2").ToString

        If Not IsDBNull(dr.Item("AddressCity")) Then _AddressCity = dr.Item("AddressCity").ToString

        If Not IsDBNull(dr.Item("AddressState")) Then _AddressState = dr.Item("AddressState").ToString

        If Not IsDBNull(dr.Item("AddressZip")) Then _AddressZip = dr.Item("AddressZip").ToString

        If Not IsDBNull(dr.Item("DoNotDelete")) Then _DoNotDelete = (dr.Item("DoNotDelete") = 1)



    End Sub


End Class
