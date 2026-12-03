

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class ReadOnlyEmployer
    Inherits OthalaReadOnlyBusinessBase
    Implements IReadOnlyEmployer



    Private _EmployerName As String
    Private _PayrollURL As String
    Private WithEvents _Note As IReadOnlyNote

    Private WithEvents _Address As IReadOnlyAddress
    Private _EmployerPhone As String
    Private _UserID As Integer

    Public Sub New(iUserId As Integer)
        MyBase.New()

        Me._loadSpName = "Employer_Get"

        _UserID = iUserId
        _EmployerName = ""
        _PayrollURL = ""
        _Note = New ReadOnlyNote(_UserID)

        _Address = New ReadOnlyAddress(_UserID)
        _EmployerPhone = ""

    End Sub
    Public Sub New(ByVal dr As DataRow, iUserId As Integer)
        MyBase.New()


        _UserID = iUserId
        _EmployerName = ""
        _PayrollURL = ""
        _Note = New ReadOnlyNote(_UserID)

        _Address = New ReadOnlyAddress(_UserID)
        _EmployerPhone = ""


        Me._loadSpName = "Employer_Get"
        LoadData(dr)
    End Sub
    Public Sub New(ByVal ds As DataSet, iUserId As Integer)
        MyBase.New()

        _UserID = iUserId
        _EmployerName = ""
        _PayrollURL = ""
        _Note = New ReadOnlyNote(_UserID)

        _Address = New ReadOnlyAddress(_UserID)
        _EmployerPhone = ""

        Me._loadSpName = "Employer_Get"
        LoadData(ds)
    End Sub

    Public ReadOnly Property EmployerID() As Integer Implements Interfaces.IReadOnlyEmployer.EmployerID
        Get
            Return _id
        End Get
    End Property

    Public ReadOnly Property EmployerName() As String Implements Interfaces.IReadOnlyEmployer.EmployerName
        Get
            Return _EmployerName
        End Get
    End Property

    Public ReadOnly Property PayrollURL() As String Implements Interfaces.IReadOnlyEmployer.PayrollURL
        Get
            Return _PayrollURL
        End Get
    End Property

    Public ReadOnly Property Note() As IReadOnlyNote Implements Interfaces.IReadOnlyEmployer.Note
        Get
            Return _Note
        End Get
    End Property

    Public ReadOnly Property Address() As IReadOnlyAddress Implements Interfaces.IReadOnlyEmployer.Address
        Get
            Return _Address
        End Get
    End Property

    Public ReadOnly Property EmployerPhone() As String Implements Interfaces.IReadOnlyEmployer.EmployerPhone
        Get
            Return _EmployerPhone
        End Get
    End Property



    Public Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
        If ds.Tables.Count > 0 Then
            For Each dr As DataRow In ds.Tables(0).Rows
                If Not IsDBNull(dr.Item("EmployerId")) Then
                    If Me._id = 0 Then
                        LoadData(dr)
                    End If

                End If
            Next
        End If

    End Sub
    Public Overrides Sub LoadData(ByVal dr As System.Data.DataRow)

        If Not IsDBNull(dr.Item("EmployerID")) Then _id = CType(dr.Item("EmployerID"), Integer)

        If Not IsDBNull(dr.Item("EmployerName")) Then _EmployerName = dr.Item("EmployerName").ToString

        If Not IsDBNull(dr.Item("PayrollURL")) Then _PayrollURL = dr.Item("PayrollURL").ToString

        Me._Note.LoadData(dr)

        Me._Address.LoadData(dr)

        If Not IsDBNull(dr.Item("EmployerPhone")) Then _EmployerPhone = dr.Item("EmployerPhone").ToString



    End Sub


End Class
