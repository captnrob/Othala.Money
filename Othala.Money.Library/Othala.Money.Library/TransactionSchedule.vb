

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class TransactionSchedule
    Inherits OthalaBusinessBase
    Implements ITransactionSchedule


    Public Enum enmFields
        CreditAccountID = 1
        DebitAccountID = 2
        TransactionAmount = 3
        TransactionTypeID = 4
        ScheduleType = 5
        ScheduleValue = 6
        IsDeleted = 7

    End Enum
#Region "Private Members"
    Private _UserID As Integer
    Private _CreditAccountID As String
    Private _DebitAccountID As String
    Private _TransactionAmount As Double
    Private _TransactionTypeID As TransactionTypes
    Private _ScheduleType As ScheduleType
    Private _ScheduleValue As Integer
    Private _NextScheduleDate As Date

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

        _CreditAccountID = ""
        _DebitAccountID = ""
        _TransactionAmount = 0
        _TransactionTypeID = TransactionTypes.Debit
        _ScheduleType = Interfaces.ScheduleType.Monthly
        _ScheduleValue = 0
        _NextScheduleDate = Date.MinValue


        Me._brokenRules.ClearRules()
        Me._createSpName = "TransactionSchedule_Create"
        Me._deleteSpName = "TransactionSchedule_Delete"
        Me._loadSpName = "TransactionSchedule_Get"
        Me._updateSpName = "TransactionSchedule_Update"
        Me._validateSpName = ""

        Me._brokenRules.AddRule("TransactionAmount", "Transaction Amount", Validation.ValidationRuleType.NumberMustNotBeZero)


        ValidateMe()
    End Sub
#End Region

#Region "Validation"
    Private Sub ValidateMe()
        _brokenRules.CheckRules("TransactionAmount", _TransactionAmount)

    End Sub
#End Region

#Region "Property Declarations"
    Public ReadOnly Property TransactionScheduleID() As Integer Implements Interfaces.ITransactionSchedule.TransactionScheduleID
        Get
            Return _id
        End Get
    End Property



    Public Property CreditAccountID() As String Implements Interfaces.ITransactionSchedule.CreditAccountID
        Get
            Return _CreditAccountID
        End Get
        Set(ByVal value As String)
            If Not Me._isDeleted Then
                If _CreditAccountID <> value Then
                    Dim oldValue As String = _CreditAccountID
                    If Not Me.BeforeEdit("CreditAccountID", _CreditAccountID, value) Then
                        _CreditAccountID = value
                        Me._undoMgr.SetLastEdited(Me, TransactionSchedule.enmFields.CreditAccountID, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("CreditAccountID", oldValue, _CreditAccountID)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property DebitAccountID() As String Implements Interfaces.ITransactionSchedule.DebitAccountID
        Get
            Return _DebitAccountID
        End Get
        Set(ByVal value As String)
            If Not Me._isDeleted Then
                If _DebitAccountID <> value Then
                    Dim oldValue As String = _DebitAccountID
                    If Not Me.BeforeEdit("DebitAccountID", _DebitAccountID, value) Then
                        _DebitAccountID = value
                        Me._undoMgr.SetLastEdited(Me, TransactionSchedule.enmFields.DebitAccountID, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("DebitAccountID", oldValue, _DebitAccountID)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property TransactionAmount() As Double Implements Interfaces.ITransactionSchedule.TransactionAmount
        Get
            Return _TransactionAmount
        End Get
        Set(ByVal value As Double)
            If Not Me._isDeleted Then
                If _TransactionAmount <> value Then
                    Dim oldValue As String = _TransactionAmount
                    If Not Me.BeforeEdit("TransactionAmount", _TransactionAmount, value) Then
                        _TransactionAmount = value
                        Me._undoMgr.SetLastEdited(Me, TransactionSchedule.enmFields.TransactionAmount, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("TransactionAmount", oldValue, _TransactionAmount)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property TransactionTypeID() As TransactionTypes Implements Interfaces.ITransactionSchedule.TransactionTypeID
        Get
            Return _TransactionTypeID
        End Get
        Set(ByVal value As TransactionTypes)
            If Not Me._isDeleted Then
                If _TransactionTypeID <> value Then
                    Dim oldValue As String = _TransactionTypeID
                    If Not Me.BeforeEdit("TransactionTypeID", _TransactionTypeID, value) Then
                        _TransactionTypeID = value
                        Me._undoMgr.SetLastEdited(Me, TransactionSchedule.enmFields.TransactionTypeID, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("TransactionTypeID", oldValue, _TransactionTypeID)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property ScheduleType() As ScheduleType Implements Interfaces.ITransactionSchedule.ScheduleType
        Get
            Return _ScheduleType
        End Get
        Set(ByVal value As ScheduleType)
            If Not Me._isDeleted Then
                If _ScheduleType <> value Then
                    Dim oldValue As String = _ScheduleType
                    If Not Me.BeforeEdit("ScheduleType", _ScheduleType, value) Then
                        _ScheduleType = value
                        Me._undoMgr.SetLastEdited(Me, TransactionSchedule.enmFields.ScheduleType, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("ScheduleType", oldValue, _ScheduleType)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property ScheduleValue() As Integer Implements Interfaces.ITransactionSchedule.ScheduleValue
        Get
            Return _ScheduleValue
        End Get
        Set(ByVal value As Integer)
            If Not Me._isDeleted Then
                If _ScheduleValue <> value Then
                    Dim oldValue As String = _ScheduleValue
                    If Not Me.BeforeEdit("ScheduleValue", _ScheduleValue, value) Then
                        _ScheduleValue = value
                        Me._undoMgr.SetLastEdited(Me, TransactionSchedule.enmFields.ScheduleValue, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("ScheduleValue", oldValue, _ScheduleValue)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public ReadOnly Property NextScheduleDate() As Date Implements Interfaces.ITransactionSchedule.NextScheduleDate
        Get
            Return _NextScheduleDate
        End Get
    End Property




    Public Overrides ReadOnly Property SaveParameters() As System.Collections.Generic.List(Of Othala.Core.Interfaces.IOthalaDataParameter)
        Get

            Dim lstParams As New List(Of IOthalaDataParameter)
            If Not Me.IsNew Then lstParams.Add(New Othala.Common.OthalaDataParameter("@ID", _id))
            lstParams.Add(New Othala.Common.OthalaDataParameter("@UserID", _UserID))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@CreditAccountID", _CreditAccountID))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@DebitAccountID", _DebitAccountID))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@TransactionAmount", _TransactionAmount))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@TransactionTypeID", _TransactionTypeID))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@ScheduleTypeID", _ScheduleType))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@ScheduleValue", _ScheduleValue))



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
            _id = CType(dr.Item("TransactionScheduleId"), Integer)
            _isNew = False
        ElseIf Me.IsDeleted Then
            Me.Initialize()
        End If
        _isDirty = False
        AfterSave()
    End Sub

    Public Overloads Overrides Sub LoadData(ByVal dr As System.Data.DataRow)
        If Not IsDBNull(dr.Item("TransactionScheduleID")) Then _id = CType(dr.Item("TransactionScheduleID"), Integer)

        If Not IsDBNull(dr.Item("CreditAccountID")) Then _CreditAccountID = dr.Item("CreditAccountID").ToString

        If Not IsDBNull(dr.Item("DebitAccountID")) Then _DebitAccountID = dr.Item("DebitAccountID").ToString

        If Not IsDBNull(dr.Item("TransactionAmount")) Then _TransactionAmount = CType(dr.Item("TransactionAmount"), Double)

        If Not IsDBNull(dr.Item("TransactionTypeID")) Then _TransactionTypeID = CType(dr.Item("TransactionTypeID"), TransactionTypes)

        If Not IsDBNull(dr.Item("ScheduleTypeID")) Then _ScheduleType = CType(dr.Item("ScheduleTypeID"), ScheduleType)

        If Not IsDBNull(dr.Item("ScheduleValue")) Then _ScheduleValue = CType(dr.Item("ScheduleValue"), Integer)

        If Not IsDBNull(dr.Item("NextScheduleDate")) Then _NextScheduleDate = CType(dr.Item("NextScheduleDate"), Date)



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

                Case Is = enmFields.CreditAccountID
                    Me.CreditAccountID = ur.OldValue

                Case Is = enmFields.DebitAccountID
                    Me.DebitAccountID = ur.OldValue

                Case Is = enmFields.TransactionAmount
                    Me.TransactionAmount = ur.OldValue



                Case Is = enmFields.ScheduleValue
                    Me.ScheduleValue = ur.OldValue



                Case Is = Employer.enmFields.IsDeleted
                    Me._isDeleted = ur.OldValue
            End Select
            ValidateMe()
            Me._undoMgr.FinishUndo()
        End If

    End Sub
#End Region
End Class
