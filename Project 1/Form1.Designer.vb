<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtNumberInHousehold = New System.Windows.Forms.TextBox()
        Me.txtHouseholdIncome = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cboCountyAndState = New System.Windows.Forms.ComboBox()
        Me.lstResults = New System.Windows.Forms.ListBox()
        Me.btnSubmit = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.btnTotalHouseholdsSurveyed = New System.Windows.Forms.Button()
        Me.btnAverageHouseholdIncome = New System.Windows.Forms.Button()
        Me.btnPercentHouseholdsInPoverty = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtNumberInHousehold)
        Me.GroupBox1.Controls.Add(Me.txtHouseholdIncome)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.cboCountyAndState)
        Me.GroupBox1.Location = New System.Drawing.Point(16, 39)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(4)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(4)
        Me.GroupBox1.Size = New System.Drawing.Size(458, 445)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Survey Input"
        '
        'txtNumberInHousehold
        '
        Me.txtNumberInHousehold.Location = New System.Drawing.Point(280, 139)
        Me.txtNumberInHousehold.Margin = New System.Windows.Forms.Padding(4)
        Me.txtNumberInHousehold.Name = "txtNumberInHousehold"
        Me.txtNumberInHousehold.Size = New System.Drawing.Size(136, 27)
        Me.txtNumberInHousehold.TabIndex = 4
        '
        'txtHouseholdIncome
        '
        Me.txtHouseholdIncome.Location = New System.Drawing.Point(280, 85)
        Me.txtHouseholdIncome.Margin = New System.Windows.Forms.Padding(4)
        Me.txtHouseholdIncome.Name = "txtHouseholdIncome"
        Me.txtHouseholdIncome.Size = New System.Drawing.Size(136, 27)
        Me.txtHouseholdIncome.TabIndex = 3
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(54, 142)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(190, 20)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Number in Household"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(54, 85)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(164, 20)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Household Income"
        '
        'cboCountyAndState
        '
        Me.cboCountyAndState.FormattingEnabled = True
        Me.cboCountyAndState.Items.AddRange(New Object() {"", "Hamilton, Ohio", "Butler, Ohio", "Boone, Kentucky", "Kenton, Kentucky"})
        Me.cboCountyAndState.Location = New System.Drawing.Point(41, 302)
        Me.cboCountyAndState.Margin = New System.Windows.Forms.Padding(4)
        Me.cboCountyAndState.Name = "cboCountyAndState"
        Me.cboCountyAndState.Size = New System.Drawing.Size(165, 28)
        Me.cboCountyAndState.TabIndex = 0
        '
        'lstResults
        '
        Me.lstResults.FormattingEnabled = True
        Me.lstResults.ItemHeight = 20
        Me.lstResults.Location = New System.Drawing.Point(534, 39)
        Me.lstResults.Margin = New System.Windows.Forms.Padding(4)
        Me.lstResults.Name = "lstResults"
        Me.lstResults.Size = New System.Drawing.Size(509, 444)
        Me.lstResults.TabIndex = 1
        '
        'btnSubmit
        '
        Me.btnSubmit.Location = New System.Drawing.Point(16, 579)
        Me.btnSubmit.Margin = New System.Windows.Forms.Padding(4)
        Me.btnSubmit.Name = "btnSubmit"
        Me.btnSubmit.Size = New System.Drawing.Size(165, 48)
        Me.btnSubmit.TabIndex = 2
        Me.btnSubmit.Text = "Submit"
        Me.btnSubmit.UseVisualStyleBackColor = True
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(227, 579)
        Me.btnExit.Margin = New System.Windows.Forms.Padding(4)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(165, 48)
        Me.btnExit.TabIndex = 3
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'btnTotalHouseholdsSurveyed
        '
        Me.btnTotalHouseholdsSurveyed.Location = New System.Drawing.Point(456, 563)
        Me.btnTotalHouseholdsSurveyed.Margin = New System.Windows.Forms.Padding(4)
        Me.btnTotalHouseholdsSurveyed.Name = "btnTotalHouseholdsSurveyed"
        Me.btnTotalHouseholdsSurveyed.Size = New System.Drawing.Size(176, 82)
        Me.btnTotalHouseholdsSurveyed.TabIndex = 4
        Me.btnTotalHouseholdsSurveyed.Text = "Total" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Households" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Surveyed"
        Me.btnTotalHouseholdsSurveyed.UseVisualStyleBackColor = True
        '
        'btnAverageHouseholdIncome
        '
        Me.btnAverageHouseholdIncome.Location = New System.Drawing.Point(675, 563)
        Me.btnAverageHouseholdIncome.Margin = New System.Windows.Forms.Padding(4)
        Me.btnAverageHouseholdIncome.Name = "btnAverageHouseholdIncome"
        Me.btnAverageHouseholdIncome.Size = New System.Drawing.Size(165, 82)
        Me.btnAverageHouseholdIncome.TabIndex = 5
        Me.btnAverageHouseholdIncome.Text = "Average" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Household" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Income"
        Me.btnAverageHouseholdIncome.UseVisualStyleBackColor = True
        '
        'btnPercentHouseholdsInPoverty
        '
        Me.btnPercentHouseholdsInPoverty.Location = New System.Drawing.Point(893, 563)
        Me.btnPercentHouseholdsInPoverty.Margin = New System.Windows.Forms.Padding(4)
        Me.btnPercentHouseholdsInPoverty.Name = "btnPercentHouseholdsInPoverty"
        Me.btnPercentHouseholdsInPoverty.Size = New System.Drawing.Size(165, 82)
        Me.btnPercentHouseholdsInPoverty.TabIndex = 6
        Me.btnPercentHouseholdsInPoverty.Text = "Percent" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Households" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & " in Poverty"
        Me.btnPercentHouseholdsInPoverty.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(11.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1100, 758)
        Me.Controls.Add(Me.btnPercentHouseholdsInPoverty)
        Me.Controls.Add(Me.btnAverageHouseholdIncome)
        Me.Controls.Add(Me.btnTotalHouseholdsSurveyed)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnSubmit)
        Me.Controls.Add(Me.lstResults)
        Me.Controls.Add(Me.GroupBox1)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lstResults As ListBox
    Friend WithEvents cboCountyAndState As ComboBox
    Friend WithEvents btnSubmit As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents btnTotalHouseholdsSurveyed As Button
    Friend WithEvents btnAverageHouseholdIncome As Button
    Friend WithEvents btnPercentHouseholdsInPoverty As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents txtNumberInHousehold As TextBox
    Friend WithEvents txtHouseholdIncome As TextBox
    Friend WithEvents Label2 As Label
End Class
