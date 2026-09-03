<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PerforationForm
    Inherits System.Windows.Forms.Form

    'Form은 Dispose를 재정의하여 구성 요소 목록을 정리합니다.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Windows Form 디자이너에 필요합니다.
    Private components As System.ComponentModel.IContainer

    '참고: 다음 프로시저는 Windows Form 디자이너에 필요합니다.
    '수정하려면 Windows Form 디자이너를 사용하십시오.  
    '코드 편집기에서는 수정하지 마세요.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(PerforationForm))
        pnlTitle = New System.Windows.Forms.Panel()
        lblClose = New System.Windows.Forms.Label()
        lblTitle = New System.Windows.Forms.Label()
        logoBox = New System.Windows.Forms.PictureBox()
        chb = New System.Windows.Forms.Button()
        pnlTitle.SuspendLayout()
        CType(logoBox, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlTitle
        ' 
        pnlTitle.Controls.Add(lblClose)
        pnlTitle.Controls.Add(lblTitle)
        pnlTitle.Controls.Add(logoBox)
        pnlTitle.Dock = System.Windows.Forms.DockStyle.Top
        pnlTitle.Font = New System.Drawing.Font("맑은 고딕", 10F)
        pnlTitle.Location = New System.Drawing.Point(0, 0)
        pnlTitle.Name = "pnlTitle"
        pnlTitle.Size = New System.Drawing.Size(176, 28)
        pnlTitle.TabIndex = 0
        ' 
        ' lblClose
        ' 
        lblClose.BackColor = Drawing.Color.Transparent
        lblClose.Cursor = System.Windows.Forms.Cursors.Hand
        lblClose.Dock = System.Windows.Forms.DockStyle.Right
        lblClose.Font = New System.Drawing.Font("맑은 고딕", 11.25F, Drawing.FontStyle.Regular, Drawing.GraphicsUnit.Point, CByte(129))
        lblClose.ForeColor = Drawing.Color.Gainsboro
        lblClose.Location = New System.Drawing.Point(148, 0)
        lblClose.Name = "lblClose"
        lblClose.Size = New System.Drawing.Size(28, 28)
        lblClose.TabIndex = 4
        lblClose.Text = "X"
        lblClose.TextAlign = Drawing.ContentAlignment.MiddleCenter
        ' 
        ' lblTitle
        ' 
        lblTitle.BackColor = Drawing.Color.Transparent
        lblTitle.Dock = System.Windows.Forms.DockStyle.Fill
        lblTitle.ForeColor = Drawing.Color.White
        lblTitle.Location = New System.Drawing.Point(34, 0)
        lblTitle.Name = "lblTitle"
        lblTitle.Padding = New System.Windows.Forms.Padding(3, 0, 0, 0)
        lblTitle.Size = New System.Drawing.Size(142, 28)
        lblTitle.TabIndex = 1
        lblTitle.Text = "Perforation"
        lblTitle.TextAlign = Drawing.ContentAlignment.MiddleLeft
        ' 
        ' logoBox
        ' 
        logoBox.BackColor = Drawing.Color.Transparent
        logoBox.Dock = System.Windows.Forms.DockStyle.Left
        logoBox.Image = CType(resources.GetObject("logoBox.Image"), Drawing.Image)
        logoBox.Location = New System.Drawing.Point(0, 0)
        logoBox.Name = "logoBox"
        logoBox.Size = New System.Drawing.Size(34, 28)
        logoBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        logoBox.TabIndex = 0
        logoBox.TabStop = False
        ' 
        ' chb
        ' 
        chb.BackColor = Drawing.Color.FromArgb(CByte(78), CByte(86), CByte(100))
        chb.FlatAppearance.BorderSize = 0
        chb.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        chb.Font = New System.Drawing.Font("맑은 고딕", 9.75F, Drawing.FontStyle.Regular, Drawing.GraphicsUnit.Point, CByte(129))
        chb.ForeColor = Drawing.Color.White
        chb.Location = New System.Drawing.Point(13, 55)
        chb.Name = "chb"
        chb.Size = New System.Drawing.Size(150, 50)
        chb.TabIndex = 1
        chb.Text = "Body selection"
        chb.UseVisualStyleBackColor = False
        ' 
        ' PerforationForm
        ' 
        AutoScaleDimensions = New System.Drawing.SizeF(7F, 15F)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        BackColor = Drawing.Color.FromArgb(CByte(59), CByte(67), CByte(83))
        ClientSize = New System.Drawing.Size(176, 175)
        Controls.Add(chb)
        Controls.Add(pnlTitle)
        ForeColor = Drawing.Color.Gainsboro
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        MaximizeBox = False
        MdiChildrenMinimizedAnchorBottom = False
        MinimizeBox = False
        Name = "PerforationForm"
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Text = "Perforation"
        pnlTitle.ResumeLayout(False)
        CType(logoBox, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlTitle As System.Windows.Forms.Panel
    Friend WithEvents logoBox As System.Windows.Forms.PictureBox
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents lblClose As System.Windows.Forms.Label
    Friend WithEvents chb As System.Windows.Forms.Button
End Class
