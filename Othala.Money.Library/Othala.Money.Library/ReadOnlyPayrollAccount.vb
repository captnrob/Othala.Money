

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class ReadOnlyPayrollAccount
    Inherits OthalaReadOnlyBusinessBase
    Implements IReadOnlyPayrollAccount



    Private WithEvents _PayrollSchedule As IReadOnlyPayrollSchedule
    Private _EmployeeID As Integer
    Private _BaseWage As Double
    Private _BaseWageType As BaseWageTypes
    Private _Exemptions As Integer

    Private _UserID As Integer

    Public Sub New(iUserId As Integer)
        MyBase.New()
        _UserID = iUserId
        Me._loadSpName = "PayrollAccount_Get"

        _PayrollSchedule = New ReadOnlyPayrollSchedule(_UserID)
        _EmployeeID = 0
        _BaseWage = 0
        _BaseWageType = New BaseWageTypes()
        _Exemptions = 0

    End Sub
    Public Sub New(ByVal dr As DataRow, iUserId As Integer)
        MyBase.New()
        _UserID = iUserId
        _PayrollSchedule = New ReadOnlyPayrollSchedule(_UserID)
        _EmployeeID = 0
        _BaseWage = 0
        _BaseWageType = New BaseWageTypes()
        _Exemptions = 0


        Me._loadSpName = "PayrollAccount_Get"
        LoadData(dr)
    End Sub
    Public Sub New(ByVal ds As DataSet, iUserId As Integer)
        MyBase.New()
        _UserID = iUserId
        _PayrollSchedule = New ReadOnlyPayrollSchedule(_UserID)
        _EmployeeID = 0
        _BaseWage = 0
        _BaseWageType = New BaseWageTypes()
        _Exemptions = 0

        Me._loadSpName = "PayrollAccount_Get"
        LoadData(ds)
    End Sub

    Public ReadOnly Property PayrollAccountID() As Integer Implements Interfaces.IReadOnlyPayrollAccount.PayrollAccountID
        Get
            Return _id
        End Get
    End Property

    Public ReadOnly Property PayrollSchedule() As IReadOnlyPayrollSchedule Implements Interfaces.IReadOnlyPayrollAccount.PayrollSchedule
        Get
            Return _PayrollSchedule
        End Get
    End Property

    Public ReadOnly Property EmployeeID() As Integer Implements Interfaces.IReadOnlyPayrollAccount.EmployeeID
        Get
            Return _EmployeeID
        End Get
    End Property

    Public ReadOnly Property BaseWage() As Double Implements Interfaces.IReadOnlyPayrollAccount.BaseWage
        Get
            Return _BaseWage
        End Get
    End Property

    Public ReadOnly Property BaseWageType() As BaseWageTypes Implements Interfaces.IReadOnlyPayrollAccount.BaseWageType
        Get
            Return _BaseWageType
        End Get
    End Property

    Public ReadOnly Property Exemptions() As Integer Implements Interfaces.IReadOnlyPayrollAccount.Exemptions
        Get
            Return _Exemptions
        End Get
    End Property



    Public Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
        If ds.Tables.Count > 0 Then
            For Each dr As DataRow In ds.Tables(0).Rows
                If Not IsDBNull(dr.Item("ID")) Then
                    If Me._id = 0 Then
                        LoadData(dr)
                    End If

                End If
            Next
        End If

    End Sub
    Public Overrides Sub LoadData(ByVal dr As System.Data.DataRow)

        If Not IsDBNull(dr.Item("ID")) Then _id = CType(dr.Item("ID"), Integer)

        Me._PayrollSchedule.LoadData(dr)

        If Not IsDBNull(dr.Item("EmployeeID")) Then _EmployeeID = CType(dr.Item("EmployeeID"), Integer)

        If Not IsDBNull(dr.Item("BaseWage")) Then _BaseWage = CType(dr.Item("BaseWage"), Double)

        If Not IsDBNull(dr.Item("BaseWageTypeID")) Then _BaseWageType = CType(dr.Item("BaseWageTypeID"), BaseWageTypes)

        If Not IsDBNull(dr.Item("Exemptions")) Then _Exemptions = CType(dr.Item("Exemptions"), Integer)



    End Sub


End Class
