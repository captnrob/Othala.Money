

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces

<Serializable()>
Public Class ReadOnlyPayrollCalendar
    Inherits OthalaReadOnlyBusinessListBase
    Implements IReadOnlyPayrollCalendar

    Private _PayrollScheduleID As Integer
    Private _StartDate As Date
    Private _EndDate As Date
    Private _UserID As Integer

    Public Sub New(iUserId As Integer)
        MyBase.New()
        _loadSpName = "PayrollCalendar_Get"
        _StartDate = Date.MinValue
        _EndDate = Date.MinValue
        _UserID = iUserId
    End Sub



    Public Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
        If ds.Tables.Count > 0 AndAlso ds.Tables(0).Rows.Count > 0 Then
            For Each dr As DataRow In ds.Tables(0).Rows

                Me._readOnlylist.Add(New ReadOnlyPayrollCalendarRecord(dr, _UserID))
            Next
        End If
    End Sub


    Private Shared Function SortByID(ByVal x As IOthalaReadOnlyBusinessBase, ByVal y As IOthalaReadOnlyBusinessBase) As Integer
        Return CType(x, Othala.Money.Interfaces.IReadOnlyPayrollCalendarRecord).PayrollCalendarID.CompareTo(CType(y, Othala.Money.Interfaces.IReadOnlyPayrollCalendarRecord).PayrollCalendarID)
    End Function

    Private Shared Function SortByIDDesc(ByVal x As IOthalaReadOnlyBusinessBase, ByVal y As IOthalaReadOnlyBusinessBase) As Integer
        Return CType(y, Othala.Money.Interfaces.IReadOnlyPayrollCalendarRecord).PayrollCalendarID.CompareTo(CType(x, Othala.Money.Interfaces.IReadOnlyPayrollCalendarRecord).PayrollCalendarID)
    End Function


    Public Overridable Sub SortByPayrollDate(ByVal SortType As SortType) Implements Othala.Money.Interfaces.IReadOnlyPayrollCalendar.SortByPayrollDate
        Dim c As Comparison(Of IOthalaReadOnlyBusinessBase)
        If SortType = SortType.Descending Then
            c = New Comparison(Of IOthalaReadOnlyBusinessBase)(AddressOf SortByPayrollDateDesc)
        Else
            c = New Comparison(Of IOthalaReadOnlyBusinessBase)(AddressOf SortByPayrollDate)
        End If

        _readOnlylist.Sort(c)
    End Sub
    Private Shared Function SortByPayrollDate(ByVal x As IOthalaReadOnlyBusinessBase, ByVal y As IOthalaReadOnlyBusinessBase) As Integer
        Return CType(x, Othala.Money.Interfaces.IReadOnlyPayrollCalendarRecord).PayrollDate.CompareTo(CType(y, Othala.Money.Interfaces.IReadOnlyPayrollCalendarRecord).PayrollDate)
    End Function

    Private Shared Function SortByPayrollDateDesc(ByVal x As IOthalaReadOnlyBusinessBase, ByVal y As IOthalaReadOnlyBusinessBase) As Integer
        Return CType(y, Othala.Money.Interfaces.IReadOnlyPayrollCalendarRecord).PayrollDate.CompareTo(CType(x, Othala.Money.Interfaces.IReadOnlyPayrollCalendarRecord).PayrollDate)
    End Function

    Public Overrides ReadOnly Property Item(ByVal index As Integer) As Othala.Core.Interfaces.IOthalaReadOnlyBusinessBase
        Get
            Return CType(MyBase.Item(index), IReadOnlyPayrollCalendarRecord)
        End Get
    End Property


    Public Property StartDate As Date Implements Othala.Money.Interfaces.IReadOnlyPayrollCalendar.StartDate
        Get
            Return _StartDate
        End Get
        Set(value As Date)
            _StartDate = value
        End Set
    End Property

    Public Property EndDate As Date Implements Othala.Money.Interfaces.IReadOnlyPayrollCalendar.EndDate
        Get
            Return _EndDate
        End Get
        Set(value As Date)
            _EndDate = value
        End Set
    End Property

    Public Sub SetPayrollScheduleID(iPayrollScheduleID As Integer) Implements Interfaces.IReadOnlyPayrollCalendar.SetPayrollScheduleID
        _PayrollScheduleID = iPayrollScheduleID
    End Sub

    Public ReadOnly Property PayrollScheduleID As Integer Implements Interfaces.IReadOnlyPayrollCalendar.PayrollScheduleID
        Get
            Return _PayrollScheduleID
        End Get
    End Property
    Public Overrides ReadOnly Property LoadParameters As System.Collections.Generic.List(Of Core.Interfaces.IOthalaDataParameter)
        Get
            Dim lstParams As New List(Of IOthalaDataParameter)

            lstParams.Add(New Othala.Common.OthalaDataParameter("@PayrollScheduleID", _PayrollScheduleID))
            lstParams.Add(New Othala.Common.OthalaDataParameter("@UserID", _UserID))

            If _StartDate > Date.MinValue Then
                lstParams.Add(New Othala.Common.OthalaDataParameter("@StartDate", _StartDate))
                If _EndDate <= Date.MinValue Then
                    _EndDate = Date.Today()
                End If

                lstParams.Add(New Othala.Common.OthalaDataParameter("@EndDate", _EndDate))
            End If

            Return lstParams
        End Get
    End Property

End Class
