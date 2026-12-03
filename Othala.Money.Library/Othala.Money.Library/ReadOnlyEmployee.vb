

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class ReadOnlyEmployee
    Inherits OthalaReadOnlyBusinessBase
    Implements IReadOnlyEmployee



    Private _UserID As Integer
    Private _EmployeeFirstName As String
    Private _EmployeeLastName As String
    Private _DateOfHire As Date
    Private _DateTerminated As Date
    Private _EmployerID As Integer


    Public Sub New(iUserId As Integer)
        MyBase.New()

        Me._loadSpName = "Employee_Get"

        _UserID = iUserId
        _EmployeeFirstName = ""
        _EmployeeLastName = ""
        _DateOfHire = Date.MinValue
        _DateTerminated = Date.MinValue
        _EmployerID = 0

    End Sub
    Public Sub New(ByVal dr As DataRow, iUserId As Integer)
        MyBase.New()

        _UserID = iUserId
        _EmployeeFirstName = ""
        _EmployeeLastName = ""
        _DateOfHire = Date.MinValue
        _DateTerminated = Date.MinValue
        _EmployerID = 0


        Me._loadSpName = "Employee_Get"
        LoadData(dr)
    End Sub
    Public Sub New(ByVal ds As DataSet, iUserId As Integer)
        MyBase.New()
        _UserID = iUserId
        _EmployeeFirstName = ""
        _EmployeeLastName = ""
        _DateOfHire = Date.MinValue
        _DateTerminated = Date.MinValue
        _EmployerID = 0

        Me._loadSpName = "Employee_Get"
        LoadData(ds)
    End Sub

    Public ReadOnly Property EmployeeID() As Integer Implements Interfaces.IReadOnlyEmployee.EmployeeID
        Get
            Return _id
        End Get
    End Property

    Public ReadOnly Property EmployeeFirstName() As String Implements Interfaces.IReadOnlyEmployee.EmployeeFirstName
        Get
            Return _EmployeeFirstName
        End Get
    End Property

    Public ReadOnly Property EmployeeLastName() As String Implements Interfaces.IReadOnlyEmployee.EmployeeLastName
        Get
            Return _EmployeeLastName
        End Get
    End Property

    Public ReadOnly Property DateOfHire() As Date Implements Interfaces.IReadOnlyEmployee.DateOfHire
        Get
            Return _DateOfHire
        End Get
    End Property

    Public ReadOnly Property DateTerminated() As Date Implements Interfaces.IReadOnlyEmployee.DateTerminated
        Get
            Return _DateTerminated
        End Get
    End Property

    Public ReadOnly Property EmployerID() As Integer Implements Interfaces.IReadOnlyEmployee.EmployerID
        Get
            Return _EmployerID
        End Get
    End Property



    Public Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
        If ds.Tables.Count > 0 Then
            For Each dr As DataRow In ds.Tables(0).Rows
                If Not IsDBNull(dr.Item("EmployeeId")) Then
                    If Me._id = 0 Then
                        LoadData(dr)
                    End If

                End If
            Next
        End If

    End Sub
    Public Overrides Sub LoadData(ByVal dr As System.Data.DataRow)

        If Not IsDBNull(dr.Item("EmployeeID")) Then _id = CType(dr.Item("EmployeeID"), Integer)

        If Not IsDBNull(dr.Item("EmployeeFirstName")) Then _EmployeeFirstName = dr.Item("EmployeeFirstName").ToString

        If Not IsDBNull(dr.Item("EmployeeLastName")) Then _EmployeeLastName = dr.Item("EmployeeLastName").ToString

        If Not IsDBNull(dr.Item("DateOfHire")) Then _DateOfHire = CType(dr.Item("DateOfHire"), Date)

        If Not IsDBNull(dr.Item("DateTerminated")) Then _DateTerminated = CType(dr.Item("DateTerminated"), Date)

        If Not IsDBNull(dr.Item("EmployerID")) Then _EmployerID = CType(dr.Item("EmployerID"), Integer)

    End Sub


End Class
