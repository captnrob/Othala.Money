

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class PayrollAccountDetail
    Inherits OthalaBusinessBase
    Implements IPayrollAccountDetail


    Public Enum enmFields
        PayrollAccountID = 0
        PayrollCalendarID = 1
        HoursWorked = 2
        Rate = 3
        BaseWageTypeID = 4
        GrossWages = 5
        PreTaxDeductions = 6
        AdjGrossWages = 7
        Exemptions = 8
        FedTax = 9
        SSTax = 10
        MedTax = 11
        StateTax = 12
        OtherTax = 13
        OtherWithholding = 14
        PayAdvance = 15
        NetPay = 16
        IsDeleted = 17

    End Enum
#Region "Private Members"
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
#End Region

#Region "Constructors"
    Public Sub New(iUserId As Integer)
        MyBase.New()
        _UserID = iUserId
        Initialize()
    End Sub

    Public Sub New(ByVal ds As DataSet, iUserId As Integer)
        MyBase.New()
        _UserID = iUserId
        Initialize()
        Me.LoadData(ds)
    End Sub

    Public Sub New(ByVal dr As DataRow, iUserId As Integer)
        MyBase.New()
        _UserID = iUserId
        Initialize()
        Me.LoadData(dr)
    End Sub
#End Region

#Region "Initialization"
    Private Sub Initialize()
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


        Me._brokenRules.ClearRules()
        Me._createSpName = "PayrollAccountDetail_Create"
        Me._deleteSpName = "PayrollAccountDetail_Delete"
        Me._loadSpName = "PayrollAccountDetail_Get"
        Me._updateSpName = "PayrollAccountDetail_Update"
        Me._validateSpName = ""

        Me._brokenRules.AddRule("PayrollAccountID", "Payroll Account ID", Validation.ValidationRuleType.IsRequired)


        Me._brokenRules.AddRule("PayrollCalendarID", "Payroll Calendar ID", Validation.ValidationRuleType.IsRequired)



















        ValidateMe()
    End Sub
#End Region

#Region "Validation"
    Private Sub ValidateMe()
        _brokenRules.CheckRules("PayrollAccountID", _PayrollAccountID)

        _brokenRules.CheckRules("PayrollCalendarID", _PayrollCalendarID)


















    End Sub
#End Region

#Region "Property Declarations"
    Public ReadOnly Property PayrollAccountDetailID() As Integer Implements Interfaces.IPayrollAccountDetail.PayrollAccountDetailID
        Get
            Return _id
        End Get
    End Property

    Public Property PayrollAccountID() As Integer Implements Interfaces.IPayrollAccountDetail.PayrollAccountID
        Get
            Return _PayrollAccountID
        End Get
        Set(ByVal value As Integer)
            If Not Me._isDeleted Then
                If _PayrollAccountID <> value Then
                    Dim oldValue As String = _PayrollAccountID
                    If Not Me.BeforeEdit("PayrollAccountID", _PayrollAccountID, value) Then
                        _PayrollAccountID = value
                        Me._undoMgr.SetLastEdited(Me, PayrollAccountDetail.enmFields.PayrollAccountID, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("PayrollAccountID", oldValue, _PayrollAccountID)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property PayrollCalendarID() As Integer Implements Interfaces.IPayrollAccountDetail.PayrollCalendarID
        Get
            Return _PayrollCalendarID
        End Get
        Set(ByVal value As Integer)
            If Not Me._isDeleted Then
                If _PayrollCalendarID <> value Then
                    Dim oldValue As String = _PayrollCalendarID
                    If Not Me.BeforeEdit("PayrollCalendarID", _PayrollCalendarID, value) Then
                        _PayrollCalendarID = value
                        Me._undoMgr.SetLastEdited(Me, PayrollAccountDetail.enmFields.PayrollCalendarID, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("PayrollCalendarID", oldValue, _PayrollCalendarID)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property HoursWorked() As Integer Implements Interfaces.IPayrollAccountDetail.HoursWorked
        Get
            Return _HoursWorked
        End Get
        Set(ByVal value As Integer)
            If Not Me._isDeleted Then
                If _HoursWorked <> value Then
                    Dim oldValue As String = _HoursWorked
                    If Not Me.BeforeEdit("HoursWorked", _HoursWorked, value) Then
                        _HoursWorked = value
                        Me._undoMgr.SetLastEdited(Me, PayrollAccountDetail.enmFields.HoursWorked, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("HoursWorked", oldValue, _HoursWorked)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property Rate() As Double Implements Interfaces.IPayrollAccountDetail.Rate
        Get
            Return _Rate
        End Get
        Set(ByVal value As Double)
            If Not Me._isDeleted Then
                If _Rate <> value Then
                    Dim oldValue As String = _Rate
                    If Not Me.BeforeEdit("Rate", _Rate, value) Then
                        _Rate = value
                        Me._undoMgr.SetLastEdited(Me, PayrollAccountDetail.enmFields.Rate, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("Rate", oldValue, _Rate)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property BaseWageTypeID() As BaseWageTypes Implements Interfaces.IPayrollAccountDetail.BaseWageTypeID
        Get
            Return _BaseWageTypeID
        End Get
        Set(ByVal value As BaseWageTypes)
            If Not Me._isDeleted Then
                If _BaseWageTypeID <> value Then
                    Dim oldValue As String = _BaseWageTypeID
                    If Not Me.BeforeEdit("BaseWageTypeID", _BaseWageTypeID, value) Then
                        _BaseWageTypeID = value
                        Me._undoMgr.SetLastEdited(Me, PayrollAccountDetail.enmFields.BaseWageTypeID, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("BaseWageTypeID", oldValue, _BaseWageTypeID)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property GrossWages() As Double Implements Interfaces.IPayrollAccountDetail.GrossWages
        Get
            Return _GrossWages
        End Get
        Set(ByVal value As Double)
            If Not Me._isDeleted Then
                If _GrossWages <> value Then
                    Dim oldValue As String = _GrossWages
                    If Not Me.BeforeEdit("GrossWages", _GrossWages, value) Then
                        _GrossWages = value
                        Me._undoMgr.SetLastEdited(Me, PayrollAccountDetail.enmFields.GrossWages, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("GrossWages", oldValue, _GrossWages)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property PreTaxDeductions() As Double Implements Interfaces.IPayrollAccountDetail.PreTaxDeductions
        Get
            Return _PreTaxDeductions
        End Get
        Set(ByVal value As Double)
            If Not Me._isDeleted Then
                If _PreTaxDeductions <> value Then
                    Dim oldValue As String = _PreTaxDeductions
                    If Not Me.BeforeEdit("PreTaxDeductions", _PreTaxDeductions, value) Then
                        _PreTaxDeductions = value
                        Me._undoMgr.SetLastEdited(Me, PayrollAccountDetail.enmFields.PreTaxDeductions, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("PreTaxDeductions", oldValue, _PreTaxDeductions)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property AdjGrossWages() As Double Implements Interfaces.IPayrollAccountDetail.AdjGrossWages
        Get
            Return _AdjGrossWages
        End Get
        Set(ByVal value As Double)
            If Not Me._isDeleted Then
                If _AdjGrossWages <> value Then
                    Dim oldValue As String = _AdjGrossWages
                    If Not Me.BeforeEdit("AdjGrossWages", _AdjGrossWages, value) Then
                        _AdjGrossWages = value
                        Me._undoMgr.SetLastEdited(Me, PayrollAccountDetail.enmFields.AdjGrossWages, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("AdjGrossWages", oldValue, _AdjGrossWages)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property Exemptions() As Double Implements Interfaces.IPayrollAccountDetail.Exemptions
        Get
            Return _Exemptions
        End Get
        Set(ByVal value As Double)
            If Not Me._isDeleted Then
                If _Exemptions <> value Then
                    Dim oldValue As String = _Exemptions
                    If Not Me.BeforeEdit("Exemptions", _Exemptions, value) Then
                        _Exemptions = value
                        Me._undoMgr.SetLastEdited(Me, PayrollAccountDetail.enmFields.Exemptions, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("Exemptions", oldValue, _Exemptions)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property FedTax() As Double Implements Interfaces.IPayrollAccountDetail.FedTax
        Get
            Return _FedTax
        End Get
        Set(ByVal value As Double)
            If Not Me._isDeleted Then
                If _FedTax <> value Then
                    Dim oldValue As String = _FedTax
                    If Not Me.BeforeEdit("FedTax", _FedTax, value) Then
                        _FedTax = value
                        Me._undoMgr.SetLastEdited(Me, PayrollAccountDetail.enmFields.FedTax, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("FedTax", oldValue, _FedTax)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property SSTax() As Double Implements Interfaces.IPayrollAccountDetail.SSTax
        Get
            Return _SSTax
        End Get
        Set(ByVal value As Double)
            If Not Me._isDeleted Then
                If _SSTax <> value Then
                    Dim oldValue As String = _SSTax
                    If Not Me.BeforeEdit("SSTax", _SSTax, value) Then
                        _SSTax = value
                        Me._undoMgr.SetLastEdited(Me, PayrollAccountDetail.enmFields.SSTax, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("SSTax", oldValue, _SSTax)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property MedTax() As Double Implements Interfaces.IPayrollAccountDetail.MedTax
        Get
            Return _MedTax
        End Get
        Set(ByVal value As Double)
            If Not Me._isDeleted Then
                If _MedTax <> value Then
                    Dim oldValue As String = _MedTax
                    If Not Me.BeforeEdit("MedTax", _MedTax, value) Then
                        _MedTax = value
                        Me._undoMgr.SetLastEdited(Me, PayrollAccountDetail.enmFields.MedTax, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("MedTax", oldValue, _MedTax)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property StateTax() As Double Implements Interfaces.IPayrollAccountDetail.StateTax
        Get
            Return _StateTax
        End Get
        Set(ByVal value As Double)
            If Not Me._isDeleted Then
                If _StateTax <> value Then
                    Dim oldValue As String = _StateTax
                    If Not Me.BeforeEdit("StateTax", _StateTax, value) Then
                        _StateTax = value
                        Me._undoMgr.SetLastEdited(Me, PayrollAccountDetail.enmFields.StateTax, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("StateTax", oldValue, _StateTax)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property OtherTax() As Double Implements Interfaces.IPayrollAccountDetail.OtherTax
        Get
            Return _OtherTax
        End Get
        Set(ByVal value As Double)
            If Not Me._isDeleted Then
                If _OtherTax <> value Then
                    Dim oldValue As String = _OtherTax
                    If Not Me.BeforeEdit("OtherTax", _OtherTax, value) Then
                        _OtherTax = value
                        Me._undoMgr.SetLastEdited(Me, PayrollAccountDetail.enmFields.OtherTax, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("OtherTax", oldValue, _OtherTax)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property OtherWithholding() As Double Implements Interfaces.IPayrollAccountDetail.OtherWithholding
        Get
            Return _OtherWithholding
        End Get
        Set(ByVal value As Double)
            If Not Me._isDeleted Then
                If _OtherWithholding <> value Then
                    Dim oldValue As String = _OtherWithholding
                    If Not Me.BeforeEdit("OtherWithholding", _OtherWithholding, value) Then
                        _OtherWithholding = value
                        Me._undoMgr.SetLastEdited(Me, PayrollAccountDetail.enmFields.OtherWithholding, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("OtherWithholding", oldValue, _OtherWithholding)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property PayAdvance() As Double Implements Interfaces.IPayrollAccountDetail.PayAdvance
        Get
            Return _PayAdvance
        End Get
        Set(ByVal value As Double)
            If Not Me._isDeleted Then
                If _PayAdvance <> value Then
                    Dim oldValue As String = _PayAdvance
                    If Not Me.BeforeEdit("PayAdvance", _PayAdvance, value) Then
                        _PayAdvance = value
                        Me._undoMgr.SetLastEdited(Me, PayrollAccountDetail.enmFields.PayAdvance, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("PayAdvance", oldValue, _PayAdvance)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property NetPay() As Double Implements Interfaces.IPayrollAccountDetail.NetPay
        Get
            Return _NetPay
        End Get
        Set(ByVal value As Double)
            If Not Me._isDeleted Then
                If _NetPay <> value Then
                    Dim oldValue As String = _NetPay
                    If Not Me.BeforeEdit("NetPay", _NetPay, value) Then
                        _NetPay = value
                        Me._undoMgr.SetLastEdited(Me, PayrollAccountDetail.enmFields.NetPay, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("NetPay", oldValue, _NetPay)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property




    Public Overrides ReadOnly Property SaveParameters() As System.Collections.Generic.List(Of Othala.Core.Interfaces.IOthalaDataParameter)
        Get

            Dim lstParams As New List(Of IOthalaDataParameter)
            If Not Me.IsNew Then lstParams.Add(New Othala.Common.OthalaDataParameter("@ID", _id))
            lstParams.Add(New Othala.Common.OthalaDataParameter("@UserID", _UserID))
            lstParams.Add(New Othala.Common.OthalaDataParameter("@PayrollAccountID", _PayrollAccountID))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@PayrollCalendarID", _PayrollCalendarID))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@HoursWorked", _HoursWorked))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@Rate", _Rate))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@BaseWageTypeID", _BaseWageTypeID))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@GrossWages", _GrossWages))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@PreTaxDeductions", _PreTaxDeductions))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@AdjGrossWages", _AdjGrossWages))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@Exemptions", _Exemptions))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@FedTax", _FedTax))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@SSTax", _SSTax))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@MedTax", _MedTax))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@StateTax", _StateTax))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@OtherTax", _OtherTax))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@OtherWithholding", _OtherWithholding))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@PayAdvance", _PayAdvance))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@NetPay", _NetPay))



            Return lstParams
        End Get
    End Property
#End Region

#Region "Methods"
    Public Overloads Overrides Sub DataSaved(ByVal iId As Integer)
        If Me.IsNew Then
            _id = iId
            _isNew = False
        ElseIf Me.IsDeleted Then
            Me.Initialize()
        End If
        _isDirty = False
        AfterSave()
    End Sub

    Public Overloads Overrides Sub DataSaved(ByVal dr As System.Data.DataRow)
        If Me.IsNew Then
            _id = CType(dr.Item("PayrollAccountDetailId"), Integer)
            _isNew = False
        ElseIf Me.IsDeleted Then
            Me.Initialize()
        End If
        _isDirty = False
        AfterSave()
    End Sub

    Public Overloads Overrides Sub LoadData(ByVal dr As System.Data.DataRow)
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



        ValidateMe()
        Me._isDirty = False
        Me._isNew = False
    End Sub

    Public Overloads Overrides Sub LoadData(ByVal ds As System.Data.DataSet)
        If ds.Tables.Count > 0 Then
            For Each dr As DataRow In ds.Tables(0).Rows
                If _id = 0 Then
                    LoadData(dr)
                End If
            Next
            ValidateMe()
            Me._isDirty = False
            Me._isNew = False
        End If
    End Sub

    Public Overrides Sub Undo()
        Dim ur As UndoRecord = Nothing
        Dim LastChangeDate As Date = Date.MinValue
        Dim LastChangeUID As String = ""

        If Me._undoMgr.HasUndoItems Then
            ur = Me._undoMgr.GetLastChange
            LastChangeDate = ur.ChangeTime
            LastChangeUID = Me._undoMgr.GetLastChange.ChangedObjectUid
        End If

        If Me.IsParent Then
            'Get Most recent change to child objects
            For Each obj As IOthalaBusinessBase In Me._children
                If obj.LastChangedUID <> "" AndAlso Date.Compare(obj.LastChangedDate, LastChangeDate) > 0 Then
                    LastChangeUID = obj.LastChangedUID
                    LastChangeDate = obj.LastChangedDate
                End If
            Next

            'loop thru children again and call undo if any match the last changed UID
            For Each obj As IOthalaBusinessBase In Me._children
                If obj.Uid = LastChangeUID Then
                    obj.Undo()
                End If
            Next
        End If


        If ur IsNot Nothing AndAlso Me.Uid = LastChangeUID Then
            Me._undoMgr.StartUndo()

            Select Case ur.ChangedField
                Case Is = enmFields.PayrollAccountID
                    Me.PayrollAccountID = ur.OldValue

                Case Is = enmFields.PayrollCalendarID
                    Me.PayrollCalendarID = ur.OldValue

                Case Is = enmFields.HoursWorked
                    Me.HoursWorked = ur.OldValue

                Case Is = enmFields.Rate
                    Me.Rate = ur.OldValue


                Case Is = enmFields.GrossWages
                    Me.GrossWages = ur.OldValue

                Case Is = enmFields.PreTaxDeductions
                    Me.PreTaxDeductions = ur.OldValue

                Case Is = enmFields.AdjGrossWages
                    Me.AdjGrossWages = ur.OldValue

                Case Is = enmFields.Exemptions
                    Me.Exemptions = ur.OldValue

                Case Is = enmFields.FedTax
                    Me.FedTax = ur.OldValue

                Case Is = enmFields.SSTax
                    Me.SSTax = ur.OldValue

                Case Is = enmFields.MedTax
                    Me.MedTax = ur.OldValue

                Case Is = enmFields.StateTax
                    Me.StateTax = ur.OldValue

                Case Is = enmFields.OtherTax
                    Me.OtherTax = ur.OldValue

                Case Is = enmFields.OtherWithholding
                    Me.OtherWithholding = ur.OldValue

                Case Is = enmFields.PayAdvance
                    Me.PayAdvance = ur.OldValue

                Case Is = enmFields.NetPay
                    Me.NetPay = ur.OldValue



                Case Is = Employer.enmFields.IsDeleted
                    Me._isDeleted = ur.OldValue
            End Select
            ValidateMe()
            Me._undoMgr.FinishUndo()
        End If

    End Sub
#End Region
End Class
