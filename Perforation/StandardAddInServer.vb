Imports System.Runtime.InteropServices
Imports Inventor
Imports Drawing = System.Drawing
Imports WinForms = System.Windows.Forms

Namespace Perforation

    ' =============================================================
    ' Inventor가 Perforation Add-In을 로드할 때 사용하는 진입 클래스
    '
    ' 아래 GUID는 .addin 파일의
    ' ClassId 및 ClientId와 반드시 같아야 합니다.
    ' =============================================================
    <ComVisible(True),
     ProgId("Perforation.StandardAddInServer"),
     Guid("60FE0CCA-1C0E-4401-AF13-55949BF972FE")>
    Public Class StandardAddInServer

        Implements Inventor.ApplicationAddInServer

        ' Inventor 리본 UI 초기화 이벤트
        Private WithEvents m_uiEvents As UserInterfaceEvents

        ' Perforation 리본 버튼
        Private m_perforationButton As ButtonDefinition

        ' Perforation 폼을 하나만 유지하기 위한 변수
        Private m_form As PerforationForm

        ' Inventor 버튼에 전달할 16×16 및 32×32 이미지입니다.
        '
        ' 지역변수로만 만들면 COM 버튼이 사용하는 도중
        ' .NET 가비지 컬렉션에 의해 정리될 수 있으므로
        ' Add-In이 종료될 때까지 필드로 유지합니다.
        Private m_smallIconImage As Drawing.Bitmap
        Private m_largeIconImage As Drawing.Bitmap

        ' Inventor가 실제로 사용하는 IPictureDisp 아이콘입니다.
        Private m_smallIcon As Object
        Private m_largeIcon As Object

        ' -------------------------------------------------------------
        ' CreateSupport와 같은 공용 HYE Piping 탭을 사용합니다.
        ' -------------------------------------------------------------
        Private Const TAB_DISPLAY As String = "HYE Piping"
        Private Const TAB_INTERNAL As String = "id_hyePiping"

        ' CreateSupport와 같은 Auto 패널을 사용합니다.
        Private Const PANEL_DISPLAY As String = "Auto"
        Private Const PANEL_INTERNAL As String = "id_Auto"

        ' Perforation 전용 버튼 정보
        Private Const BTN_DISPLAY As String = "Perforation"
        Private Const BTN_INTERNAL As String = "hye.PerforationButton.v1"

#Region "ApplicationAddInServer"

        ' =============================================================
        ' Inventor가 Add-In을 로드할 때 호출됩니다.
        ' =============================================================
        Public Sub Activate(
            addInSiteObject As ApplicationAddInSite,
            firstTime As Boolean
        ) Implements ApplicationAddInServer.Activate

            Try
                ' 현재 실행 중인 Inventor Application을 저장합니다.
                Globals.g_inventorApplication =
                    addInSiteObject.Application

                If Globals.g_inventorApplication Is Nothing Then
                    Throw New InvalidOperationException(
                        "Inventor Application 객체를 가져오지 못했습니다.")
                End If

                ' 리본 UI 초기화 이벤트를 연결합니다.
                m_uiEvents =
                    Globals.g_inventorApplication.
                    UserInterfaceManager.
                    UserInterfaceEvents

                Dim commandManager As CommandManager =
                    Globals.g_inventorApplication.CommandManager

                Dim controlDefinitions As ControlDefinitions =
                    commandManager.ControlDefinitions

                ' 같은 내부 ID의 버튼이 이미 있는지 검색합니다.
                m_perforationButton =
                    FindButtonDefinition(
                        controlDefinitions,
                        BTN_INTERNAL)

                ' 버튼이 없을 때만 새로 생성합니다.
                If m_perforationButton Is Nothing Then

                    ' Visual Studio 리소스에 등록된 PMUICON을 읽고,
                    ' Inventor 버튼용 16×16 및 32×32 아이콘으로 만듭니다.
                    CreatePerforationButtonIcons()

                    m_perforationButton =
                        controlDefinitions.AddButtonDefinition(
                            DisplayName:=BTN_DISPLAY,
                            InternalName:=BTN_INTERNAL,
                            Classification:=CommandTypesEnum.kShapeEditCmdType,
                            ClientId:=Globals.AddInClientID(),
                            DescriptionText:="BODY Assembly 자동 타공 도구",
                            ToolTipText:="Perforation",
                            StandardIcon:=m_smallIcon,
                            LargeIcon:=m_largeIcon)

                End If

                If m_perforationButton Is Nothing Then
                    Throw New InvalidOperationException(
                        "Perforation 버튼 정의를 생성하지 못했습니다.")
                End If

                ' 중복 이벤트 연결을 방지합니다.
                Try
                    RemoveHandler m_perforationButton.OnExecute,
                        AddressOf PerforationButton_OnExecute
                Catch
                End Try

                AddHandler m_perforationButton.OnExecute,
                    AddressOf PerforationButton_OnExecute

                ' Part와 Assembly 리본에 버튼을 추가합니다.
                AddToUserInterface()

            Catch ex As Exception

                WinForms.MessageBox.Show(
                    "Perforation Add-In 활성화 중 오류가 발생했습니다." &
                    vbCrLf &
                    vbCrLf &
                    ex.Message,
                    "Perforation",
                    WinForms.MessageBoxButtons.OK,
                    WinForms.MessageBoxIcon.Error)

            End Try

        End Sub

        ' =============================================================
        ' Inventor 종료 또는 Add-In 언로드 시 호출됩니다.
        ' =============================================================
        Public Sub Deactivate() _
            Implements ApplicationAddInServer.Deactivate

            Try
                If m_perforationButton IsNot Nothing Then

                    Try
                        RemoveHandler m_perforationButton.OnExecute,
                            AddressOf PerforationButton_OnExecute
                    Catch
                    End Try

                    m_perforationButton = Nothing

                End If

                m_uiEvents = Nothing

                If m_form IsNot Nothing Then

                    Try
                        RemoveHandler m_form.FormClosed,
                            AddressOf PerforationForm_FormClosed
                    Catch
                    End Try

                    Try
                        m_form.Close()
                    Catch
                    End Try

                    Try
                        m_form.Dispose()
                    Catch
                    End Try

                    m_form = Nothing

                End If

                ' 버튼 정의를 해제한 다음
                ' .NET 쪽에서 보관하던 이미지 자원을 정리합니다.
                DisposePerforationButtonIcons()

                Globals.g_inventorApplication = Nothing

            Catch
                ' Inventor 종료 중에는 별도 오류창을 표시하지 않습니다.
            End Try

        End Sub

        Public ReadOnly Property Automation As Object _
            Implements ApplicationAddInServer.Automation

            Get
                Return Nothing
            End Get

        End Property

        Public Sub ExecuteCommand(commandID As Integer) _
            Implements ApplicationAddInServer.ExecuteCommand

        End Sub

#End Region

#Region "리본 아이콘"

        ' =============================================================
        ' Visual Studio 리소스의 PMUICON을 읽어
        ' Inventor 리본 버튼용 아이콘을 생성합니다.
        '
        ' 지원 형식:
        '   - PNG, BMP 등의 System.Drawing.Image
        '   - ICO 형식의 System.Drawing.Icon
        ' =============================================================
        Private Sub CreatePerforationButtonIcons()

            ' 이전에 생성된 이미지가 남아 있다면 먼저 정리합니다.
            DisposePerforationButtonIcons()

            Dim resourceObject As Object = Nothing
            Dim sourceImage As Drawing.Image = Nothing
            Dim convertedIconImage As Drawing.Bitmap = Nothing

            Try
                ' 문자열로 리소스를 가져오므로 리소스가 아직 등록되지 않아도
                ' 빌드 오류 대신 실행 시 명확한 오류를 표시할 수 있습니다.
                resourceObject =
                    My.Resources.Resource1.ResourceManager.GetObject(
                        "PMUICON")

                If resourceObject Is Nothing Then
                    Throw New InvalidOperationException(
                        "프로젝트 리소스에서 PMUICON을 찾을 수 없습니다." &
                        vbCrLf &
                        "프로젝트 속성 → 리소스 → 이미지에서 " &
                        "PMUICON을 등록해 주세요.")
                End If

                ' PNG, BMP 등 일반 이미지인 경우입니다.
                sourceImage =
                    TryCast(
                        resourceObject,
                        Drawing.Image)

                ' ICO 리소스로 등록된 경우 Bitmap으로 변환합니다.
                If sourceImage Is Nothing Then

                    Dim sourceIcon As Drawing.Icon =
                        TryCast(
                            resourceObject,
                            Drawing.Icon)

                    If sourceIcon IsNot Nothing Then

                        convertedIconImage =
                            sourceIcon.ToBitmap()

                        sourceImage =
                            convertedIconImage

                    End If

                End If

                If sourceImage Is Nothing Then
                    Throw New InvalidOperationException(
                        "PMUICON 리소스가 지원되는 이미지 형식이 아닙니다." &
                        vbCrLf &
                        "투명 배경 PNG 또는 ICO 파일을 사용해 주세요.")
                End If

                ' Inventor 표준 아이콘 크기인 16×16 이미지를 만듭니다.
                m_smallIconImage =
                    CreateScaledIconBitmap(
                        sourceImage,
                        16,
                        16)

                ' Inventor 큰 버튼용 32×32 이미지를 만듭니다.
                m_largeIconImage =
                    CreateScaledIconBitmap(
                        sourceImage,
                        32,
                        32)

                ' .NET Bitmap을 Inventor가 사용하는 IPictureDisp로 변환합니다.
                m_smallIcon =
                    PictureDispConverter.ToIPictureDisp(
                        m_smallIconImage)

                m_largeIcon =
                    PictureDispConverter.ToIPictureDisp(
                        m_largeIconImage)

                If m_smallIcon Is Nothing OrElse
                   m_largeIcon Is Nothing Then

                    Throw New InvalidOperationException(
                        "PMUICON을 Inventor 리본 아이콘 형식으로 " &
                        "변환하지 못했습니다.")

                End If

            Finally
                ' ICO를 Bitmap으로 임시 변환한 경우에만 정리합니다.
                '
                ' PNG와 BMP는 My.Resources에서 관리하므로
                ' 여기서 직접 Dispose하지 않습니다.
                If convertedIconImage IsNot Nothing Then
                    convertedIconImage.Dispose()
                    convertedIconImage = Nothing
                End If

            End Try

        End Sub

        ' =============================================================
        ' 원본 이미지를 지정한 크기의 투명 Bitmap으로 변환합니다.
        ' =============================================================
        Private Function CreateScaledIconBitmap(
            sourceImage As Drawing.Image,
            targetWidth As Integer,
            targetHeight As Integer
        ) As Drawing.Bitmap

            If sourceImage Is Nothing Then
                Throw New ArgumentNullException(
                    NameOf(sourceImage))
            End If

            If targetWidth <= 0 OrElse targetHeight <= 0 Then
                Throw New ArgumentOutOfRangeException(
                    NameOf(targetWidth),
                    "아이콘 크기는 0보다 커야 합니다.")
            End If

            Dim resultBitmap As New Drawing.Bitmap(
                targetWidth,
                targetHeight,
                Drawing.Imaging.PixelFormat.Format32bppArgb)

            Try
                Using graphics As Drawing.Graphics =
                    Drawing.Graphics.FromImage(resultBitmap)

                    ' 투명 배경을 유지합니다.
                    graphics.Clear(
                        Drawing.Color.Transparent)

                    ' 축소 시 아이콘의 외곽선이 거칠어지는 것을 줄입니다.
                    graphics.CompositingMode =
                        Drawing.Drawing2D.CompositingMode.SourceOver

                    graphics.CompositingQuality =
                        Drawing.Drawing2D.CompositingQuality.HighQuality

                    graphics.InterpolationMode =
                        Drawing.Drawing2D.InterpolationMode.HighQualityBicubic

                    graphics.SmoothingMode =
                        Drawing.Drawing2D.SmoothingMode.HighQuality

                    graphics.PixelOffsetMode =
                        Drawing.Drawing2D.PixelOffsetMode.HighQuality

                    graphics.DrawImage(
                        sourceImage,
                        New Drawing.Rectangle(
                            0,
                            0,
                            targetWidth,
                            targetHeight))

                End Using

                Return resultBitmap

            Catch
                resultBitmap.Dispose()
                Throw
            End Try

        End Function

        ' =============================================================
        ' Add-In 종료 시 아이콘 관련 .NET 자원을 정리합니다.
        ' =============================================================
        Private Sub DisposePerforationButtonIcons()

            ' IPictureDisp는 Inventor COM 객체가 참조할 수 있으므로
            ' Marshal.FinalReleaseComObject를 강제로 호출하지 않습니다.
            m_smallIcon = Nothing
            m_largeIcon = Nothing

            If m_smallIconImage IsNot Nothing Then

                Try
                    m_smallIconImage.Dispose()
                Catch
                End Try

                m_smallIconImage = Nothing

            End If

            If m_largeIconImage IsNot Nothing Then

                Try
                    m_largeIconImage.Dispose()
                Catch
                End Try

                m_largeIconImage = Nothing

            End If

        End Sub

        ' =============================================================
        ' System.Drawing.Image를 Inventor에서 사용하는
        ' stdole.IPictureDisp 형식으로 변환합니다.
        ' =============================================================
        Private NotInheritable Class PictureDispConverter

            Inherits WinForms.AxHost

            Private Sub New()
                MyBase.New(String.Empty)
            End Sub

            ''' <summary>
            ''' .NET Image를 Inventor 리본 버튼이 받을 수 있는
            ''' COM Picture 객체로 변환합니다.
            ''' </summary>
            Public Shared Function ToIPictureDisp(
        image As Drawing.Image
    ) As Object

                If image Is Nothing Then
                    Return Nothing
                End If

                ' AddButtonDefinition의 아이콘 매개변수 형식은 Object이므로
                ' stdole.IPictureDisp로 직접 캐스팅하지 않습니다.
                Return GetIPictureDispFromPicture(image)

            End Function

        End Class

#End Region

#Region "리본 UI"

        ' =============================================================
        ' Part 및 Assembly 리본에 Perforation 버튼을 추가합니다.
        ' =============================================================
        Private Sub AddToUserInterface()

            If Globals.g_inventorApplication Is Nothing Then
                Return
            End If

            Dim uiManager As UserInterfaceManager =
                Globals.g_inventorApplication.UserInterfaceManager

            ' Part 환경
            Try
                Dim partRibbon As Ribbon =
                    uiManager.Ribbons.Item("Part")

                Dim hyeTab As RibbonTab =
                    GetOrCreateTab(
                        partRibbon,
                        TAB_DISPLAY,
                        TAB_INTERNAL)

                Dim autoPanel As RibbonPanel =
                    GetOrCreatePanel(
                        hyeTab,
                        PANEL_DISPLAY,
                        PANEL_INTERNAL)

                AddButtonIfMissing(
                    autoPanel,
                    m_perforationButton)

            Catch ex As Exception

                WinForms.MessageBox.Show(
                    "Part 리본에 Perforation 버튼을 추가하지 못했습니다." &
                    vbCrLf &
                    ex.Message,
                    "Perforation",
                    WinForms.MessageBoxButtons.OK,
                    WinForms.MessageBoxIcon.Warning)

            End Try

            ' Assembly 환경
            Try
                Dim assemblyRibbon As Ribbon =
                    uiManager.Ribbons.Item("Assembly")

                Dim hyeTab As RibbonTab =
                    GetOrCreateTab(
                        assemblyRibbon,
                        TAB_DISPLAY,
                        TAB_INTERNAL)

                Dim autoPanel As RibbonPanel =
                    GetOrCreatePanel(
                        hyeTab,
                        PANEL_DISPLAY,
                        PANEL_INTERNAL)

                AddButtonIfMissing(
                    autoPanel,
                    m_perforationButton)

            Catch ex As Exception

                WinForms.MessageBox.Show(
                    "Assembly 리본에 Perforation 버튼을 추가하지 못했습니다." &
                    vbCrLf &
                    ex.Message,
                    "Perforation",
                    WinForms.MessageBoxButtons.OK,
                    WinForms.MessageBoxIcon.Warning)

            End Try

        End Sub

        ' 같은 InternalName의 버튼 정의를 안전하게 검색합니다.
        Private Function FindButtonDefinition(
            controlDefinitions As ControlDefinitions,
            internalName As String
        ) As ButtonDefinition

            If controlDefinitions Is Nothing Then
                Return Nothing
            End If

            If String.IsNullOrWhiteSpace(internalName) Then
                Return Nothing
            End If

            Try
                For Each controlDefinition As ControlDefinition _
                    In controlDefinitions

                    Try
                        If controlDefinition Is Nothing Then
                            Continue For
                        End If

                        If String.Equals(
                            controlDefinition.InternalName,
                            internalName,
                            StringComparison.OrdinalIgnoreCase) Then

                            Return TryCast(
                                controlDefinition,
                                ButtonDefinition)

                        End If

                    Catch
                    End Try

                Next

            Catch
            End Try

            Return Nothing

        End Function

        ' 기존 탭을 반환하고, 없으면 새로 생성합니다.
        Private Function GetOrCreateTab(
            ribbon As Ribbon,
            displayName As String,
            internalName As String
        ) As RibbonTab

            For Each ribbonTab As RibbonTab In ribbon.RibbonTabs

                If String.Equals(
                    ribbonTab.InternalName,
                    internalName,
                    StringComparison.OrdinalIgnoreCase) Then

                    Return ribbonTab

                End If

            Next

            Return ribbon.RibbonTabs.Add(
                displayName,
                internalName,
                Globals.AddInClientID())

        End Function

        ' 기존 패널을 반환하고, 없으면 새로 생성합니다.
        Private Function GetOrCreatePanel(
            ribbonTab As RibbonTab,
            displayName As String,
            internalName As String
        ) As RibbonPanel

            For Each ribbonPanel As RibbonPanel _
                In ribbonTab.RibbonPanels

                If String.Equals(
                    ribbonPanel.InternalName,
                    internalName,
                    StringComparison.OrdinalIgnoreCase) Then

                    Return ribbonPanel

                End If

            Next

            Return ribbonTab.RibbonPanels.Add(
                displayName,
                internalName,
                Globals.AddInClientID())

        End Function

        ' 같은 버튼이 패널에 없을 때만 추가합니다.
        Private Sub AddButtonIfMissing(
            ribbonPanel As RibbonPanel,
            buttonDefinition As ButtonDefinition
        )

            If ribbonPanel Is Nothing Then
                Return
            End If

            If buttonDefinition Is Nothing Then
                Return
            End If

            For Each commandControl As CommandControl _
                In ribbonPanel.CommandControls

                If String.Equals(
                    commandControl.InternalName,
                    buttonDefinition.InternalName,
                    StringComparison.OrdinalIgnoreCase) Then

                    Return

                End If

            Next

            Try
                ribbonPanel.CommandControls.AddButton(
                    buttonDefinition,
                    True,
                    True)

            Catch
                ribbonPanel.CommandControls.AddButton(
                    buttonDefinition)
            End Try

        End Sub

        ' 사용자가 Inventor 리본을 초기화하면 버튼을 복구합니다.
        Private Sub UiEvents_OnResetRibbonInterface(
            context As NameValueMap
        ) Handles m_uiEvents.OnResetRibbonInterface

            AddToUserInterface()

        End Sub

#End Region

#Region "버튼 실행"

        ' =============================================================
        ' Perforation 리본 버튼을 눌렀을 때 폼을 엽니다.
        ' =============================================================
        Private Sub PerforationButton_OnExecute(
            context As NameValueMap
        )

            Try
                If Globals.g_inventorApplication Is Nothing Then
                    Return
                End If

                ' 폼이 없거나 종료된 경우에만 새로 생성합니다.
                If m_form Is Nothing OrElse m_form.IsDisposed Then

                    m_form = New PerforationForm()

                    AddHandler m_form.FormClosed,
                        AddressOf PerforationForm_FormClosed

                End If

                ' 최소화 상태면 정상 상태로 복구합니다.
                If m_form.WindowState =
                    WinForms.FormWindowState.Minimized Then

                    m_form.WindowState =
                        WinForms.FormWindowState.Normal

                End If

                If Not m_form.Visible Then

                    ' Inventor 메인 창을 폼의 Owner로 지정합니다.
                    Dim inventorHandle As New IntPtr(
                        CLng(
                            Globals.g_inventorApplication.
                            MainFrameHWND))

                    Dim inventorOwner As New Globals.WindowWrapper(
                        inventorHandle)

                    m_form.Show(inventorOwner)

                Else
                    m_form.BringToFront()
                End If

                m_form.Activate()

            Catch ex As Exception

                WinForms.MessageBox.Show(
                    "Perforation 폼을 여는 중 오류가 발생했습니다." &
                    vbCrLf &
                    vbCrLf &
                    ex.Message,
                    "Perforation",
                    WinForms.MessageBoxButtons.OK,
                    WinForms.MessageBoxIcon.Error)

            End Try

        End Sub

        ' 폼이 닫히면 기존 폼 참조를 제거합니다.
        Private Sub PerforationForm_FormClosed(
            sender As Object,
            e As WinForms.FormClosedEventArgs
        )

            m_form = Nothing

        End Sub

#End Region

    End Class

End Namespace

' =================================================================
' Add-In 전체에서 공유하는 Inventor Application과 ClientId
' =================================================================
Public Module Globals

    Public g_inventorApplication As Inventor.Application

    ' StandardAddInServer 클래스에 설정한 GUID를 반환합니다.
    Public Function AddInClientID() As String

        Try
            Dim serverType As Type =
                GetType(Perforation.StandardAddInServer)

            Dim attributes() As Object =
                serverType.GetCustomAttributes(
                    GetType(GuidAttribute),
                    False)

            If attributes Is Nothing OrElse
               attributes.Length = 0 Then

                Return String.Empty

            End If

            Dim guidAttribute As GuidAttribute =
                DirectCast(
                    attributes(0),
                    GuidAttribute)

            Return "{" & guidAttribute.Value & "}"

        Catch
            Return String.Empty
        End Try

    End Function

    ' Inventor 메인 창을 WinForms Owner로 지정하기 위한 래퍼입니다.
    Public Class WindowWrapper

        Implements WinForms.IWin32Window

        Private ReadOnly m_handle As IntPtr

        Public Sub New(handle As IntPtr)
            m_handle = handle
        End Sub

        Public ReadOnly Property Handle As IntPtr _
            Implements WinForms.IWin32Window.Handle

            Get
                Return m_handle
            End Get

        End Property

    End Class

End Module