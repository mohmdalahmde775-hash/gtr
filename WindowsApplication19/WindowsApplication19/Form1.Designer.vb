<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.ClockToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DateToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.NowToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MonthdateToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.YeardataToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.WeekdayToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TimeToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.الوقتالحاليToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SeconddataToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MiinutedataToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(24, 24)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ClockToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(1356, 33)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'ClockToolStripMenuItem
        '
        Me.ClockToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.DateToolStripMenuItem, Me.TimeToolStripMenuItem})
        Me.ClockToolStripMenuItem.Name = "ClockToolStripMenuItem"
        Me.ClockToolStripMenuItem.Size = New System.Drawing.Size(67, 29)
        Me.ClockToolStripMenuItem.Text = "Clock"
        '
        'DateToolStripMenuItem
        '
        Me.DateToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.NowToolStripMenuItem, Me.MonthdateToolStripMenuItem, Me.YeardataToolStripMenuItem, Me.WeekdayToolStripMenuItem})
        Me.DateToolStripMenuItem.Name = "DateToolStripMenuItem"
        Me.DateToolStripMenuItem.Size = New System.Drawing.Size(210, 30)
        Me.DateToolStripMenuItem.Text = "Date"
        '
        'NowToolStripMenuItem
        '
        Me.NowToolStripMenuItem.Name = "NowToolStripMenuItem"
        Me.NowToolStripMenuItem.Size = New System.Drawing.Size(168, 30)
        Me.NowToolStripMenuItem.Text = "Now"
        '
        'MonthdateToolStripMenuItem
        '
        Me.MonthdateToolStripMenuItem.Name = "MonthdateToolStripMenuItem"
        Me.MonthdateToolStripMenuItem.Size = New System.Drawing.Size(168, 30)
        Me.MonthdateToolStripMenuItem.Text = "Month"
        '
        'YeardataToolStripMenuItem
        '
        Me.YeardataToolStripMenuItem.Name = "YeardataToolStripMenuItem"
        Me.YeardataToolStripMenuItem.Size = New System.Drawing.Size(168, 30)
        Me.YeardataToolStripMenuItem.Text = "Year"
        '
        'WeekdayToolStripMenuItem
        '
        Me.WeekdayToolStripMenuItem.Name = "WeekdayToolStripMenuItem"
        Me.WeekdayToolStripMenuItem.Size = New System.Drawing.Size(168, 30)
        Me.WeekdayToolStripMenuItem.Text = "Weekday"
        '
        'TimeToolStripMenuItem
        '
        Me.TimeToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.الوقتالحاليToolStripMenuItem, Me.SeconddataToolStripMenuItem, Me.MiinutedataToolStripMenuItem})
        Me.TimeToolStripMenuItem.Name = "TimeToolStripMenuItem"
        Me.TimeToolStripMenuItem.Size = New System.Drawing.Size(210, 30)
        Me.TimeToolStripMenuItem.Text = "Time"
        '
        'الوقتالحاليToolStripMenuItem
        '
        Me.الوقتالحاليToolStripMenuItem.Name = "الوقتالحاليToolStripMenuItem"
        Me.الوقتالحاليToolStripMenuItem.Size = New System.Drawing.Size(210, 30)
        Me.الوقتالحاليToolStripMenuItem.Text = "Hour"
        '
        'SeconddataToolStripMenuItem
        '
        Me.SeconddataToolStripMenuItem.Name = "SeconddataToolStripMenuItem"
        Me.SeconddataToolStripMenuItem.Size = New System.Drawing.Size(210, 30)
        Me.SeconddataToolStripMenuItem.Text = "Second"
        '
        'MiinutedataToolStripMenuItem
        '
        Me.MiinutedataToolStripMenuItem.Name = "MiinutedataToolStripMenuItem"
        Me.MiinutedataToolStripMenuItem.Size = New System.Drawing.Size(210, 30)
        Me.MiinutedataToolStripMenuItem.Text = "Minute"
        '
        'Label1
        '
        Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(453, 206)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(225, 53)
        Me.Label1.TabIndex = 1
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        Me.Timer1.Interval = 1000
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 19.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1356, 639)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents ClockToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DateToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TimeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Label1 As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents الوقتالحاليToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents NowToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents MonthdateToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents YeardataToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents WeekdayToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SeconddataToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents MiinutedataToolStripMenuItem As ToolStripMenuItem
End Class
