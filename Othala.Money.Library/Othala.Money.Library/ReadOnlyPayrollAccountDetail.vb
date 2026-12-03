

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class ReadOnlyPayrollAccountDetail
    Inherits OthalaReadOnlyBusinessBase
    Implements IReadOnlyPayrollAccountDetail



    Private _PayrollAccountID As Integer
    Private _PayrollCalendarID As Integer
    Private _HoursWorked As Integer
    Private _Rate As Double
    Private _BaseWageTypeID As BaseWageTypes
    Private _GrossWages As Double
    Private _PreTaxDeductions As Double
    Private _AdjGrossWages As Double
    Private _Exemptions As Double
    Private _FedTax As Double
    Private _SSTax As Double
    Private _MedTax As Double
    Private _StateTax As Double
    Private _OtherTax As Double
    Private _OtherWithholding As Double
    Private _PayAdvance As Double
    Private _NetPay As Double

    Private _UserID As Integer

    Public Sub New(iUserId As Integer)
        MyBase.New()
        _UserID = iUserId
        Me._loadSpName = "PayrollAccountDetail_Get"

        _PayrollAccountID = 0
        _PayrollCalendarID = 0
        _HoursWorked = 0
        _Rate = 0
        _BaseWageTypeID = New BaseWageTypes()
        _GrossWages = 0
        _PreTaxDeductions = 0
        _AdjGrossWages = 0
        _Exemptions = 0
        _FedTax = 0
        _SSTax = 0
        _MedTax = 0
        _StateTax = 0
        _OtherTax = 0
        _OtherWithholding = 0
        _PayAdvance = 0
        _NetPay = 0

    End Sub
    Public Sub New(ByVal dr As DataRow, iUserId As Integer)
        MyBase.New()
        _UserID = iUserId
        _PayrollAccountID = 0
        _PayrollCalendarID = 0
        _HoursWorked = 0
        _Rate = 0
        _BaseWageTypeID = New BaseWageTypes()
        _GrossWages = 0
        _PreTaxDeductions = 0
        _AdjGrossWages = 0
        _Exemptions = 0
        _FedTax = 0
        _SSTax = 0
        _MedTax = 0
        _StateTax = 0
        _OtherTax = 0
        _OtherWithholding = 0
        _PayAdvance = 0
        _NetPay = 0


        Me._loadSpName = "PayrollAccountDetail_Get"
        LoadData(dr)
    End Sub
    Public Sub New(ByVal ds As DataSet, iUserId As Integer)
        MyBase.New()
        _UserID = iUserId
        _PayrollAccountID = 0
        _PayrollCalendarID = 0
        _HoursWorked = 0
        _Rate = 0
        _BaseWageTypeID = New BaseWageTypes()
        _GrossWages = 0
        _PreTaxDeductions = 0
        _AdjGrossWages = 0
        _Exemptions = 0
        _FedTax = 0
        _SSTax = 0
        _MedTax = 0
        _StateTax = 0
        _OtherTax = 0
        _OtherWithholding = 0
        _PayAdvance = 0
        _NetPay = 0

        Me._loadSpName = "PayrollAccountDetail_Get"
        LoadData(ds)
    End Sub

    Public ReadOnly Property PayrollAccountDetailID() As Integer Implements Interfaces.IReadOnlyPayrollAccountDetail.PayrollAccountDetailID
        Get
            Return _id
        End Get
    End Property

    Public ReadOnly Property PayrollAccountID() As Integer Implements Interfaces.IReadOnlyPayrollAccountDetail.PayrollAccountID
        Get
            Return _PayrollAccountID
        End Get
    End Property

    Public ReadOnly Property PayrollCalendarID() As Integer Implements Interfaces.IReadOnlyPayrollAccountDetail.PayrollCalendarID
        Get
            Return _PayrollCalendarID
        End Get
    End Property

    Public ReadOnly Property HoursWorked() As Integer Implements Interfaces.IReadOnlyPayrollAccountDetail.HoursWorked
        Get
            Return _HoursWorked
        End Get
    End Property

    Public ReadOnly Property Rate() As Double Implements Interfaces.IReadOnlyPayrollAccountDetail.Rate
        Get
            Return _Rate
        End Get
    End Property

    Public ReadOnly Property BaseWageTypeID() As BaseWageTypes Implements Interfaces.IReadOnlyPayrollAccountDetail.BaseWageTypeID
        Get
            Return _BaseWageTypeID
        End Get
    End Property

    Public ReadOnly Property GrossWages() As Double Implements Interfaces.IReadOnlyPayrollAccountDetail.GrossWages
        Get
            Return _GrossWages
        End Get
    End Property

    Public ReadOnly Property PreTaxDeductions() As Double Implements Interfaces.IReadOnlyPayrollAccountDetail.PreTaxDeductions
        Get
            Return _PreTaxDeductions
        End Get
    End Property

    Public ReadOnly Property AdjGrossWages() As Double Implements Interfaces.IReadOnlyPayrollAccountDetail.AdjGrossWages
        Get
            Return _AdjGrossWages
        End Get
    End Property

    Public ReadOnly Property Exemptions() As Double Implements Interfaces.IReadOnlyPayrollAccountDetail.Exemptions
        Get
            Return _Exemptions
        End Get
    End Property

    Public ReadOnly Property FedTax() As Double Implements Interfaces.IReadOnlyPayrollAccountDetail.FedTax
        Get
            Return _FedTax
        End Get
    End Property

    Public ReadOnly Property SSTax() As Double Implements Interfaces.IReadOnlyPayrollAccountDetail.SSTax
        Get
            Return _SSTax
        End Get
    End Property

    Public ReadOnly Property MedTax() As Double Implements Interfaces.IReadOnlyPayrollAccountDetail.MedTax
        Get
            Return _MedTax
        End Get
    End Property

    Public ReadOnly Property StateTax() As Double Implements Interfaces.IReadOnlyPayrollAccountDetail.StateTax
        Get
            Return _StateTax
        End Get
    End Property

    Public ReadOnly Property OtherTax() As Double Implements Interfaces.IReadOnlyPayrollAccountDetail.OtherTax
        Get
            Return _OtherTax
        End Get
    End Property

    Public ReadOnly Property OtherWithholding() As Double Implements Interfaces.IReadOnlyPayrollAccountDetail.OtherWithholding
        Get
            Return _OtherWithholding
        End Get
    End Property

    Public ReadOnly Property PayAdvance() As Double Implements Interfaces.IReadOnlyPayrollAccountDetail.PayAdvance
        Get
            Return _PayAdvance
        End Get
    End Property

    Public ReadOnly Property NetPay() As Double Implements Interfaces.IReadOnlyPayrollAccountDetail.NetPay
        Get
            Return _NetPay
        End Get
    End Property



    Public Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
        If ds.Tables.Count > 0 Then
            For Each dr As DataRow In ds.Tables(0).Rows
                If Not IsDBNull(dr.Item("PayrollAccountDetailId")) Then
                    If Me._id = 0 Then
                        LoadData(dr)
                    End If

                End If
            Next
        End If

    End Sub
    Public Overrides Sub LoadData(ByVal dr As System.Data.DataRow)

        If Not IsDBNull(dr.Item("PayrollAccountDetailID")) Then _id = CType(dr.Item("PayrollAccountDetailID"), Integer)

        If Not IsDBNull(dr.Item("PayrollAccountID")) Then _PayrollAccountID = CType(dr.Item("PayrollAccountID"), Integer)

        If Not IsDBNull(dr.Item("PayrollCalendarID")) Then _PayrollCalendarID = CType(dr.Item("PayrollCalendarID"), Integer)

        If Not IsDBNull(dr.Item("HoursWorked")) Then _HoursWorked = CType(dr.Item("HoursWorked"), Integer)

        If Not IsDBNull(dr.Item("Rate")) Then _Rate = CType(dr.Item("Rate"), Double)

        If Not IsDBNull(dr.Item("BaseWageTypeID")) Then _BaseWageTypeID = CType(dr.Item("BaseWageTypeID"), BaseWageTypes)

        If Not IsDBNull(dr.Item("GrossWages")) Then _GrossWages = CType(dr.Item("GrossWages"), Double)

        If Not IsDBNull(dr.Item("PreTaxDeductions")) Then _PreTaxDeductions = CType(dr.Item("PreTaxDeductions"), Double)

        If Not IsDBNull(dr.Item("AdjGrossWages")) Then _AdjGrossWages = CType(dr.Item("AdjGrossWages"), Double)

        If Not IsDBNull(dr.Item("Exemptions")) Then _Exemptions = CType(dr.Item("Exemptions"), Double)

        If Not IsDBNull(dr.Item("FedTax")) Then _FedTax = CType(dr.Item("FedTax"), Double)

        If Not IsDBNull(dr.Item("SSTax")) Then _SSTax = CType(dr.Item("SSTax"), Double)

        If Not IsDBNull(dr.Item("MedTax")) Then _MedTax = CType(dr.Item("MedTax"), Double)

        If Not IsDBNull(dr.Item("StateTax")) Then _StateTax = CType(dr.Item("StateTax"), Double)

        If Not IsDBNull(dr.Item("OtherTax")) Then _OtherTax = CType(dr.Item("OtherTax"), Double)

        If Not IsDBNull(dr.Item("OtherWithholding")) Then _OtherWithholding = CType(dr.Item("OtherWithholding"), Double)

        If Not IsDBNull(dr.Item("PayAdvance")) Then _PayAdvance = CType(dr.Item("PayAdvance"), Double)

        If Not IsDBNull(dr.Item("NetPay")) Then _NetPay = CType(dr.Item("NetPay"), Double)



    End Sub


End Class
