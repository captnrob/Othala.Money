

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class ReadOnlyPayrollSchedule
    Inherits OthalaReadOnlyBusinessBase
    Implements IReadOnlyPayrollSchedule



    Private _UserID As Integer
    Private _EmployerID As Integer
    Private _PayrollScheduleDesc As String
    Private _ScheduleTypeID As ScheduleType
    Private _PayrollBaseDate As Date


    Public Sub New(iUserId As Integer)
        MyBase.New()
        _UserID = iUserId

        Me._loadSpName = "PayrollSchedule_Get"

        _EmployerID = 0
        _PayrollScheduleDesc = ""
        _ScheduleTypeID = New ScheduleType()
        _PayrollBaseDate = Date.MinValue

    End Sub
    Public Sub New(ByVal dr As DataRow, iUserId As Integer)
        MyBase.New()
        _UserID = iUserId

        _EmployerID = 0
        _PayrollScheduleDesc = ""
        _ScheduleTypeID = New ScheduleType()
        _PayrollBaseDate = Date.MinValue


        Me._loadSpName = "PayrollSchedule_Get"
        LoadData(dr)
    End Sub
    Public Sub New(ByVal ds As DataSet, iUserId As Integer)
        MyBase.New()
        _UserID = iUserId
        _EmployerID = 0
        _PayrollScheduleDesc = ""
        _ScheduleTypeID = New ScheduleType()
        _PayrollBaseDate = Date.MinValue

        Me._loadSpName = "PayrollSchedule_Get"
        LoadData(ds)
    End Sub

    Public ReadOnly Property PayrollScheduleID() As Integer Implements Interfaces.IReadOnlyPayrollSchedule.PayrollScheduleID
        Get
            Return _id
        End Get
    End Property


    Public ReadOnly Property EmployerID() As Integer Implements Interfaces.IReadOnlyPayrollSchedule.EmployerID
        Get
            Return _EmployerID
        End Get
    End Property

    Public ReadOnly Property PayrollScheduleDesc() As String Implements Interfaces.IReadOnlyPayrollSchedule.PayrollScheduleDesc
        Get
            Return _PayrollScheduleDesc
        End Get
    End Property

    Public ReadOnly Property ScheduleTypeID() As ScheduleType Implements Interfaces.IReadOnlyPayrollSchedule.ScheduleTypeID
        Get
            Return _ScheduleTypeID
        End Get
    End Property

    Public ReadOnly Property PayrollBaseDate() As Date Implements Interfaces.IReadOnlyPayrollSchedule.PayrollBaseDate
        Get
            Return _PayrollBaseDate
        End Get
    End Property



    Public Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
        If ds.Tables.Count > 0 Then
            For Each dr As DataRow In ds.Tables(0).Rows
                If Not IsDBNull(dr.Item("PayrollScheduleId")) Then
                    If Me._id = 0 Then
                        LoadData(dr)
                    End If

                End If
            Next
        End If

    End Sub
    Public Overrides Sub LoadData(ByVal dr As System.Data.DataRow)

        If Not IsDBNull(dr.Item("PayrollScheduleID")) Then _id = CType(dr.Item("PayrollScheduleID"), Integer)

        If Not IsDBNull(dr.Item("EmployerID")) Then _EmployerID = CType(dr.Item("EmployerID"), Integer)

        If Not IsDBNull(dr.Item("PayrollScheduleDesc")) Then _PayrollScheduleDesc = dr.Item("PayrollScheduleDesc").ToString

        If Not IsDBNull(dr.Item("ScheduleTypeID")) Then _ScheduleTypeID = CType(dr.Item("ScheduleTypeID"), ScheduleType)

        If Not IsDBNull(dr.Item("PayrollBaseDate")) Then _PayrollBaseDate = CType(dr.Item("PayrollBaseDate"), Date)



    End Sub


End Class
