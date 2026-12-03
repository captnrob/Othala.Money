

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces

<Serializable()>
Public Class PayrollSchedules
    Inherits Core.Library.OthalaBusinessListBase
    Implements IPayrollSchedules



    Private _EmployerID As Integer
    Private _UserID As Integer

    Public Sub New(iUserId As Integer)
        MyBase.New()
        _UserID = iUserId
        _loadSpName = "PayrollSchedules_Get"
    End Sub

    Public Overrides ReadOnly Property Item(ByVal index As Integer) As Othala.Core.Interfaces.IOthalaBusinessBase
        Get
            Return CType(MyBase.Item(index), IPayrollSchedule)
        End Get
    End Property

    Public Overloads Overrides Sub DataSaved(ds As System.Data.DataSet)
        If ds.Tables.Count > 0 Then
            For Each r As DataRow In ds.Tables(0).Rows
                AddItem(New PayrollSchedule(r, _UserID))
            Next
        End If
    End Sub

    Public Overloads Overrides Sub DataSaved(dr As System.Data.IDataReader)
        Dim lr As PayrollSchedule
        Dim iRecordCount As Integer = 0
        While dr.Read
            If Me._id = 0 Then Me._id = dr.Item("PayrollScheduleID")
            lr = Me.FindByID(dr.Item("PayrollScheduleID"))
            If lr IsNot Nothing Then
                lr.DataSaved(dr.Item("PayrollScheduleID"))
            End If
            iRecordCount += 1
        End While
        Me._isDirty = False
        Me._isNew = False
        If iRecordCount = 0 Then
            Throw New Exception("Error in PayrollSchedules_DataSaved: No data returned")
        End If
    End Sub

    Public Overloads Overrides Sub LoadData(ds As System.Data.DataSet)
        Dim acct As PayrollSchedule
        If ds.Tables.Count > 0 AndAlso ds.Tables(0).Rows.Count > 0 Then

            For Each dr As DataRow In ds.Tables(0).Rows
                acct = New PayrollSchedule(_UserID)
                acct.LoadData(dr)
                Me.AddItem(acct)
            Next
            'Else
            '    Throw New Exception("Error in PayrollSchedules_LoadData: No data to load.")
        End If
    End Sub

    Public Sub SetEmployerID(iEmployerID As Integer) Implements Interfaces.IPayrollSchedules.SetEmployerID
        _EmployerID = iEmployerID
    End Sub

    Public ReadOnly Property EmployerD As Object Implements Interfaces.IPayrollSchedules.EmployerID
        Get
            Return _EmployerID
        End Get
    End Property
    Public Overrides ReadOnly Property LoadParameters As System.Collections.Generic.List(Of Core.Interfaces.IOthalaDataParameter)
        Get
            Dim lstParams As New List(Of IOthalaDataParameter)

            lstParams.Add(New Othala.Common.OthalaDataParameter("@EmployerID", _EmployerID))
            lstParams.Add(New Othala.Common.OthalaDataParameter("@UserID", _UserID))



            Return lstParams
        End Get
    End Property

End Class
