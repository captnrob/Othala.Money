

Option Explicit On

Imports Othala.Core.Library
Imports Othala.Core.Interfaces
Imports Othala.Money.Interfaces
Imports Othala.Core.Validation
Imports Othala.Common.CommonFunctions

<Serializable()>
Public Class DirectDepositAccountDetail
    Inherits OthalaBusinessBase
    Implements IDirectDepositAccountDetail


    Public Enum enmFields

        AccountID = 1
        Amount = 2
        DirectDepositAccountID = 3
        IsDeleted = 4

    End Enum
#Region "Private Members"
    Private _UserID As Integer
    Private _AccountID As Integer
    Private _Amount As Double
    Private _DirectDepositAccountID As Integer

#End Region

#Region "Constructors"
    Public Sub New(iUserId As Integer)
        MyBase.New()
        Initialize()
        _UserID = iUserId
    End Sub

    Public Sub New(ByVal ds As DataSet, iUserId As Integer)
        MyBase.New()
        Initialize()
        _UserID = iUserId
        Me.LoadData(ds)
    End Sub

    Public Sub New(ByVal dr As DataRow, iUserId As Integer)
        MyBase.New()
        Initialize()
        _UserID = iUserId
        Me.LoadData(dr)
    End Sub
#End Region

#Region "Initialization"
    Private Sub Initialize()
        _UserID = 0
        _AccountID = 0
        _Amount = 0
        _DirectDepositAccountID = 0


        Me._brokenRules.ClearRules()
        Me._createSpName = "DirectDepositAccountDetail_Create"
        Me._deleteSpName = "DirectDepositAccountDetail_Delete"
        Me._loadSpName = "DirectDepositAccountDetail_Get"
        Me._updateSpName = "DirectDepositAccountDetail_Update"
        Me._validateSpName = ""


        Me._brokenRules.AddRule("AccountID", "Account ID", Validation.ValidationRuleType.IsRequired)
        Me._brokenRules.AddRule("DirectDepositAccountID", "Direct Deposit Account ID", Validation.ValidationRuleType.IsRequired)

        ValidateMe()
    End Sub
#End Region

#Region "Validation"
    Private Sub ValidateMe()
        _brokenRules.CheckRules("AccountID", _AccountID)
        _brokenRules.CheckRules("DirectDepositAccountID", _DirectDepositAccountID)

    End Sub
#End Region

#Region "Property Declarations"
    Public ReadOnly Property DirectDepositAccountDetailID() As Integer Implements Interfaces.IDirectDepositAccountDetail.DirectDepositAccountDetailID
        Get
            Return _id
        End Get
    End Property


    Public Property AccountID() As Integer Implements Interfaces.IDirectDepositAccountDetail.AccountID
        Get
            Return _AccountID
        End Get
        Set(ByVal value As Integer)
            If Not Me._isDeleted Then
                If _AccountID <> value Then
                    Dim oldValue As String = _AccountID
                    If Not Me.BeforeEdit("AccountID", _AccountID, value) Then
                        _AccountID = value
                        Me._undoMgr.SetLastEdited(Me, DirectDepositAccountDetail.enmFields.AccountID, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("AccountID", oldValue, _AccountID)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property Amount() As Double Implements Interfaces.IDirectDepositAccountDetail.Amount
        Get
            Return _Amount
        End Get
        Set(ByVal value As Double)
            If Not Me._isDeleted Then
                If _Amount <> value Then
                    Dim oldValue As String = _Amount
                    If Not Me.BeforeEdit("Amount", _Amount, value) Then
                        _Amount = value
                        Me._undoMgr.SetLastEdited(Me, DirectDepositAccountDetail.enmFields.Amount, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("Amount", oldValue, _Amount)
                    End If
                End If
            Else
                Throw New Exception("Cannot edit deleted object.")
            End If
        End Set


    End Property

    Public Property DirectDepositAccountID() As Integer Implements Interfaces.IDirectDepositAccountDetail.DirectDepositAccountID
        Get
            Return _DirectDepositAccountID
        End Get
        Set(ByVal value As Integer)
            If Not Me._isDeleted Then
                If _DirectDepositAccountID <> value Then
                    Dim oldValue As String = _DirectDepositAccountID
                    If Not Me.BeforeEdit("DirectDepositAccountID", _DirectDepositAccountID, value) Then
                        _DirectDepositAccountID = value
                        Me._undoMgr.SetLastEdited(Me, DirectDepositAccountDetail.enmFields.DirectDepositAccountID, oldValue)
                        ValidateMe()
                        _isDirty = (oldValue <> value)
                        Me.AfterEdit("DirectDepositAccountID", oldValue, _DirectDepositAccountID)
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

            lstParams.Add(New Othala.Common.OthalaDataParameter("@AccountID", _AccountID))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@Amount", _Amount))

            lstParams.Add(New Othala.Common.OthalaDataParameter("@DirectDepositAccountID", _DirectDepositAccountID))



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
            _id = CType(dr.Item("DirectDepositAccountDetailId"), Integer)
            _isNew = False
        ElseIf Me.IsDeleted Then
            Me.Initialize()
        End If
        _isDirty = False
        AfterSave()
    End Sub

    Public Overloads Overrides Sub LoadData(ByVal dr As System.Data.DataRow)
        If Not IsDBNull(dr.Item("DirectDepositAccountDetailID")) Then _id = CType(dr.Item("DirectDepositAccountDetailID"), Integer)


        If Not IsDBNull(dr.Item("AccountID")) Then _AccountID = CType(dr.Item("AccountID"), Integer)

        If Not IsDBNull(dr.Item("Amount")) Then _Amount = CType(dr.Item("Amount"), Double)

        If Not IsDBNull(dr.Item("DirectDepositAccountID")) Then _DirectDepositAccountID = CType(dr.Item("DirectDepositAccountID"), Integer)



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


                Case Is = enmFields.AccountID
                    Me.AccountID = ur.OldValue

                Case Is = enmFields.Amount
                    Me.Amount = ur.OldValue

                Case Is = enmFields.DirectDepositAccountID
                    Me.DirectDepositAccountID = ur.OldValue



                Case Is = Employer.enmFields.IsDeleted
                    Me._isDeleted = ur.OldValue
            End Select
            ValidateMe()
            Me._undoMgr.FinishUndo()
        End If

    End Sub
#End Region
End Class
