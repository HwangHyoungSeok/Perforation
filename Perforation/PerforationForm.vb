Imports System.Runtime.InteropServices
Imports System.Collections.Generic
Imports System.Text
Imports Inventor
Imports IO = System.IO
Imports Drawing = System.Drawing
Imports WinForms = System.Windows.Forms
Public Class PerforationForm
    Private Const WM_NCLBUTTONDOWN As Integer = &HA1
    Private Const HTCAPTION As Integer = 2
    Private Const USER_DEFINED_PROPERTY_SET_ID As String =
        "{D5CDD505-2E9C-101B-9397-08002B2CF9AE}"
    Private Shared ReadOnly TARGET_PART_FILE_NAME_KEYWORDS As String() = {
    "BULKHEAD_UNION",
    "PANEL_MOUNT",
    "PANEL_MOUNTING_UNION",
    "TUBE_SOCKET_WELD_CONNECTOR",
    "MACHINING_CONNECTOR"
}
    Private Const DUPLICATE_HOLE_POINT_TOLERANCE_CM As Double = 0.01
    Private Const NEXT_FACE_RAY_RADIUS_CM As Double = 0.0001
    Private Const NEXT_FACE_IGNORE_DISTANCE_CM As Double = 0.001
    Private Const DEFAULT_HOLE_FEATURE_GROUP_NAME As String = "HOLE"
    Private Const PERFORATION_POINT_ATTRIBUTE_SET As String =
    "HYE_PerforationPoint"
    Private Const PERFORATION_FEATURE_ATTRIBUTE_SET As String =
    "HYE_PerforationFeature"
    Private Const PERFORATION_MANAGED_BY_VALUE As String =
    "HYE_PERFORATION"
    Private Const PERFORATION_SCHEMA_VERSION As String =
    "2"
    Private Const ATTR_MANAGED_BY As String =
    "ManagedBy"
    Private Const ATTR_SCHEMA_VERSION As String =
    "SchemaVersion"
    Private Const ATTR_LINK_ID As String =
    "LinkId"
    Private Const ATTR_GROUP_ID As String =
    "GroupId"
    Private Const ATTR_SOURCE_REFERENCE_KEY As String =
    "SourceOccurrenceReferenceKey"
    Private Const ATTR_SOURCE_OCCURRENCE_PATH As String =
    "SourceOccurrencePath"
    Private Const ATTR_SOURCE_FILE_NAME As String =
    "SourceFileName"
    Private Const ATTR_SOURCE_PART_NAME As String =
    "SourcePartName"
    Private Const ATTR_SOURCE_ASSEMBLY_INTERNAL_NAME As String =
    "SourceAssemblyInternalName"
    Private Const ATTR_HOLE_DIAMETER_MM As String =
    "HoleDiameterMm"
    Private Const ATTR_START_FACE_KEY As String =
    "StartFaceKey"
    Private Const ATTR_TERMINATION_FACE_KEY As String =
    "TerminationFaceKey"
    Private Const ATTR_FEATURE_NAME As String =
    "FeatureName"
    Private Const ATTR_START_FACE_REFERENCE_KEY As String =
    "StartFaceReferenceKey"
    Private Const ATTR_START_FACE_CONTEXT_DATA As String =
    "StartFaceContextData"
    Private Const ATTR_TERMINATION_FACE_REFERENCE_KEY As String =
    "TerminationFaceReferenceKey"
    Private Const ATTR_TERMINATION_FACE_CONTEXT_DATA As String =
    "TerminationFaceContextData"
    Private Shared ReadOnly TitleBackColor As Drawing.Color =
        Drawing.Color.FromArgb(59, 67, 83)
    Private Shared ReadOnly ResultBackColor As Drawing.Color =
        Drawing.Color.FromArgb(49, 58, 71)
    Private Shared ReadOnly ButtonBackColor As Drawing.Color =
        Drawing.Color.FromArgb(78, 86, 100)
    Private Shared ReadOnly BorderColor As Drawing.Color =
        Drawing.Color.FromArgb(86, 96, 114)
    Private Shared ReadOnly CloseHoverColor As Drawing.Color =
        Drawing.Color.FromArgb(235, 112, 102)
    Private NotInheritable Class InterferencePartInfo
        Public Property FileName As String
        Public Property Maker As String
        Public Property PartName As String
        Public Property PartsNo As String
        Public Property Spec As String
        Public Property HoleSize As String
    End Class
    Private NotInheritable Class InterferenceOccurrencePair
        Public Property OccurrenceOnePath As String
        Public Property OccurrenceTwoPath As String
        Public Property OccurrenceOne As ComponentOccurrence
        Public Property OccurrenceTwo As ComponentOccurrence
    End Class
    Private NotInheritable Class PlanarFaceCandidate
        Public Property FaceReferenceKey As Byte()
        Public Property FaceKeyContext As Long
        Public Property FaceKey As String
        Public Property EstimatedThicknessCm As Double
    End Class
    Private NotInheritable Class FaceReferenceInfo
        Public Property FaceReferenceKey As Byte()
        Public Property FaceKeyContext As Long
        Public Property FaceKey As String
        Public Property RayDistanceCm As Double
    End Class
    Private NotInheritable Class HoleCenterLinkInfo
        Public Property ModelPoint As Inventor.Point
        Public Property SourceOccurrence As ComponentOccurrence
        Public Property LinkId As String
        Public Property SourceOccurrenceReferenceKey As String
        Public Property SourceOccurrencePath As String
        Public Property SourceFileName As String
        Public Property SourcePartName As String
        Public Property SourceAssemblyInternalName As String
    End Class
    Private NotInheritable Class ManagedHolePointInfo
        Public Property HoleFeature As HoleFeature
        Public Property FeatureName As String
        Public Property Sketch As PlanarSketch
        Public Property SketchPoint As SketchPoint
        Public Property SchemaVersion As String
        Public Property LinkId As String
        Public Property GroupId As String
        Public Property SourceOccurrenceReferenceKey As String
        Public Property SourceOccurrencePath As String
        Public Property SourceFileName As String
        Public Property SourcePartName As String
        Public Property SourceAssemblyInternalName As String
        Public Property HoleDiameterMm As Double
        Public Property StartFaceKey As String
        Public Property TerminationFaceKey As String
        Public Property StartFaceReferenceKey As String
        Public Property StartFaceContextData As String
        Public Property TerminationFaceReferenceKey As String
        Public Property TerminationFaceContextData As String
    End Class
    Private NotInheritable Class PendingManagedHolePointUpdate
        Public Property ManagedPoint As ManagedHolePointInfo
        Public Property TargetModelPoint As Inventor.Point
        Public Property DisplayName As String
    End Class
    Private NotInheritable Class PendingManagedHolePointDeletion
        Public Property ManagedPoint As ManagedHolePointInfo
        Public Property Reason As String
    End Class
    Private NotInheritable Class HoleGroupInfo
        Public Property GroupKey As String
        Public Property PersistentGroupId As String
        Public Property BodyOccurrence As ComponentOccurrence
        Public Property BodyOccurrenceKey As String
        Public ReadOnly Property TargetOccurrences _
        As List(Of ComponentOccurrence) =
            New List(Of ComponentOccurrence)()
        Public ReadOnly Property TargetOccurrenceKeys _
        As HashSet(Of String) =
            New HashSet(Of String)(
                StringComparer.OrdinalIgnoreCase)
        Public Property FaceReferenceKey As Byte()
        Public Property FaceKeyContext As Long
        Public Property FaceKey As String
        Public Property TerminationFaceReferenceKey As Byte()
        Public Property TerminationFaceKeyContext As Long
        Public Property TerminationFaceKey As String
        Public Property TerminationRayDistanceCm As Double
        Public Property FeatureGroupName As String
        Public Property HoleSizeText As String
        Public Property HoleDiameterMm As Double
        Public ReadOnly Property CenterLinks _
        As List(Of HoleCenterLinkInfo) =
            New List(Of HoleCenterLinkInfo)()
        Public Property PreparedSketch As PlanarSketch
        Public Property PreparedHoleCenters As ObjectCollection
        Public Property PreparedCenterLinks _
        As List(Of HoleCenterLinkInfo)
        Public Property PreparedSketchPoints _
        As List(Of SketchPoint)
    End Class
    Private NotInheritable Class HoleCreationSummary
        Public Property RequestedGroupCount As Integer
        Public Property RequestedCenterCount As Integer
        Public Property CreatedFeatureCount As Integer
        Public Property CreatedCenterCount As Integer
        Public Property SkippedNoHoleSizeCount As Integer
        Public Property SkippedNoOriginPointCount As Integer
        Public Property SkippedNoPlanarFaceCount As Integer
        Public Property FailedGroupCount As Integer
        Public Property UpdatedExistingCenterCount As Integer
        Public Property UnchangedExistingCenterCount As Integer
        Public Property DeletedExistingCenterCount As Integer
        Public Property DeletedExistingFeatureCount As Integer
        Public Property LinkWriteFailureCount As Integer
        Public ReadOnly Property FailureMessages _
    As List(Of String) =
        New List(Of String)()
    End Class
    Private NotInheritable Class PerforationProgressForm
        Inherits WinForms.Form
        Private ReadOnly m_statusLabel As WinForms.Label
        Private ReadOnly m_trackPanel As WinForms.Panel
        Private ReadOnly m_fillPanel As WinForms.Panel
        Private ReadOnly m_totalSteps As Integer
        Private m_currentStep As Integer
        Public Sub New(
            titleText As String,
            numberOfSteps As Integer,
            formBackColor As Drawing.Color,
            trackBackColor As Drawing.Color,
            fillBackColor As Drawing.Color
        )
            m_totalSteps = Math.Max(1, numberOfSteps)
            m_currentStep = 0
            Me.Text = If(titleText, "Perforation")
            Me.StartPosition = WinForms.FormStartPosition.CenterScreen
            Me.FormBorderStyle = WinForms.FormBorderStyle.None
            Me.MaximizeBox = False
            Me.MinimizeBox = False
            Me.ControlBox = False
            Me.ShowInTaskbar = False
            Me.TopMost = True
            Me.ClientSize = New Drawing.Size(460, 126)
            Me.BackColor = formBackColor
            Me.ForeColor = Drawing.Color.White
            Me.Font = New Drawing.Font(
                "맑은 고딕",
                9.0F,
                Drawing.FontStyle.Regular)
            Dim titleLabel As New WinForms.Label()
            titleLabel.AutoSize = False
            titleLabel.Location = New Drawing.Point(18, 14)
            titleLabel.Size = New Drawing.Size(424, 24)
            titleLabel.Text = If(titleText, "Perforation")
            titleLabel.ForeColor = Drawing.Color.White
            titleLabel.BackColor = Drawing.Color.Transparent
            titleLabel.Font = New Drawing.Font(
                "맑은 고딕",
                10.0F,
                Drawing.FontStyle.Bold)
            m_statusLabel = New WinForms.Label()
            m_statusLabel.AutoSize = False
            m_statusLabel.Location = New Drawing.Point(18, 45)
            m_statusLabel.Size = New Drawing.Size(424, 24)
            m_statusLabel.Text = "준비 중..."
            m_statusLabel.ForeColor = Drawing.Color.Gainsboro
            m_statusLabel.BackColor = Drawing.Color.Transparent
            m_trackPanel = New WinForms.Panel()
            m_trackPanel.Location = New Drawing.Point(18, 83)
            m_trackPanel.Size = New Drawing.Size(424, 16)
            m_trackPanel.BackColor = trackBackColor
            m_trackPanel.BorderStyle = WinForms.BorderStyle.FixedSingle
            m_fillPanel = New WinForms.Panel()
            m_fillPanel.Location = New Drawing.Point(0, 0)
            m_fillPanel.Size = New Drawing.Size(0, 14)
            m_fillPanel.BackColor = fillBackColor
            m_trackPanel.Controls.Add(m_fillPanel)
            Me.Controls.Add(titleLabel)
            Me.Controls.Add(m_statusLabel)
            Me.Controls.Add(m_trackPanel)
        End Sub
        Public Sub Advance(message As String)
            m_currentStep = Math.Min(
                m_totalSteps,
                m_currentStep + 1)
            m_statusLabel.Text = If(message, String.Empty)
            Dim availableWidth As Integer =
                Math.Max(0, m_trackPanel.ClientSize.Width)
            Dim newWidth As Integer =
                CInt(
                    Math.Round(
                        availableWidth *
                        (CDbl(m_currentStep) / CDbl(m_totalSteps))))
            m_fillPanel.Width =
                Math.Max(
                    0,
                    Math.Min(
                        availableWidth,
                        newWidth))
            Me.Refresh()
        End Sub
        Protected Overrides ReadOnly Property CreateParams _
            As WinForms.CreateParams
            Get
                Const CS_DROPSHADOW As Integer = &H20000
                Dim parameters As WinForms.CreateParams =
                    MyBase.CreateParams
                parameters.ClassStyle =
                    parameters.ClassStyle Or
                    CS_DROPSHADOW
                Return parameters
            End Get
        End Property
    End Class
    Private NotInheritable Class HoleSizeRule
        Public ReadOnly Property PartNameKeyword As String
        Public ReadOnly Property MakerKeyword As String
        Public ReadOnly Property SpecAliases As String()
        Public ReadOnly Property HoleSize As String
        Public Sub New(
            partNameKeyword As String,
            makerKeyword As String,
            holeSize As String,
            ParamArray specAliases() As String
        )
            Me.PartNameKeyword =
                If(partNameKeyword, String.Empty)
            Me.MakerKeyword =
                If(makerKeyword, String.Empty)
            Me.HoleSize =
                If(
                    String.IsNullOrWhiteSpace(holeSize),
                    "-",
                    holeSize.Trim())
            If specAliases Is Nothing Then
                Me.SpecAliases = Array.Empty(Of String)()
            Else
                Me.SpecAliases = specAliases
            End If
        End Sub
    End Class
    Private Shared ReadOnly HOLE_SIZE_RULES As List(Of HoleSizeRule) =
        CreateHoleSizeRules()
    Private Const OPTIMIZE_TOP_BEFORE_ANALYSIS As Boolean = True
    Private Const OPTIMIZE_TOP_AFTER_RESTORE As Boolean = True
    Private Const OPTIMIZE_BODY_AFTER_RESTORE As Boolean = True
    ' 배포용 False / 개발 및 문제 분석용 True
#Const PERFORATION_DIAGNOSTIC_BUILD = False

#If PERFORATION_DIAGNOSTIC_BUILD Then
    Private Const ENABLE_PERFORATION_DIAGNOSTIC As Boolean = True
#Else
    Private Const ENABLE_PERFORATION_DIAGNOSTIC As Boolean = False
#End If

    Private m_perforationDiagnostic As StringBuilder = Nothing
    Private m_diagnosticFilteredCount As Integer = 0

    ' 진단 OFF 시 함수 호출과 전달 인수 계산 자체를 생략한다.
    <System.Diagnostics.Conditional("PERFORATION_DIAGNOSTIC_BUILD")>
    Private Sub AddPerforationDiagnostic(message As String)
        If Not ENABLE_PERFORATION_DIAGNOSTIC OrElse
           m_perforationDiagnostic Is Nothing Then
            Return
        End If
        If m_perforationDiagnostic.Length >= 500000 Then
            Return
        End If
        m_perforationDiagnostic.AppendLine(
            If(message, String.Empty))
    End Sub
    Private Function DiagnosticPointMm(
        point As Inventor.Point
    ) As String
        If point Is Nothing Then Return "Nothing"
        Try
            Return "(" &
                (point.X * 10.0).ToString(
                    "0.###",
                    Globalization.CultureInfo.InvariantCulture) &
                ", " &
                (point.Y * 10.0).ToString(
                    "0.###",
                    Globalization.CultureInfo.InvariantCulture) &
                ", " &
                (point.Z * 10.0).ToString(
                    "0.###",
                    Globalization.CultureInfo.InvariantCulture) &
                ") mm"
        Catch ex As Exception
            Return "좌표 확인 실패: " & ex.Message
        End Try
    End Function
    Private Function DiagnosticPoint2dMm(
        point As Point2d
    ) As String
        If point Is Nothing Then Return "Nothing"
        Try
            Return "(" &
                (point.X * 10.0).ToString(
                    "0.###",
                    Globalization.CultureInfo.InvariantCulture) &
                ", " &
                (point.Y * 10.0).ToString(
                    "0.###",
                    Globalization.CultureInfo.InvariantCulture) &
                ") mm"
        Catch ex As Exception
            Return "스케치 좌표 확인 실패: " & ex.Message
        End Try
    End Function
    Private Function GetPerforationDiagnosticReport() As String
        If Not ENABLE_PERFORATION_DIAGNOSTIC OrElse
           m_perforationDiagnostic Is Nothing Then
            Return String.Empty
        End If
        Return vbCrLf & vbCrLf &
               New String("="c, 70) & vbCrLf &
               "[PERFORATION DIAGNOSTIC / 단위 mm]" & vbCrLf &
               m_perforationDiagnostic.ToString()
    End Function
    <DllImport("user32.dll")>
    Private Shared Function ReleaseCapture() As Boolean
    End Function
    <DllImport("user32.dll")>
    Private Shared Function SendMessage(
        hWnd As IntPtr,
        msg As Integer,
        wParam As IntPtr,
        lParam As IntPtr
    ) As IntPtr
    End Function
    Private Sub PerforationForm_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load
        Me.ShowInTaskbar = False
        Me.Invalidate()
    End Sub
#Region "상단 제목 영역 이동"
    Private Sub TitleArea_MouseDown(
        sender As Object,
        e As WinForms.MouseEventArgs
    ) Handles pnlTitle.MouseDown,
              lblTitle.MouseDown,
              logoBox.MouseDown
        If e.Button <> WinForms.MouseButtons.Left Then
            Return
        End If
        ReleaseCapture()
        SendMessage(
            Me.Handle,
            WM_NCLBUTTONDOWN,
            New IntPtr(HTCAPTION),
            IntPtr.Zero)
    End Sub
#End Region
#Region "닫기 버튼"
    Private Sub lblClose_Click(
        sender As Object,
        e As EventArgs
    ) Handles lblClose.Click
        Me.Close()
    End Sub
    Private Sub lblClose_MouseEnter(
        sender As Object,
        e As EventArgs
    ) Handles lblClose.MouseEnter
        lblClose.BackColor = Drawing.Color.Transparent
        lblClose.ForeColor = CloseHoverColor
    End Sub
    Private Sub lblClose_MouseLeave(
        sender As Object,
        e As EventArgs
    ) Handles lblClose.MouseLeave
        lblClose.BackColor = Drawing.Color.Transparent
        lblClose.ForeColor = Drawing.Color.Gainsboro
    End Sub
#End Region
#Region "폼 외곽선"
    Protected Overrides Sub OnPaint(
        e As WinForms.PaintEventArgs
    )
        MyBase.OnPaint(e)
        If Me.ClientSize.Width <= 1 OrElse
           Me.ClientSize.Height <= 1 Then
            Return
        End If
        Using borderPen As New Drawing.Pen(
            BorderColor,
            1.0F)
            Dim borderRectangle As New Drawing.Rectangle(
                0,
                0,
                Me.ClientSize.Width - 1,
                Me.ClientSize.Height - 1)
            e.Graphics.DrawRectangle(
                borderPen,
                borderRectangle)
        End Using
    End Sub
    Protected Overrides Sub OnResize(
        e As EventArgs
    )
        MyBase.OnResize(e)
        Me.Invalidate()
    End Sub
#End Region
#Region "무테 폼 그림자"
    Protected Overrides ReadOnly Property CreateParams _
        As WinForms.CreateParams
        Get
            Const CS_DROPSHADOW As Integer = &H20000
            Dim parameters As WinForms.CreateParams =
                MyBase.CreateParams
            parameters.ClassStyle =
                parameters.ClassStyle Or CS_DROPSHADOW
            Return parameters
        End Get
    End Property
#End Region
#Region "Body Assembly 선택 및 간섭 검사"
    Private Sub chb_Click(
        sender As Object,
        e As EventArgs
    ) Handles chb.Click
        Dim inventorApp As Inventor.Application =
            Globals.g_inventorApplication
        If inventorApp Is Nothing Then
            WinForms.MessageBox.Show(
                Me,
                "Inventor Application 객체를 가져오지 못했습니다.",
                "Perforation",
                WinForms.MessageBoxButtons.OK,
                WinForms.MessageBoxIcon.Warning)
            Return
        End If
        If inventorApp.ActiveDocument Is Nothing Then
            WinForms.MessageBox.Show(
                Me,
                "먼저 조립품 문서를 열어주세요.",
                "Perforation",
                WinForms.MessageBoxButtons.OK,
                WinForms.MessageBoxIcon.Information)
            Return
        End If
        If inventorApp.ActiveDocument.DocumentType <>
           DocumentTypeEnum.kAssemblyDocumentObject Then
            WinForms.MessageBox.Show(
                Me,
                "조립품 문서에서 실행해주세요.",
                "Perforation",
                WinForms.MessageBoxButtons.OK,
                WinForms.MessageBoxIcon.Information)
            Return
        End If
        Dim assemblyDocument As AssemblyDocument =
            DirectCast(
                inventorApp.ActiveDocument,
                AssemblyDocument)
        Dim selectedOccurrence As ComponentOccurrence = Nothing
        Dim pickCancelled As Boolean = False
        Dim operationError As Exception = Nothing
        Dim validationMessage As String = String.Empty
        Dim reportText As String = String.Empty
        Dim originalButtonText As String = chb.Text
        m_perforationDiagnostic =
            If(ENABLE_PERFORATION_DIAGNOSTIC,
               New StringBuilder(),
               Nothing)
        m_diagnosticFilteredCount = 0
        AddPerforationDiagnostic(
            "실행 시각: " &
            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"))
        AddPerforationDiagnostic(
            "최상위 Assembly: " & assemblyDocument.FullFileName)
        chb.Enabled = False
        Try
            Me.Hide()
            WinForms.Application.DoEvents()
            Try
                Dim pickedObject As Object =
                    inventorApp.CommandManager.Pick(
                        SelectionFilterEnum.kAssemblyOccurrenceFilter,
                        "Body Assembly를 선택하세요.")
                selectedOccurrence =
                    TryCast(
                        pickedObject,
                        ComponentOccurrence)
            Catch ex As COMException
                pickCancelled = True
            End Try
            RestorePerforationForm()
            If selectedOccurrence Is Nothing Then
                validationMessage =
                    "Body Assembly를 선택하지 못했습니다."
            ElseIf selectedOccurrence.DefinitionDocumentType <>
                   DocumentTypeEnum.kAssemblyDocumentObject Then
                validationMessage =
                    "어셈블리 파일만 선택할 수 있습니다."
            Else
                AddPerforationDiagnostic(
                    "선택 BODY: " &
                    GetOccurrencePathKey(selectedOccurrence))
                AddPerforationDiagnostic(
                    "BODY 파일: " &
                    GetOccurrenceFileName(selectedOccurrence))
                AddPerforationDiagnostic(
                    "BODY 원점(TOP): " &
                    DiagnosticPointMm(
                        GetOccurrenceOriginInAssembly(
                            inventorApp,
                            selectedOccurrence)))
                chb.Text = "처리 중..."
                lblClose.Enabled = False
                Me.UseWaitCursor = True
                Me.Refresh()
                WinForms.Application.DoEvents()
                Dim perforationWatch As System.Diagnostics.Stopwatch =
                    System.Diagnostics.Stopwatch.StartNew()
                reportText =
                    BuildInterferenceReportWithRigidBody(
                        inventorApp,
                        assemblyDocument,
                        selectedOccurrence
                        )
                perforationWatch.Stop()
                Dim elapsedSeconds As Double =
                    perforationWatch.Elapsed.TotalSeconds
                reportText &= vbCrLf & vbCrLf &
                    "[자동 타공 소요시간]" & vbCrLf &
                    "총 소요시간 : " &
                    elapsedSeconds.ToString(
                        "0.000",
                        Globalization.CultureInfo.InvariantCulture) &
                    " 초"
            End If
        Catch ex As Exception
            operationError = ex
        Finally
            RestorePerforationForm()
            If Not Me.IsDisposed Then
                chb.Text = originalButtonText
                lblClose.Enabled = True
                Me.UseWaitCursor = False
                chb.Enabled = True
                Me.Refresh()
            End If
        End Try
        If pickCancelled Then
            Return
        End If
        If operationError IsNot Nothing Then
            Dim errorText As String =
                "Body Assembly 간섭 검사 또는 자동 타공 중 오류가 발생했습니다." &
                vbCrLf &
                vbCrLf &
                operationError.Message
            ShowInterferenceResultDialog(
                errorText & vbCrLf &
                operationError.ToString() &
                GetPerforationDiagnosticReport())
            Return
        End If
        If Not String.IsNullOrWhiteSpace(validationMessage) Then
            WinForms.MessageBox.Show(
                Me,
                validationMessage,
                "Perforation",
                WinForms.MessageBoxButtons.OK,
                WinForms.MessageBoxIcon.Warning)
            Return
        End If
        ShowInterferenceResultDialog(
            reportText & GetPerforationDiagnosticReport())
    End Sub
    Private Function BuildInterferenceReportWithRigidBody(
        inventorApp As Inventor.Application,
        assemblyDocument As AssemblyDocument,
        selectedBodyAssembly As ComponentOccurrence
    ) As String
        Dim assemblyDefinition As AssemblyComponentDefinition =
            assemblyDocument.ComponentDefinition
        Dim bodyDocument As AssemblyDocument =
            TryCast(
                selectedBodyAssembly.Definition.Document,
                AssemblyDocument)
        If bodyDocument Is Nothing Then
            Throw New InvalidOperationException(
                "BODY Assembly 문서를 가져오지 못했습니다.")
        End If
        Dim bodyPath As String =
            GetOccurrencePathKey(selectedBodyAssembly)
        Dim originalStates As New List(Of KeyValuePair(Of String, Boolean))()
        Dim topVisibilityStates As New List(Of KeyValuePair(Of String, Boolean))()
        Dim bodyVisibilityStates As New List(Of KeyValuePair(Of String, Boolean))()
        Dim restoreErrors As New List(Of String)()
        Dim flexibleRestoreRequired As Boolean = False
        Dim visibilityRestoreRequired As Boolean = False
        Dim operationError As Exception = Nothing
        Dim result As String = String.Empty
        Try
            CollectBodyFlexibleStates(
                selectedBodyAssembly,
                originalStates)
            CollectBodyVisibilityStates(
                selectedBodyAssembly,
                topVisibilityStates)
            For Each occurrence As ComponentOccurrence _
                In bodyDocument.ComponentDefinition.Occurrences
                CollectBodyVisibilityStates(
                    occurrence,
                    bodyVisibilityStates)
            Next
            visibilityRestoreRequired = True
            For index As Integer = originalStates.Count - 1 To 0 Step -1
                Dim state = originalStates(index)
                If Not state.Value Then Continue For
                flexibleRestoreRequired = True
                Dim currentOccurrence As ComponentOccurrence =
                    FindFlexibleStateOccurrence(
                        assemblyDefinition,
                        state.Key)
                If currentOccurrence Is Nothing Then
                    Throw New InvalidOperationException(
                        "가변 해제 대상 Assembly를 찾지 못했습니다." &
                        vbCrLf & state.Key)
                End If
                If currentOccurrence.Flexible Then
                    currentOccurrence.Flexible = False
                End If
            Next
            If flexibleRestoreRequired Then
                assemblyDocument.Update2(True)
            End If
            For Each state In originalStates
                Dim currentOccurrence As ComponentOccurrence =
                    FindFlexibleStateOccurrence(
                        assemblyDefinition,
                        state.Key)
                If currentOccurrence Is Nothing OrElse
                   currentOccurrence.Flexible Then
                    Throw New InvalidOperationException(
                        "BODY Assembly 가변 해제 실패" &
                        vbCrLf & state.Key)
                End If
            Next
            Dim visibilityErrors As New List(Of String)()
            ApplyBodyVisibilityStates(
                bodyDocument.ComponentDefinition,
                bodyVisibilityStates,
                False,
                visibilityErrors)
            ApplyBodyVisibilityStates(
                assemblyDefinition,
                topVisibilityStates,
                False,
                visibilityErrors)
            VerifyBodyVisibilityStates(
                bodyDocument.ComponentDefinition,
                bodyVisibilityStates,
                False,
                visibilityErrors)
            VerifyBodyVisibilityStates(
                assemblyDefinition,
                topVisibilityStates,
                False,
                visibilityErrors)
            If visibilityErrors.Count > 0 Then
                Throw New InvalidOperationException(
                    "BODY 가시성 활성화에 실패했습니다." &
                    vbCrLf &
                    String.Join(vbCrLf, visibilityErrors))
            End If
            selectedBodyAssembly =
                FindOccurrenceByPathInAssembly(
                    assemblyDefinition,
                    bodyPath)
            If selectedBodyAssembly Is Nothing Then
                Throw New InvalidOperationException(
                    "BODY Assembly를 다시 찾지 못했습니다.")
            End If
            result =
                BuildInterferenceReport(
                    inventorApp,
                    assemblyDocument,
                    selectedBodyAssembly)
        Catch ex As Exception
            operationError = ex
        Finally
            If flexibleRestoreRequired Then
                Try
                    RestoreBodyFlexibleStates(
                        assemblyDocument,
                        originalStates,
                        restoreErrors)
                Catch ex As Exception
                    restoreErrors.Add(
                        "가변 상태 복원 실패: " & ex.Message)
                End Try
            End If
            If visibilityRestoreRequired Then
                ApplyBodyVisibilityStates(
                    bodyDocument.ComponentDefinition,
                    bodyVisibilityStates,
                    True,
                    restoreErrors)
                ApplyBodyVisibilityStates(
                    assemblyDefinition,
                    topVisibilityStates,
                    True,
                    restoreErrors)
                VerifyBodyVisibilityStates(
                    bodyDocument.ComponentDefinition,
                    bodyVisibilityStates,
                    True,
                    restoreErrors)
                VerifyBodyVisibilityStates(
                    assemblyDefinition,
                    topVisibilityStates,
                    True,
                    restoreErrors)
            End If
        End Try
        If restoreErrors.Count > 0 Then
            Dim restoreMessage As String =
                "BODY 가변 또는 가시성 상태 복원에 실패했습니다." &
                vbCrLf &
                String.Join(vbCrLf, restoreErrors)
            If operationError IsNot Nothing Then
                restoreMessage &=
                    vbCrLf & vbCrLf &
                    operationError.Message
            End If
            Throw New InvalidOperationException(
                restoreMessage,
                operationError)
        End If
        If operationError IsNot Nothing Then
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.
                Capture(operationError).Throw()
        End If
        Return result
    End Function
    Private Sub CollectBodyFlexibleStates(
        occurrence As ComponentOccurrence,
        originalStates As List(Of KeyValuePair(Of String, Boolean))
    )
        If occurrence Is Nothing Then Return
        If occurrence.Suppressed Then Return
        If occurrence.DefinitionDocumentType <>
           DocumentTypeEnum.kAssemblyDocumentObject Then
            Return
        End If
        Dim occurrencePath As String =
            GetOccurrencePathKey(occurrence)
        If String.IsNullOrWhiteSpace(occurrencePath) Then
            Throw New InvalidOperationException(
                "가변 상태 저장 대상의 Occurrence 경로를 확인하지 못했습니다.")
        End If
        Dim occurrenceProxy As ComponentOccurrenceProxy =
            TryCast(occurrence, ComponentOccurrenceProxy)
        If occurrenceProxy IsNot Nothing Then
            Dim nativeOccurrence As ComponentOccurrence =
                occurrenceProxy.NativeObject
            If nativeOccurrence Is Nothing Then
                Throw New InvalidOperationException(
                    "Native Assembly Occurrence를 확인하지 못했습니다." &
                    vbCrLf & occurrencePath)
            End If
            originalStates.Add(
                New KeyValuePair(Of String, Boolean)(
                    "NATIVE|" & occurrencePath,
                    nativeOccurrence.Flexible))
        End If
        originalStates.Add(
            New KeyValuePair(Of String, Boolean)(
                occurrencePath,
                occurrence.Flexible))
        For Each childOccurrence As ComponentOccurrence _
            In occurrence.SubOccurrences
            CollectBodyFlexibleStates(
                childOccurrence,
                originalStates)
        Next
    End Sub
    Private Function FindFlexibleStateOccurrence(
        assemblyDefinition As AssemblyComponentDefinition,
        stateKey As String
    ) As ComponentOccurrence
        If assemblyDefinition Is Nothing OrElse
           String.IsNullOrWhiteSpace(stateKey) Then
            Return Nothing
        End If
        Const nativePrefix As String = "NATIVE|"
        Dim useNative As Boolean =
            stateKey.StartsWith(
                nativePrefix,
                StringComparison.OrdinalIgnoreCase)
        Dim occurrencePath As String =
            If(useNative,
               stateKey.Substring(nativePrefix.Length),
               stateKey)
        Dim occurrence As ComponentOccurrence =
            FindOccurrenceByPathInAssembly(
                assemblyDefinition,
                occurrencePath)
        If occurrence Is Nothing Then Return Nothing
        If useNative Then
            Dim occurrenceProxy As ComponentOccurrenceProxy =
                TryCast(occurrence, ComponentOccurrenceProxy)
            If occurrenceProxy Is Nothing Then Return Nothing
            Return occurrenceProxy.NativeObject
        End If
        Return occurrence
    End Function
    Private Sub CollectBodyVisibilityStates(
        occurrence As ComponentOccurrence,
        originalStates As List(Of KeyValuePair(Of String, Boolean))
    )
        If occurrence Is Nothing Then Return
        If occurrence.Suppressed Then Return
        Dim documentType As DocumentTypeEnum =
            occurrence.DefinitionDocumentType
        Dim isAssembly As Boolean =
            documentType = DocumentTypeEnum.kAssemblyDocumentObject
        If Not isAssembly AndAlso
           documentType <> DocumentTypeEnum.kPartDocumentObject Then
            Return
        End If
        Dim occurrencePath As String =
            GetOccurrencePathKey(occurrence)
        If String.IsNullOrWhiteSpace(occurrencePath) Then
            Throw New InvalidOperationException(
                "가시성 상태 저장 대상의 경로를 확인하지 못했습니다.")
        End If
        Dim occurrenceProxy As ComponentOccurrenceProxy =
            TryCast(occurrence, ComponentOccurrenceProxy)
        If occurrenceProxy IsNot Nothing Then
            Dim nativeOccurrence As ComponentOccurrence =
                occurrenceProxy.NativeObject
            If nativeOccurrence Is Nothing Then
                Throw New InvalidOperationException(
                    "Native 가시성 상태를 확인하지 못했습니다." &
                    vbCrLf & occurrencePath)
            End If
            originalStates.Add(
                New KeyValuePair(Of String, Boolean)(
                    "NATIVE|" & occurrencePath,
                    nativeOccurrence.Visible))
        End If
        originalStates.Add(
            New KeyValuePair(Of String, Boolean)(
                occurrencePath,
                occurrence.Visible))
        If isAssembly Then
            For Each childOccurrence As ComponentOccurrence _
                In occurrence.SubOccurrences
                CollectBodyVisibilityStates(
                    childOccurrence,
                    originalStates)
            Next
        End If
    End Sub
    Private Sub ApplyBodyVisibilityStates(
        assemblyDefinition As AssemblyComponentDefinition,
        originalStates As List(Of KeyValuePair(Of String, Boolean)),
        restoreOriginal As Boolean,
        errors As List(Of String)
    )
        For offset As Integer = 0 To originalStates.Count - 1
            Dim index As Integer =
                If(restoreOriginal,
                   originalStates.Count - 1 - offset,
                   offset)
            Dim state = originalStates(index)
            Try
                Dim currentOccurrence As ComponentOccurrence =
                    FindFlexibleStateOccurrence(
                        assemblyDefinition,
                        state.Key)
                If currentOccurrence Is Nothing Then
                    Throw New InvalidOperationException(
                        "가시성 설정 대상 객체를 찾지 못했습니다.")
                End If
                Dim targetVisible As Boolean =
                    If(restoreOriginal, state.Value, True)
                If currentOccurrence.Visible <> targetVisible Then
                    currentOccurrence.Visible = targetVisible
                End If
            Catch ex As Exception
                errors.Add(
                    state.Key & " : 가시성 변경 실패 - " & ex.Message)
            End Try
        Next
    End Sub
    Private Sub VerifyBodyVisibilityStates(
        assemblyDefinition As AssemblyComponentDefinition,
        originalStates As List(Of KeyValuePair(Of String, Boolean)),
        restoreOriginal As Boolean,
        errors As List(Of String)
    )
        For Each state In originalStates
            Try
                Dim currentOccurrence As ComponentOccurrence =
                    FindFlexibleStateOccurrence(
                        assemblyDefinition,
                        state.Key)
                Dim expectedVisible As Boolean =
                    If(restoreOriginal, state.Value, True)
                If currentOccurrence Is Nothing OrElse
                   currentOccurrence.Visible <> expectedVisible Then
                    errors.Add(
                        state.Key &
                        If(restoreOriginal,
                           " : 기존 가시성 복원 실패",
                           " : 가시성 활성화 실패"))
                End If
            Catch ex As Exception
                errors.Add(
                    state.Key & " : 가시성 확인 실패 - " & ex.Message)
            End Try
        Next
    End Sub
    Private Sub RestoreBodyFlexibleStates(
        assemblyDocument As AssemblyDocument,
        originalStates As List(Of KeyValuePair(Of String, Boolean)),
        restoreErrors As List(Of String)
    )
        Dim assemblyDefinition As AssemblyComponentDefinition =
            assemblyDocument.ComponentDefinition
        For Each state In originalStates
            Try
                Dim currentOccurrence As ComponentOccurrence =
                    FindFlexibleStateOccurrence(
                        assemblyDefinition,
                        state.Key)
                If currentOccurrence Is Nothing Then
                    Throw New InvalidOperationException(
                        "복원 대상 Assembly를 찾지 못했습니다.")
                End If
                If currentOccurrence.Flexible <> state.Value Then
                    currentOccurrence.Flexible = state.Value
                End If
                AddPerforationDiagnostic(
                    "[FLEXIBLE RESTORE] " &
                    state.Key &
                    " / Flexible=" &
                    state.Value.ToString())
            Catch ex As Exception
                restoreErrors.Add(
                    state.Key & " : " & ex.Message)
            End Try
        Next
        Try
            assemblyDocument.Update2(True)
        Catch ex As Exception
            restoreErrors.Add(
                "가변 복원 후 Assembly Update 실패: " &
                ex.Message)
        End Try
        For Each state In originalStates
            Try
                Dim currentOccurrence As ComponentOccurrence =
                    FindFlexibleStateOccurrence(
                        assemblyDefinition,
                        state.Key)
                If currentOccurrence Is Nothing OrElse
                   currentOccurrence.Flexible <> state.Value Then
                    restoreErrors.Add(
                        state.Key & " : 기존 가변 상태와 불일치")
                End If
            Catch ex As Exception
                restoreErrors.Add(
                    state.Key & " : 복원 검증 실패 - " &
                    ex.Message)
            End Try
        Next
    End Sub
    Private Sub RestorePerforationForm()
        If Me.IsDisposed Then
            Return
        End If
        Me.Show()
        Me.BringToFront()
        Me.Activate()
    End Sub
#End Region
#Region "진행 표시"
    Private Function CreateProgressBarSafe(
        numberOfSteps As Integer,
        title As String
    ) As PerforationProgressForm
        Try
            Dim progressForm As New PerforationProgressForm(
                If(title, "Perforation"),
                Math.Max(1, numberOfSteps),
                TitleBackColor,
                ResultBackColor,
                ButtonBackColor)
            progressForm.Show(Me)
            progressForm.BringToFront()
            progressForm.Refresh()
            Return progressForm
        Catch
            Return Nothing
        End Try
    End Function
    Private Sub AdvanceProgressSafe(
        progressBar As PerforationProgressForm,
        message As String
    )
        If progressBar IsNot Nothing Then
            Try
                progressBar.Advance(message)
            Catch
            End Try
        End If
        Try
            WinForms.Application.DoEvents()
        Catch
        End Try
    End Sub
    Private Sub CloseProgressBarSafe(
        progressBar As PerforationProgressForm
    )
        If progressBar Is Nothing Then
            Return
        End If
        Try
            progressBar.Close()
            progressBar.Dispose()
        Catch
        End Try
    End Sub
    Private Sub ReleaseReferenceKeyContextSafe(
        keyManager As ReferenceKeyManager,
        keyContext As Long
    )
        If keyManager Is Nothing OrElse
           keyContext = 0 Then
            Return
        End If
        Try
            keyManager.ReleaseKeyContext(
                keyContext)
        Catch
        End Try
    End Sub
#End Region
#Region "간섭 검사 핵심"
    Private Function IsManagedPerforationHoleFeature(
    holeFeature As HoleFeature
) As Boolean
        If holeFeature Is Nothing Then
            Return False
        End If
        Dim managedBy As String =
        ReadStringAttribute(
            holeFeature.AttributeSets,
            PERFORATION_FEATURE_ATTRIBUTE_SET,
            ATTR_MANAGED_BY)
        Return String.Equals(
        managedBy,
        PERFORATION_MANAGED_BY_VALUE,
        StringComparison.OrdinalIgnoreCase)
    End Function
    Private Function GetManagedPerforationHoleFeatures(
    assemblyDocument As AssemblyDocument
) As List(Of HoleFeature)
        Dim result As New List(Of HoleFeature)()
        If assemblyDocument Is Nothing Then
            Return result
        End If
        Dim assemblyDefinition As AssemblyComponentDefinition =
        Nothing
        Try
            assemblyDefinition =
            assemblyDocument.ComponentDefinition
        Catch
            assemblyDefinition = Nothing
        End Try
        If assemblyDefinition Is Nothing Then
            Return result
        End If
        Try
            For Each holeFeature As HoleFeature _
            In assemblyDefinition.Features.HoleFeatures
                If IsManagedPerforationHoleFeature(
                holeFeature) Then
                    result.Add(
                    holeFeature)
                End If
            Next
        Catch
        End Try
        Return result
    End Function
    Private Sub ForcePerforationModelUpdate(
    inventorApp As Inventor.Application,
    bodyAssemblyDocument As AssemblyDocument,
    topAssemblyDocument As AssemblyDocument,
    updateActiveView As Boolean
)
        If bodyAssemblyDocument IsNot Nothing Then
            Try
                bodyAssemblyDocument.Update2(
                    True)
            Catch ex As Exception
                Throw New InvalidOperationException(
                "BODY Assembly 모형 업데이트에 실패했습니다." &
                vbCrLf &
                ex.Message,
                ex)
            End Try
        End If
        If topAssemblyDocument IsNot Nothing AndAlso
       Not Object.ReferenceEquals(
           bodyAssemblyDocument,
           topAssemblyDocument) Then
            Try
                topAssemblyDocument.Update2(
                    True)
            Catch ex As Exception
                Throw New InvalidOperationException(
                "최상위 Assembly 모형 업데이트에 실패했습니다." &
                vbCrLf &
                ex.Message,
                ex)
            End Try
        End If
        If updateActiveView AndAlso
       inventorApp IsNot Nothing Then
            Try
                If inventorApp.ActiveView IsNot Nothing Then
                    inventorApp.ActiveView.Update()
                End If
            Catch
            End Try
        End If
    End Sub
    Private Function ForcePerforationGeometryRebuild(
        bodyAssemblyDocument As AssemblyDocument,
        topAssemblyDocument As AssemblyDocument,
        Optional tryTopUpdateFirst As Boolean = False,
        Optional tryBodyUpdateFirst As Boolean = False
    ) As Boolean
        Dim allRebuildsClean As Boolean = True
        If bodyAssemblyDocument IsNot Nothing Then
            Try
                Dim bodyRebuildResult As Boolean = False
                If tryBodyUpdateFirst Then
                    Try
                        bodyRebuildResult = bodyAssemblyDocument.Update2(True)
                        If bodyRebuildResult Then
                            bodyRebuildResult =
                                Not bodyAssemblyDocument.RequiresUpdate
                        End If
                    Catch
                        bodyRebuildResult = False
                    End Try
                End If
                If Not bodyRebuildResult Then
                    bodyRebuildResult =
                        bodyAssemblyDocument.Rebuild2(True)
                    If Not bodyRebuildResult Then
                        bodyRebuildResult =
                            bodyAssemblyDocument.Update2(True)
                    End If
                End If
                allRebuildsClean =
                    allRebuildsClean AndAlso bodyRebuildResult
            Catch ex As Exception
                Throw New InvalidOperationException(
                    "BODY Assembly 전체 재계산에 실패했습니다." &
                    vbCrLf &
                    ex.Message,
                    ex)
            End Try
        End If
        If topAssemblyDocument IsNot Nothing AndAlso
           Not Object.ReferenceEquals(
               bodyAssemblyDocument,
               topAssemblyDocument) Then
            Try
                Dim topRebuildResult As Boolean = False
                If tryTopUpdateFirst Then
                    Try
                        topRebuildResult = topAssemblyDocument.Update2(True)
                        If topRebuildResult Then
                            topRebuildResult =
                                Not topAssemblyDocument.RequiresUpdate
                        End If
                    Catch
                        topRebuildResult = False
                    End Try
                End If
                If Not topRebuildResult Then
                    topRebuildResult =
                        topAssemblyDocument.Rebuild2(True)
                    If Not topRebuildResult Then
                        topRebuildResult =
                            topAssemblyDocument.Update2(True)
                    End If
                End If
                allRebuildsClean =
                    allRebuildsClean AndAlso topRebuildResult
            Catch ex As Exception
                Throw New InvalidOperationException(
                    "최상위 Assembly 전체 재계산에 실패했습니다." &
                    vbCrLf &
                    ex.Message,
                    ex)
            End Try
        End If
        Return allRebuildsClean
    End Function
    Private Function GetOccurrencePathListFromCollection(
    sourceCollection As ObjectCollection
) As List(Of String)
        Dim result As New List(Of String)()
        If sourceCollection Is Nothing Then
            Return result
        End If
        Dim uniquePaths _
        As New HashSet(Of String)(
            StringComparer.OrdinalIgnoreCase)
        For index As Integer = 1 _
        To sourceCollection.Count
            Dim occurrence As ComponentOccurrence =
            Nothing
            Try
                occurrence =
                TryCast(
                    sourceCollection.Item(
                        index),
                    ComponentOccurrence)
            Catch
                occurrence = Nothing
            End Try
            If occurrence Is Nothing Then
                Continue For
            End If
            Dim occurrencePath As String =
            GetOccurrencePathKey(
                occurrence)
            If String.IsNullOrWhiteSpace(
            occurrencePath) Then
                Continue For
            End If
            If uniquePaths.Add(
            occurrencePath) Then
                result.Add(
                occurrencePath)
            End If
        Next
        Return result
    End Function
    Private Function FindOccurrenceByPathInAssembly(
    assemblyDefinition As AssemblyComponentDefinition,
    occurrencePath As String
) As ComponentOccurrence
        If assemblyDefinition Is Nothing OrElse
       String.IsNullOrWhiteSpace(
           occurrencePath) Then
            Return Nothing
        End If
        Dim pathSegments As String() =
        occurrencePath.Split(
            New Char() {"\"c},
            StringSplitOptions.RemoveEmptyEntries)
        If pathSegments Is Nothing OrElse
       pathSegments.Length = 0 Then
            Return Nothing
        End If
        Dim currentOccurrence As ComponentOccurrence =
        Nothing
        For segmentIndex As Integer = 0 _
        To pathSegments.Length - 1
            Dim targetName As String =
            pathSegments(segmentIndex)
            Dim foundOccurrence As ComponentOccurrence =
            Nothing
            If segmentIndex = 0 Then
                Try
                    For Each candidate As ComponentOccurrence _
                    In assemblyDefinition.Occurrences
                        If candidate Is Nothing Then
                            Continue For
                        End If
                        Dim candidateName As String =
                        String.Empty
                        Try
                            candidateName =
                            candidate.Name
                        Catch
                            candidateName =
                            String.Empty
                        End Try
                        If String.Equals(
                        candidateName,
                        targetName,
                        StringComparison.OrdinalIgnoreCase) Then
                            foundOccurrence =
                            candidate
                            Exit For
                        End If
                    Next
                Catch
                    foundOccurrence = Nothing
                End Try
            Else
                If currentOccurrence Is Nothing Then
                    Return Nothing
                End If
                Try
                    For Each candidate As ComponentOccurrence _
                    In currentOccurrence.SubOccurrences
                        If candidate Is Nothing Then
                            Continue For
                        End If
                        Dim candidateName As String =
                        String.Empty
                        Try
                            candidateName =
                            candidate.Name
                        Catch
                            candidateName =
                            String.Empty
                        End Try
                        If String.Equals(
                        candidateName,
                        targetName,
                        StringComparison.OrdinalIgnoreCase) Then
                            foundOccurrence =
                            candidate
                            Exit For
                        End If
                    Next
                Catch
                    foundOccurrence = Nothing
                End Try
            End If
            If foundOccurrence Is Nothing Then
                Return Nothing
            End If
            currentOccurrence =
            foundOccurrence
        Next
        Return currentOccurrence
    End Function
    Private Function CreateFreshOccurrenceCollectionFromPaths(
    inventorApp As Inventor.Application,
    assemblyDefinition As AssemblyComponentDefinition,
    occurrencePaths As List(Of String),
    ByRef missingPaths As List(Of String)
) As ObjectCollection
        missingPaths =
        New List(Of String)()
        If inventorApp Is Nothing OrElse
       assemblyDefinition Is Nothing OrElse
       occurrencePaths Is Nothing Then
            Return Nothing
        End If
        Dim result As ObjectCollection =
        inventorApp.TransientObjects.CreateObjectCollection()
        For Each occurrencePath As String _
        In occurrencePaths
            If String.IsNullOrWhiteSpace(
            occurrencePath) Then
                Continue For
            End If
            Dim currentOccurrence As ComponentOccurrence =
            FindOccurrenceByPathInAssembly(
                assemblyDefinition,
                occurrencePath)
            If currentOccurrence Is Nothing Then
                missingPaths.Add(
                occurrencePath)
                Continue For
            End If
            result.Add(
            currentOccurrence)
        Next
        Return result
    End Function
    Private Function AnalyzeInterferenceIgnoringManagedHoles(
    inventorApp As Inventor.Application,
    topAssemblyDocument As AssemblyDocument,
    bodyAssemblyDocument As AssemblyDocument,
    assemblyDefinition As AssemblyComponentDefinition,
    bodySet As ObjectCollection,
    candidateSet As ObjectCollection,
    ByRef allowDeleteMissingManagedPoints As Boolean
) As List(Of InterferenceOccurrencePair)
        Dim result As New List(Of InterferenceOccurrencePair)()
        allowDeleteMissingManagedPoints =
    False
        If inventorApp Is Nothing OrElse
   topAssemblyDocument Is Nothing OrElse
   bodyAssemblyDocument Is Nothing OrElse
   assemblyDefinition Is Nothing OrElse
   bodySet Is Nothing OrElse
   candidateSet Is Nothing Then
            Return result
        End If
        Dim bodyOccurrencePaths As List(Of String) =
        GetOccurrencePathListFromCollection(
            bodySet)
        Dim candidateOccurrencePaths As List(Of String) =
        GetOccurrencePathListFromCollection(
            candidateSet)
        If bodyOccurrencePaths.Count <>
       bodySet.Count Then
            Throw New InvalidOperationException(
            "BODY 간섭 대상 Occurrence 경로를 전부 저장하지 못했습니다." &
            vbCrLf &
            "기존 Hole 삭제를 방지하기 위해 작업을 중단합니다.")
        End If
        If candidateOccurrencePaths.Count <>
       candidateSet.Count Then
            Throw New InvalidOperationException(
            "간섭 후보 Occurrence 경로를 전부 저장하지 못했습니다." &
            vbCrLf &
            "기존 Hole 삭제를 방지하기 위해 작업을 중단합니다.")
        End If
        Dim managedHoleFeatures As List(Of HoleFeature) =
        GetManagedPerforationHoleFeatures(
            bodyAssemblyDocument)
        If managedHoleFeatures.Count = 0 Then
            allowDeleteMissingManagedPoints =
        True
        End If
        Dim suppressionTransaction As Transaction =
        Nothing
        Dim oldScreenUpdating As Boolean =
        inventorApp.ScreenUpdating
        Dim detectedPairs _
        As New List(Of InterferenceOccurrencePair)()
        Dim suppressionWasApplied As Boolean =
    False
        Dim suppressionRebuildClean As Boolean =
    True
        Try
            inventorApp.ScreenUpdating =
        False
            If managedHoleFeatures.Count > 0 Then
                suppressionTransaction =
                inventorApp.TransactionManager.StartTransaction(
                    bodyAssemblyDocument,
                    "Perforation 간섭 분석용 Hole 임시 억제")
                For Each holeFeature As HoleFeature _
                In managedHoleFeatures
                    If holeFeature Is Nothing Then
                        Continue For
                    End If
                    Try
                        If Not holeFeature.Suppressed Then
                            holeFeature.Suppressed =
                            True
                        End If
                    Catch ex As Exception
                        Throw New InvalidOperationException(
                        "기존 자동 Hole을 임시 억제하지 못했습니다." &
                        vbCrLf &
                        ex.Message,
                        ex)
                    End Try
                Next
                suppressionWasApplied =
                True
                suppressionRebuildClean =
    ForcePerforationGeometryRebuild(
        bodyAssemblyDocument,
        topAssemblyDocument,
        OPTIMIZE_TOP_BEFORE_ANALYSIS)
                allowDeleteMissingManagedPoints =
    suppressionRebuildClean
            End If
            Dim missingBodyPaths As List(Of String) =
            Nothing
            Dim freshBodySet As ObjectCollection =
            CreateFreshOccurrenceCollectionFromPaths(
                inventorApp,
                assemblyDefinition,
                bodyOccurrencePaths,
                missingBodyPaths)
            If freshBodySet Is Nothing OrElse
           missingBodyPaths Is Nothing OrElse
           missingBodyPaths.Count > 0 OrElse
           freshBodySet.Count <> bodyOccurrencePaths.Count Then
                Dim missingText As String =
                String.Empty
                If missingBodyPaths IsNot Nothing Then
                    missingText =
                    String.Join(
                        vbCrLf,
                        missingBodyPaths)
                End If
                Throw New InvalidOperationException(
                "Hole 억제 후 BODY Occurrence를 전부 다시 찾지 못했습니다." &
                vbCrLf &
                missingText &
                vbCrLf &
                "불완전한 간섭 결과로 기존 Hole이 삭제되지 않도록 작업을 중단합니다.")
            End If
            Dim missingCandidatePaths As List(Of String) =
            Nothing
            Dim freshCandidateSet As ObjectCollection =
            CreateFreshOccurrenceCollectionFromPaths(
                inventorApp,
                assemblyDefinition,
                candidateOccurrencePaths,
                missingCandidatePaths)
            If freshCandidateSet Is Nothing OrElse
           missingCandidatePaths Is Nothing OrElse
           missingCandidatePaths.Count > 0 OrElse
           freshCandidateSet.Count <>
           candidateOccurrencePaths.Count Then
                Dim missingText As String =
                String.Empty
                If missingCandidatePaths IsNot Nothing Then
                    missingText =
                    String.Join(
                        vbCrLf,
                        missingCandidatePaths)
                End If
                Throw New InvalidOperationException(
                "Hole 억제 후 간섭 후보 Occurrence를 전부 다시 찾지 못했습니다." &
                vbCrLf &
                missingText &
                vbCrLf &
                "불완전한 간섭 결과로 기존 Hole이 삭제되지 않도록 작업을 중단합니다.")
            End If
            Dim rawInterferenceResults As InterferenceResults =
            assemblyDefinition.AnalyzeInterference(
                freshBodySet,
                freshCandidateSet)
            If rawInterferenceResults IsNot Nothing Then
                For Each rawResult As InterferenceResult _
                In rawInterferenceResults
                    If rawResult Is Nothing OrElse
                   rawResult.OccurrenceOne Is Nothing OrElse
                   rawResult.OccurrenceTwo Is Nothing Then
                        Continue For
                    End If
                    Dim occurrenceOnePath As String =
                    GetOccurrencePathKey(
                        rawResult.OccurrenceOne)
                    Dim occurrenceTwoPath As String =
                    GetOccurrencePathKey(
                        rawResult.OccurrenceTwo)
                    If String.IsNullOrWhiteSpace(
                    occurrenceOnePath) OrElse
                   String.IsNullOrWhiteSpace(
                    occurrenceTwoPath) Then
                        Throw New InvalidOperationException(
                        "간섭 결과 Occurrence의 전체 경로를 가져오지 못했습니다." &
                        vbCrLf &
                        "기존 Hole 삭제를 방지하기 위해 작업을 중단합니다.")
                    End If
                    detectedPairs.Add(
                    New InterferenceOccurrencePair() With {
                        .OccurrenceOnePath =
                            occurrenceOnePath,
                        .OccurrenceTwoPath =
                            occurrenceTwoPath
                    })
                Next
            End If
        Finally
            Try
                If suppressionTransaction IsNot Nothing Then
                    Try
                        suppressionTransaction.Abort()
                    Catch ex As Exception
                        Throw New InvalidOperationException(
                        "간섭 분석용 Hole 억제 Transaction을 복원하지 못했습니다." &
                        vbCrLf &
                        ex.Message,
                        ex)
                    End Try
                    suppressionTransaction =
                    Nothing
                End If
                If suppressionWasApplied Then
                    Dim restoreRebuildClean As Boolean =
                        ForcePerforationGeometryRebuild(
                            bodyAssemblyDocument,
                            topAssemblyDocument,
                            OPTIMIZE_TOP_AFTER_RESTORE,
                            OPTIMIZE_BODY_AFTER_RESTORE)
                    If Not restoreRebuildClean Then
                        allowDeleteMissingManagedPoints = False
                        Throw New InvalidOperationException(
                            "기존 Hole 복원 후 BODY/TOP 재계산이 " &
                            "완료되지 않아 자동 타공을 중단했습니다.")
                    End If
                End If
            Finally
                inventorApp.ScreenUpdating =
                oldScreenUpdating
            End Try
        End Try
        For Each detectedPair As InterferenceOccurrencePair _
        In detectedPairs
            If detectedPair Is Nothing Then
                Continue For
            End If
            Dim currentOccurrenceOne As ComponentOccurrence =
            FindOccurrenceByPathInAssembly(
                assemblyDefinition,
                detectedPair.OccurrenceOnePath)
            Dim currentOccurrenceTwo As ComponentOccurrence =
            FindOccurrenceByPathInAssembly(
                assemblyDefinition,
                detectedPair.OccurrenceTwoPath)
            If currentOccurrenceOne Is Nothing OrElse
           currentOccurrenceTwo Is Nothing Then
                Throw New InvalidOperationException(
                "Hole 억제 복원 후 간섭 Occurrence를 다시 찾지 못했습니다." &
                vbCrLf &
                detectedPair.OccurrenceOnePath &
                vbCrLf &
                detectedPair.OccurrenceTwoPath &
                vbCrLf &
                "기존 Hole 삭제를 방지하기 위해 작업을 중단합니다.")
            End If
            detectedPair.OccurrenceOne =
            currentOccurrenceOne
            detectedPair.OccurrenceTwo =
            currentOccurrenceTwo
            result.Add(
            detectedPair)
        Next
        Return result
    End Function
    Private Function BuildInterferenceReport(
    inventorApp As Inventor.Application,
    assemblyDocument As AssemblyDocument,
    selectedBodyAssembly As ComponentOccurrence
) As String
        Dim assemblyDefinition As AssemblyComponentDefinition =
    assemblyDocument.ComponentDefinition
        Dim sourceOccurrenceKeyManager As ReferenceKeyManager =
    assemblyDocument.ReferenceKeyManager
        If sourceOccurrenceKeyManager Is Nothing Then
            Throw New InvalidOperationException(
        "최상위 Assembly의 ReferenceKeyManager를 가져오지 못했습니다.")
        End If
        Dim currentSourceAssemblyInternalName As String =
    GetDocumentInternalNameSafe(
        assemblyDocument)
        If String.IsNullOrWhiteSpace(
    currentSourceAssemblyInternalName) Then
            Throw New InvalidOperationException(
        "최상위 Assembly의 InternalName을 가져오지 못했습니다.")
        End If
        Dim bodyAssemblyFileName As String =
    GetOccurrenceFileName(
        selectedBodyAssembly)
        Dim bodyAssemblyDocument As AssemblyDocument = Nothing
        Try
            bodyAssemblyDocument =
            TryCast(
                selectedBodyAssembly.Definition.Document,
                AssemblyDocument)
        Catch
            bodyAssemblyDocument = Nothing
        End Try
        If bodyAssemblyDocument Is Nothing Then
            Throw New InvalidOperationException(
            "선택한 BODY Assembly 문서를 가져오지 못했습니다.")
        End If
        Dim bodyAssemblyDefinition As AssemblyComponentDefinition =
        bodyAssemblyDocument.ComponentDefinition
        If bodyAssemblyDefinition Is Nothing Then
            Throw New InvalidOperationException(
            "선택한 BODY Assembly의 ComponentDefinition을 가져오지 못했습니다.")
        End If
        Dim scanProgress As PerforationProgressForm = Nothing
        Dim analysisProgress As PerforationProgressForm = Nothing
        Dim keyManager As ReferenceKeyManager = Nothing
        Dim keyContext As Long = 0
        Try
            keyManager =
            bodyAssemblyDocument.ReferenceKeyManager
            keyContext =
            keyManager.CreateKeyContext()
            scanProgress =
                CreateProgressBarSafe(
                    4,
                    "Perforation - 간섭 검사")
            AdvanceProgressSafe(
                scanProgress,
                "1/4 BODY 내부 Part를 수집하고 있습니다...")
            Dim bodyPartOccurrences As New List(Of ComponentOccurrence)()
            Dim bodyPartKeys As New HashSet(Of String)(
                StringComparer.OrdinalIgnoreCase)
            Dim bodyScanComplete As Boolean = True
            CollectBodyPartOccurrences(
                selectedBodyAssembly,
                bodyPartOccurrences,
                bodyPartKeys,
                bodyScanComplete)
            If Not bodyScanComplete Then
                Throw New InvalidOperationException(
                    "BODY Assembly 내부 Part를 완전히 수집하지 못했습니다." &
                    vbCrLf &
                    "기존 Hole 오삭제를 방지하기 위해 작업을 중단합니다.")
            End If
            AddPerforationDiagnostic(
                "BODY Leaf Part 개수: " &
                bodyPartOccurrences.Count.ToString())
            If bodyPartOccurrences.Count = 0 Then
                Throw New InvalidOperationException(
                    "선택한 Body Assembly 내부에서 검사 가능한 Part를 찾지 못했습니다.")
            End If
            Dim bodyRangeBox As Inventor.Box = Nothing
            Try
                bodyRangeBox =
                    selectedBodyAssembly.RangeBox
            Catch
                bodyRangeBox = Nothing
            End Try
            AdvanceProgressSafe(
                scanProgress,
                "2/4 간섭 검사 후보 Part를 수집하고 있습니다...")
            Dim candidatePartOccurrences As New List(Of ComponentOccurrence)()
            Dim candidatePartKeys As New HashSet(Of String)(
                StringComparer.OrdinalIgnoreCase)
            Dim candidateScanComplete As Boolean = True
            For Each topOccurrence As ComponentOccurrence _
                In assemblyDefinition.Occurrences
                If topOccurrence Is Nothing Then
                    candidateScanComplete = False
                    Continue For
                End If
                Dim isSuppressed As Boolean = False
                Try
                    isSuppressed =
                        topOccurrence.Suppressed
                Catch
                    candidateScanComplete = False
                    Continue For
                End Try
                If isSuppressed Then
                    Continue For
                End If
                Dim occurrenceDocumentType As DocumentTypeEnum
                Try
                    occurrenceDocumentType =
                        topOccurrence.DefinitionDocumentType
                Catch
                    candidateScanComplete = False
                    Continue For
                End Try
                If occurrenceDocumentType <>
                   DocumentTypeEnum.kAssemblyDocumentObject Then
#If PERFORATION_DIAGNOSTIC_BUILD Then
                    If occurrenceDocumentType =
                       DocumentTypeEnum.kPartDocumentObject AndAlso
                       IsTargetInterferencePart(topOccurrence) Then
                        AddPerforationDiagnostic(
                            "[CANDIDATE SKIP / TOP 직접 Part] " &
                            GetOccurrencePathKey(topOccurrence))
                    End If
#End If
                    Continue For
                End If
                CollectCandidatePartOccurrences(
                    topOccurrence,
                    bodyPartKeys,
                    bodyRangeBox,
                    candidatePartOccurrences,
                    candidatePartKeys,
                    candidateScanComplete)
            Next
            If Not candidateScanComplete Then
                Throw New InvalidOperationException(
                    "간섭 후보 Part를 완전히 수집하지 못했습니다." &
                    vbCrLf &
                    "기존 Hole 오삭제를 방지하기 위해 작업을 중단합니다.")
            End If
            AddPerforationDiagnostic(
                "후보 Leaf Part 개수: " &
                candidatePartOccurrences.Count.ToString())
            AddPerforationDiagnostic(
                "파일명 필터 제외 Leaf 개수: " &
                m_diagnosticFilteredCount.ToString())
            If candidatePartOccurrences.Count = 0 Then
                AddPerforationDiagnostic(
                    "[STOP] 간섭 후보가 없어 새 타공을 생성하지 않습니다.")
                AdvanceProgressSafe(
        scanProgress,
        "3/4 간섭 후보가 없습니다.")
                AdvanceProgressSafe(
        scanProgress,
        "4/4 검사 완료")
                CloseProgressBarSafe(
        scanProgress)
                scanProgress = Nothing
                Return BuildNoCurrentInterferenceManagedHoleReport(
    inventorApp,
    assemblyDocument,
    sourceOccurrenceKeyManager,
    currentSourceAssemblyInternalName,
    bodyAssemblyDocument,
    keyManager,
    bodyAssemblyFileName,
    bodyScanComplete AndAlso candidateScanComplete)
            End If
            Dim bodySet As ObjectCollection =
                inventorApp.TransientObjects.CreateObjectCollection()
            For Each bodyPart As ComponentOccurrence _
                In bodyPartOccurrences
                bodySet.Add(bodyPart)
            Next
            Dim candidateSet As ObjectCollection =
                inventorApp.TransientObjects.CreateObjectCollection()
            For Each candidatePart As ComponentOccurrence _
                In candidatePartOccurrences
                candidateSet.Add(candidatePart)
            Next
            AdvanceProgressSafe(
                scanProgress,
                "3/4 실제 간섭 검사를 실행하고 있습니다...")
            Dim allowDeleteMissingManagedPoints As Boolean =
    False
            Dim interferenceResults _
    As List(Of InterferenceOccurrencePair) =
        AnalyzeInterferenceIgnoringManagedHoles(
            inventorApp,
            assemblyDocument,
            bodyAssemblyDocument,
            assemblyDefinition,
            bodySet,
            candidateSet,
            allowDeleteMissingManagedPoints)
            Dim interferenceCount As Integer =
    interferenceResults.Count
            AddPerforationDiagnostic(
                "AnalyzeInterference 결과 쌍: " &
                interferenceCount.ToString())
            AddPerforationDiagnostic(
                "기존 자동 Hole 누락 삭제 허용: " &
                allowDeleteMissingManagedPoints.ToString())
            AdvanceProgressSafe(
                scanProgress,
                "4/4 간섭 검사 완료: " &
                interferenceCount.ToString() &
                "개")
            CloseProgressBarSafe(scanProgress)
            scanProgress = Nothing
            If interferenceResults.Count = 0 Then
                Return BuildNoCurrentInterferenceManagedHoleReport(
        inventorApp,
        assemblyDocument,
        sourceOccurrenceKeyManager,
        currentSourceAssemblyInternalName,
        bodyAssemblyDocument,
        keyManager,
        bodyAssemblyFileName,
        allowDeleteMissingManagedPoints)
            End If
            Dim interferenceParts As New Dictionary(
                Of String,
                InterferencePartInfo)(
                StringComparer.OrdinalIgnoreCase)
            Dim holeGroups As New Dictionary(
                Of String,
                HoleGroupInfo)(
                StringComparer.OrdinalIgnoreCase)
            Dim planarFaceCache As New Dictionary(
                Of String,
                List(Of PlanarFaceCandidate))(
                StringComparer.OrdinalIgnoreCase)
            Dim preEditResolvedFaceCache As New Dictionary(
                Of String,
                Object)(
                StringComparer.OrdinalIgnoreCase)
            Dim holeSummary As New HoleCreationSummary()
            Dim currentInterferingSourcePaths _
    As New HashSet(Of String)(
        StringComparer.OrdinalIgnoreCase)
            Dim currentInterferingSourcePoints _
    As New Dictionary(Of String, Inventor.Point)(
        StringComparer.OrdinalIgnoreCase)
            analysisProgress =
    CreateProgressBarSafe(
        interferenceResults.Count + 1,
        "Perforation - 타공 위치 분석")
            Dim interferenceIndex As Integer = 0
            For Each interferenceResult As InterferenceOccurrencePair _
    In interferenceResults
                interferenceIndex += 1
                AdvanceProgressSafe(
                    analysisProgress,
                    "간섭 결과 분석 중 (" &
                    interferenceIndex.ToString() &
                    "/" &
                    interferenceResults.Count.ToString() &
                    ")")
                Dim occurrenceOne As ComponentOccurrence =
                    interferenceResult.OccurrenceOne
                Dim occurrenceTwo As ComponentOccurrence =
                    interferenceResult.OccurrenceTwo
                If occurrenceOne Is Nothing OrElse
                   occurrenceTwo Is Nothing Then
                    AddPerforationDiagnostic(
                        "[PAIR " & interferenceIndex.ToString() &
                        "] SKIP: Occurrence Nothing")
                    Continue For
                End If
                Dim occurrenceOneKey As String =
                    GetOccurrencePathKey(occurrenceOne)
                Dim occurrenceTwoKey As String =
                    GetOccurrencePathKey(occurrenceTwo)
                AddPerforationDiagnostic("")
                AddPerforationDiagnostic(
                    "[PAIR " & interferenceIndex.ToString() & "] " &
                    occurrenceOneKey & " <-> " & occurrenceTwoKey)
                Dim interferingBodyPart As ComponentOccurrence = Nothing
                Dim interferingOtherPart As ComponentOccurrence = Nothing
                If bodyPartKeys.Contains(occurrenceOneKey) AndAlso
                   candidatePartKeys.Contains(occurrenceTwoKey) Then
                    interferingBodyPart = occurrenceOne
                    interferingOtherPart = occurrenceTwo
                ElseIf bodyPartKeys.Contains(occurrenceTwoKey) AndAlso
                       candidatePartKeys.Contains(occurrenceOneKey) Then
                    interferingBodyPart = occurrenceTwo
                    interferingOtherPart = occurrenceOne
                Else
                    AddPerforationDiagnostic(
                        "  SKIP: BODY/후보 경로 분류 실패")
                    Continue For
                End If
                Dim currentInterferingSourcePath As String =
    GetOccurrencePathKey(
        interferingOtherPart)
                If Not String.IsNullOrWhiteSpace(
    currentInterferingSourcePath) Then
                    currentInterferingSourcePaths.Add(
        currentInterferingSourcePath)
                End If
                Dim interferingDocument As Inventor.Document =
                    GetOccurrenceDocument(interferingOtherPart)
                If interferingDocument Is Nothing Then
                    AddPerforationDiagnostic(
                        "  SKIP: 간섭 Source Document Nothing")
                    Continue For
                End If
                Dim documentKey As String =
                    GetDocumentIdentityKey(
                        interferingDocument,
                        interferingOtherPart)
                Dim item As InterferencePartInfo = Nothing
                If Not interferenceParts.TryGetValue(
                    documentKey,
                    item) Then
                    Dim fileName As String =
                        GetDocumentFileName(interferingDocument)
                    Dim maker As String =
                        ReadUserDefinedIProperty(
                            interferingDocument,
                            "Maker")
                    Dim partName As String =
                        ReadUserDefinedIProperty(
                            interferingDocument,
                            "Part Name")
                    Dim partsNo As String =
                        ReadUserDefinedIProperty(
                            interferingDocument,
                            "Parts No")
                    Dim spec As String =
                        ReadUserDefinedIProperty(
                            interferingDocument,
                            "Spec")
                    Dim holeSize As String =
                        ResolveHoleSize(
                            partName,
                            maker,
                            spec)
                    item =
                        New InterferencePartInfo() With {
                            .FileName = fileName,
                            .Maker = maker,
                            .PartName = partName,
                            .PartsNo = partsNo,
                            .Spec = spec,
                            .HoleSize = holeSize
                        }
                    interferenceParts.Add(
                        documentKey,
                        item)
                End If
                AddPerforationDiagnostic(
                    "  Source: " & currentInterferingSourcePath &
                    " / File=" & item.FileName &
                    " / HOLE SIZE=" & item.HoleSize)
                Dim holeDiameterMm As Double
                If Not TryParseHoleDiameterMm(
                    item.HoleSize,
                    holeDiameterMm) Then
                    holeSummary.SkippedNoHoleSizeCount += 1
                    AddPerforationDiagnostic(
                        "  SKIP: HOLE SIZE 해석 실패" &
                        " / Maker=" & item.Maker &
                        " / PartName=" & item.PartName &
                        " / Spec=" & item.Spec)
                    Continue For
                End If
                Dim occurrenceOriginInTopAssembly As Inventor.Point =
    GetOccurrenceOriginInAssembly(
        inventorApp,
        interferingOtherPart)
                If occurrenceOriginInTopAssembly Is Nothing Then
                    holeSummary.SkippedNoOriginPointCount += 1
                    AddPerforationDiagnostic(
                        "  SKIP: Source TOP 원점 변환 실패")
                    Continue For
                End If
                Dim occurrenceOriginInBodyAssembly As Inventor.Point =
    TransformTopAssemblyPointToBodyAssembly(
        occurrenceOriginInTopAssembly,
        selectedBodyAssembly)
                If occurrenceOriginInBodyAssembly Is Nothing Then
                    holeSummary.SkippedNoOriginPointCount += 1
                    AddPerforationDiagnostic(
                        "  SKIP: TOP -> BODY 좌표 변환 실패")
                    Continue For
                End If
                AddPerforationDiagnostic(
                    "  Source 원점 TOP: " &
                    DiagnosticPointMm(occurrenceOriginInTopAssembly))
                AddPerforationDiagnostic(
                    "  Source 원점 BODY: " &
                    DiagnosticPointMm(occurrenceOriginInBodyAssembly))
#If PERFORATION_DIAGNOSTIC_BUILD Then
                Try
                    Dim roundTripPoint As Inventor.Point =
                        occurrenceOriginInBodyAssembly.Copy()
                    roundTripPoint.TransformBy(
                        selectedBodyAssembly.Transformation)
                    Dim roundTripErrorMm As Double =
                        roundTripPoint.DistanceTo(
                            occurrenceOriginInTopAssembly) * 10.0
                    AddPerforationDiagnostic(
                        "  BODY -> TOP 역검산: " &
                        DiagnosticPointMm(roundTripPoint) &
                        " / 오차=" &
                        roundTripErrorMm.ToString(
                            "0.######",
                            Globalization.CultureInfo.InvariantCulture) &
                        " mm")
                    Dim parentOccurrence As ComponentOccurrence =
                        interferingOtherPart.ParentOccurrence
                    If parentOccurrence IsNot Nothing Then
                        AddPerforationDiagnostic(
                            "  Source 상위 Occurrence: " &
                            GetOccurrencePathKey(parentOccurrence) &
                            " / 원점 TOP: " &
                            DiagnosticPointMm(
                                GetOccurrenceOriginInAssembly(
                                    inventorApp,
                                    parentOccurrence)))
                    End If
                Catch ex As Exception
                    AddPerforationDiagnostic(
                        "  좌표 검산 실패: " & ex.Message)
                End Try
#End If
                If Not String.IsNullOrWhiteSpace(
    currentInterferingSourcePath) Then
                    currentInterferingSourcePoints(
        currentInterferingSourcePath) =
            occurrenceOriginInBodyAssembly.Copy()
                End If
                Dim bodyContextOccurrence As ComponentOccurrence =
    GetBodyAssemblyContextOccurrence(
        bodyAssemblyDefinition,
        selectedBodyAssembly,
        interferingBodyPart)
                If bodyContextOccurrence Is Nothing Then
                    AddPerforationDiagnostic(
                        "  SKIP: BODY 문맥 Occurrence를 다시 찾지 못함 / " &
                        GetOccurrencePathKey(interferingBodyPart))
                    Continue For
                End If
                Dim bodyOccurrenceKey As String =
    GetOccurrencePathKey(
        bodyContextOccurrence)
                Dim sourceAxisInBody As UnitVector =
                    GetSourceCylinderAxisInBodyAssembly(
                        interferingOtherPart,
                        occurrenceOriginInTopAssembly,
                        selectedBodyAssembly)
                Dim representativeFace As PlanarFaceCandidate =
    FindNearestPlanarFace(
        bodyAssemblyDocument,
        bodyContextOccurrence,
        bodyOccurrenceKey,
        keyContext,
        occurrenceOriginInBodyAssembly,
        planarFaceCache,
        preEditResolvedFaceCache,
        sourceAxisInBody)
                If representativeFace Is Nothing Then
                    holeSummary.SkippedNoPlanarFaceCount += 1
                    AddPerforationDiagnostic(
                        "  SKIP: 관통축 조건에 맞는 시작 평면 없음 / BODY=" &
                        bodyOccurrenceKey)
                    Continue For
                End If
                AddPerforationDiagnostic(
                    "  BODY Target: " & bodyOccurrenceKey &
                    " / 시작 Face=" & representativeFace.FaceKey &
                    " / 예상 두께=" &
                    (representativeFace.EstimatedThicknessCm * 10.0).
                        ToString(
                            "0.###",
                            Globalization.CultureInfo.InvariantCulture) &
                    " mm")
                Dim startFaceObject As Object =
    ResolvePlanarFaceFromReferenceKey(
        keyManager,
        representativeFace)
                If startFaceObject Is Nothing Then
                    holeSummary.SkippedNoPlanarFaceCount += 1
                    AddPerforationDiagnostic(
                        "  SKIP: 시작 Face ReferenceKey 바인딩 실패")
                    Continue For
                End If
#If PERFORATION_DIAGNOSTIC_BUILD Then
                Dim startClosestPoint As Inventor.Point =
                    GetClosestPointOnFace(
                        startFaceObject,
                        occurrenceOriginInBodyAssembly)
                AddPerforationDiagnostic(
                    "  시작 Face 최근접점: " &
                    DiagnosticPointMm(startClosestPoint))
#End If
                Dim terminationFace As FaceReferenceInfo =
    FindNextTerminationFaceReference(
        inventorApp,
        keyManager,
        startFaceObject,
        occurrenceOriginInBodyAssembly,
        keyContext,
        holeDiameterMm,
        representativeFace.EstimatedThicknessCm)
                If terminationFace Is Nothing AndAlso
                   sourceAxisInBody IsNot Nothing Then
                    AddPerforationDiagnostic(
                        "  [FACE RETRY] 최초 종료 Face 검색 실패 - 대체 면 검색 시작")
                    Dim excludedFaceKeys As New HashSet(Of String)(
                        StringComparer.OrdinalIgnoreCase)
                    excludedFaceKeys.Add(representativeFace.FaceKey)
                    For retryIndex As Integer = 1 To 8
                        Dim alternativeFace As PlanarFaceCandidate =
                            FindNearestPlanarFace(
                                bodyAssemblyDocument,
                                bodyContextOccurrence,
                                bodyOccurrenceKey,
                                keyContext,
                                occurrenceOriginInBodyAssembly,
                                planarFaceCache,
                                preEditResolvedFaceCache,
                                sourceAxisInBody,
                                excludedFaceKeys,
                                True)
                        If alternativeFace Is Nothing Then
                            AddPerforationDiagnostic(
                                "  [FACE RETRY] 관통축이 통과하는 대체 Face 없음")
                            Exit For
                        End If
                        excludedFaceKeys.Add(alternativeFace.FaceKey)
                        Dim alternativeFaceObject As Object =
                            ResolvePlanarFaceFromReferenceKey(
                                keyManager,
                                alternativeFace)
                        If alternativeFaceObject Is Nothing Then
                            Continue For
                        End If
                        Dim alternativeTermination As FaceReferenceInfo =
                            FindNextTerminationFaceReference(
                                inventorApp,
                                keyManager,
                                alternativeFaceObject,
                                occurrenceOriginInBodyAssembly,
                                keyContext,
                                holeDiameterMm,
                                alternativeFace.EstimatedThicknessCm)
                        If alternativeTermination Is Nothing Then
                            AddPerforationDiagnostic(
                                "  [FACE RETRY " & retryIndex.ToString() &
                                "] 종료 Face 검색 실패")
                            Continue For
                        End If
                        representativeFace = alternativeFace
                        startFaceObject = alternativeFaceObject
                        terminationFace = alternativeTermination
                        AddPerforationDiagnostic(
                            "  [FACE RETRY SUCCESS] 시작 Face=" &
                            representativeFace.FaceKey &
                            " / 종료 거리=" &
                            (terminationFace.RayDistanceCm * 10.0).
                                ToString(
                                    "0.###",
                                    Globalization.CultureInfo.InvariantCulture) &
                            " mm")
                        Exit For
                    Next
                End If
                Dim usedLocalThickness As Boolean = False
                If terminationFace Is Nothing AndAlso
                   sourceAxisInBody IsNot Nothing AndAlso
                   representativeFace.EstimatedThicknessCm > 0.0 Then
                    terminationFace =
                        FindNextTerminationFaceReference(
                            inventorApp,
                            keyManager,
                            startFaceObject,
                            occurrenceOriginInBodyAssembly,
                            keyContext,
                            holeDiameterMm,
                            representativeFace.EstimatedThicknessCm,
                            True)
                    If terminationFace IsNot Nothing Then
                        usedLocalThickness = True
                        AddPerforationDiagnostic(
                            "  [LOCAL THICKNESS SUCCESS]" &
                            " / 외곽 예상 두께=" &
                            (representativeFace.EstimatedThicknessCm * 10.0).
                                ToString("0.###") &
                            " mm / 실제 국부 두께=" &
                            (terminationFace.RayDistanceCm * 10.0).
                                ToString("0.###") & " mm")
                    End If
                End If
                If terminationFace Is Nothing Then
                    AddPerforationDiagnostic(
                        "  SKIP: 종료 Face Ray 검색 실패 - 유효한 대체 면 없음")
                    Continue For
                End If
                AddPerforationDiagnostic(
                    "  종료 Face: " & terminationFace.FaceKey &
                    " / Ray 거리=" &
                    (terminationFace.RayDistanceCm * 10.0).
                        ToString(
                            "0.###",
                            Globalization.CultureInfo.InvariantCulture) &
                    " mm")
                Dim initialTerminationFace As Object =
                    ResolveFaceFromReferenceKey(
                        keyManager,
                        terminationFace.FaceReferenceKey,
                        terminationFace.FaceKeyContext)
                If representativeFace.EstimatedThicknessCm > 0.0 Then
                    Dim startPlane As Inventor.Plane = Nothing
                    Dim endPlane As Inventor.Plane = Nothing
                    Try
                        If TypeOf startFaceObject Is FaceProxy Then
                            startPlane = TryCast(
                                DirectCast(startFaceObject, FaceProxy).Geometry,
                                Inventor.Plane)
                        ElseIf TypeOf startFaceObject Is Face Then
                            startPlane = TryCast(
                                DirectCast(startFaceObject, Face).Geometry,
                                Inventor.Plane)
                        End If
                        If TypeOf initialTerminationFace Is FaceProxy Then
                            endPlane = TryCast(
                                DirectCast(initialTerminationFace, FaceProxy).Geometry,
                                Inventor.Plane)
                        ElseIf TypeOf initialTerminationFace Is Face Then
                            endPlane = TryCast(
                                DirectCast(initialTerminationFace, Face).Geometry,
                                Inventor.Plane)
                        End If
                    Catch
                        startPlane = Nothing
                        endPlane = Nothing
                    End Try
                    Dim facesParallel As Boolean =
                        startPlane IsNot Nothing AndAlso
                        endPlane IsNot Nothing
                    If facesParallel Then
                        facesParallel =
                            Math.Abs(
                                startPlane.Normal.DotProduct(
                                    endPlane.Normal)) >= 0.999
                    End If
                    Dim thicknessDifferenceCm As Double =
                        Math.Abs(
                            terminationFace.RayDistanceCm -
                            representativeFace.EstimatedThicknessCm)
                    Dim thicknessMismatch As Boolean =
                        Not usedLocalThickness AndAlso
                        thicknessDifferenceCm > 0.05
                    If Not facesParallel OrElse
                       thicknessMismatch Then
                        AddPerforationDiagnostic(
                            "  SKIP: 시작/종료 면 평행도 또는 두께 불일치" &
                            " / 평행=" & facesParallel.ToString() &
                            " / 두께 차이=" &
                            (thicknessDifferenceCm * 10.0).
                                ToString(
                                    "0.###",
                                    Globalization.CultureInfo.InvariantCulture) &
                            " mm")
                        Continue For
                    End If
                End If
                Dim groupKey As String =
    BuildHoleExtentGroupKey(
        holeDiameterMm,
        representativeFace.FaceKey,
        terminationFace.FaceKey)
                Dim holeGroup As HoleGroupInfo = Nothing
                If Not holeGroups.TryGetValue(
    groupKey,
    holeGroup) Then
                    holeGroup =
    New HoleGroupInfo() With {
        .GroupKey =
            groupKey,
        .PersistentGroupId =
    Guid.NewGuid().ToString("D"),
.BodyOccurrence =
    bodyContextOccurrence,
.BodyOccurrenceKey =
    bodyOccurrenceKey,
.FaceReferenceKey =
            DirectCast(
                representativeFace.FaceReferenceKey.Clone(),
                Byte()),
        .FaceKeyContext =
            representativeFace.FaceKeyContext,
        .FaceKey =
            representativeFace.FaceKey,
        .TerminationFaceReferenceKey =
            DirectCast(
                terminationFace.FaceReferenceKey.Clone(),
                Byte()),
        .TerminationFaceKeyContext =
            terminationFace.FaceKeyContext,
                .TerminationFaceKey =
            terminationFace.FaceKey,
        .TerminationRayDistanceCm =
            terminationFace.RayDistanceCm,
        .FeatureGroupName =
            item.PartName,
        .HoleSizeText =
            item.HoleSize,
        .HoleDiameterMm =
            holeDiameterMm
    }
                    holeGroups.Add(
        groupKey,
        holeGroup)
                End If
                Dim sourceOccurrenceReferenceKey As String =
    GetOccurrenceReferenceKeyString(
        sourceOccurrenceKeyManager,
        interferingOtherPart)
                Dim sourceOccurrencePath As String =
    currentInterferingSourcePath
                AddOriginPointToHoleGroup(
    holeGroup,
    bodyContextOccurrence,
    bodyOccurrenceKey,
    occurrenceOriginInBodyAssembly,
    interferingOtherPart,
    sourceOccurrenceReferenceKey,
    sourceOccurrencePath,
    GetOccurrenceFileName(
        interferingOtherPart),
    item.PartName,
        currentSourceAssemblyInternalName,
    holeSummary)
                AddPerforationDiagnostic(
                    "  GROUP ADD: Ø" &
                    holeDiameterMm.ToString(
                        "0.###",
                        Globalization.CultureInfo.InvariantCulture) &
                    " / 중심=" &
                    DiagnosticPointMm(occurrenceOriginInBodyAssembly) &
                    " / Group 중심 개수=" &
                    holeGroup.CenterLinks.Count.ToString())
            Next
            AdvanceProgressSafe(
                analysisProgress,
                "타공 위치 분석 완료: " &
                holeGroups.Count.ToString() &
                "개 그룹")
            CloseProgressBarSafe(analysisProgress)
            analysisProgress = Nothing
            preEditResolvedFaceCache.Clear()
            preEditResolvedFaceCache = Nothing
            Dim pendingExistingHoleDeletions _
    As List(Of PendingManagedHolePointDeletion) =
        Nothing
            Dim pendingExistingHoleUpdates _
    As List(Of PendingManagedHolePointUpdate) =
        PrepareExistingManagedHoleSynchronization(
            sourceOccurrenceKeyManager,
            currentSourceAssemblyInternalName,
            bodyAssemblyDocument,
            keyManager,
            holeGroups,
            currentInterferingSourcePaths,
            currentInterferingSourcePoints,
            allowDeleteMissingManagedPoints,
            holeSummary,
                                                                                               pendingExistingHoleDeletions)
            AddPerforationDiagnostic(
                "[SYNC] 기존 Hole 삭제 예약=" &
                pendingExistingHoleDeletions.Count.ToString() &
                " / 이동 예약=" &
                pendingExistingHoleUpdates.Count.ToString())
#If PERFORATION_DIAGNOSTIC_BUILD Then
            For Each pendingDeletion As PendingManagedHolePointDeletion _
                In pendingExistingHoleDeletions
                AddPerforationDiagnostic(
                    "  DELETE: " &
                    pendingDeletion.ManagedPoint.SourceOccurrencePath &
                    " / " & pendingDeletion.Reason)
            Next
            For Each pendingUpdate As PendingManagedHolePointUpdate _
                In pendingExistingHoleUpdates
                AddPerforationDiagnostic(
                    "  MOVE: " &
                    pendingUpdate.DisplayName &
                    " / TO=" &
                    DiagnosticPointMm(pendingUpdate.TargetModelPoint))
            Next
#End If
            ApplyPerforationModelChanges(
    inventorApp,
    assemblyDocument,
    bodyAssemblyDocument,
    keyManager,
    holeGroups,
    pendingExistingHoleDeletions,
    pendingExistingHoleUpdates,
    holeSummary
        )
            AddPerforationDiagnostic(
                "[RESULT] 생성 Feature=" &
                holeSummary.CreatedFeatureCount.ToString() &
                " / 생성 중심=" &
                holeSummary.CreatedCenterCount.ToString() &
                " / 기존 이동=" &
                holeSummary.UpdatedExistingCenterCount.ToString() &
                " / 기존 동일=" &
                holeSummary.UnchangedExistingCenterCount.ToString() &
                " / 기존 삭제=" &
                holeSummary.DeletedExistingCenterCount.ToString())
            Dim reportText As String =
    String.Empty
            If interferenceParts.Count = 0 Then
                reportText =
        BuildNoInterferenceReport(
            bodyAssemblyFileName
            )
            Else
                Dim sortedItems As New List(Of InterferencePartInfo)(
        interferenceParts.Values)
                sortedItems.Sort(
        Function(leftItem As InterferencePartInfo,
                 rightItem As InterferencePartInfo) As Integer
            Return StringComparer.OrdinalIgnoreCase.Compare(
                leftItem.FileName,
                rightItem.FileName)
        End Function)
                reportText =
        BuildInterferenceReportText(
            bodyAssemblyFileName,
            sortedItems)
            End If
            Return reportText &
       BuildHoleCreationSummaryText(
           holeSummary)
        Finally
            CloseProgressBarSafe(scanProgress)
            CloseProgressBarSafe(analysisProgress)
            ReleaseReferenceKeyContextSafe(
                keyManager,
                keyContext)
        End Try
    End Function
#Region "자동 타공 그룹화 및 생성"
    Private Function TryParseHoleDiameterMm(
        holeSizeText As String,
        ByRef holeDiameterMm As Double
    ) As Boolean
        holeDiameterMm = 0.0
        If String.IsNullOrWhiteSpace(holeSizeText) Then
            Return False
        End If
        Dim normalizedText As String =
            holeSizeText.
                Trim().
                Replace("Ø", String.Empty).
                Replace("⌀", String.Empty).
                Replace("mm", String.Empty).
                Replace("MM", String.Empty).
                Trim()
        If String.IsNullOrWhiteSpace(normalizedText) OrElse
           normalizedText = "-" Then
            Return False
        End If
        If Double.TryParse(
            normalizedText,
            Globalization.NumberStyles.Float,
            Globalization.CultureInfo.InvariantCulture,
            holeDiameterMm) AndAlso
           holeDiameterMm > 0.0 Then
            Return True
        End If
        If Double.TryParse(
            normalizedText,
            Globalization.NumberStyles.Float,
            Globalization.CultureInfo.CurrentCulture,
            holeDiameterMm) AndAlso
           holeDiameterMm > 0.0 Then
            Return True
        End If
        holeDiameterMm = 0.0
        Return False
    End Function
    Private Function GetSourceCylinderAxisInBodyAssembly(
        sourceOccurrence As ComponentOccurrence,
        sourceOriginTop As Inventor.Point,
        selectedBodyAssembly As ComponentOccurrence
    ) As UnitVector
        If sourceOccurrence Is Nothing OrElse
           sourceOriginTop Is Nothing OrElse
           selectedBodyAssembly Is Nothing Then
            Return Nothing
        End If
        Dim bestAxisTop As UnitVector = Nothing
        Dim bestRadiusCm As Double = -1.0
        Dim bestOffsetCm As Double = Double.MaxValue
        Try
            Dim sourceBodies As SurfaceBodies =
                sourceOccurrence.SurfaceBodies
            If sourceBodies Is Nothing Then Return Nothing
            For bodyIndex As Integer = 1 To sourceBodies.Count
                Dim sourceBody As SurfaceBody =
                    sourceBodies.Item(bodyIndex)
                If sourceBody Is Nothing Then Continue For
                For faceIndex As Integer = 1 To sourceBody.Faces.Count
                    Try
                        Dim sourceFace As Object =
                            sourceBody.Faces.Item(faceIndex)
                        Dim cylinder As Inventor.Cylinder = Nothing
                        If TypeOf sourceFace Is FaceProxy Then
                            Dim proxy As FaceProxy =
                                DirectCast(sourceFace, FaceProxy)
                            If proxy.SurfaceType <>
                               SurfaceTypeEnum.kCylinderSurface Then
                                Continue For
                            End If
                            cylinder =
                                TryCast(proxy.Geometry, Inventor.Cylinder)
                        ElseIf TypeOf sourceFace Is Face Then
                            Dim nativeFace As Face =
                                DirectCast(sourceFace, Face)
                            If nativeFace.SurfaceType <>
                               SurfaceTypeEnum.kCylinderSurface Then
                                Continue For
                            End If
                            cylinder =
                                TryCast(nativeFace.Geometry, Inventor.Cylinder)
                        End If
                        If cylinder Is Nothing Then Continue For
                        Dim axis As UnitVector = cylinder.AxisVector
                        Dim basePoint As Inventor.Point = cylinder.BasePoint
                        If axis Is Nothing OrElse basePoint Is Nothing Then
                            Continue For
                        End If
                        Dim dx As Double =
                            sourceOriginTop.X - basePoint.X
                        Dim dy As Double =
                            sourceOriginTop.Y - basePoint.Y
                        Dim dz As Double =
                            sourceOriginTop.Z - basePoint.Z
                        Dim axialCm As Double =
                            dx * axis.X +
                            dy * axis.Y +
                            dz * axis.Z
                        Dim radialCm As Double =
                            Math.Sqrt(
                                Math.Max(
                                    0.0,
                                    dx * dx + dy * dy + dz * dz -
                                    axialCm * axialCm))
                        If radialCm > 0.1 Then Continue For
                        If cylinder.Radius > bestRadiusCm Then
                            bestRadiusCm = cylinder.Radius
                            bestOffsetCm = radialCm
                            bestAxisTop = axis.Copy()
                        End If
                    Catch
                    End Try
                Next
            Next
            If bestAxisTop Is Nothing Then
                AddPerforationDiagnostic(
                    "  [SOURCE AXIS] 중심 원통축 미검출 - 기존 Face 검색 유지")
                Return Nothing
            End If
            Dim inverseBodyTransform As Inventor.Matrix =
                selectedBodyAssembly.Transformation.Copy()
            inverseBodyTransform.Invert()
            bestAxisTop.TransformBy(inverseBodyTransform)
            AddPerforationDiagnostic(
                "  [SOURCE AXIS] BODY=(" &
                bestAxisTop.X.ToString("0.####",
                    Globalization.CultureInfo.InvariantCulture) & ", " &
                bestAxisTop.Y.ToString("0.####",
                    Globalization.CultureInfo.InvariantCulture) & ", " &
                bestAxisTop.Z.ToString("0.####",
                    Globalization.CultureInfo.InvariantCulture) & ")" &
                " / Cylinder Radius=" &
                (bestRadiusCm * 10.0).ToString("0.###",
                    Globalization.CultureInfo.InvariantCulture) & "mm" &
                " / 중심축 오차=" &
                (bestOffsetCm * 10.0).ToString("0.###",
                    Globalization.CultureInfo.InvariantCulture) & "mm")
            Return bestAxisTop
        Catch ex As Exception
            AddPerforationDiagnostic(
                "  [SOURCE AXIS ERROR] " & ex.Message)
            Return Nothing
        End Try
    End Function
    Private Function FindNearestPlanarFace(
        assemblyDocument As AssemblyDocument,
        bodyOccurrence As ComponentOccurrence,
        bodyOccurrenceKey As String,
        keyContext As Long,
        referencePoint As Inventor.Point,
        planarFaceCache As Dictionary(
            Of String,
            List(Of PlanarFaceCandidate)),
                preEditResolvedFaceCache As Dictionary(
            Of String,
            Object),
        sourceAxisInBody As UnitVector,
        Optional excludedFaceKeys As HashSet(Of String) = Nothing,
        Optional requireAxisIntersection As Boolean = False
    ) As PlanarFaceCandidate
        If assemblyDocument Is Nothing OrElse
           bodyOccurrence Is Nothing OrElse
           referencePoint Is Nothing OrElse
           planarFaceCache Is Nothing OrElse
           preEditResolvedFaceCache Is Nothing Then
            Return Nothing
        End If
        Dim planarFaces As List(Of PlanarFaceCandidate) = Nothing
        If Not planarFaceCache.TryGetValue(
            bodyOccurrenceKey,
            planarFaces) Then
            planarFaces =
                CollectPlanarFacesForOccurrence(
                    assemblyDocument,
                    bodyOccurrence,
                    bodyOccurrenceKey,
                    keyContext)
            planarFaceCache.Add(
                bodyOccurrenceKey,
                planarFaces)
        End If
        If planarFaces Is Nothing OrElse
           planarFaces.Count = 0 Then
            Return Nothing
        End If
        Dim nearestFace As PlanarFaceCandidate = Nothing
        Dim nearestDistanceCm As Double = Double.MaxValue
        Dim axisRejectedCount As Integer = 0
        For Each candidate As PlanarFaceCandidate In planarFaces
            If candidate Is Nothing OrElse
               candidate.FaceReferenceKey Is Nothing OrElse
               candidate.FaceReferenceKey.Length = 0 Then
                Continue For
            End If
            If excludedFaceKeys IsNot Nothing AndAlso
               excludedFaceKeys.Contains(candidate.FaceKey) Then
                Continue For
            End If
            Dim faceObject As Object = Nothing
            If Not preEditResolvedFaceCache.TryGetValue(
                candidate.FaceKey,
                faceObject) Then
                faceObject =
                    ResolvePlanarFaceFromReferenceKey(
                        assemblyDocument.ReferenceKeyManager,
                        candidate)
                If faceObject IsNot Nothing Then
                    preEditResolvedFaceCache.Add(
                        candidate.FaceKey,
                        faceObject)
                End If
            End If
            If faceObject Is Nothing Then Continue For
            If sourceAxisInBody IsNot Nothing Then
                Dim facePlane As Inventor.Plane = Nothing
                Try
                    If TypeOf faceObject Is FaceProxy Then
                        facePlane =
                            TryCast(
                                DirectCast(faceObject, FaceProxy).Geometry,
                                Inventor.Plane)
                    ElseIf TypeOf faceObject Is Face Then
                        facePlane =
                            TryCast(
                                DirectCast(faceObject, Face).Geometry,
                                Inventor.Plane)
                    End If
                Catch
                    facePlane = Nothing
                End Try
                If facePlane Is Nothing Then
                    Continue For
                End If
                Dim axisAlignment As Double =
                    Math.Abs(
                        facePlane.Normal.DotProduct(sourceAxisInBody))
                If axisAlignment < 0.98 Then
                    axisRejectedCount += 1
                    Continue For
                End If
            End If
            Dim closestPoint As Inventor.Point =
                GetClosestPointOnFace(
                    faceObject,
                    referencePoint)
            If closestPoint Is Nothing Then Continue For
            Dim distanceCm As Double
            Try
                distanceCm =
                    referencePoint.DistanceTo(closestPoint)
            Catch
                Continue For
            End Try
            If requireAxisIntersection AndAlso
               distanceCm > 20.0 Then
                Continue For
            End If
            If requireAxisIntersection AndAlso
               sourceAxisInBody IsNot Nothing Then
                Dim dx As Double = closestPoint.X - referencePoint.X
                Dim dy As Double = closestPoint.Y - referencePoint.Y
                Dim dz As Double = closestPoint.Z - referencePoint.Z
                Dim alongCm As Double =
                    dx * sourceAxisInBody.X +
                    dy * sourceAxisInBody.Y +
                    dz * sourceAxisInBody.Z
                Dim sidewaysCm As Double =
                    Math.Sqrt(Math.Max(
                        0.0,
                        distanceCm * distanceCm - alongCm * alongCm))
                If sidewaysCm > 0.05 Then
                    Continue For
                End If
            End If
            If distanceCm < nearestDistanceCm Then
                nearestDistanceCm = distanceCm
                nearestFace = candidate
            End If
        Next
        If sourceAxisInBody IsNot Nothing Then
            AddPerforationDiagnostic(
                "  [AXIS FACE] 방향 불일치 제외=" &
                axisRejectedCount.ToString() &
                " / 선택 거리=" &
                If(nearestFace Is Nothing,
                   "선택 실패",
                   (nearestDistanceCm * 10.0).ToString(
                       "0.###",
                       Globalization.CultureInfo.InvariantCulture) & "mm"))
            If nearestFace Is Nothing Then
                AddPerforationDiagnostic(
                    "  [AXIS FACE SKIP] 관통축과 일치하는 " &
                    "BODY 평면이 없어 잘못된 타공을 방지합니다.")
            End If
        End If
        Return nearestFace
    End Function
    Private Function CollectPlanarFacesForOccurrence(
    assemblyDocument As AssemblyDocument,
    bodyOccurrence As ComponentOccurrence,
    bodyOccurrenceKey As String,
    keyContext As Long
) As List(Of PlanarFaceCandidate)
        Dim result As New List(Of PlanarFaceCandidate)()
        If assemblyDocument Is Nothing OrElse
       bodyOccurrence Is Nothing Then
            Return result
        End If
        Dim keyManager As ReferenceKeyManager =
        assemblyDocument.ReferenceKeyManager
        Dim planarFaceIndex As Integer = 0
        Dim thicknessDirection As UnitVector = Nothing
        Dim estimatedThicknessCm As Double = 0.0
        Try
            Dim orientedBox As OrientedBox =
                bodyOccurrence.OrientedMinimumRangeBox
            If orientedBox IsNot Nothing Then
                Dim boxDirections As Inventor.Vector() = {
                    orientedBox.DirectionOne,
                    orientedBox.DirectionTwo,
                    orientedBox.DirectionThree
                }
                Dim minimumIndex As Integer = 0
                For index As Integer = 1 To 2
                    If boxDirections(index).Length <
                       boxDirections(minimumIndex).Length Then
                        minimumIndex = index
                    End If
                Next
                Dim secondLengthCm As Double = Double.MaxValue
                For index As Integer = 0 To 2
                    If index <> minimumIndex Then
                        secondLengthCm = Math.Min(
                            secondLengthCm,
                            boxDirections(index).Length)
                    End If
                Next
                Dim minimumLengthCm As Double =
                    boxDirections(minimumIndex).Length
                If minimumLengthCm > 0.0 AndAlso
                   secondLengthCm >= minimumLengthCm * 2.0 Then
                    thicknessDirection =
                        boxDirections(minimumIndex).AsUnitVector()
                    estimatedThicknessCm = minimumLengthCm
                End If
            End If
        Catch ex As Exception
            thicknessDirection = Nothing
            estimatedThicknessCm = 0.0
        End Try
        Try
            Dim surfaceBodies As SurfaceBodies =
            bodyOccurrence.SurfaceBodies
            If surfaceBodies Is Nothing Then
                Return result
            End If
            For bodyIndex As Integer = 1 _
            To surfaceBodies.Count
                Dim surfaceBody As SurfaceBody =
                surfaceBodies.Item(bodyIndex)
                If surfaceBody Is Nothing Then
                    Continue For
                End If
                For faceIndex As Integer = 1 _
                To surfaceBody.Faces.Count
                    Dim faceObject As Object =
                    surfaceBody.Faces.Item(faceIndex)
                    If Not IsPlanarFaceObject(faceObject) Then
                        Continue For
                    End If
                    If thicknessDirection IsNot Nothing Then
                        Dim facePlane As Inventor.Plane = Nothing
                        Try
                            If TypeOf faceObject Is FaceProxy Then
                                facePlane = TryCast(
                                    DirectCast(faceObject, FaceProxy).Geometry,
                                    Inventor.Plane)
                            ElseIf TypeOf faceObject Is Face Then
                                facePlane = TryCast(
                                    DirectCast(faceObject, Face).Geometry,
                                    Inventor.Plane)
                            End If
                        Catch
                            facePlane = Nothing
                        End Try
                        If facePlane Is Nothing Then
                            Continue For
                        End If
                        Dim normalAlignment As Double =
                            Math.Abs(
                                facePlane.Normal.DotProduct(
                                    thicknessDirection))
                        If normalAlignment < 0.98 Then
                            Continue For
                        End If
                    End If
                    Dim referenceKey() As Byte =
                    New Byte() {}
                    Try
                        If TypeOf faceObject Is FaceProxy Then
                            DirectCast(
                            faceObject,
                            FaceProxy).GetReferenceKey(
                                referenceKey,
                                keyContext)
                        ElseIf TypeOf faceObject Is Face Then
                            DirectCast(
                            faceObject,
                            Face).GetReferenceKey(
                                referenceKey,
                                keyContext)
                        Else
                            Continue For
                        End If
                    Catch
                        Continue For
                    End Try
                    If referenceKey Is Nothing OrElse
                   referenceKey.Length = 0 Then
                        Continue For
                    End If
                    planarFaceIndex += 1
                    Dim referenceKeyText As String =
                    String.Empty
                    Try
                        referenceKeyText =
                        keyManager.KeyToString(
                            referenceKey)
                    Catch
                        referenceKeyText =
                        String.Empty
                    End Try
                    Dim faceKey As String
                    If String.IsNullOrWhiteSpace(
                    referenceKeyText) Then
                        faceKey =
                        bodyOccurrenceKey &
                        "|PLANAR_FACE_" &
                        planarFaceIndex.ToString(
                            Globalization.CultureInfo.InvariantCulture)
                    Else
                        faceKey =
                        bodyOccurrenceKey &
                        "|RK=" &
                        referenceKeyText
                    End If
                    result.Add(
                    New PlanarFaceCandidate() With {
                        .FaceReferenceKey =
                            DirectCast(
                                referenceKey.Clone(),
                                Byte()),
                        .FaceKeyContext =
                            keyContext,
                        .FaceKey =
                            faceKey,
                        .EstimatedThicknessCm =
                            estimatedThicknessCm
                    })
                Next
            Next
        Catch
        End Try
        Return result
    End Function
    Private Function IsPlanarFaceObject(
        faceObject As Object
    ) As Boolean
        If faceObject Is Nothing Then
            Return False
        End If
        Try
            If TypeOf faceObject Is FaceProxy Then
                Return DirectCast(
                    faceObject,
                    FaceProxy).SurfaceType =
                    SurfaceTypeEnum.kPlaneSurface
            End If
            If TypeOf faceObject Is Face Then
                Return DirectCast(
                    faceObject,
                    Face).SurfaceType =
                    SurfaceTypeEnum.kPlaneSurface
            End If
        Catch
            Return False
        End Try
        Return False
    End Function
    Private Function GetClosestPointOnFace(
        faceObject As Object,
        inputPoint As Inventor.Point
    ) As Inventor.Point
        If faceObject Is Nothing OrElse
           inputPoint Is Nothing Then
            Return Nothing
        End If
        Try
            If TypeOf faceObject Is FaceProxy Then
                Return DirectCast(
                    faceObject,
                    FaceProxy).GetClosestPointTo(
                    inputPoint)
            End If
            If TypeOf faceObject Is Face Then
                Return DirectCast(
                    faceObject,
                    Face).GetClosestPointTo(
                    inputPoint)
            End If
        Catch
            Return Nothing
        End Try
        Return Nothing
    End Function
    Private Function FindNextTerminationFaceReference(
        inventorApp As Inventor.Application,
        keyManager As ReferenceKeyManager,
        startFaceObject As Object,
        holeCenter As Inventor.Point,
        keyContext As Long,
        Optional targetHoleDiameterMm As Double = 0.0,
        Optional expectedThicknessCm As Double = 0.0,
        Optional useLocalThickness As Boolean = False
    ) As FaceReferenceInfo
        If inventorApp Is Nothing OrElse
           keyManager Is Nothing OrElse
           startFaceObject Is Nothing OrElse
           holeCenter Is Nothing Then
            Return Nothing
        End If
        Dim startPlane As Inventor.Plane = Nothing
        Dim surfaceBody As SurfaceBody = Nothing
        Try
            If TypeOf startFaceObject Is FaceProxy Then
                Dim faceProxy As FaceProxy =
                    DirectCast(startFaceObject, FaceProxy)
                startPlane = TryCast(faceProxy.Geometry, Inventor.Plane)
                surfaceBody = faceProxy.SurfaceBody
            ElseIf TypeOf startFaceObject Is Face Then
                Dim nativeFace As Face =
                    DirectCast(startFaceObject, Face)
                startPlane = TryCast(nativeFace.Geometry, Inventor.Plane)
                surfaceBody = nativeFace.SurfaceBody
            End If
        Catch
            Return Nothing
        End Try
        If startPlane Is Nothing OrElse surfaceBody Is Nothing Then
            Return Nothing
        End If
        Dim rayStartPoint As Inventor.Point =
            GetClosestPointOnFace(startFaceObject, holeCenter)
        If rayStartPoint Is Nothing Then
            Return Nothing
        End If
        Dim transientGeometry As TransientGeometry =
            inventorApp.TransientGeometry
        Dim normal As UnitVector = startPlane.Normal
        If normal Is Nothing Then
            Return Nothing
        End If
        Dim rayDirections As UnitVector() = {
            transientGeometry.CreateUnitVector(normal.X, normal.Y, normal.Z),
            transientGeometry.CreateUnitVector(-normal.X, -normal.Y, -normal.Z)
        }
        Dim rayStartPoints As New List(Of Inventor.Point) From {
            rayStartPoint
        }
        If targetHoleDiameterMm > 0.0 Then
            Dim deltaX As Double = rayStartPoint.X - holeCenter.X
            Dim deltaY As Double = rayStartPoint.Y - holeCenter.Y
            Dim deltaZ As Double = rayStartPoint.Z - holeCenter.Z
            Dim normalDistanceCm As Double =
                deltaX * normal.X +
                deltaY * normal.Y +
                deltaZ * normal.Z
            deltaX -= normalDistanceCm * normal.X
            deltaY -= normalDistanceCm * normal.Y
            deltaZ -= normalDistanceCm * normal.Z
            Dim radialDistanceCm As Double =
                Math.Sqrt(deltaX * deltaX +
                          deltaY * deltaY +
                          deltaZ * deltaZ)
            Dim targetRadiusCm As Double = targetHoleDiameterMm / 20.0
            If radialDistanceCm > 0.01 AndAlso
               radialDistanceCm < targetRadiusCm - 0.02 Then
                Dim maximumOffsetCm As Double =
                    targetRadiusCm - radialDistanceCm - 0.02
                Dim lastOffsetCm As Double = 0.0
                For Each preferredOffsetCm As Double In New Double() {0.05, 0.15}
                    Dim offsetCm As Double =
                        Math.Min(preferredOffsetCm, maximumOffsetCm)
                    If offsetCm <= 0.01 OrElse
                       offsetCm <= lastOffsetCm + 0.001 Then
                        Continue For
                    End If
                    lastOffsetCm = offsetCm
                    Dim probePoint As Inventor.Point =
                        transientGeometry.CreatePoint(
                            rayStartPoint.X + deltaX / radialDistanceCm * offsetCm,
                            rayStartPoint.Y + deltaY / radialDistanceCm * offsetCm,
                            rayStartPoint.Z + deltaZ / radialDistanceCm * offsetCm)
                    Dim closestProbePoint As Inventor.Point =
                        GetClosestPointOnFace(startFaceObject, probePoint)
                    If closestProbePoint Is Nothing Then
                        Continue For
                    End If
                    If closestProbePoint.DistanceTo(probePoint) <= 0.005 Then
                        rayStartPoints.Add(probePoint)
                    End If
                Next
            End If
        End If
        If useLocalThickness Then
            Return FindLocalSolidExitFaceReference(
                keyManager,
                surfaceBody,
                holeCenter,
                normal,
                rayStartPoints,
                rayDirections,
                keyContext,
                targetHoleDiameterMm,
                expectedThicknessCm)
        End If
        For Each currentRayStart As Inventor.Point In rayStartPoints
            Dim nearestFaceObject As Object = Nothing
            Dim nearestDistanceCm As Double = Double.MaxValue
            For Each rayDirection As UnitVector In rayDirections
                Dim foundEntities As ObjectsEnumerator = Nothing
                Dim locationPoints As ObjectsEnumerator = Nothing
                Try
                    surfaceBody.FindUsingRay(
                        currentRayStart,
                        rayDirection,
                        NEXT_FACE_RAY_RADIUS_CM,
                        foundEntities,
                        locationPoints,
                        False)
                Catch
                    Continue For
                End Try
                If foundEntities Is Nothing OrElse
                   locationPoints Is Nothing Then
                    Continue For
                End If
                Dim resultCount As Integer =
                    Math.Min(foundEntities.Count, locationPoints.Count)
                For resultIndex As Integer = 1 To resultCount
                    Dim intersectionPoint As Inventor.Point = Nothing
                    Dim intersectedEntity As Object = Nothing
                    Try
                        intersectionPoint = TryCast(
                            locationPoints.Item(resultIndex),
                            Inventor.Point)
                        intersectedEntity = foundEntities.Item(resultIndex)
                    Catch
                        Continue For
                    End Try
                    If intersectionPoint Is Nothing OrElse
                       Not IsPlanarFaceObject(intersectedEntity) Then
                        Continue For
                    End If
                    Dim distanceCm As Double
                    Try
                        distanceCm = currentRayStart.DistanceTo(intersectionPoint)
                    Catch
                        Continue For
                    End Try
                    If distanceCm <= NEXT_FACE_IGNORE_DISTANCE_CM Then
                        Continue For
                    End If
                    Dim endPlane As Inventor.Plane = Nothing
                    Try
                        If TypeOf intersectedEntity Is FaceProxy Then
                            endPlane = TryCast(
                                DirectCast(intersectedEntity, FaceProxy).Geometry,
                                Inventor.Plane)
                        ElseIf TypeOf intersectedEntity Is Face Then
                            endPlane = TryCast(
                                DirectCast(intersectedEntity, Face).Geometry,
                                Inventor.Plane)
                        End If
                    Catch
                        Continue For
                    End Try
                    If endPlane Is Nothing OrElse
                       Math.Abs(normal.DotProduct(endPlane.Normal)) < 0.999 Then
                        Continue For
                    End If
                    If expectedThicknessCm > 0.0 AndAlso
                       Math.Abs(distanceCm - expectedThicknessCm) > 0.05 Then
                        Continue For
                    End If
                    If distanceCm < nearestDistanceCm Then
                        nearestDistanceCm = distanceCm
                        nearestFaceObject = intersectedEntity
                    End If
                Next
            Next
            If nearestFaceObject IsNot Nothing Then
                Dim terminationInfo As FaceReferenceInfo =
                    CreateFaceReferenceInfo(
                        keyManager,
                        nearestFaceObject,
                        keyContext,
                        "TERMINATION_FACE")
                If terminationInfo IsNot Nothing Then
                    terminationInfo.RayDistanceCm = nearestDistanceCm
                    Return terminationInfo
                End If
            End If
        Next
        Return Nothing
    End Function
    Private Function FindLocalSolidExitFaceReference(
        keyManager As ReferenceKeyManager,
        surfaceBody As SurfaceBody,
        holeCenter As Inventor.Point,
        normal As UnitVector,
        rayStartPoints As List(Of Inventor.Point),
        rayDirections As UnitVector(),
        keyContext As Long,
        targetHoleDiameterMm As Double,
        expectedThicknessCm As Double
    ) As FaceReferenceInfo
        If surfaceBody Is Nothing OrElse
           holeCenter Is Nothing OrElse
           normal Is Nothing OrElse
           rayStartPoints Is Nothing OrElse
           rayDirections Is Nothing OrElse
           targetHoleDiameterMm <= 0.0 OrElse
           expectedThicknessCm <= 0.0 Then
            Return Nothing
        End If
        Try
            If Not surfaceBody.IsSolid Then Return Nothing
        Catch
            Return Nothing
        End Try
        Dim targetRadiusCm As Double =
            targetHoleDiameterMm / 20.0
        For Each rayStart As Inventor.Point In rayStartPoints
            If rayStart Is Nothing Then Continue For
            Dim dx As Double = rayStart.X - holeCenter.X
            Dim dy As Double = rayStart.Y - holeCenter.Y
            Dim dz As Double = rayStart.Z - holeCenter.Z
            Dim normalDistance As Double =
                dx * normal.X +
                dy * normal.Y +
                dz * normal.Z
            dx -= normalDistance * normal.X
            dy -= normalDistance * normal.Y
            dz -= normalDistance * normal.Z
            Dim radialDistanceCm As Double =
                Math.Sqrt(dx * dx + dy * dy + dz * dz)
            If radialDistanceCm >= targetRadiusCm Then
                Continue For
            End If
            For Each rayDirection As UnitVector In rayDirections
                Try
                    Dim foundEntities As ObjectsEnumerator = Nothing
                    Dim locationPoints As ObjectsEnumerator = Nothing
                    surfaceBody.FindUsingRay(
                        rayStart,
                        rayDirection,
                        NEXT_FACE_RAY_RADIUS_CM,
                        foundEntities,
                        locationPoints,
                        False)
                    If foundEntities Is Nothing OrElse
                       locationPoints Is Nothing Then
                        Continue For
                    End If
                    Dim firstHitObject As Object = Nothing
                    Dim firstHitDistanceCm As Double = Double.MaxValue
                    Dim resultCount As Integer =
                        Math.Min(
                            foundEntities.Count,
                            locationPoints.Count)
                    For resultIndex As Integer = 1 To resultCount
                        Dim hitPoint As Inventor.Point =
                            TryCast(
                                locationPoints.Item(resultIndex),
                                Inventor.Point)
                        If hitPoint Is Nothing Then Continue For
                        Dim distanceCm As Double =
                            (hitPoint.X - rayStart.X) * rayDirection.X +
                            (hitPoint.Y - rayStart.Y) * rayDirection.Y +
                            (hitPoint.Z - rayStart.Z) * rayDirection.Z
                        If distanceCm <= NEXT_FACE_IGNORE_DISTANCE_CM Then
                            Continue For
                        End If
                        If distanceCm < firstHitDistanceCm Then
                            firstHitDistanceCm = distanceCm
                            firstHitObject =
                                foundEntities.Item(resultIndex)
                        End If
                    Next
                    If firstHitObject Is Nothing Then
                        Continue For
                    End If
                    If Not IsPlanarFaceObject(firstHitObject) Then
                        Continue For
                    End If
                    If firstHitDistanceCm >=
                       expectedThicknessCm - 0.05 Then
                        Continue For
                    End If
                    Dim endPlane As Inventor.Plane = Nothing
                    If TypeOf firstHitObject Is FaceProxy Then
                        endPlane =
                            TryCast(
                                DirectCast(
                                    firstHitObject,
                                    FaceProxy).Geometry,
                                Inventor.Plane)
                    ElseIf TypeOf firstHitObject Is Face Then
                        endPlane =
                            TryCast(
                                DirectCast(
                                    firstHitObject,
                                    Face).Geometry,
                                Inventor.Plane)
                    End If
                    If endPlane Is Nothing OrElse
                       Math.Abs(
                           normal.DotProduct(
                               endPlane.Normal)) < 0.999 Then
                        Continue For
                    End If
                    Dim stepCm As Double =
                        Math.Min(
                            0.005,
                            firstHitDistanceCm / 4.0)
                    Dim sampleDistances As Double() = {
                        stepCm,
                        firstHitDistanceCm / 2.0,
                        firstHitDistanceCm - stepCm
                    }
                    Dim allSamplesInside As Boolean = True
                    For Each sampleDistance As Double In sampleDistances
                        Dim samplePoint As Double() = {
                            rayStart.X +
                                rayDirection.X * sampleDistance,
                            rayStart.Y +
                                rayDirection.Y * sampleDistance,
                            rayStart.Z +
                                rayDirection.Z * sampleDistance
                        }
                        If surfaceBody.IsPointInside(
                            samplePoint,
                            False) <>
                            ContainmentEnum.kInsideContainment Then
                            allSamplesInside = False
                            Exit For
                        End If
                    Next
                    If Not allSamplesInside Then
                        Continue For
                    End If
                    Dim outsideDistanceCm As Double =
                        firstHitDistanceCm + stepCm
                    Dim outsidePoint As Double() = {
                        rayStart.X +
                            rayDirection.X * outsideDistanceCm,
                        rayStart.Y +
                            rayDirection.Y * outsideDistanceCm,
                        rayStart.Z +
                            rayDirection.Z * outsideDistanceCm
                    }
                    If surfaceBody.IsPointInside(
                        outsidePoint,
                        False) <>
                        ContainmentEnum.kOutsideContainment Then
                        Continue For
                    End If
                    Dim terminationInfo As FaceReferenceInfo =
                        CreateFaceReferenceInfo(
                            keyManager,
                            firstHitObject,
                            keyContext,
                            "TERMINATION_FACE")
                    If terminationInfo Is Nothing Then
                        Continue For
                    End If
                    terminationInfo.RayDistanceCm =
                        firstHitDistanceCm
                    Return terminationInfo
                Catch ex As Exception
                    AddPerforationDiagnostic(
                        "  [LOCAL THICKNESS ERROR] " &
                        ex.Message)
                End Try
            Next
        Next
        Return Nothing
    End Function
    Private Function IsFaceObject(
    inputObject As Object
) As Boolean
        Return TypeOf inputObject Is Face OrElse
           TypeOf inputObject Is FaceProxy
    End Function
    Private Function CreateFaceReferenceInfo(
    keyManager As ReferenceKeyManager,
    faceObject As Object,
    keyContext As Long,
    keyPrefix As String
) As FaceReferenceInfo
        If keyManager Is Nothing OrElse
       faceObject Is Nothing Then
            Return Nothing
        End If
        Dim referenceKey() As Byte =
        New Byte() {}
        Try
            If TypeOf faceObject Is FaceProxy Then
                DirectCast(
                faceObject,
                FaceProxy).GetReferenceKey(
                    referenceKey,
                    keyContext)
            ElseIf TypeOf faceObject Is Face Then
                DirectCast(
                faceObject,
                Face).GetReferenceKey(
                    referenceKey,
                    keyContext)
            Else
                Return Nothing
            End If
        Catch
            Return Nothing
        End Try
        If referenceKey Is Nothing OrElse
       referenceKey.Length = 0 Then
            Return Nothing
        End If
        Dim referenceKeyText As String =
        String.Empty
        Try
            referenceKeyText =
            keyManager.KeyToString(
                referenceKey)
        Catch
            referenceKeyText =
            String.Empty
        End Try
        Dim faceKey As String =
        If(keyPrefix, "FACE") &
        "|RK=" &
        referenceKeyText
        Return New FaceReferenceInfo() With {
        .FaceReferenceKey =
            DirectCast(
                referenceKey.Clone(),
                Byte()),
        .FaceKeyContext =
            keyContext,
        .FaceKey =
            faceKey
    }
    End Function
    Private Function ResolveFaceFromReferenceKey(
        keyManager As ReferenceKeyManager,
        referenceKeySource As Byte(),
        keyContext As Long
    ) As Object
        If keyManager Is Nothing OrElse
           referenceKeySource Is Nothing OrElse
           referenceKeySource.Length = 0 Then
            Return Nothing
        End If
        Try
            Dim referenceKey() As Byte =
                DirectCast(referenceKeySource.Clone(), Byte())
            Dim matchType As Object = Nothing
            Dim boundObject As Object =
                keyManager.BindKeyToObject(
                    referenceKey,
                    keyContext,
                    matchType)
            If IsFaceObject(boundObject) Then
                Return boundObject
            End If
            If TypeOf boundObject Is ObjectCollection Then
                Dim matches As ObjectCollection =
                    DirectCast(boundObject, ObjectCollection)
                For matchIndex As Integer = 1 To matches.Count
                    Dim candidateObject As Object =
                        matches.Item(matchIndex)
                    If IsFaceObject(candidateObject) Then
                        Return candidateObject
                    End If
                Next
            End If
        Catch ex As Exception
            Return Nothing
        End Try
        Return Nothing
    End Function
    Private Function ResolvePlanarFaceFromReferenceKey(
        keyManager As ReferenceKeyManager,
        candidate As PlanarFaceCandidate
    ) As Object
        If keyManager Is Nothing OrElse
           candidate Is Nothing OrElse
           candidate.FaceReferenceKey Is Nothing OrElse
           candidate.FaceReferenceKey.Length = 0 Then
            Return Nothing
        End If
        Try
            Dim referenceKey() As Byte =
                DirectCast(
                    candidate.FaceReferenceKey.Clone(),
                    Byte())
            Dim matchType As Object = Nothing
            Dim boundObject As Object =
                keyManager.BindKeyToObject(
                    referenceKey,
                    candidate.FaceKeyContext,
                    matchType)
            Return ExtractPlanarFaceFromBoundObject(
                boundObject)
        Catch
            Return Nothing
        End Try
    End Function
    Private Function ExtractPlanarFaceFromBoundObject(
        boundObject As Object
    ) As Object
        If boundObject Is Nothing Then
            Return Nothing
        End If
        If IsPlanarFaceObject(boundObject) Then
            Return boundObject
        End If
        Try
            If TypeOf boundObject Is ObjectCollection Then
                Dim matches As ObjectCollection =
                    DirectCast(
                        boundObject,
                        ObjectCollection)
                For index As Integer = 1 _
                    To matches.Count
                    Dim candidateObject As Object =
                        matches.Item(index)
                    If IsPlanarFaceObject(candidateObject) Then
                        Return candidateObject
                    End If
                Next
            End If
        Catch
            Return Nothing
        End Try
        Return Nothing
    End Function
    Private Function BuildHoleExtentGroupKey(
    holeDiameterMm As Double,
    startFaceKey As String,
    terminationFaceKey As String
) As String
        Return "D=" &
           holeDiameterMm.ToString(
               "0.###",
               Globalization.CultureInfo.InvariantCulture) &
           "|START=" &
           If(startFaceKey, String.Empty) &
           "|END=" &
           If(terminationFaceKey, String.Empty)
    End Function
    Private Sub AddOriginPointToHoleGroup(
    group As HoleGroupInfo,
    bodyOccurrence As ComponentOccurrence,
    bodyOccurrenceKey As String,
    occurrenceOrigin As Inventor.Point,
    sourceOccurrence As ComponentOccurrence,
    sourceOccurrenceReferenceKey As String,
    sourceOccurrencePath As String,
    sourceFileName As String,
    sourcePartName As String,
    sourceAssemblyInternalName As String,
    summary As HoleCreationSummary
)
        If group Is Nothing OrElse
       bodyOccurrence Is Nothing OrElse
       String.IsNullOrWhiteSpace(
           bodyOccurrenceKey) OrElse
       occurrenceOrigin Is Nothing OrElse
       sourceOccurrence Is Nothing OrElse
       summary Is Nothing Then
            Return
        End If
        If group.TargetOccurrenceKeys.Add(
        bodyOccurrenceKey) Then
            group.TargetOccurrences.Add(
            bodyOccurrence)
        End If
        Dim centerLink As New HoleCenterLinkInfo() With {
        .ModelPoint =
            occurrenceOrigin.Copy(),
        .SourceOccurrence =
            sourceOccurrence,
        .LinkId =
            Guid.NewGuid().ToString("D"),
        .SourceOccurrenceReferenceKey =
            If(
                sourceOccurrenceReferenceKey,
                String.Empty),
        .SourceOccurrencePath =
            If(
                sourceOccurrencePath,
                String.Empty),
        .SourceFileName =
            If(
                sourceFileName,
                String.Empty),
        .SourcePartName =
            If(
                sourcePartName,
                String.Empty),
        .SourceAssemblyInternalName =
            If(
                sourceAssemblyInternalName,
                String.Empty)
    }
        group.CenterLinks.Add(
        centerLink)
        summary.RequestedCenterCount += 1
    End Sub
    Private Sub CreateGroupedAssemblyHoles(
    inventorApp As Inventor.Application,
    assemblyDocument As AssemblyDocument,
    keyManager As ReferenceKeyManager,
    holeGroups As Dictionary(Of String, HoleGroupInfo),
    summary As HoleCreationSummary
)
        If inventorApp Is Nothing OrElse
       assemblyDocument Is Nothing OrElse
       keyManager Is Nothing OrElse
       holeGroups Is Nothing OrElse
       summary Is Nothing Then
            Return
        End If
        Dim groups As New List(Of HoleGroupInfo)(
        holeGroups.Values)
        groups.RemoveAll(
        Function(group As HoleGroupInfo) As Boolean
            Return group Is Nothing OrElse
                   group.CenterLinks.Count = 0
        End Function)
        groups.Sort(
        Function(leftGroup As HoleGroupInfo,
                 rightGroup As HoleGroupInfo) As Integer
            Return leftGroup.HoleDiameterMm.CompareTo(
                rightGroup.HoleDiameterMm)
        End Function)
        summary.RequestedGroupCount =
        groups.Count
        If groups.Count = 0 Then
            Return
        End If
        Dim assemblyDefinition As AssemblyComponentDefinition =
        assemblyDocument.ComponentDefinition
        Dim progressBar As PerforationProgressForm =
        Nothing
        Try
            progressBar =
            CreateProgressBarSafe(
                groups.Count * 2 + 2,
                "Perforation - Assembly Hole 생성")
            AdvanceProgressSafe(
            progressBar,
            "타공 그룹 " &
            groups.Count.ToString() &
            "개를 준비합니다...")
            For groupIndex As Integer = 0 _
            To groups.Count - 1
                Dim group As HoleGroupInfo =
                groups(groupIndex)
                AdvanceProgressSafe(
                progressBar,
                "타공 Sketch 준비 중 (" &
                (groupIndex + 1).ToString() &
                "/" &
                groups.Count.ToString() &
                ")")
                Dim prepareError As String =
                String.Empty
                If Not PrepareAssemblyHoleSketchForGroup(
                inventorApp,
                assemblyDefinition,
                keyManager,
                group,
                prepareError) Then
                    summary.FailedGroupCount += 1
                    summary.FailureMessages.Add(
                    GetHoleGroupDisplayName(
                        group) &
                    " : Sketch 준비 실패 - " &
                    If(
                        String.IsNullOrWhiteSpace(
                            prepareError),
                        "원인 미확인",
                        prepareError))
                    Throw New InvalidOperationException(
                    "Assembly Hole Sketch 준비에 실패했습니다." &
                    vbCrLf &
                    prepareError)
                End If
            Next
            For groupIndex As Integer = 0 _
            To groups.Count - 1
                Dim group As HoleGroupInfo =
                groups(groupIndex)
                AdvanceProgressSafe(
                progressBar,
                "Hole Feature 생성 중 (" &
                (groupIndex + 1).ToString() &
                "/" &
                groups.Count.ToString() &
                ")")
                If group.PreparedSketch Is Nothing OrElse
               group.PreparedHoleCenters Is Nothing OrElse
               group.PreparedHoleCenters.Count = 0 Then
                    Continue For
                End If
                Dim groupError As String =
                String.Empty
                Dim holeFeature As HoleFeature =
                CreateAssemblyHoleForPreparedGroup(
                    inventorApp,
                    assemblyDefinition,
                    keyManager,
                    group,
                    groupError)
                If holeFeature Is Nothing Then
                    summary.FailedGroupCount += 1
                    summary.FailureMessages.Add(
                    GetHoleGroupDisplayName(
                        group) &
                    " : " &
                    If(
                        String.IsNullOrWhiteSpace(
                            groupError),
                        "알 수 없는 오류",
                        groupError))
                    Throw New InvalidOperationException(
                    "Assembly Hole 생성에 실패했습니다." &
                    vbCrLf &
                    groupError)
                End If
                Dim featureName As String =
                GetAvailableGroupHoleFeatureName(
                    assemblyDefinition,
                    group)
                Try
                    holeFeature.Name =
                    featureName
                Catch
                End Try
                Dim actualCreatedCenterCount As Integer =
                group.PreparedHoleCenters.Count
                Dim metadataError As String =
                String.Empty
                If Not WriteManagedHoleMetadata(
                keyManager,
                holeFeature,
                group,
                featureName,
                metadataError) Then
                    summary.LinkWriteFailureCount +=
                    actualCreatedCenterCount
                    Throw New InvalidOperationException(
                    "Hole 연결정보 기록에 실패했습니다." &
                    vbCrLf &
                    featureName &
                    vbCrLf &
                    metadataError)
                End If
                summary.CreatedFeatureCount += 1
                summary.CreatedCenterCount +=
                actualCreatedCenterCount
            Next
            AdvanceProgressSafe(
            progressBar,
            "Assembly Hole 생성을 마무리하고 있습니다...")
        Finally
            CloseProgressBarSafe(
            progressBar)
            For Each group As HoleGroupInfo _
            In groups
                group.PreparedHoleCenters = Nothing
                group.PreparedSketch = Nothing
                group.PreparedCenterLinks = Nothing
                group.PreparedSketchPoints = Nothing
            Next
        End Try
    End Sub
    Private Function PrepareAssemblyHoleSketchForGroup(
    inventorApp As Inventor.Application,
    assemblyDefinition As AssemblyComponentDefinition,
    keyManager As ReferenceKeyManager,
    group As HoleGroupInfo,
    ByRef errorMessage As String
) As Boolean
        errorMessage = String.Empty
        If inventorApp Is Nothing OrElse
       assemblyDefinition Is Nothing OrElse
       keyManager Is Nothing OrElse
       group Is Nothing OrElse
       group.FaceReferenceKey Is Nothing OrElse
       group.FaceReferenceKey.Length = 0 OrElse
       group.CenterLinks.Count = 0 Then
            errorMessage =
            "타공 그룹 또는 Face ReferenceKey가 올바르지 않습니다."
            Return False
        End If
        Dim sketch As PlanarSketch = Nothing
        Try
            Dim faceCandidate As New PlanarFaceCandidate() With {
            .FaceReferenceKey =
                DirectCast(
                    group.FaceReferenceKey.Clone(),
                    Byte()),
            .FaceKeyContext =
                group.FaceKeyContext,
            .FaceKey =
                group.FaceKey
        }
            Dim currentFaceObject As Object =
            ResolvePlanarFaceFromReferenceKey(
                keyManager,
                faceCandidate)
            If currentFaceObject Is Nothing Then
                Throw New InvalidOperationException(
                "저장된 ReferenceKey로 현재 BODY 평면을 다시 찾지 못했습니다.")
            End If
            sketch =
            assemblyDefinition.Sketches.Add(
                currentFaceObject,
                False)
            Dim holeCenters As ObjectCollection =
    inventorApp.TransientObjects.CreateObjectCollection()
            Dim preparedCenterLinks _
As New List(Of HoleCenterLinkInfo)()
            Dim preparedSketchPoints _
As New List(Of SketchPoint)()
            For Each centerLink As HoleCenterLinkInfo _
In group.CenterLinks
                If centerLink Is Nothing OrElse
       centerLink.ModelPoint Is Nothing Then
                    Continue For
                End If
                Dim sketchPoint2d As Point2d =
        sketch.ModelToSketchSpace(
            centerLink.ModelPoint)
                If sketchPoint2d Is Nothing Then
                    Continue For
                End If
                Dim sketchPoint As SketchPoint =
        sketch.SketchPoints.Add(
            sketchPoint2d,
            True)
                holeCenters.Add(
        sketchPoint)
                preparedCenterLinks.Add(
        centerLink)
                preparedSketchPoints.Add(
        sketchPoint)
#If PERFORATION_DIAGNOSTIC_BUILD Then
                Try
                    Dim actualModelPoint As Inventor.Point =
                        sketch.SketchToModelSpace(
                            sketchPoint.Geometry)
                    Dim projectionDistanceMm As Double =
                        actualModelPoint.DistanceTo(
                            centerLink.ModelPoint) * 10.0
                    AddPerforationDiagnostic(
                        "[SKETCH] Source=" &
                        centerLink.SourceOccurrencePath &
                        " / Target BODY=" &
                        DiagnosticPointMm(centerLink.ModelPoint) &
                        " / Sketch XY=" &
                        DiagnosticPoint2dMm(sketchPoint.Geometry) &
                        " / Actual BODY=" &
                        DiagnosticPointMm(actualModelPoint) &
                        " / 투영 거리=" &
                        projectionDistanceMm.ToString(
                            "0.###",
                            Globalization.CultureInfo.InvariantCulture) &
                        " mm")
                Catch ex As Exception
                    AddPerforationDiagnostic(
                        "[SKETCH] 실제 좌표 확인 실패: " &
                        ex.Message)
                End Try
#End If
            Next
            If holeCenters.Count = 0 Then
                Throw New InvalidOperationException(
                "스케치에 구멍 중심점을 생성하지 못했습니다.")
            End If
            group.PreparedSketch =
            sketch
            group.PreparedHoleCenters =
            holeCenters
            group.PreparedCenterLinks =
            preparedCenterLinks
            group.PreparedSketchPoints =
            preparedSketchPoints
            Return True
        Catch ex As Exception
            errorMessage =
            ex.Message
            Dim cleanupError As String =
            String.Empty
            If Not TryDeleteFailedHoleAndSketch(
            Nothing,
            sketch,
            cleanupError) Then
                Throw New InvalidOperationException(
                "실패한 Sketch를 정리하지 못했습니다." &
                vbCrLf &
                cleanupError,
                ex)
            End If
            group.PreparedSketch = Nothing
            group.PreparedHoleCenters = Nothing
            group.PreparedCenterLinks = Nothing
            group.PreparedSketchPoints = Nothing
            Return False
        End Try
    End Function
    Private Function TryRecoverTerminationFaceForGroup(
        inventorApp As Inventor.Application,
        keyManager As ReferenceKeyManager,
        group As HoleGroupInfo,
        ByRef recoveredFace As Object,
        ByRef errorMessage As String
    ) As Boolean
        recoveredFace = Nothing
        errorMessage = String.Empty
        If inventorApp Is Nothing OrElse
           keyManager Is Nothing OrElse
           group Is Nothing OrElse
           group.FaceReferenceKey Is Nothing OrElse
           group.TerminationRayDistanceCm <= 0 OrElse
           group.PreparedCenterLinks Is Nothing OrElse
           group.PreparedCenterLinks.Count = 0 OrElse
           group.PreparedCenterLinks(0) Is Nothing OrElse
           group.PreparedCenterLinks(0).ModelPoint Is Nothing Then
            errorMessage = "종료 면 재검색에 필요한 원본 정보가 없습니다."
            Return False
        End If
        Try
            Dim startCandidate As New PlanarFaceCandidate() With {
                .FaceReferenceKey =
                    DirectCast(group.FaceReferenceKey.Clone(), Byte()),
                .FaceKeyContext = group.FaceKeyContext,
                .FaceKey = group.FaceKey
            }
            Dim currentStartFace As Object =
                ResolvePlanarFaceFromReferenceKey(
                    keyManager,
                    startCandidate)
            If currentStartFace Is Nothing Then
                errorMessage = "시작 면 ReferenceKey도 복원되지 않습니다."
                Return False
            End If
            Dim refreshedEnd As FaceReferenceInfo =
                FindNextTerminationFaceReference(
                    inventorApp,
                    keyManager,
                    currentStartFace,
                    group.PreparedCenterLinks(0).ModelPoint,
                    group.FaceKeyContext,
                    group.HoleDiameterMm,
                    group.TerminationRayDistanceCm)
            If refreshedEnd Is Nothing Then
                errorMessage = "현재 형상에서 종료 면을 재검출하지 못했습니다."
                Return False
            End If
            Dim differenceMm As Double =
                Math.Abs(refreshedEnd.RayDistanceCm -
                         group.TerminationRayDistanceCm) * 10.0
            If differenceMm > 0.2 Then
                errorMessage =
                    "재검출 종료 면의 거리가 원래 면과 0.2mm를 초과하여 다릅니다."
                Return False
            End If
            Dim currentEndFace As Object =
                ResolveFaceFromReferenceKey(
                    keyManager,
                    refreshedEnd.FaceReferenceKey,
                    refreshedEnd.FaceKeyContext)
            If currentEndFace Is Nothing Then
                errorMessage =
                    "새로 검출한 종료 면의 ReferenceKey도 복원되지 않습니다."
                Return False
            End If
            group.TerminationFaceReferenceKey =
                DirectCast(refreshedEnd.FaceReferenceKey.Clone(), Byte())
            group.TerminationFaceKeyContext = refreshedEnd.FaceKeyContext
            group.TerminationFaceKey = refreshedEnd.FaceKey
            group.TerminationRayDistanceCm = refreshedEnd.RayDistanceCm
            recoveredFace = currentEndFace
            Return True
        Catch ex As Exception
            errorMessage = ex.Message
            Return False
        End Try
    End Function
    Private Function CreateAssemblyHoleForPreparedGroup(
    inventorApp As Inventor.Application,
    assemblyDefinition As AssemblyComponentDefinition,
    keyManager As ReferenceKeyManager,
    group As HoleGroupInfo,
    ByRef errorMessage As String
) As HoleFeature
        errorMessage = String.Empty
        If assemblyDefinition Is Nothing OrElse
       keyManager Is Nothing OrElse
       group Is Nothing OrElse
       group.BodyOccurrence Is Nothing OrElse
       group.PreparedSketch Is Nothing OrElse
       group.PreparedHoleCenters Is Nothing OrElse
       group.PreparedHoleCenters.Count = 0 OrElse
       group.TerminationFaceReferenceKey Is Nothing OrElse
       group.TerminationFaceReferenceKey.Length = 0 Then
            errorMessage =
            "준비된 Sketch 또는 다음 종료 면 정보가 올바르지 않습니다."
            Return Nothing
        End If
        Dim holeFeatures As HoleFeatures =
        assemblyDefinition.Features.HoleFeatures
        Dim placementDefinition As SketchHolePlacementDefinition =
        Nothing
        Try
            placementDefinition =
            holeFeatures.CreateSketchPlacementDefinition(
                group.PreparedHoleCenters)
        Catch ex As Exception
            errorMessage =
            "SketchHolePlacementDefinition 생성 실패: " &
            ex.Message
            Return Nothing
        End Try
        If placementDefinition Is Nothing Then
            errorMessage =
            "SketchHolePlacementDefinition을 생성하지 못했습니다."
            Return Nothing
        End If
        Dim terminationFaceObject As Object =
        ResolveFaceFromReferenceKey(
            keyManager,
            group.TerminationFaceReferenceKey,
            group.TerminationFaceKeyContext)
        If terminationFaceObject Is Nothing Then
            Dim recoveryError As String = String.Empty
            If Not TryRecoverTerminationFaceForGroup(
                inventorApp,
                keyManager,
                group,
                terminationFaceObject,
                recoveryError) Then
                errorMessage =
                    "저장된 ReferenceKey로 종료 면을 찾지 못했고 재검색도 실패했습니다." &
                    vbCrLf &
                    recoveryError
                Return Nothing
            End If
        End If
        Dim holeDiameterCm As Double =
            group.HoleDiameterMm / 10.0
        Dim holeFeature As HoleFeature = Nothing
        Try
            holeFeature =
                holeFeatures.AddDrilledByToFaceExtent(
                    placementDefinition,
                    holeDiameterCm,
                    terminationFaceObject,
                    True)
            If holeFeature Is Nothing Then
                Throw New InvalidOperationException(
                    "Hole Feature가 생성되지 않았습니다.")
            End If
        Catch ex As Exception
            errorMessage =
                "다음 종료 면까지 Hole 생성 실패" &
                vbCrLf &
                "타공 그룹: " & GetHoleGroupDisplayName(group) &
                vbCrLf &
                "대상 BODY: " & group.BodyOccurrenceKey &
                vbCrLf &
                "Hole 지름: " &
                group.HoleDiameterMm.ToString("0.###") & " mm" &
                vbCrLf &
                "종료 면 거리: " &
                (group.TerminationRayDistanceCm * 10.0).
                    ToString("0.###") & " mm" &
                vbCrLf &
                ex.Message
            Return Nothing
        End Try
        If EnsureOnlyTargetHoleParticipants(
        holeFeature,
        group.TargetOccurrences) Then
            AddPerforationDiagnostic(
                "[HOLE CREATED] Ø" &
                group.HoleDiameterMm.ToString(
                    "0.###",
                    Globalization.CultureInfo.InvariantCulture) &
                " / Target BODY=" &
                group.BodyOccurrenceKey &
                " / Participant=" &
                group.TargetOccurrences.Count.ToString() &
                " / 중심=" &
                group.PreparedHoleCenters.Count.ToString())
            Return holeFeature
        End If
        AddPerforationDiagnostic(
            "[HOLE FAILED] Participant 확정 실패 / " &
            group.BodyOccurrenceKey)
        errorMessage =
        "Hole은 생성됐지만 대상 BODY Participant를 확정하지 못했습니다."
        Dim participantCleanupError As String =
        String.Empty
        If Not TryDeleteFailedHoleAndSketch(
        holeFeature,
        group.PreparedSketch,
        participantCleanupError) Then
            Throw New InvalidOperationException(
            "Participant 실패 후 Hole Feature를 정리하지 못했습니다." &
            vbCrLf &
            participantCleanupError)
        End If
        group.PreparedSketch = Nothing
        group.PreparedHoleCenters = Nothing
        Return Nothing
    End Function
    Private Function EnsureOnlyTargetHoleParticipants(
        holeFeature As HoleFeature,
        targetOccurrences As List(Of ComponentOccurrence)
    ) As Boolean
        If holeFeature Is Nothing OrElse
           targetOccurrences Is Nothing OrElse
           targetOccurrences.Count = 0 Then
            Return False
        End If
        Dim targetKeys As New HashSet(Of String)(
            StringComparer.OrdinalIgnoreCase)
        Dim validTargets As New List(Of ComponentOccurrence)()
        For Each targetOccurrence As ComponentOccurrence _
            In targetOccurrences
            If targetOccurrence Is Nothing Then
                Continue For
            End If
            Dim targetKey As String =
                GetOccurrencePathKey(targetOccurrence)
            If String.IsNullOrWhiteSpace(targetKey) Then
                Continue For
            End If
            If targetKeys.Add(targetKey) Then
                validTargets.Add(targetOccurrence)
            End If
        Next
        If validTargets.Count = 0 Then
            Return False
        End If
        For Each targetOccurrence As ComponentOccurrence _
            In validTargets
            Dim targetKey As String =
                GetOccurrencePathKey(targetOccurrence)
            If Not HoleFeatureContainsParticipant(
                holeFeature,
                targetKey) Then
                Try
                    holeFeature.AddParticipant(targetOccurrence)
                Catch
                End Try
            End If
        Next
        Dim participantsToRemove As New List(Of ComponentOccurrence)()
        Try
            For Each participant As ComponentOccurrence _
                In holeFeature.Participants
                Dim participantKey As String =
                    GetOccurrencePathKey(participant)
                If Not targetKeys.Contains(participantKey) Then
                    participantsToRemove.Add(participant)
                End If
            Next
        Catch
            Return False
        End Try
        For Each participant As ComponentOccurrence _
            In participantsToRemove
            Try
                holeFeature.RemoveParticipant(participant)
            Catch
            End Try
        Next
        Dim finalParticipantKeys As New HashSet(Of String)(
            StringComparer.OrdinalIgnoreCase)
        Try
            For Each participant As ComponentOccurrence _
                In holeFeature.Participants
                finalParticipantKeys.Add(
                    GetOccurrencePathKey(participant))
            Next
        Catch
            Return False
        End Try
        Return finalParticipantKeys.SetEquals(targetKeys)
    End Function
    Private Function HoleFeatureContainsParticipant(
        holeFeature As HoleFeature,
        targetOccurrenceKey As String
    ) As Boolean
        If holeFeature Is Nothing OrElse
           String.IsNullOrWhiteSpace(targetOccurrenceKey) Then
            Return False
        End If
        Try
            For Each participant As ComponentOccurrence _
                In holeFeature.Participants
                If String.Equals(
                    GetOccurrencePathKey(participant),
                    targetOccurrenceKey,
                    StringComparison.OrdinalIgnoreCase) Then
                    Return True
                End If
            Next
        Catch
            Return False
        End Try
        Return False
    End Function
    Private Function TryDeleteFailedHoleAndSketch(
        holeFeature As HoleFeature,
        sketch As PlanarSketch,
        ByRef errorMessage As String
    ) As Boolean
        errorMessage = String.Empty
        Dim holeFeatureWasCreated As Boolean =
            holeFeature IsNot Nothing
        If holeFeatureWasCreated Then
            Try
                holeFeature.Delete()
            Catch ex As Exception
                errorMessage =
                    "실패한 Hole Feature 삭제 실패: " &
                    ex.Message
                Return False
            End Try
        End If
        If sketch IsNot Nothing Then
            Try
                sketch.Delete()
            Catch ex As Exception
                If Not holeFeatureWasCreated Then
                    errorMessage =
                        "실패한 Sketch 삭제 실패: " &
                        ex.Message
                    Return False
                End If
            End Try
        End If
        Return True
    End Function
    Private Function GetOccurrenceReferenceKeyString(
    keyManager As ReferenceKeyManager,
    occurrence As ComponentOccurrence
) As String
        If keyManager Is Nothing OrElse
       occurrence Is Nothing Then
            Return String.Empty
        End If
        Dim referenceKey() As Byte =
        New Byte() {}
        Try
            occurrence.GetReferenceKey(
            referenceKey,
            0)
        Catch
            Return String.Empty
        End Try
        Return GetReferenceKeyStringFromBytes(
        keyManager,
        referenceKey)
    End Function
    Private Function GetReferenceKeyStringFromBytes(
    keyManager As ReferenceKeyManager,
    referenceKey As Byte()
) As String
        If keyManager Is Nothing OrElse
       referenceKey Is Nothing OrElse
       referenceKey.Length = 0 Then
            Return String.Empty
        End If
        Try
            Return keyManager.KeyToString(
            referenceKey)
        Catch
            Return String.Empty
        End Try
    End Function
    Private Function GetKeyContextDataString(
    keyManager As ReferenceKeyManager,
    keyContext As Long
) As String
        If keyManager Is Nothing OrElse
       keyContext = 0 Then
            Return String.Empty
        End If
        Dim contextData() As Byte =
        New Byte() {}
        Try
            keyManager.SaveContextToArray(
            keyContext,
            contextData)
        Catch
            Return String.Empty
        End Try
        If contextData Is Nothing OrElse
       contextData.Length = 0 Then
            Return String.Empty
        End If
        Try
            Return Convert.ToBase64String(
            contextData)
        Catch
            Return String.Empty
        End Try
    End Function
    Private Function GetDocumentInternalNameSafe(
    document As Inventor.Document
) As String
        If document Is Nothing Then
            Return String.Empty
        End If
        Try
            Return If(
            document.InternalName,
            String.Empty)
        Catch
            Return String.Empty
        End Try
    End Function
    Private Function GetOrCreatePersistentAttributeSet(
    attributeSets As AttributeSets,
    attributeSetName As String
) As AttributeSet
        If attributeSets Is Nothing OrElse
       String.IsNullOrWhiteSpace(
           attributeSetName) Then
            Return Nothing
        End If
        Try
            Dim existingSet As AttributeSet =
            attributeSets.Item(
                attributeSetName)
            If existingSet IsNot Nothing Then
                Return existingSet
            End If
        Catch
        End Try
        Try
            Return attributeSets.Add(
            attributeSetName,
            False)
        Catch
            Return Nothing
        End Try
    End Function
    Private Function WriteStringAttribute(
    attributeSet As AttributeSet,
    attributeName As String,
    attributeValue As String
) As Boolean
        If attributeSet Is Nothing OrElse
       String.IsNullOrWhiteSpace(
           attributeName) Then
            Return False
        End If
        Dim safeValue As String =
        If(
            attributeValue,
            String.Empty)
        Try
            Dim existingAttribute As Inventor.Attribute =
            attributeSet.Item(
                attributeName)
            existingAttribute.Value =
            safeValue
            Return True
        Catch
        End Try
        Try
            attributeSet.Add(
            attributeName,
            ValueTypeEnum.kStringType,
            safeValue)
            Return True
        Catch
            Return False
        End Try
    End Function
    Private Function ReadStringAttribute(
    attributeSets As AttributeSets,
    attributeSetName As String,
    attributeName As String
) As String
        If attributeSets Is Nothing OrElse
       String.IsNullOrWhiteSpace(
           attributeSetName) OrElse
       String.IsNullOrWhiteSpace(
           attributeName) Then
            Return String.Empty
        End If
        Try
            Dim attributeSet As AttributeSet =
            attributeSets.Item(
                attributeSetName)
            Dim targetAttribute As Inventor.Attribute =
            attributeSet.Item(
                attributeName)
            Return Convert.ToString(
            targetAttribute.Value,
            Globalization.CultureInfo.InvariantCulture)
        Catch
            Return String.Empty
        End Try
    End Function
    Private Function TryParseInvariantDouble(
    value As String,
    ByRef result As Double
) As Boolean
        result = 0.0
        If String.IsNullOrWhiteSpace(
        value) Then
            Return False
        End If
        If Double.TryParse(
        value,
        Globalization.NumberStyles.Float,
        Globalization.CultureInfo.InvariantCulture,
        result) Then
            Return True
        End If
        Return Double.TryParse(
        value,
        Globalization.NumberStyles.Float,
        Globalization.CultureInfo.CurrentCulture,
        result)
    End Function
    Private Function ResolveOccurrenceObjectFromReferenceKeyString(
    keyManager As ReferenceKeyManager,
    referenceKeyString As String
) As Object
        If keyManager Is Nothing OrElse
       String.IsNullOrWhiteSpace(
           referenceKeyString) Then
            Return Nothing
        End If
        Dim referenceKey() As Byte =
        New Byte() {}
        Try
            keyManager.StringToKey(
            referenceKeyString,
            referenceKey)
        Catch
            Return Nothing
        End Try
        If referenceKey Is Nothing OrElse
       referenceKey.Length = 0 Then
            Return Nothing
        End If
        Try
            Dim matchType As Object =
            Nothing
            Dim boundObject As Object =
            keyManager.BindKeyToObject(
                referenceKey,
                0,
                matchType)
            Return ExtractOccurrenceObjectFromBoundObject(
            boundObject)
        Catch
            Return Nothing
        End Try
    End Function
    Private Function ExtractOccurrenceObjectFromBoundObject(
    boundObject As Object
) As Object
        If boundObject Is Nothing Then
            Return Nothing
        End If
        If TypeOf boundObject Is ComponentOccurrence OrElse
       TypeOf boundObject Is ComponentOccurrenceProxy Then
            Return boundObject
        End If
        Try
            If TypeOf boundObject Is ObjectCollection Then
                Dim matches As ObjectCollection =
                DirectCast(
                    boundObject,
                    ObjectCollection)
                For index As Integer = 1 _
                To matches.Count
                    Dim candidate As Object =
                    matches.Item(
                        index)
                    If TypeOf candidate Is ComponentOccurrence OrElse
                   TypeOf candidate Is ComponentOccurrenceProxy Then
                        Return candidate
                    End If
                Next
            End If
        Catch
            Return Nothing
        End Try
        Return Nothing
    End Function
    Private Function AreSameInventorObjects(
    leftObject As Object,
    rightObject As Object
) As Boolean
        If leftObject Is Nothing OrElse
       rightObject Is Nothing Then
            Return False
        End If
        If Object.ReferenceEquals(
        leftObject,
        rightObject) Then
            Return True
        End If
        Dim leftPointer As IntPtr =
        IntPtr.Zero
        Dim rightPointer As IntPtr =
        IntPtr.Zero
        Try
            leftPointer =
            Marshal.GetIUnknownForObject(
                leftObject)
            rightPointer =
            Marshal.GetIUnknownForObject(
                rightObject)
            Return leftPointer =
               rightPointer
        Catch
            Return False
        Finally
            If leftPointer <>
           IntPtr.Zero Then
                Try
                    Marshal.Release(
                    leftPointer)
                Catch
                End Try
            End If
            If rightPointer <>
           IntPtr.Zero Then
                Try
                    Marshal.Release(
                    rightPointer)
                Catch
                End Try
            End If
        End Try
    End Function
    Private Function NormalizeSourceFileNameForIdentity(
    fileName As String
) As String
        If String.IsNullOrWhiteSpace(
        fileName) Then
            Return String.Empty
        End If
        Try
            Return IO.Path.GetFileName(
                   fileName.Trim()).
               ToUpperInvariant()
        Catch
            Return fileName.
                   Trim().
                   ToUpperInvariant()
        End Try
    End Function
    Private Function AreSourceFileNamesCompatible(
    storedFileName As String,
    currentFileName As String
) As Boolean
        Dim normalizedStoredFileName As String =
        NormalizeSourceFileNameForIdentity(
            storedFileName)
        Dim normalizedCurrentFileName As String =
        NormalizeSourceFileNameForIdentity(
            currentFileName)
        If String.IsNullOrWhiteSpace(
        normalizedStoredFileName) OrElse
       String.IsNullOrWhiteSpace(
        normalizedCurrentFileName) Then
            Return True
        End If
        Return String.Equals(
        normalizedStoredFileName,
        normalizedCurrentFileName,
        StringComparison.OrdinalIgnoreCase)
    End Function
    Private Function IsSameManagedSourceOccurrence(
    storedSourceObject As Object,
    managedPoint As ManagedHolePointInfo,
    centerLink As HoleCenterLinkInfo
) As Boolean
        If managedPoint Is Nothing OrElse
       centerLink Is Nothing Then
            Return False
        End If
        If storedSourceObject IsNot Nothing AndAlso
       centerLink.SourceOccurrence IsNot Nothing AndAlso
       AreSameInventorObjects(
           storedSourceObject,
           centerLink.SourceOccurrence) Then
            Return True
        End If
        If Not String.IsNullOrWhiteSpace(
        managedPoint.SourceOccurrencePath) AndAlso
       Not String.IsNullOrWhiteSpace(
        centerLink.SourceOccurrencePath) AndAlso
       String.Equals(
           managedPoint.SourceOccurrencePath,
           centerLink.SourceOccurrencePath,
           StringComparison.OrdinalIgnoreCase) AndAlso
       AreSourceFileNamesCompatible(
           managedPoint.SourceFileName,
           centerLink.SourceFileName) Then
            Return True
        End If
        Dim reboundOccurrence As ComponentOccurrence =
        Nothing
        Try
            reboundOccurrence =
            TryCast(
                storedSourceObject,
                ComponentOccurrence)
        Catch
            reboundOccurrence = Nothing
        End Try
        If reboundOccurrence Is Nothing Then
            Return False
        End If
        Dim reboundPath As String =
        GetOccurrencePathKey(
            reboundOccurrence)
        If String.IsNullOrWhiteSpace(
        reboundPath) OrElse
       String.IsNullOrWhiteSpace(
        centerLink.SourceOccurrencePath) Then
            Return False
        End If
        Return String.Equals(
               reboundPath,
               centerLink.SourceOccurrencePath,
               StringComparison.OrdinalIgnoreCase) AndAlso
           AreSourceFileNamesCompatible(
               managedPoint.SourceFileName,
               centerLink.SourceFileName)
    End Function
    Private Function StoredFaceMatchesCurrentFace(
    keyManager As ReferenceKeyManager,
    storedReferenceKeyString As String,
    storedContextDataString As String,
    currentReferenceKey As Byte(),
    currentKeyContext As Long
) As Boolean
        If keyManager Is Nothing OrElse
       String.IsNullOrWhiteSpace(
           storedReferenceKeyString) OrElse
       String.IsNullOrWhiteSpace(
           storedContextDataString) OrElse
       currentReferenceKey Is Nothing OrElse
       currentReferenceKey.Length = 0 OrElse
       currentKeyContext = 0 Then
            Return False
        End If
        Dim loadedStoredContext As Long =
        0
        Try
            Dim storedContextData() As Byte =
            Convert.FromBase64String(
                storedContextDataString)
            If storedContextData Is Nothing OrElse
           storedContextData.Length = 0 Then
                Return False
            End If
            loadedStoredContext =
            keyManager.LoadContextFromArray(
                storedContextData)
            If loadedStoredContext = 0 Then
                Return False
            End If
            Dim storedReferenceKey() As Byte =
            New Byte() {}
            keyManager.StringToKey(
            storedReferenceKeyString,
            storedReferenceKey)
            If storedReferenceKey Is Nothing OrElse
           storedReferenceKey.Length = 0 Then
                Return False
            End If
            Dim storedMatchType As Object =
            Nothing
            Dim currentMatchType As Object =
            Nothing
            Dim storedBoundObject As Object =
            keyManager.BindKeyToObject(
                storedReferenceKey,
                loadedStoredContext,
                storedMatchType)
            Dim currentReferenceKeyCopy() As Byte =
            DirectCast(
                currentReferenceKey.Clone(),
                Byte())
            Dim currentBoundObject As Object =
            keyManager.BindKeyToObject(
                currentReferenceKeyCopy,
                currentKeyContext,
                currentMatchType)
            Dim storedFaces As New List(Of Object)()
            Dim currentFaces As New List(Of Object)()
            AddFaceObjectsFromBoundObject(
            storedBoundObject,
            storedFaces)
            AddFaceObjectsFromBoundObject(
            currentBoundObject,
            currentFaces)
            For Each storedFace As Object _
            In storedFaces
                For Each currentFace As Object _
                In currentFaces
                    If AreSameInventorObjects(
                    storedFace,
                    currentFace) Then
                        Return True
                    End If
                Next
            Next
        Catch
            Return False
        Finally
            If loadedStoredContext <> 0 Then
                Try
                    keyManager.ReleaseKeyContext(
                    loadedStoredContext)
                Catch
                End Try
            End If
        End Try
        Return False
    End Function
    Private Sub AddFaceObjectsFromBoundObject(
    boundObject As Object,
    targetFaces As List(Of Object)
)
        If boundObject Is Nothing OrElse
       targetFaces Is Nothing Then
            Return
        End If
        If IsFaceObject(
        boundObject) Then
            targetFaces.Add(
            boundObject)
            Return
        End If
        Try
            If TypeOf boundObject Is ObjectCollection Then
                Dim matches As ObjectCollection =
                DirectCast(
                    boundObject,
                    ObjectCollection)
                For index As Integer = 1 _
                To matches.Count
                    Dim candidate As Object =
                    matches.Item(
                        index)
                    If IsFaceObject(
                    candidate) Then
                        targetFaces.Add(
                        candidate)
                    End If
                Next
            End If
        Catch
        End Try
    End Sub
    Private Function WriteManagedHoleMetadata(
    keyManager As ReferenceKeyManager,
    holeFeature As HoleFeature,
    group As HoleGroupInfo,
    featureName As String,
    ByRef errorMessage As String
) As Boolean
        errorMessage = String.Empty
        If keyManager Is Nothing OrElse
       holeFeature Is Nothing OrElse
       group Is Nothing OrElse
       group.PreparedCenterLinks Is Nothing OrElse
       group.PreparedSketchPoints Is Nothing Then
            errorMessage =
            "ReferenceKeyManager, HoleFeature 또는 SketchPoint 정보가 없습니다."
            Return False
        End If
        If group.PreparedCenterLinks.Count <>
       group.PreparedSketchPoints.Count Then
            errorMessage =
            "SketchPoint와 연결정보 개수가 일치하지 않습니다."
            Return False
        End If
        If group.PreparedCenterLinks.Count = 0 Then
            errorMessage =
            "기록할 SketchPoint 연결정보가 없습니다."
            Return False
        End If
        If String.IsNullOrWhiteSpace(
        group.PersistentGroupId) Then
            group.PersistentGroupId =
            Guid.NewGuid().ToString("D")
        End If
        Dim startFaceReferenceKeyString As String =
        GetReferenceKeyStringFromBytes(
            keyManager,
            group.FaceReferenceKey)
        Dim terminationFaceReferenceKeyString As String =
        GetReferenceKeyStringFromBytes(
            keyManager,
            group.TerminationFaceReferenceKey)
        Dim startFaceContextDataString As String =
        GetKeyContextDataString(
            keyManager,
            group.FaceKeyContext)
        Dim terminationFaceContextDataString As String =
        GetKeyContextDataString(
            keyManager,
            group.TerminationFaceKeyContext)
        If String.IsNullOrWhiteSpace(
        startFaceReferenceKeyString) OrElse
       String.IsNullOrWhiteSpace(
        terminationFaceReferenceKeyString) OrElse
       String.IsNullOrWhiteSpace(
        startFaceContextDataString) OrElse
       String.IsNullOrWhiteSpace(
        terminationFaceContextDataString) Then
            errorMessage =
            "시작 또는 종료 Face의 ReferenceKey/Context를 저장하지 못했습니다."
            Return False
        End If
        Dim diameterText As String =
        group.HoleDiameterMm.ToString(
            "0.###",
            Globalization.CultureInfo.InvariantCulture)
        Dim featureAttributeSet As AttributeSet =
        GetOrCreatePersistentAttributeSet(
            holeFeature.AttributeSets,
            PERFORATION_FEATURE_ATTRIBUTE_SET)
        If featureAttributeSet Is Nothing Then
            errorMessage =
            "HoleFeature AttributeSet을 생성하지 못했습니다."
            Return False
        End If
        If Not WriteStringAttribute(
        featureAttributeSet,
        ATTR_MANAGED_BY,
        PERFORATION_MANAGED_BY_VALUE) OrElse
       Not WriteStringAttribute(
        featureAttributeSet,
        ATTR_SCHEMA_VERSION,
        PERFORATION_SCHEMA_VERSION) OrElse
       Not WriteStringAttribute(
        featureAttributeSet,
        ATTR_GROUP_ID,
        group.PersistentGroupId) OrElse
       Not WriteStringAttribute(
        featureAttributeSet,
        ATTR_FEATURE_NAME,
        featureName) OrElse
       Not WriteStringAttribute(
        featureAttributeSet,
        ATTR_HOLE_DIAMETER_MM,
        diameterText) OrElse
       Not WriteStringAttribute(
        featureAttributeSet,
        ATTR_START_FACE_KEY,
        group.FaceKey) OrElse
       Not WriteStringAttribute(
        featureAttributeSet,
        ATTR_TERMINATION_FACE_KEY,
        group.TerminationFaceKey) OrElse
       Not WriteStringAttribute(
        featureAttributeSet,
        ATTR_START_FACE_REFERENCE_KEY,
        startFaceReferenceKeyString) OrElse
       Not WriteStringAttribute(
        featureAttributeSet,
        ATTR_START_FACE_CONTEXT_DATA,
        startFaceContextDataString) OrElse
       Not WriteStringAttribute(
        featureAttributeSet,
        ATTR_TERMINATION_FACE_REFERENCE_KEY,
        terminationFaceReferenceKeyString) OrElse
       Not WriteStringAttribute(
        featureAttributeSet,
        ATTR_TERMINATION_FACE_CONTEXT_DATA,
        terminationFaceContextDataString) Then
            errorMessage =
            "HoleFeature Attribute 기록에 실패했습니다."
            Return False
        End If
        For index As Integer = 0 _
        To group.PreparedSketchPoints.Count - 1
            Dim sketchPoint As SketchPoint =
            group.PreparedSketchPoints(index)
            Dim centerLink As HoleCenterLinkInfo =
            group.PreparedCenterLinks(index)
            If sketchPoint Is Nothing OrElse
           centerLink Is Nothing Then
                errorMessage =
                "SketchPoint 또는 CenterLink가 없습니다."
                Return False
            End If
            If String.IsNullOrWhiteSpace(
            centerLink.SourceOccurrenceReferenceKey) Then
                errorMessage =
                "Source Occurrence ReferenceKey가 없습니다: " &
                centerLink.SourceOccurrencePath
                Return False
            End If
            If String.IsNullOrWhiteSpace(
            centerLink.SourceAssemblyInternalName) Then
                errorMessage =
                "Source Assembly InternalName이 없습니다: " &
                centerLink.SourceOccurrencePath
                Return False
            End If
            Dim pointAttributeSet As AttributeSet =
            GetOrCreatePersistentAttributeSet(
                sketchPoint.AttributeSets,
                PERFORATION_POINT_ATTRIBUTE_SET)
            If pointAttributeSet Is Nothing Then
                errorMessage =
                "SketchPoint AttributeSet을 생성하지 못했습니다."
                Return False
            End If
            If String.IsNullOrWhiteSpace(
            centerLink.LinkId) Then
                centerLink.LinkId =
                Guid.NewGuid().ToString("D")
            End If
            If Not WriteStringAttribute(
            pointAttributeSet,
            ATTR_MANAGED_BY,
            PERFORATION_MANAGED_BY_VALUE) OrElse
           Not WriteStringAttribute(
            pointAttributeSet,
            ATTR_SCHEMA_VERSION,
            PERFORATION_SCHEMA_VERSION) OrElse
           Not WriteStringAttribute(
            pointAttributeSet,
            ATTR_LINK_ID,
            centerLink.LinkId) OrElse
           Not WriteStringAttribute(
            pointAttributeSet,
            ATTR_GROUP_ID,
            group.PersistentGroupId) OrElse
           Not WriteStringAttribute(
            pointAttributeSet,
            ATTR_SOURCE_REFERENCE_KEY,
            centerLink.SourceOccurrenceReferenceKey) OrElse
           Not WriteStringAttribute(
            pointAttributeSet,
            ATTR_SOURCE_OCCURRENCE_PATH,
            centerLink.SourceOccurrencePath) OrElse
           Not WriteStringAttribute(
            pointAttributeSet,
            ATTR_SOURCE_FILE_NAME,
            centerLink.SourceFileName) OrElse
           Not WriteStringAttribute(
            pointAttributeSet,
            ATTR_SOURCE_PART_NAME,
            centerLink.SourcePartName) OrElse
           Not WriteStringAttribute(
            pointAttributeSet,
            ATTR_SOURCE_ASSEMBLY_INTERNAL_NAME,
            centerLink.SourceAssemblyInternalName) OrElse
           Not WriteStringAttribute(
            pointAttributeSet,
            ATTR_HOLE_DIAMETER_MM,
            diameterText) OrElse
           Not WriteStringAttribute(
            pointAttributeSet,
            ATTR_START_FACE_KEY,
            group.FaceKey) OrElse
           Not WriteStringAttribute(
            pointAttributeSet,
            ATTR_TERMINATION_FACE_KEY,
            group.TerminationFaceKey) OrElse
           Not WriteStringAttribute(
            pointAttributeSet,
            ATTR_START_FACE_REFERENCE_KEY,
            startFaceReferenceKeyString) OrElse
           Not WriteStringAttribute(
            pointAttributeSet,
            ATTR_START_FACE_CONTEXT_DATA,
            startFaceContextDataString) OrElse
           Not WriteStringAttribute(
            pointAttributeSet,
            ATTR_TERMINATION_FACE_REFERENCE_KEY,
            terminationFaceReferenceKeyString) OrElse
           Not WriteStringAttribute(
            pointAttributeSet,
            ATTR_TERMINATION_FACE_CONTEXT_DATA,
            terminationFaceContextDataString) Then
                errorMessage =
                "SketchPoint 연결 Attribute 기록에 실패했습니다."
                Return False
            End If
        Next
        Return True
    End Function
    Private Function BuildManagedHoleFeatureIndex(
    assemblyDefinition As AssemblyComponentDefinition
) As Dictionary(Of String, HoleFeature)
        Dim result As New Dictionary(
        Of String,
        HoleFeature)(
            StringComparer.OrdinalIgnoreCase)
        If assemblyDefinition Is Nothing Then
            Return result
        End If
        Try
            For Each holeFeature As HoleFeature _
            In assemblyDefinition.Features.HoleFeatures
                If Not IsManagedPerforationHoleFeature(
                holeFeature) Then
                    Continue For
                End If
                Dim groupId As String =
                ReadStringAttribute(
                    holeFeature.AttributeSets,
                    PERFORATION_FEATURE_ATTRIBUTE_SET,
                    ATTR_GROUP_ID)
                If String.IsNullOrWhiteSpace(
                groupId) Then
                    Continue For
                End If
                If Not result.ContainsKey(
                groupId) Then
                    result.Add(
                    groupId,
                    holeFeature)
                End If
            Next
        Catch
        End Try
        Return result
    End Function
    Private Function GetHoleFeatureNameSafe(
    holeFeature As HoleFeature
) As String
        If holeFeature Is Nothing Then
            Return "(Feature 미확인)"
        End If
        Try
            Return If(
            holeFeature.Name,
            "(Feature 미확인)")
        Catch
            Return "(Feature 미확인)"
        End Try
    End Function
    Private Function BuildManagedHolePointIndex(
    assemblyDocument As AssemblyDocument
) As List(Of ManagedHolePointInfo)
        Dim result As New List(Of ManagedHolePointInfo)()
        If assemblyDocument Is Nothing Then
            Return result
        End If
        Dim assemblyDefinition As AssemblyComponentDefinition =
        assemblyDocument.ComponentDefinition
        If assemblyDefinition Is Nothing Then
            Return result
        End If
        Dim featureIndex _
        As Dictionary(Of String, HoleFeature) =
            BuildManagedHoleFeatureIndex(
                assemblyDefinition)
        Try
            For Each sketch As PlanarSketch _
            In assemblyDefinition.Sketches
                If sketch Is Nothing Then
                    Continue For
                End If
                For Each sketchPoint As SketchPoint _
                In sketch.SketchPoints
                    If sketchPoint Is Nothing Then
                        Continue For
                    End If
                    Dim managedBy As String =
                    ReadStringAttribute(
                        sketchPoint.AttributeSets,
                        PERFORATION_POINT_ATTRIBUTE_SET,
                        ATTR_MANAGED_BY)
                    If Not String.Equals(
                    managedBy,
                    PERFORATION_MANAGED_BY_VALUE,
                    StringComparison.OrdinalIgnoreCase) Then
                        Continue For
                    End If
                    Dim groupId As String =
                    ReadStringAttribute(
                        sketchPoint.AttributeSets,
                        PERFORATION_POINT_ATTRIBUTE_SET,
                        ATTR_GROUP_ID)
                    Dim ownerHoleFeature As HoleFeature =
                    Nothing
                    If Not String.IsNullOrWhiteSpace(
                    groupId) Then
                        featureIndex.TryGetValue(
                        groupId,
                        ownerHoleFeature)
                    End If
                    Dim diameterMm As Double =
                    0.0
                    TryParseInvariantDouble(
                    ReadStringAttribute(
                        sketchPoint.AttributeSets,
                        PERFORATION_POINT_ATTRIBUTE_SET,
                        ATTR_HOLE_DIAMETER_MM),
                    diameterMm)
                    result.Add(
                    New ManagedHolePointInfo() With {
                        .HoleFeature =
                            ownerHoleFeature,
                        .FeatureName =
                            GetHoleFeatureNameSafe(
                                ownerHoleFeature),
                        .Sketch =
                            sketch,
                        .SketchPoint =
                            sketchPoint,
                        .SchemaVersion =
                            ReadStringAttribute(
                                sketchPoint.AttributeSets,
                                PERFORATION_POINT_ATTRIBUTE_SET,
                                ATTR_SCHEMA_VERSION),
                        .LinkId =
                            ReadStringAttribute(
                                sketchPoint.AttributeSets,
                                PERFORATION_POINT_ATTRIBUTE_SET,
                                ATTR_LINK_ID),
                        .GroupId =
                            groupId,
                        .SourceOccurrenceReferenceKey =
                            ReadStringAttribute(
                                sketchPoint.AttributeSets,
                                PERFORATION_POINT_ATTRIBUTE_SET,
                                ATTR_SOURCE_REFERENCE_KEY),
                        .SourceOccurrencePath =
                            ReadStringAttribute(
                                sketchPoint.AttributeSets,
                                PERFORATION_POINT_ATTRIBUTE_SET,
                                ATTR_SOURCE_OCCURRENCE_PATH),
                        .SourceFileName =
                            ReadStringAttribute(
                                sketchPoint.AttributeSets,
                                PERFORATION_POINT_ATTRIBUTE_SET,
                                ATTR_SOURCE_FILE_NAME),
                        .SourcePartName =
                            ReadStringAttribute(
                                sketchPoint.AttributeSets,
                                PERFORATION_POINT_ATTRIBUTE_SET,
                                ATTR_SOURCE_PART_NAME),
                        .SourceAssemblyInternalName =
                            ReadStringAttribute(
                                sketchPoint.AttributeSets,
                                PERFORATION_POINT_ATTRIBUTE_SET,
                                ATTR_SOURCE_ASSEMBLY_INTERNAL_NAME),
                        .HoleDiameterMm =
                            diameterMm,
                        .StartFaceKey =
                            ReadStringAttribute(
                                sketchPoint.AttributeSets,
                                PERFORATION_POINT_ATTRIBUTE_SET,
                                ATTR_START_FACE_KEY),
                        .TerminationFaceKey =
                            ReadStringAttribute(
                                sketchPoint.AttributeSets,
                                PERFORATION_POINT_ATTRIBUTE_SET,
                                ATTR_TERMINATION_FACE_KEY),
                        .StartFaceReferenceKey =
                            ReadStringAttribute(
                                sketchPoint.AttributeSets,
                                PERFORATION_POINT_ATTRIBUTE_SET,
                                ATTR_START_FACE_REFERENCE_KEY),
                        .StartFaceContextData =
                            ReadStringAttribute(
                                sketchPoint.AttributeSets,
                                PERFORATION_POINT_ATTRIBUTE_SET,
                                ATTR_START_FACE_CONTEXT_DATA),
                        .TerminationFaceReferenceKey =
                            ReadStringAttribute(
                                sketchPoint.AttributeSets,
                                PERFORATION_POINT_ATTRIBUTE_SET,
                                ATTR_TERMINATION_FACE_REFERENCE_KEY),
                        .TerminationFaceContextData =
                            ReadStringAttribute(
                                sketchPoint.AttributeSets,
                                PERFORATION_POINT_ATTRIBUTE_SET,
                                ATTR_TERMINATION_FACE_CONTEXT_DATA)
                    })
                Next
            Next
        Catch
        End Try
        Return result
    End Function
    Private Function GetManagedPointUsageKey(
    managedPoint As ManagedHolePointInfo
) As String
        If managedPoint Is Nothing Then
            Return String.Empty
        End If
        If Not String.IsNullOrWhiteSpace(
        managedPoint.LinkId) Then
            Return "LINK|" &
               managedPoint.LinkId
        End If
        Dim sketchName As String =
        String.Empty
        Try
            sketchName =
            managedPoint.Sketch.Name
        Catch
            sketchName =
            String.Empty
        End Try
        Dim pointHash As String =
        String.Empty
        Try
            pointHash =
            managedPoint.SketchPoint.GetHashCode().ToString(
                Globalization.CultureInfo.InvariantCulture)
        Catch
            pointHash =
            Guid.NewGuid().ToString("D")
        End Try
        Return "RUNTIME|" &
           managedPoint.GroupId &
           "|" &
           sketchName &
           "|" &
           pointHash
    End Function
    Private Function IsManagedPointFromCurrentAssembly(
    managedPoint As ManagedHolePointInfo,
    currentAssemblyInternalName As String
) As Boolean
        If managedPoint Is Nothing OrElse
       String.IsNullOrWhiteSpace(
           currentAssemblyInternalName) Then
            Return False
        End If
        Return String.Equals(
        managedPoint.SourceAssemblyInternalName,
        currentAssemblyInternalName,
        StringComparison.OrdinalIgnoreCase)
    End Function
    Private Function TryFindBestManagedHolePoint(
    sourceOccurrenceKeyManager As ReferenceKeyManager,
    bodyKeyManager As ReferenceKeyManager,
    currentAssemblyInternalName As String,
    managedPoints As List(Of ManagedHolePointInfo),
    usedManagedPointKeys As HashSet(Of String),
    group As HoleGroupInfo,
    centerLink As HoleCenterLinkInfo,
    ByRef matchedPoint As ManagedHolePointInfo,
    ByRef sourceLinkedPoint As ManagedHolePointInfo,
    ByRef incompatibilityReason As String
) As Boolean
        matchedPoint = Nothing
        sourceLinkedPoint = Nothing
        incompatibilityReason = String.Empty
        If sourceOccurrenceKeyManager Is Nothing OrElse
       bodyKeyManager Is Nothing OrElse
       managedPoints Is Nothing OrElse
       usedManagedPointKeys Is Nothing OrElse
       group Is Nothing OrElse
       centerLink Is Nothing OrElse
       centerLink.SourceOccurrence Is Nothing OrElse
       centerLink.ModelPoint Is Nothing Then
            Return False
        End If
        Dim nearestDistanceCm As Double =
        Double.MaxValue
        For Each candidate As ManagedHolePointInfo _
        In managedPoints
            If candidate Is Nothing Then
                Continue For
            End If
            If Not IsManagedPointFromCurrentAssembly(
            candidate,
            currentAssemblyInternalName) Then
                Continue For
            End If
            Dim usageKey As String =
            GetManagedPointUsageKey(
                candidate)
            If Not String.IsNullOrWhiteSpace(
            usageKey) AndAlso
           usedManagedPointKeys.Contains(
               usageKey) Then
                Continue For
            End If
            Dim storedSourceObject As Object =
    ResolveOccurrenceObjectFromReferenceKeyString(
        sourceOccurrenceKeyManager,
        candidate.SourceOccurrenceReferenceKey)
            If Not IsSameManagedSourceOccurrence(
    storedSourceObject,
    candidate,
    centerLink) Then
                Continue For
            End If
            If sourceLinkedPoint Is Nothing Then
                sourceLinkedPoint =
                candidate
            End If
            If Not String.Equals(
            candidate.SchemaVersion,
            PERFORATION_SCHEMA_VERSION,
            StringComparison.OrdinalIgnoreCase) Then
                incompatibilityReason =
                "구 버전 연결정보여서 Face Context를 복원할 수 없습니다."
                Continue For
            End If
            If Math.Abs(
            candidate.HoleDiameterMm -
            group.HoleDiameterMm) >
           0.0001 Then
                incompatibilityReason =
                "기존 Hole 지름과 현재 HOLE SIZE가 다릅니다."
                Continue For
            End If
            Dim stableTarget2d As Point2d = Nothing
            Dim stableCurrent2d As Point2d = Nothing
            If candidate.HoleFeature IsNot Nothing AndAlso
               candidate.Sketch IsNot Nothing AndAlso
               candidate.SketchPoint IsNot Nothing AndAlso
               HoleFeatureContainsParticipant(
                   candidate.HoleFeature,
                   group.BodyOccurrenceKey) Then
                Try
                    stableTarget2d =
                        candidate.Sketch.ModelToSketchSpace(
                            centerLink.ModelPoint)
                    stableCurrent2d =
                        candidate.SketchPoint.Geometry
                Catch
                    stableTarget2d = Nothing
                    stableCurrent2d = Nothing
                End Try
                If stableTarget2d IsNot Nothing AndAlso
                   stableCurrent2d IsNot Nothing Then
                    Dim stableDistanceCm As Double =
                        GetPoint2dDistance(
                            stableCurrent2d,
                            stableTarget2d)
                    If stableDistanceCm <=
                       DUPLICATE_HOLE_POINT_TOLERANCE_CM Then
                        matchedPoint = candidate
                        AddPerforationDiagnostic(
                            "[SYNC EXISTING STABLE] " &
                            centerLink.SourceOccurrencePath &
                            " / 기존 Feature=" &
                            candidate.FeatureName &
                            " / Sketch XY 오차=" &
                            (stableDistanceCm * 10.0).ToString(
                                "0.###",
                                Globalization.CultureInfo.InvariantCulture) &
                            "mm / 기존 Hole 유지")
                        Return True
                    End If
                End If
            End If
            Dim sameStartFace As Boolean =
            StoredFaceMatchesCurrentFace(
                bodyKeyManager,
                candidate.StartFaceReferenceKey,
                candidate.StartFaceContextData,
                group.FaceReferenceKey,
                group.FaceKeyContext)
            If Not sameStartFace Then
                incompatibilityReason =
                "기존 Hole 시작 면과 현재 시작 면이 다릅니다."
                Continue For
            End If
            Dim sameTerminationFace As Boolean =
            StoredFaceMatchesCurrentFace(
                bodyKeyManager,
                candidate.TerminationFaceReferenceKey,
                candidate.TerminationFaceContextData,
                group.TerminationFaceReferenceKey,
                group.TerminationFaceKeyContext)
            If Not sameTerminationFace Then
                incompatibilityReason =
                "기존 Hole 종료 면과 현재 종료 면이 다릅니다."
                Continue For
            End If
            Dim targetPoint2d As Point2d =
            Nothing
            Dim currentPoint2d As Point2d =
            Nothing
            Try
                targetPoint2d =
                candidate.Sketch.ModelToSketchSpace(
                    centerLink.ModelPoint)
                currentPoint2d =
                candidate.SketchPoint.Geometry
            Catch
                targetPoint2d = Nothing
                currentPoint2d = Nothing
            End Try
            If targetPoint2d Is Nothing OrElse
           currentPoint2d Is Nothing Then
                incompatibilityReason =
                "기존 SketchPoint 위치를 계산하지 못했습니다."
                Continue For
            End If
            Dim distanceCm As Double =
            GetPoint2dDistance(
                currentPoint2d,
                targetPoint2d)
            If distanceCm <
           nearestDistanceCm Then
                nearestDistanceCm =
                distanceCm
                matchedPoint =
                candidate
            End If
        Next
        Return matchedPoint IsNot Nothing
    End Function
    Private Sub QueueManagedHolePointDeletion(
    pendingDeletions As List(Of PendingManagedHolePointDeletion),
    queuedDeletionKeys As HashSet(Of String),
    managedPoint As ManagedHolePointInfo,
    reason As String
)
        If pendingDeletions Is Nothing OrElse
       queuedDeletionKeys Is Nothing OrElse
       managedPoint Is Nothing Then
            Return
        End If
        Dim usageKey As String =
        GetManagedPointUsageKey(
            managedPoint)
        If String.IsNullOrWhiteSpace(
        usageKey) Then
            Return
        End If
        If Not queuedDeletionKeys.Add(
        usageKey) Then
            Return
        End If
        pendingDeletions.Add(
        New PendingManagedHolePointDeletion() With {
            .ManagedPoint =
                managedPoint,
            .Reason =
                If(
                    reason,
                    String.Empty)
        })
    End Sub
    Private Function PrepareExistingManagedHoleSynchronization(
    sourceOccurrenceKeyManager As ReferenceKeyManager,
    currentAssemblyInternalName As String,
    assemblyDocument As AssemblyDocument,
    bodyKeyManager As ReferenceKeyManager,
    holeGroups As Dictionary(Of String, HoleGroupInfo),
    currentInterferingSourcePaths As HashSet(Of String),
    currentInterferingSourcePoints _
        As Dictionary(Of String, Inventor.Point),
    allowDeleteMissingManagedPoints As Boolean,
    summary As HoleCreationSummary,
    ByRef pendingDeletions _
        As List(Of PendingManagedHolePointDeletion)
) As List(Of PendingManagedHolePointUpdate)
        Dim pendingUpdates _
        As New List(Of PendingManagedHolePointUpdate)()
        pendingDeletions =
        New List(Of PendingManagedHolePointDeletion)()
        If sourceOccurrenceKeyManager Is Nothing OrElse
   String.IsNullOrWhiteSpace(
       currentAssemblyInternalName) OrElse
   assemblyDocument Is Nothing OrElse
   bodyKeyManager Is Nothing OrElse
   holeGroups Is Nothing OrElse
   currentInterferingSourcePaths Is Nothing OrElse
   currentInterferingSourcePoints Is Nothing OrElse
   summary Is Nothing Then
            Return pendingUpdates
        End If
        Dim managedPoints As List(Of ManagedHolePointInfo) =
        BuildManagedHolePointIndex(
            assemblyDocument)
        AddPerforationDiagnostic(
            "[SYNC INDEX] 기존 관리 중심=" &
            managedPoints.Count.ToString() &
            " / 현재 간섭 Source=" &
            currentInterferingSourcePaths.Count.ToString() &
            " / 현재 타공 그룹=" &
            holeGroups.Count.ToString() &
            " / 삭제 허용=" &
            allowDeleteMissingManagedPoints.ToString())
        If managedPoints.Count = 0 Then
            Return pendingUpdates
        End If
        Dim handledManagedPointKeys _
        As New HashSet(Of String)(
            StringComparer.OrdinalIgnoreCase)
        Dim queuedDeletionKeys _
        As New HashSet(Of String)(
            StringComparer.OrdinalIgnoreCase)
        For Each group As HoleGroupInfo _
        In holeGroups.Values
            If group Is Nothing OrElse
           group.CenterLinks.Count = 0 Then
                Continue For
            End If
            Dim remainingNewCenters _
            As New List(Of HoleCenterLinkInfo)()
            For Each centerLink As HoleCenterLinkInfo _
            In group.CenterLinks
                If centerLink Is Nothing OrElse
               centerLink.ModelPoint Is Nothing Then
                    Continue For
                End If
                Dim matchedPoint As ManagedHolePointInfo =
                Nothing
                Dim sourceLinkedPoint As ManagedHolePointInfo =
                Nothing
                Dim incompatibilityReason As String =
                String.Empty
                Dim matchedExistingPoint As Boolean =
                TryFindBestManagedHolePoint(
                    sourceOccurrenceKeyManager,
                    bodyKeyManager,
                    currentAssemblyInternalName,
                    managedPoints,
                    handledManagedPointKeys,
                    group,
                    centerLink,
                    matchedPoint,
                    sourceLinkedPoint,
                    incompatibilityReason)
                If Not matchedExistingPoint Then
                    If sourceLinkedPoint Is Nothing Then
                        AddPerforationDiagnostic(
                            "[SYNC SOURCE UNMATCHED] " &
                            centerLink.SourceOccurrencePath &
                            " / HOLE SIZE=" &
                            group.HoleDiameterMm.ToString(
                                "0.###",
                                Globalization.CultureInfo.InvariantCulture) &
                            " / 기존 관리 중심 전체=" &
                            managedPoints.Count.ToString() &
                            " / Source ReferenceKey 존재=" &
                            (Not String.IsNullOrWhiteSpace(
                                centerLink.SourceOccurrenceReferenceKey)).ToString())
                        remainingNewCenters.Add(
                        centerLink)
                        Continue For
                    End If
                    Dim sourceLinkedUsageKey As String =
                    GetManagedPointUsageKey(
                        sourceLinkedPoint)
                    If Not String.IsNullOrWhiteSpace(
                    sourceLinkedUsageKey) Then
                        handledManagedPointKeys.Add(
                        sourceLinkedUsageKey)
                    End If
                    QueueManagedHolePointDeletion(
                    pendingDeletions,
                    queuedDeletionKeys,
                    sourceLinkedPoint,
                    If(
                        String.IsNullOrWhiteSpace(
                            incompatibilityReason),
                        "시작·종료 면 또는 HOLE SIZE 변경",
                        incompatibilityReason))
                    remainingNewCenters.Add(
                    centerLink)
                    AddPerforationDiagnostic(
                        "[EXISTING HOLE REPLACE] " &
                        centerLink.SourceOccurrencePath &
                        " / 사유=" & incompatibilityReason)
                    Continue For
                End If
                Dim matchedUsageKey As String =
                GetManagedPointUsageKey(
                    matchedPoint)
                AddPerforationDiagnostic(
                    "[SYNC MATCHED] " &
                    centerLink.SourceOccurrencePath &
                    " / 기존 Feature=" &
                    matchedPoint.FeatureName &
                    " / 기존 LinkId=" &
                    matchedPoint.LinkId &
                    " / 기존 중심 Source=" &
                    matchedPoint.SourceOccurrencePath)
                If Not String.IsNullOrWhiteSpace(
                matchedUsageKey) Then
                    handledManagedPointKeys.Add(
                    matchedUsageKey)
                End If
                Dim targetPoint2d As Point2d =
                Nothing
                Dim currentPoint2d As Point2d =
                Nothing
                Try
                    targetPoint2d =
                    matchedPoint.Sketch.ModelToSketchSpace(
                        centerLink.ModelPoint)
                    currentPoint2d =
                    matchedPoint.SketchPoint.Geometry
                Catch
                    targetPoint2d = Nothing
                    currentPoint2d = Nothing
                End Try
                If targetPoint2d Is Nothing OrElse
               currentPoint2d Is Nothing Then
                    QueueManagedHolePointDeletion(
                    pendingDeletions,
                    queuedDeletionKeys,
                    matchedPoint,
                    "기존 Sketch 좌표 계산 실패")
                    remainingNewCenters.Add(
                    centerLink)
                    Continue For
                End If
                Dim pointDistanceCm As Double =
                GetPoint2dDistance(
                    currentPoint2d,
                    targetPoint2d)
                If pointDistanceCm <=
               DUPLICATE_HOLE_POINT_TOLERANCE_CM Then
                    summary.UnchangedExistingCenterCount += 1
                    AddPerforationDiagnostic(
                        "[EXISTING HOLE SAME] " &
                        centerLink.SourceOccurrencePath &
                        " / Sketch XY=" &
                        DiagnosticPoint2dMm(currentPoint2d) &
                        " / 요청 XY=" &
                        DiagnosticPoint2dMm(targetPoint2d))
                    Continue For
                End If
                pendingUpdates.Add(
                New PendingManagedHolePointUpdate() With {
                    .ManagedPoint =
                        matchedPoint,
                    .TargetModelPoint =
                        centerLink.ModelPoint.Copy(),
                    .DisplayName =
                        centerLink.SourceOccurrencePath
                })
            Next
            group.CenterLinks.Clear()
            group.CenterLinks.AddRange(
            remainingNewCenters)
        Next
        For Each managedPoint As ManagedHolePointInfo _
        In managedPoints
            If managedPoint Is Nothing Then
                Continue For
            End If
            If Not IsManagedPointFromCurrentAssembly(
            managedPoint,
            currentAssemblyInternalName) Then
                Continue For
            End If
            Dim usageKey As String =
            GetManagedPointUsageKey(
                managedPoint)
            If Not String.IsNullOrWhiteSpace(
            usageKey) AndAlso
           handledManagedPointKeys.Contains(
               usageKey) Then
                Continue For
            End If
            If Not String.IsNullOrWhiteSpace(
    managedPoint.SourceOccurrencePath) AndAlso
   currentInterferingSourcePaths.Contains(
       managedPoint.SourceOccurrencePath) Then
                If Not String.IsNullOrWhiteSpace(
        usageKey) Then
                    handledManagedPointKeys.Add(
            usageKey)
                End If
                Dim currentSourcePoint As Inventor.Point =
        Nothing
                Dim targetPoint2d As Point2d =
        Nothing
                Dim currentPoint2d As Point2d =
        Nothing
                Dim projectedTargetPoint As Inventor.Point =
        Nothing
                If currentInterferingSourcePoints.TryGetValue(
        managedPoint.SourceOccurrencePath,
        currentSourcePoint) AndAlso
       currentSourcePoint IsNot Nothing AndAlso
       managedPoint.Sketch IsNot Nothing AndAlso
       managedPoint.SketchPoint IsNot Nothing Then
                    Try
                        targetPoint2d =
                managedPoint.Sketch.ModelToSketchSpace(
                    currentSourcePoint)
                        currentPoint2d =
                managedPoint.SketchPoint.Geometry
                        If targetPoint2d IsNot Nothing Then
                            projectedTargetPoint =
                    managedPoint.Sketch.SketchToModelSpace(
                        targetPoint2d)
                        End If
                    Catch
                        targetPoint2d = Nothing
                        currentPoint2d = Nothing
                        projectedTargetPoint = Nothing
                    End Try
                End If
                If targetPoint2d IsNot Nothing AndAlso
       currentPoint2d IsNot Nothing AndAlso
       projectedTargetPoint IsNot Nothing Then
                    Dim pointDistanceCm As Double =
            GetPoint2dDistance(
                currentPoint2d,
                targetPoint2d)
                    Dim distanceFromSketchPlaneCm As Double =
            Double.MaxValue
                    Try
                        distanceFromSketchPlaneCm =
                currentSourcePoint.DistanceTo(
                    projectedTargetPoint)
                    Catch
                        distanceFromSketchPlaneCm =
                Double.MaxValue
                    End Try
                    If distanceFromSketchPlaneCm <=
       DUPLICATE_HOLE_POINT_TOLERANCE_CM AndAlso
   pointDistanceCm <=
       DUPLICATE_HOLE_POINT_TOLERANCE_CM Then
                        summary.UnchangedExistingCenterCount += 1
                        Continue For
                    End If
                    If distanceFromSketchPlaneCm <=
   DUPLICATE_HOLE_POINT_TOLERANCE_CM Then
                        pendingUpdates.Add(
        New PendingManagedHolePointUpdate() With {
            .ManagedPoint =
                managedPoint,
            .TargetModelPoint =
                currentSourcePoint.Copy(),
            .DisplayName =
                managedPoint.SourceOccurrencePath
        })
                        Continue For
                    End If
                End If
                AddPerforationDiagnostic(
                    "[EXISTING HOLE KEEP / 미이동] " &
                    managedPoint.SourceOccurrencePath &
                    " / 현재 간섭 Source이나 기존 Sketch 면·좌표 조건 불일치")
                Continue For
            End If
            AddPerforationDiagnostic(
                "[SYNC MISSING SOURCE] " &
                managedPoint.SourceOccurrencePath &
                " / Feature=" &
                managedPoint.FeatureName &
                " / 기존 LinkId=" &
                managedPoint.LinkId &
                " / 삭제 허용=" &
                allowDeleteMissingManagedPoints.ToString())
            If Not allowDeleteMissingManagedPoints Then
                AddPerforationDiagnostic(
                    "[EXISTING HOLE KEEP / 삭제 제한] " &
                    managedPoint.SourceOccurrencePath)
                Continue For
            End If
            Dim storedSourceObject As Object =
    ResolveOccurrenceObjectFromReferenceKeyString(
        sourceOccurrenceKeyManager,
        managedPoint.SourceOccurrenceReferenceKey)
            Dim deletionReason As String
            If storedSourceObject Is Nothing Then
                deletionReason =
        "원본 Occurrence 삭제 또는 ReferenceKey 바인딩 실패"
            Else
                deletionReason =
        "원본 Occurrence가 현재 BODY와 더 이상 간섭하지 않음"
            End If
            QueueManagedHolePointDeletion(
            pendingDeletions,
            queuedDeletionKeys,
            managedPoint,
            deletionReason)
        Next
        Return pendingUpdates
    End Function
    Private Sub ApplyPendingManagedHolePointDeletions(
    pendingDeletions As List(Of PendingManagedHolePointDeletion),
    summary As HoleCreationSummary
)
        If pendingDeletions Is Nothing OrElse
       pendingDeletions.Count = 0 OrElse
       summary Is Nothing Then
            Return
        End If
        For Each pendingDeletion _
        As PendingManagedHolePointDeletion _
        In pendingDeletions
            If pendingDeletion Is Nothing OrElse
           pendingDeletion.ManagedPoint Is Nothing Then
                Throw New InvalidOperationException(
                "삭제할 기존 Hole 연결정보가 올바르지 않습니다.")
            End If
            Dim managedPoint As ManagedHolePointInfo =
            pendingDeletion.ManagedPoint
            If managedPoint.Sketch Is Nothing OrElse
           managedPoint.SketchPoint Is Nothing Then
                Throw New InvalidOperationException(
                "삭제할 기존 Hole의 Sketch 또는 SketchPoint를 찾지 못했습니다." &
                vbCrLf &
                managedPoint.SourceOccurrencePath)
            End If
            Dim sketchPointCount As Integer =
            0
            Try
                sketchPointCount =
                managedPoint.Sketch.SketchPoints.Count
            Catch ex As Exception
                Throw New InvalidOperationException(
                "기존 Hole SketchPoint 개수를 확인하지 못했습니다." &
                vbCrLf &
                managedPoint.SourceOccurrencePath &
                vbCrLf &
                ex.Message,
                ex)
            End Try
            Try
                If sketchPointCount <= 1 Then
                    If managedPoint.HoleFeature Is Nothing Then
                        Throw New InvalidOperationException(
                        "마지막 Hole 중심이지만 소유 Hole Feature를 찾지 못했습니다." &
                        vbCrLf &
                        managedPoint.SourceOccurrencePath)
                    End If
                    managedPoint.HoleFeature.Delete(
                    False,
                    False,
                    False)
                    summary.DeletedExistingFeatureCount += 1
                Else
                    managedPoint.SketchPoint.Delete()
                End If
                summary.DeletedExistingCenterCount += 1
            Catch ex As Exception
                Throw New InvalidOperationException(
                "기존 Hole 삭제에 실패했습니다." &
                vbCrLf &
                managedPoint.FeatureName &
                vbCrLf &
                managedPoint.SourceOccurrencePath &
                vbCrLf &
                ex.Message,
                ex)
            End Try
        Next
    End Sub
    Private Function BuildNoCurrentInterferenceManagedHoleReport(
    inventorApp As Inventor.Application,
    topAssemblyDocument As AssemblyDocument,
    sourceOccurrenceKeyManager As ReferenceKeyManager,
    currentAssemblyInternalName As String,
    bodyAssemblyDocument As AssemblyDocument,
    bodyKeyManager As ReferenceKeyManager,
    bodyAssemblyFileName As String,
    allowDeleteMissingManagedPoints As Boolean
) As String
        Dim emptyGroups As New Dictionary(
        Of String,
        HoleGroupInfo)(
            StringComparer.OrdinalIgnoreCase)
        Dim summary As New HoleCreationSummary()
        Dim pendingDeletions _
        As List(Of PendingManagedHolePointDeletion) =
            Nothing
        Dim emptyInterferingSourcePaths _
    As New HashSet(Of String)(
        StringComparer.OrdinalIgnoreCase)
        Dim emptyInterferingSourcePoints _
    As New Dictionary(Of String, Inventor.Point)(
        StringComparer.OrdinalIgnoreCase)
        Dim pendingUpdates _
    As List(Of PendingManagedHolePointUpdate) =
        PrepareExistingManagedHoleSynchronization(
            sourceOccurrenceKeyManager,
            currentAssemblyInternalName,
            bodyAssemblyDocument,
            bodyKeyManager,
            emptyGroups,
            emptyInterferingSourcePaths,
            emptyInterferingSourcePoints,
            allowDeleteMissingManagedPoints,
            summary,
            pendingDeletions)
        ApplyPerforationModelChanges(
        inventorApp,
        topAssemblyDocument,
        bodyAssemblyDocument,
        bodyKeyManager,
        emptyGroups,
        pendingDeletions,
        pendingUpdates,
        summary
        )
        Return BuildNoInterferenceReport(
               bodyAssemblyFileName) &
           BuildHoleCreationSummaryText(
               summary)
    End Function
    Private Sub ApplyPendingManagedHolePointUpdates(
    pendingUpdates As List(Of PendingManagedHolePointUpdate),
    summary As HoleCreationSummary
)
        If pendingUpdates Is Nothing OrElse
       pendingUpdates.Count = 0 OrElse
       summary Is Nothing Then
            Return
        End If
        For Each pendingUpdate _
        As PendingManagedHolePointUpdate _
        In pendingUpdates
            If pendingUpdate Is Nothing OrElse
           pendingUpdate.ManagedPoint Is Nothing OrElse
           pendingUpdate.ManagedPoint.Sketch Is Nothing OrElse
           pendingUpdate.ManagedPoint.SketchPoint Is Nothing OrElse
           pendingUpdate.TargetModelPoint Is Nothing Then
                Throw New InvalidOperationException(
                "기존 Hole 이동 예약정보가 올바르지 않습니다.")
            End If
            Dim targetPoint2d As Point2d =
            Nothing
            Try
                targetPoint2d =
                pendingUpdate.ManagedPoint.Sketch.ModelToSketchSpace(
                    pendingUpdate.TargetModelPoint)
            Catch ex As Exception
                Throw New InvalidOperationException(
                "이동 대상 Sketch 좌표를 계산하지 못했습니다." &
                vbCrLf &
                pendingUpdate.DisplayName &
                vbCrLf &
                ex.Message,
                ex)
            End Try
            If targetPoint2d Is Nothing Then
                Throw New InvalidOperationException(
                "이동 대상 Sketch 좌표가 없습니다." &
                vbCrLf &
                pendingUpdate.DisplayName)
            End If
            Try
                pendingUpdate.ManagedPoint.SketchPoint.MoveTo(
                targetPoint2d)
                Dim actualPoint2d As Point2d =
                pendingUpdate.ManagedPoint.SketchPoint.Geometry
                Dim remainingDistanceCm As Double =
                GetPoint2dDistance(
                    actualPoint2d,
                    targetPoint2d)
                If remainingDistanceCm >
               DUPLICATE_HOLE_POINT_TOLERANCE_CM Then
                    Throw New InvalidOperationException(
                    "Sketch 구속으로 인해 요청 위치까지 이동하지 못했습니다.")
                End If
                summary.UpdatedExistingCenterCount += 1
                AddPerforationDiagnostic(
                    "[EXISTING HOLE MOVED] " &
                    pendingUpdate.DisplayName &
                    " / XY=" &
                    DiagnosticPoint2dMm(actualPoint2d) &
                    " / 잔여 오차=" &
                    (remainingDistanceCm * 10.0).
                        ToString(
                            "0.###",
                            Globalization.CultureInfo.InvariantCulture) &
                    " mm")
            Catch ex As Exception
                Throw New InvalidOperationException(
                "기존 Hole SketchPoint 이동에 실패했습니다." &
                vbCrLf &
                pendingUpdate.DisplayName &
                vbCrLf &
                ex.Message,
                ex)
            End Try
        Next
    End Sub
    Private Sub ApplyPerforationModelChanges(
    inventorApp As Inventor.Application,
    topAssemblyDocument As AssemblyDocument,
    bodyAssemblyDocument As AssemblyDocument,
    keyManager As ReferenceKeyManager,
    holeGroups As Dictionary(Of String, HoleGroupInfo),
    pendingDeletions As List(Of PendingManagedHolePointDeletion),
    pendingUpdates As List(Of PendingManagedHolePointUpdate),
    summary As HoleCreationSummary
)
        If inventorApp Is Nothing OrElse
       topAssemblyDocument Is Nothing OrElse
       bodyAssemblyDocument Is Nothing OrElse
       keyManager Is Nothing OrElse
       holeGroups Is Nothing OrElse
       pendingDeletions Is Nothing OrElse
       pendingUpdates Is Nothing OrElse
       summary Is Nothing Then
            Return
        End If
        Dim hasNewHoleCenters As Boolean =
        False
        For Each group As HoleGroupInfo _
        In holeGroups.Values
            If group IsNot Nothing AndAlso
           group.CenterLinks.Count > 0 Then
                hasNewHoleCenters =
                True
                Exit For
            End If
        Next
        Dim hasModelChanges As Boolean =
        pendingDeletions.Count > 0 OrElse
        pendingUpdates.Count > 0 OrElse
        hasNewHoleCenters
        If Not hasModelChanges Then
            AddPerforationDiagnostic(
                "[NO CHANGE] 신규 Hole 및 기존 Hole 변경 대상 없음")
            Return
        End If
        Dim oldScreenUpdating As Boolean =
        inventorApp.ScreenUpdating
        Dim transaction As Transaction =
        Nothing
        Try
            inventorApp.ScreenUpdating =
            False
            transaction =
            inventorApp.TransactionManager.StartTransaction(
                bodyAssemblyDocument,
                "Perforation Hole 이동·삭제·생성")
            ApplyPendingManagedHolePointDeletions(
            pendingDeletions,
            summary
            )
            If pendingDeletions.Count > 0 Then
                ForcePerforationModelUpdate(
                inventorApp,
                bodyAssemblyDocument,
                topAssemblyDocument,
                False)
            End If
            CreateGroupedAssemblyHoles(
            inventorApp,
            bodyAssemblyDocument,
            keyManager,
            holeGroups,
            summary
            )
            ApplyPendingManagedHolePointUpdates(
            pendingUpdates,
            summary
            )
            ForcePerforationModelUpdate(
            inventorApp,
            bodyAssemblyDocument,
            topAssemblyDocument,
            True)
            transaction.End()
            transaction = Nothing
        Catch ex As Exception
            If transaction IsNot Nothing Then
                Try
                    transaction.Abort()
                Catch rollbackEx As Exception
                    Throw New InvalidOperationException(
                        "자동 타공 작업을 롤백하지 못했습니다." &
                        vbCrLf &
                        "문서를 저장하지 마세요." &
                        vbCrLf &
                        rollbackEx.Message,
                        ex)
                End Try
                transaction = Nothing
            End If
            Throw New InvalidOperationException(
                "Hole 이동·삭제·생성 작업 중 오류가 발생했습니다." &
                vbCrLf &
                ex.Message,
                ex)
        Finally
            inventorApp.ScreenUpdating =
            oldScreenUpdating
            Try
                If inventorApp.ActiveView IsNot Nothing Then
                    inventorApp.ActiveView.Update()
                End If
            Catch
            End Try
        End Try
    End Sub
    Private Function GetPoint2dDistance(
    pointOne As Point2d,
    pointTwo As Point2d
) As Double
        If pointOne Is Nothing OrElse
       pointTwo Is Nothing Then
            Return Double.MaxValue
        End If
        Dim deltaX As Double =
        pointOne.X -
        pointTwo.X
        Dim deltaY As Double =
        pointOne.Y -
        pointTwo.Y
        Return Math.Sqrt(
        deltaX * deltaX +
        deltaY * deltaY)
    End Function
    Private Function GetAvailableGroupHoleFeatureName(
    assemblyDefinition As AssemblyComponentDefinition,
    group As HoleGroupInfo
) As String
        Dim baseName As String =
        BuildHoleFeatureBaseName(
            group)
        Dim candidateName As String =
        baseName
        Dim suffixNumber As Integer =
        2
        Do While HoleFeatureNameExists(
        assemblyDefinition,
        candidateName)
            candidateName =
            baseName &
            "_" &
            suffixNumber.ToString(
                Globalization.CultureInfo.InvariantCulture)
            suffixNumber += 1
        Loop
        Return candidateName
    End Function
    Private Function BuildHoleFeatureBaseName(
    group As HoleGroupInfo
) As String
        If group Is Nothing Then
            Return DEFAULT_HOLE_FEATURE_GROUP_NAME
        End If
        Dim groupName As String =
        NormalizeHoleFeatureGroupName(
            group.FeatureGroupName)
        If String.IsNullOrWhiteSpace(
        groupName) Then
            groupName =
            DEFAULT_HOLE_FEATURE_GROUP_NAME
        End If
        Dim diameterToken As String =
        FormatHoleDiameterToken(
            group.HoleDiameterMm)
        Return groupName &
           "_" &
           diameterToken
    End Function
    Private Function NormalizeHoleFeatureGroupName(
    value As String
) As String
        If String.IsNullOrWhiteSpace(
        value) Then
            Return DEFAULT_HOLE_FEATURE_GROUP_NAME
        End If
        Dim builder As New StringBuilder()
        Dim previousWasUnderscore As Boolean =
        False
        For Each character As Char _
        In value.Trim().ToUpperInvariant()
            If Char.IsLetterOrDigit(
            character) Then
                builder.Append(
                character)
                previousWasUnderscore =
                False
            Else
                If builder.Length > 0 AndAlso
               Not previousWasUnderscore Then
                    builder.Append(
                    "_"c)
                    previousWasUnderscore =
                    True
                End If
            End If
        Next
        Dim normalizedName As String =
        builder.ToString().Trim(
            "_"c)
        If String.IsNullOrWhiteSpace(
        normalizedName) Then
            Return DEFAULT_HOLE_FEATURE_GROUP_NAME
        End If
        Return normalizedName
    End Function
    Private Function FormatHoleDiameterToken(
    holeDiameterMm As Double
) As String
        Dim diameterText As String =
        holeDiameterMm.ToString(
            "0.###",
            Globalization.CultureInfo.InvariantCulture)
        Return diameterText.Replace(
        ".",
        "P")
    End Function
    Private Function HoleFeatureNameExists(
        assemblyDefinition As AssemblyComponentDefinition,
        featureName As String
    ) As Boolean
        If assemblyDefinition Is Nothing OrElse
           String.IsNullOrWhiteSpace(featureName) Then
            Return False
        End If
        Try
            Dim existingFeature As HoleFeature =
                assemblyDefinition.Features.HoleFeatures.Item(
                    featureName)
            Return existingFeature IsNot Nothing
        Catch
            Return False
        End Try
    End Function
    Private Function GetHoleGroupDisplayName(
    group As HoleGroupInfo
) As String
        If group Is Nothing Then
            Return "(알 수 없는 타공 그룹)"
        End If
        Return BuildHoleFeatureBaseName(
               group) &
           " / 신규 중심 " &
           group.CenterLinks.Count.ToString() &
           "개 / BODY " &
           group.TargetOccurrences.Count.ToString() &
           "개"
    End Function
#End Region
    Private Sub CollectBodyPartOccurrences(
        occurrence As ComponentOccurrence,
        targetOccurrences As List(Of ComponentOccurrence),
        targetKeys As HashSet(Of String),
        ByRef scanComplete As Boolean
    )
        If occurrence Is Nothing Then
            scanComplete = False
            Return
        End If
        Dim isSuppressed As Boolean = False
        Try
            isSuppressed =
                occurrence.Suppressed
        Catch
            scanComplete = False
            Return
        End Try
        If isSuppressed Then
            Return
        End If
        Dim documentType As DocumentTypeEnum
        Try
            documentType =
                occurrence.DefinitionDocumentType
        Catch
            scanComplete = False
            Return
        End Try
        If documentType =
           DocumentTypeEnum.kPartDocumentObject Then
            Dim occurrenceKey As String =
                GetOccurrencePathKey(
                    occurrence)
            If String.IsNullOrWhiteSpace(
                occurrenceKey) Then
                scanComplete = False
                Return
            End If
            If targetKeys.Add(
                occurrenceKey) Then
                targetOccurrences.Add(
                    occurrence)
            End If
            Return
        End If
        If documentType <>
           DocumentTypeEnum.kAssemblyDocumentObject Then
            Return
        End If
        Try
            For Each childOccurrence As ComponentOccurrence _
                In occurrence.SubOccurrences
                CollectBodyPartOccurrences(
                    childOccurrence,
                    targetOccurrences,
                    targetKeys,
                    scanComplete)
            Next
        Catch
            scanComplete = False
        End Try
    End Sub
    Private Sub CollectCandidatePartOccurrences(
        occurrence As ComponentOccurrence,
        bodyPartKeys As HashSet(Of String),
        bodyRangeBox As Inventor.Box,
        targetOccurrences As List(Of ComponentOccurrence),
        targetKeys As HashSet(Of String),
        ByRef scanComplete As Boolean
    )
        If occurrence Is Nothing Then
            scanComplete = False
            Return
        End If
        Dim isSuppressed As Boolean = False
        Try
            isSuppressed =
                occurrence.Suppressed
        Catch
            scanComplete = False
            Return
        End Try
        If isSuppressed Then
            Return
        End If
        Dim documentType As DocumentTypeEnum
        Try
            documentType =
                occurrence.DefinitionDocumentType
        Catch
            scanComplete = False
            Return
        End Try
        If documentType =
           DocumentTypeEnum.kPartDocumentObject Then
            Dim occurrenceKey As String =
                GetOccurrencePathKey(
                    occurrence)
            If String.IsNullOrWhiteSpace(
                occurrenceKey) Then
                scanComplete = False
                Return
            End If
            If bodyPartKeys.Contains(
                occurrenceKey) Then
                Return
            End If
            If targetKeys.Contains(
                occurrenceKey) Then
                Return
            End If
            If Not IsTargetInterferencePart(
                occurrence) Then
#If PERFORATION_DIAGNOSTIC_BUILD Then
                m_diagnosticFilteredCount += 1
                If m_diagnosticFilteredCount <= 50 Then
                    AddPerforationDiagnostic(
                        "[FILTER SKIP] " & occurrenceKey &
                        " / File=" & GetOccurrenceFileName(occurrence))
                End If
#End If
                Return
            End If
            If Not CouldOverlapBodyRange(
                bodyRangeBox,
                occurrence) Then
                AddPerforationDiagnostic(
                    "[RANGEBOX SKIP] " & occurrenceKey &
                    " / File=" & GetOccurrenceFileName(occurrence))
                Return
            End If
            targetKeys.Add(
                occurrenceKey)
            targetOccurrences.Add(
                occurrence)
            AddPerforationDiagnostic(
                "[CANDIDATE OK] " & occurrenceKey &
                " / File=" & GetOccurrenceFileName(occurrence))
            Return
        End If
        If documentType <>
           DocumentTypeEnum.kAssemblyDocumentObject Then
            Return
        End If
        Try
            For Each childOccurrence As ComponentOccurrence _
                In occurrence.SubOccurrences
                CollectCandidatePartOccurrences(
                    childOccurrence,
                    bodyPartKeys,
                    bodyRangeBox,
                    targetOccurrences,
                    targetKeys,
                    scanComplete)
            Next
        Catch
            scanComplete = False
        End Try
    End Sub
#End Region
#Region "검사 대상 파일명 필터"
    Private Function IsTargetInterferencePart(
        occurrence As ComponentOccurrence
    ) As Boolean
        If occurrence Is Nothing Then
            Return False
        End If
        Dim fileName As String =
            GetOccurrenceFileName(occurrence)
        Return IsTargetInterferencePartFileName(fileName)
    End Function
    Private Function IsTargetInterferencePartFileName(
        fileName As String
    ) As Boolean
        If String.IsNullOrWhiteSpace(fileName) Then
            Return False
        End If
        Dim fileNameWithoutExtension As String
        Try
            fileNameWithoutExtension =
                IO.Path.GetFileNameWithoutExtension(fileName)
        Catch
            fileNameWithoutExtension = fileName
        End Try
        If String.IsNullOrWhiteSpace(fileNameWithoutExtension) Then
            Return False
        End If
        For Each keyword As String _
            In TARGET_PART_FILE_NAME_KEYWORDS
            If String.IsNullOrWhiteSpace(keyword) Then
                Continue For
            End If
            If fileNameWithoutExtension.IndexOf(
                keyword,
                StringComparison.OrdinalIgnoreCase) >= 0 Then
                Return True
            End If
        Next
        Return False
    End Function
#End Region
#Region "RangeBox 사전 필터"
    Private Function CouldOverlapBodyRange(
        bodyRangeBox As Inventor.Box,
        candidateOccurrence As ComponentOccurrence
    ) As Boolean
        If bodyRangeBox Is Nothing Then
            Return True
        End If
        If candidateOccurrence Is Nothing Then
            Return False
        End If
        Try
            Dim candidateRangeBox As Inventor.Box =
                candidateOccurrence.RangeBox
            If candidateRangeBox Is Nothing Then
                Return True
            End If
            Const toleranceCm As Double = 0.001
            Dim separatedOnX As Boolean =
                candidateRangeBox.MaxPoint.X <
                bodyRangeBox.MinPoint.X - toleranceCm OrElse
                candidateRangeBox.MinPoint.X >
                bodyRangeBox.MaxPoint.X + toleranceCm
            Dim separatedOnY As Boolean =
                candidateRangeBox.MaxPoint.Y <
                bodyRangeBox.MinPoint.Y - toleranceCm OrElse
                candidateRangeBox.MinPoint.Y >
                bodyRangeBox.MaxPoint.Y + toleranceCm
            Dim separatedOnZ As Boolean =
                candidateRangeBox.MaxPoint.Z <
                bodyRangeBox.MinPoint.Z - toleranceCm OrElse
                candidateRangeBox.MinPoint.Z >
                bodyRangeBox.MaxPoint.Z + toleranceCm
            Return Not (
                separatedOnX OrElse
                separatedOnY OrElse
                separatedOnZ)
        Catch
            Return True
        End Try
    End Function
#End Region
#Region "Occurrence 및 문서 유틸리티"
    Private Function IsOccurrenceUsable(
        occurrence As ComponentOccurrence
    ) As Boolean
        If occurrence Is Nothing Then
            Return False
        End If
        Try
            If occurrence.Suppressed Then
                Return False
            End If
        Catch
            Return False
        End Try
        Return True
    End Function
    Private Function GetOccurrenceOriginInAssembly(
    inventorApp As Inventor.Application,
    occurrence As ComponentOccurrence
) As Inventor.Point
        If inventorApp Is Nothing OrElse
       occurrence Is Nothing Then
            Return Nothing
        End If
        Try
            Dim originPoint As Inventor.Point =
            inventorApp.TransientGeometry.CreatePoint(
                0.0,
                0.0,
                0.0)
            Dim occurrenceMatrix As Inventor.Matrix =
            occurrence.Transformation
            If occurrenceMatrix Is Nothing Then
                Return Nothing
            End If
            originPoint.TransformBy(
            occurrenceMatrix)
            Return originPoint
        Catch
            Return Nothing
        End Try
    End Function
    Private Function GetBodyAssemblyContextOccurrence(
    bodyAssemblyDefinition As AssemblyComponentDefinition,
    selectedBodyAssembly As ComponentOccurrence,
    topAssemblyBodyPart As ComponentOccurrence
) As ComponentOccurrence
        If bodyAssemblyDefinition Is Nothing OrElse
       selectedBodyAssembly Is Nothing OrElse
       topAssemblyBodyPart Is Nothing Then
            Return Nothing
        End If
        Dim selectedBodyAssemblyPath As String =
        GetOccurrencePathKey(
            selectedBodyAssembly)
        Dim topAssemblyBodyPartPath As String =
        GetOccurrencePathKey(
            topAssemblyBodyPart)
        If String.IsNullOrWhiteSpace(
        selectedBodyAssemblyPath) OrElse
       String.IsNullOrWhiteSpace(
        topAssemblyBodyPartPath) Then
            Return Nothing
        End If
        Dim bodyPathPrefix As String =
        selectedBodyAssemblyPath &
        "\"
        If Not topAssemblyBodyPartPath.StartsWith(
        bodyPathPrefix,
        StringComparison.OrdinalIgnoreCase) Then
            Return Nothing
        End If
        Dim bodyRelativeOccurrencePath As String =
        topAssemblyBodyPartPath.Substring(
            bodyPathPrefix.Length)
        If String.IsNullOrWhiteSpace(
        bodyRelativeOccurrencePath) Then
            Return Nothing
        End If
        Dim bodyContextOccurrence As ComponentOccurrence =
        FindOccurrenceByPathInAssembly(
            bodyAssemblyDefinition,
            bodyRelativeOccurrencePath)
        If bodyContextOccurrence Is Nothing OrElse
       Not IsOccurrenceUsable(
           bodyContextOccurrence) Then
            Return Nothing
        End If
        Try
            If bodyContextOccurrence.DefinitionDocumentType <>
           DocumentTypeEnum.kPartDocumentObject Then
                Return Nothing
            End If
        Catch
            Return Nothing
        End Try
        Return bodyContextOccurrence
    End Function
    Private Function TransformTopAssemblyPointToBodyAssembly(
    topAssemblyPoint As Inventor.Point,
    selectedBodyAssembly As ComponentOccurrence
) As Inventor.Point
        If topAssemblyPoint Is Nothing OrElse
       selectedBodyAssembly Is Nothing Then
            Return Nothing
        End If
        Try
            Dim bodyLocalPoint As Inventor.Point =
            topAssemblyPoint.Copy()
            Dim bodyTransform As Inventor.Matrix =
            selectedBodyAssembly.Transformation.Copy()
            If bodyTransform Is Nothing Then
                Return Nothing
            End If
            bodyTransform.Invert()
            bodyLocalPoint.TransformBy(
            bodyTransform)
            Return bodyLocalPoint
        Catch
            Return Nothing
        End Try
    End Function
    Private Function GetOccurrencePathKey(
        occurrence As ComponentOccurrence
    ) As String
        If occurrence Is Nothing Then
            Return String.Empty
        End If
        Dim names As New List(Of String)()
        Dim currentOccurrence As ComponentOccurrence =
            occurrence
        While currentOccurrence IsNot Nothing
            Try
                names.Add(
                    currentOccurrence.Name)
            Catch
                names.Add(
                    currentOccurrence.GetHashCode().ToString())
            End Try
            Try
                currentOccurrence =
                    currentOccurrence.ParentOccurrence
            Catch
                currentOccurrence = Nothing
            End Try
        End While
        names.Reverse()
        Return String.Join(
            "\",
            names)
    End Function
    Private Function GetOccurrenceDocument(
        occurrence As ComponentOccurrence
    ) As Inventor.Document
        If occurrence Is Nothing Then
            Return Nothing
        End If
        Try
            Return DirectCast(
                occurrence.Definition.Document,
                Inventor.Document)
        Catch
            Return Nothing
        End Try
    End Function
    Private Function GetOccurrenceFileName(
        occurrence As ComponentOccurrence
    ) As String
        Dim document As Inventor.Document =
            GetOccurrenceDocument(occurrence)
        If document IsNot Nothing Then
            Return GetDocumentFileName(document)
        End If
        Try
            Return occurrence.Name
        Catch
            Return "(알 수 없음)"
        End Try
    End Function
    Private Function GetDocumentFileName(
        document As Inventor.Document
    ) As String
        If document Is Nothing Then
            Return "(알 수 없음)"
        End If
        Try
            If Not String.IsNullOrWhiteSpace(
                document.FullFileName) Then
                Return IO.Path.GetFileName(
                    document.FullFileName)
            End If
        Catch
        End Try
        Try
            If Not String.IsNullOrWhiteSpace(
                document.DisplayName) Then
                Return document.DisplayName
            End If
        Catch
        End Try
        Return "(알 수 없음)"
    End Function
    Private Function GetDocumentIdentityKey(
        document As Inventor.Document,
        occurrence As ComponentOccurrence
    ) As String
        If document IsNot Nothing Then
            Try
                If Not String.IsNullOrWhiteSpace(
                    document.FullFileName) Then
                    Return document.FullFileName
                End If
            Catch
            End Try
            Try
                If Not String.IsNullOrWhiteSpace(
                    document.DisplayName) Then
                    Return document.DisplayName
                End If
            Catch
            End Try
        End If
        Return GetOccurrencePathKey(occurrence)
    End Function
#End Region
#Region "사용자 iProperty 읽기"
    Private Function ReadUserDefinedIProperty(
        document As Inventor.Document,
        propertyName As String
    ) As String
        If document Is Nothing OrElse
           String.IsNullOrWhiteSpace(propertyName) Then
            Return "-"
        End If
        Try
            Dim userDefinedSet As PropertySet =
                document.PropertySets.Item(
                    USER_DEFINED_PROPERTY_SET_ID)
            If userDefinedSet Is Nothing Then
                Return "-"
            End If
            Try
                Dim userProperty As Inventor.Property =
                    userDefinedSet.Item(propertyName)
                Return ConvertPropertyValueToText(
                    userProperty.Value)
            Catch
            End Try
            For Each userProperty As Inventor.Property _
                In userDefinedSet
                If String.Equals(
                    userProperty.Name,
                    propertyName,
                    StringComparison.OrdinalIgnoreCase) Then
                    Return ConvertPropertyValueToText(
                        userProperty.Value)
                End If
            Next
        Catch
        End Try
        Return "-"
    End Function
    Private Function ConvertPropertyValueToText(
        propertyValue As Object
    ) As String
        If propertyValue Is Nothing Then
            Return "-"
        End If
        Dim text As String =
            Convert.ToString(
                propertyValue,
                Globalization.CultureInfo.CurrentCulture)
        If String.IsNullOrWhiteSpace(text) Then
            Return "-"
        End If
        Return text.Trim()
    End Function
#End Region
#Region "HOLE SIZE 하드코딩 데이터 및 매칭"
    Private Shared Function CreateHoleSizeRules() _
        As List(Of HoleSizeRule)
        Dim rules As New List(Of HoleSizeRule)()
        AddFiveInchSizeRules(
            rules,
            "PANEL_MOUNTING_UNION",
            "PRIMELOCK",
            "16",
            "23",
            "27",
            "36",
            "46")
        AddFiveInchSizeRules(
            rules,
            "PANEL_MOUNTING_UNION",
            "ENIB",
            "20",
            "24",
            "29",
            "36",
            "46")
        AddFiveInchSizeRules(
            rules,
            "PANEL_MOUNTING_UNION",
            "ENTEGRIS(PURELINE)",
            "23",
            "27",
            "30",
            "37",
            "44")
        AddFiveInchSizeRules(
            rules,
            "PANEL_MOUNTING_UNION",
            "PILLAR",
            "12",
            "20",
            "22",
            "31",
            "43")
        AddFiveInchSizeRules(
            rules,
            "PANEL_MOUNTING_UNION",
            "EUHAN",
            "14",
            "18",
            "21",
            "27",
            "38")
        AddFiveInchSizeRules(
            rules,
            "BULKHEAD_UNION",
            "ASFLOW",
            "14.5",
            "-",
            "22.5",
            "32",
            "38.5")
        AddFiveInchSizeRules(
            rules,
            "BULKHEAD_UNION",
            "BMT",
            "11.5",
            "16",
            "19.5",
            "25.5",
            "33.5")
        AddHoleSizeRule(
            rules,
            "PANEL_MOUNT",
            "GENERAL",
            "53",
            "25A")
        AddHoleSizeRule(
            rules,
            "PANEL_MOUNT",
            "GENERAL",
            "63",
            "32A")
        AddHoleSizeRule(
            rules,
            "PANEL_MOUNT",
            "GENERAL",
            "65",
            "40A")
        AddHoleSizeRule(
            rules,
            "PANEL_MOUNT",
            "GENERAL",
            "83",
            "50A")
        AddHoleSizeRule(
            rules,
            "PANEL_MOUNT",
            "GENERAL",
            "98",
            "65A")
        AddHoleSizeRule(
            rules,
            "PANEL_MOUNT",
            "GENERAL",
            "110",
            "80A")
        AddFiveInchSizeRules(
            rules,
            "TUBE_SOCKET_WELD_CONNECTOR",
            "BMT",
            "15",
            "18",
            "23",
            "28",
            "35")
        Return rules
    End Function
    Private Shared Sub AddFiveInchSizeRules(
        rules As List(Of HoleSizeRule),
        partNameKeyword As String,
        makerKeyword As String,
        holeSizeQuarter As String,
        holeSizeThreeEighth As String,
        holeSizeHalf As String,
        holeSizeThreeQuarter As String,
        holeSizeOneInch As String
    )
        AddHoleSizeRule(
            rules,
            partNameKeyword,
            makerKeyword,
            holeSizeQuarter,
            "1/4""",
            "6B")
        AddHoleSizeRule(
            rules,
            partNameKeyword,
            makerKeyword,
            holeSizeThreeEighth,
            "3/8""",
            "10B")
        AddHoleSizeRule(
            rules,
            partNameKeyword,
            makerKeyword,
            holeSizeHalf,
            "1/2""",
            "15B")
        AddHoleSizeRule(
            rules,
            partNameKeyword,
            makerKeyword,
            holeSizeThreeQuarter,
            "3/4""",
            "20B")
        AddHoleSizeRule(
            rules,
            partNameKeyword,
            makerKeyword,
            holeSizeOneInch,
            "1""",
            "25B")
    End Sub
    Private Shared Sub AddHoleSizeRule(
        rules As List(Of HoleSizeRule),
        partNameKeyword As String,
        makerKeyword As String,
        holeSize As String,
        ParamArray specAliases() As String
    )
        If rules Is Nothing Then
            Return
        End If
        rules.Add(
            New HoleSizeRule(
                partNameKeyword,
                makerKeyword,
                holeSize,
                specAliases))
    End Sub
    Private Function ResolveHoleSize(
        partName As String,
        maker As String,
        spec As String
    ) As String
        If String.IsNullOrWhiteSpace(partName) OrElse
           String.IsNullOrWhiteSpace(maker) OrElse
           String.IsNullOrWhiteSpace(spec) Then
            Return "-"
        End If
        Dim normalizedPartName As String =
            NormalizeLookupText(partName)
        Dim normalizedMaker As String =
            NormalizeLookupText(maker)
        If String.IsNullOrWhiteSpace(normalizedPartName) OrElse
           String.IsNullOrWhiteSpace(normalizedMaker) Then
            Return "-"
        End If
        Dim bestPartKeywordLength As Integer = 0
        For Each rule As HoleSizeRule _
            In HOLE_SIZE_RULES
            Dim normalizedRulePartName As String =
                NormalizeLookupText(
                    rule.PartNameKeyword)
            If String.IsNullOrWhiteSpace(normalizedRulePartName) Then
                Continue For
            End If
            If normalizedPartName.Contains(
                normalizedRulePartName,
                StringComparison.OrdinalIgnoreCase) Then
                bestPartKeywordLength =
                    Math.Max(
                        bestPartKeywordLength,
                        normalizedRulePartName.Length)
            End If
        Next
        If bestPartKeywordLength = 0 Then
            Return "-"
        End If
        For Each rule As HoleSizeRule _
            In HOLE_SIZE_RULES
            Dim normalizedRulePartName As String =
                NormalizeLookupText(
                    rule.PartNameKeyword)
            If normalizedRulePartName.Length <>
               bestPartKeywordLength Then
                Continue For
            End If
            If Not normalizedPartName.Contains(
                normalizedRulePartName,
                StringComparison.OrdinalIgnoreCase) Then
                Continue For
            End If
            Dim normalizedRuleMaker As String =
                NormalizeLookupText(
                    rule.MakerKeyword)
            If String.IsNullOrWhiteSpace(normalizedRuleMaker) OrElse
               Not normalizedMaker.Contains(
                   normalizedRuleMaker,
                   StringComparison.OrdinalIgnoreCase) Then
                Continue For
            End If
            If Not SpecContainsAnyAlias(
                spec,
                rule.SpecAliases) Then
                Continue For
            End If
            Return rule.HoleSize
        Next
        Return "-"
    End Function
    Private Shared Function NormalizeLookupText(
        value As String
    ) As String
        If String.IsNullOrWhiteSpace(value) Then
            Return String.Empty
        End If
        Dim builder As New StringBuilder()
        For Each character As Char _
            In value.Trim().ToUpperInvariant()
            If Char.IsLetterOrDigit(character) Then
                builder.Append(character)
            End If
        Next
        Return builder.ToString()
    End Function
    Private Shared Function SpecContainsAnyAlias(
        spec As String,
        specAliases As String()
    ) As Boolean
        If String.IsNullOrWhiteSpace(spec) OrElse
           specAliases Is Nothing OrElse
           specAliases.Length = 0 Then
            Return False
        End If
        Dim normalizedSpec As String =
            NormalizeSpecText(spec)
        For Each specAlias As String _
            In specAliases
            Dim normalizedAlias As String =
                NormalizeSpecText(specAlias)
            If String.IsNullOrWhiteSpace(normalizedAlias) Then
                Continue For
            End If
            If normalizedSpec.Contains(
                normalizedAlias,
                StringComparison.OrdinalIgnoreCase) Then
                Return True
            End If
        Next
        Return False
    End Function
    Private Shared Function NormalizeSpecText(
        value As String
    ) As String
        If String.IsNullOrWhiteSpace(value) Then
            Return String.Empty
        End If
        Return value.
            Trim().
            ToUpperInvariant().
            Replace(" ", String.Empty).
            Replace("　", String.Empty).
            Replace("″", """").
            Replace("”", """").
            Replace("“", """")
    End Function
#End Region
#Region "결과 문자열 작성"
    Private Function BuildNoInterferenceReport(
        bodyAssemblyFileName As String
    ) As String
        Dim builder As New StringBuilder()
        builder.AppendLine(
            "Body Assembly  : " &
            bodyAssemblyFileName)
        builder.AppendLine()
        builder.AppendLine(
            "간섭 항목 : 없음")
        Return builder.ToString()
    End Function
    Private Function BuildInterferenceReportText(
        bodyAssemblyFileName As String,
        interferenceParts As List(Of InterferencePartInfo)
    ) As String
        Dim builder As New StringBuilder()
        builder.AppendLine(
            "Body Assembly  : " &
            bodyAssemblyFileName)
        builder.AppendLine()
        builder.AppendLine(
            "간섭 항목 : " &
            interferenceParts.Count.ToString() &
            "개")
        builder.AppendLine(
            New String("-"c, 65))
        For index As Integer = 0 _
            To interferenceParts.Count - 1
            Dim item As InterferencePartInfo =
                interferenceParts(index)
            builder.AppendLine()
            builder.AppendLine(
                "[" &
                (index + 1).ToString() &
                "]")
            builder.AppendLine(
                "파일명    : " &
                item.FileName)
            builder.AppendLine(
                "Maker     : " &
                item.Maker)
            builder.AppendLine(
                "Part Name : " &
                item.PartName)
            builder.AppendLine(
                "Parts No  : " &
                item.PartsNo)
            builder.AppendLine(
                "Spec      : " &
                item.Spec)
            builder.AppendLine(
                "HOLE SIZE : " &
                item.HoleSize)
            If index <
               interferenceParts.Count - 1 Then
                builder.AppendLine()
                builder.AppendLine(
                    New String("-"c, 65))
            End If
        Next
        Return builder.ToString()
    End Function
    Private Function BuildHoleCreationSummaryText(
    summary As HoleCreationSummary
) As String
        If summary Is Nothing Then
            Return String.Empty
        End If
        Dim builder As New StringBuilder()
        builder.AppendLine()
        builder.AppendLine()
        builder.AppendLine(
        New String("="c, 65))
        builder.AppendLine(
        "자동 타공 결과")
        builder.AppendLine(
        New String("-"c, 65))
        builder.AppendLine(
        "타공 그룹        : " &
        summary.RequestedGroupCount.ToString() &
        "개")
        builder.AppendLine(
        "생성 Hole Feature: " &
        summary.CreatedFeatureCount.ToString() &
        "개")
        builder.AppendLine(
        "생성 구멍 중심   : " &
        summary.CreatedCenterCount.ToString() &
        "개")
        builder.AppendLine(
        "HOLE SIZE 제외   : " &
        summary.SkippedNoHoleSizeCount.ToString() &
        "건")
        builder.AppendLine(
        "객체 원점 미확인 : " &
        summary.SkippedNoOriginPointCount.ToString() &
        "건")
        builder.AppendLine(
        "시작 평면 미확인 : " &
        summary.SkippedNoPlanarFaceCount.ToString() &
        "건")
        builder.AppendLine(
        "생성 실패 그룹   : " &
        summary.FailedGroupCount.ToString() &
        "개")
        builder.AppendLine(
        "기존 Hole 이동   : " &
        summary.UpdatedExistingCenterCount.ToString() &
        "개")
        builder.AppendLine(
        "기존 Hole 동일   : " &
        summary.UnchangedExistingCenterCount.ToString() &
        "개")
        builder.AppendLine(
        "기존 Hole 삭제   : " &
        summary.DeletedExistingCenterCount.ToString() &
        "개")
        builder.AppendLine(
        "삭제 Hole Feature: " &
        summary.DeletedExistingFeatureCount.ToString() &
        "개")
        builder.AppendLine(
        "연결정보 실패    : " &
        summary.LinkWriteFailureCount.ToString() &
        "개")
        If summary.FailureMessages.Count > 0 Then
            builder.AppendLine()
            builder.AppendLine(
            "[생성 실패 상세]")
            For Each failureMessage As String _
        In summary.FailureMessages
                builder.AppendLine(
                "- " &
                failureMessage)
            Next
        End If
        Return builder.ToString()
    End Function
#End Region
#Region "간섭 결과 알림창"
    Private Sub ShowInterferenceResultDialog(
        reportText As String
    )
        Using resultForm As New WinForms.Form()
            resultForm.Text =
                "Perforation - 간섭 검사 결과"
            resultForm.StartPosition =
                WinForms.FormStartPosition.CenterParent
            resultForm.FormBorderStyle =
                WinForms.FormBorderStyle.FixedDialog
            resultForm.MaximizeBox = False
            resultForm.MinimizeBox = False
            resultForm.ShowInTaskbar = False
            resultForm.BackColor =
                TitleBackColor
            resultForm.ForeColor =
                Drawing.Color.White
            resultForm.ClientSize =
                New Drawing.Size(
                    650,
                    500)
            Dim resultTextBox As New WinForms.TextBox()
            resultTextBox.Dock =
                WinForms.DockStyle.Fill
            resultTextBox.Multiline = True
            resultTextBox.ReadOnly = True
            resultTextBox.ScrollBars =
                WinForms.ScrollBars.Both
            resultTextBox.WordWrap = False
            resultTextBox.BackColor =
                ResultBackColor
            resultTextBox.ForeColor =
                Drawing.Color.White
            resultTextBox.BorderStyle =
                WinForms.BorderStyle.FixedSingle
            resultTextBox.Font =
                New Drawing.Font(
                    "맑은 고딕",
                    9.75F,
                    Drawing.FontStyle.Regular)
            resultTextBox.Text =
                If(
                    reportText,
                    String.Empty)
            resultTextBox.SelectionStart = 0
            resultTextBox.SelectionLength = 0
            Dim bottomPanel As New WinForms.Panel()
            bottomPanel.Dock =
                WinForms.DockStyle.Bottom
            bottomPanel.Height = 52
            bottomPanel.Padding =
                New WinForms.Padding(
                    0,
                    10,
                    12,
                    10)
            bottomPanel.BackColor =
                TitleBackColor
            Dim confirmButton As New WinForms.Button()
            confirmButton.Text = "확인"
            confirmButton.Dock =
                WinForms.DockStyle.Right
            confirmButton.Width = 90
            confirmButton.BackColor =
                ButtonBackColor
            confirmButton.ForeColor =
                Drawing.Color.White
            confirmButton.FlatStyle =
                WinForms.FlatStyle.Flat
            confirmButton.FlatAppearance.BorderSize = 0
            confirmButton.FlatAppearance.MouseOverBackColor =
                ButtonBackColor
            confirmButton.FlatAppearance.MouseDownBackColor =
                Drawing.Color.FromArgb(
                    69,
                    77,
                    91)
            confirmButton.Font =
                New Drawing.Font(
                    "맑은 고딕",
                    9.75F,
                    Drawing.FontStyle.Regular)
            confirmButton.DialogResult =
                WinForms.DialogResult.OK
            Dim copyButton As New WinForms.Button()
            copyButton.Text = "진단 로그 복사"
            copyButton.Visible = ENABLE_PERFORATION_DIAGNOSTIC
            copyButton.Dock = WinForms.DockStyle.Right
            copyButton.Width = 140
            copyButton.BackColor = ButtonBackColor
            copyButton.ForeColor = Drawing.Color.White
            copyButton.FlatStyle = WinForms.FlatStyle.Flat
            copyButton.FlatAppearance.BorderSize = 0
            copyButton.Font =
                New Drawing.Font(
                    "맑은 고딕",
                    9.75F,
                    Drawing.FontStyle.Regular)
            AddHandler copyButton.Click,
                Sub()
                    Try
                        WinForms.Clipboard.SetText(resultTextBox.Text)
                        copyButton.Text = "복사 완료"
                    Catch ex As Exception
                        WinForms.MessageBox.Show(
                            resultForm,
                            "클립보드 복사 실패: " & ex.Message,
                            "Perforation",
                            WinForms.MessageBoxButtons.OK,
                            WinForms.MessageBoxIcon.Warning)
                    End Try
                End Sub
            bottomPanel.Controls.Add(copyButton)
            bottomPanel.Controls.Add(confirmButton)
            resultForm.Controls.Add(
                resultTextBox)
            resultForm.Controls.Add(
                bottomPanel)
            resultForm.AcceptButton =
                confirmButton
            resultForm.CancelButton =
                confirmButton
            resultForm.ShowDialog(Me)
        End Using
    End Sub
#End Region
End Class