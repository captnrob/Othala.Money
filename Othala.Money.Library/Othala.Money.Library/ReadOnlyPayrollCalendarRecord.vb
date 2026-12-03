

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class ReadOnlyPayrollCalendarRecord
    Inherits OthalaReadOnlyBusinessBase
    Implements IReadOnlyPayrollCalendarRecord



    Private _UserID As String
    Private _PayrollScheduleID As Integer
    Private _PayrollPeriodStart As Date
    Private _PayrollPeriodEnd As Date
    Private _PayrollDate As Date


    Public Sub New(iUserId As Integer)
        MyBase.New()

        Me._loadSpName = "PayrollCalendarRecord_Get"


        _UserID = iUserId
        _PayrollScheduleID = 0
        _PayrollPeriodStart = Date.MinValue
        _PayrollPeriodEnd = Date.MinValue
        _PayrollDate = Date.MinValue

    End Sub
    Public Sub New(ByVal dr As DataRow, iUserId As Integer)
        MyBase.New()


        _UserID = iUserId
        _PayrollScheduleID = 0
        _PayrollPeriodStart = Date.MinValue
        _PayrollPeriodEnd = Date.MinValue
        _PayrollDate = Date.MinValue


        Me._loadSpName = "PayrollCalendarRecord_Get"
        LoadData(dr)
    End Sub
    Public Sub New(ByVal ds As DataSet, iUserId As Integer)
        MyBase.New()

        _UserID = iUserId
        _PayrollScheduleID = 0
        _PayrollPeriodStart = Date.MinValue
        _PayrollPeriodEnd = Date.MinValue
        _PayrollDate = Date.MinValue

        Me._loadSpName = "PayrollCalendarRecord_Get"
        LoadData(ds)
    End Sub

    Public ReadOnly Property PayrollCalendarID() As Integer Implements Interfaces.IReadOnlyPayrollCalendarRecord.PayrollCalendarID
        Get
            Return _id
        End Get
    End Property


    Public ReadOnly Property PayrollScheduleID() As Integer Implements Interfaces.IReadOnlyPayrollCalendarRecord.PayrollScheduleID
        Get
            Return _PayrollScheduleID
        End Get
    End Property

    Public ReadOnly Property PayrollPeriodStart() As Date Implements Interfaces.IReadOnlyPayrollCalendarRecord.PayrollPeriodStart
        Get
            Return _PayrollPeriodStart
        End Get
    End Property

    Public ReadOnly Property PayrollPeriodEnd() As Date Implements Interfaces.IReadOnlyPayrollCalendarRecord.PayrollPeriodEnd
        Get
            Return _PayrollPeriodEnd
        End Get
    End Property

    Public ReadOnly Property PayrollDate() As Date Implements Interfaces.IReadOnlyPayrollCalendarRecord.PayrollDate
        Get
            Return _PayrollDate
        End Get
    End Property



    Public Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
        If ds.Tables.Count > 0 Then
            For Each dr As DataRow In ds.Tables(0).Rows
                If Not IsDBNull(dr.Item("PayrollCalendarID")) Then
                    If Me._id = 0 Then
                        LoadData(dr)
                    End If

                End If
            Next
        End If

    End Sub
    Public Overrides Sub LoadData(ByVal dr As System.Data.DataRow)

        If Not IsDBNull(dr.Item("PayrollCalendarID")) Then _id = CType(dr.Item("PayrollCalendarID"), Integer)

        If Not IsDBNull(dr.Item("PayrollScheduleID")) Then _PayrollScheduleID = CType(dr.Item("PayrollScheduleID"), Integer)

        If Not IsDBNull(dr.Item("PayrollPeriodStart")) Then _PayrollPeriodStart = CType(dr.Item("PayrollPeriodStart"), Date)

        If Not IsDBNull(dr.Item("PayrollPeriodEnd")) Then _PayrollPeriodEnd = CType(dr.Item("PayrollPeriodEnd"), Date)

        If Not IsDBNull(dr.Item("PayrollDate")) Then _PayrollDate = CType(dr.Item("PayrollDate"), Date)



    End Sub


End Class
