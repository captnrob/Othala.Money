

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces

<Serializable()>
Public Class PayrollCalendar
    Inherits Core.Library.OthalaBusinessListBase
    Implements IPayrollCalendar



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

    Public Overrides ReadOnly Property Item(ByVal index As Integer) As Othala.Core.Interfaces.IOthalaBusinessBase
        Get
            Return CType(MyBase.Item(index), IPayrollCalendarRecord)
        End Get
    End Property

    Public Property StartDate As Date Implements Othala.Money.Interfaces.IPayrollCalendar.StartDate
        Get
            Return _StartDate
        End Get
        Set(value As Date)
            _StartDate = value
        End Set
    End Property

    Public Property EndDate As Date Implements Othala.Money.Interfaces.IPayrollCalendar.EndDate
        Get
            Return _EndDate
        End Get
        Set(value As Date)
            _EndDate = value
        End Set
    End Property

    Public Overloads Overrides Sub DataSaved(ds As System.Data.DataSet)
        If ds.Tables.Count > 0 Then
            For Each r As DataRow In ds.Tables(0).Rows
                AddItem(New PayrollCalendarRecord(r, _UserID))
            Next
        End If
    End Sub

    Public Overloads Overrides Sub DataSaved(dr As System.Data.IDataReader)
        Dim lr As PayrollCalendarRecord
        Dim iRecordCount As Integer = 0
        While dr.Read
            If Me._id = 0 Then Me._id = dr.Item("PayrollCalendarID")
            lr = Me.FindByID(dr.Item("PayrollCalendarID"))
            If lr IsNot Nothing Then
                lr.DataSaved(dr.Item("PayrollCalendarID"))
            End If
            iRecordCount += 1
        End While
        Me._isDirty = False
        Me._isNew = False
        If iRecordCount = 0 Then
            Throw New Exception("Error in PayrollCalendar_DataSaved: No data returned")
        End If
    End Sub

    Public Overloads Overrides Sub LoadData(ds As System.Data.DataSet)
        Dim acct As PayrollCalendarRecord
        If ds.Tables.Count > 0 AndAlso ds.Tables(0).Rows.Count > 0 Then

            For Each dr As DataRow In ds.Tables(0).Rows
                acct = New PayrollCalendarRecord(_UserID)
                acct.LoadData(dr)
                Me.AddItem(acct)
            Next
            'Else
            '    Throw New Exception("Error in PayrollCalendar_LoadData: No data to load.")
        End If
    End Sub

    Public Sub SetPayrollScheduleID(iPayrollScheduleID As Integer) Implements Interfaces.IPayrollCalendar.SetPayrollScheduleID
        _PayrollScheduleID = iPayrollScheduleID
    End Sub

    Public ReadOnly Property PayrollScheduleID As Integer Implements Interfaces.IPayrollCalendar.PayrollScheduleID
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

    Public Overridable Sub SortByPayrollDate(ByVal SortType As SortType) Implements Othala.Money.Interfaces.IPayrollCalendar.SortByPayrollDate
        Dim c As Comparison(Of IOthalaBusinessBase)
        If SortType = SortType.Descending Then
            c = New Comparison(Of IOthalaBusinessBase)(AddressOf SortByPayrollDateDesc)
        Else
            c = New Comparison(Of IOthalaBusinessBase)(AddressOf SortByPayrollDate)
        End If

        _businessList.Sort(c)
    End Sub
    Private Shared Function SortByPayrollDate(ByVal x As IOthalaBusinessBase, ByVal y As IOthalaBusinessBase) As Integer
        Return CType(x, Othala.Money.Interfaces.IPayrollCalendarRecord).PayrollDate.CompareTo(CType(y, Othala.Money.Interfaces.IPayrollCalendarRecord).PayrollDate)
    End Function

    Private Shared Function SortByPayrollDateDesc(ByVal x As IOthalaBusinessBase, ByVal y As IOthalaBusinessBase) As Integer
        Return CType(y, Othala.Money.Interfaces.IPayrollCalendarRecord).PayrollDate.CompareTo(CType(x, Othala.Money.Interfaces.IPayrollCalendarRecord).PayrollDate)
    End Function
End Class
