<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class tprofile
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(tprofile))
        gender_txt = New TextBox()
        email_txt = New TextBox()
        teachername_txt = New TextBox()
        username_txt = New TextBox()
        teacherid_txt = New TextBox()
        department_txt = New TextBox()
        Label5 = New Label()
        Label4 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        Label7 = New Label()
        Label6 = New Label()
        Label9 = New Label()
        Button1 = New Button()
        Label3 = New Label()
        Label8 = New Label()
        Label10 = New Label()
        maritalstatus_txt = New TextBox()
        dob_txt = New TextBox()
        bloodgroup_txt = New TextBox()
        Panel1 = New Panel()
        PictureBox1 = New PictureBox()
        Panel2 = New Panel()
        Panel1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        Panel2.SuspendLayout()
        SuspendLayout()
        ' 
        ' gender_txt
        ' 
        gender_txt.Location = New Point(282, 235)
        gender_txt.Name = "gender_txt"
        gender_txt.Size = New Size(238, 31)
        gender_txt.TabIndex = 40
        ' 
        ' email_txt
        ' 
        email_txt.Location = New Point(282, 186)
        email_txt.Name = "email_txt"
        email_txt.Size = New Size(238, 31)
        email_txt.TabIndex = 39
        ' 
        ' teachername_txt
        ' 
        teachername_txt.Location = New Point(282, 129)
        teachername_txt.Name = "teachername_txt"
        teachername_txt.Size = New Size(238, 31)
        teachername_txt.TabIndex = 37
        ' 
        ' username_txt
        ' 
        username_txt.Location = New Point(282, 71)
        username_txt.Name = "username_txt"
        username_txt.Size = New Size(238, 31)
        username_txt.TabIndex = 36
        ' 
        ' teacherid_txt
        ' 
        teacherid_txt.Location = New Point(282, 16)
        teacherid_txt.Name = "teacherid_txt"
        teacherid_txt.Size = New Size(238, 31)
        teacherid_txt.TabIndex = 35
        ' 
        ' department_txt
        ' 
        department_txt.Location = New Point(282, 287)
        department_txt.Name = "department_txt"
        department_txt.Size = New Size(238, 31)
        department_txt.TabIndex = 41
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point)
        Label5.Location = New Point(26, 235)
        Label5.Name = "Label5"
        Label5.Size = New Size(85, 25)
        Label5.TabIndex = 47
        Label5.Text = "GENDER"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point)
        Label4.Location = New Point(26, 186)
        Label4.Name = "Label4"
        Label4.Size = New Size(66, 25)
        Label4.TabIndex = 46
        Label4.Text = "EMAIL"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point)
        Label2.Location = New Point(26, 129)
        Label2.Name = "Label2"
        Label2.Size = New Size(146, 25)
        Label2.TabIndex = 44
        Label2.Text = "TEACHERNAME"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point)
        Label1.Location = New Point(26, 19)
        Label1.Name = "Label1"
        Label1.Size = New Size(113, 25)
        Label1.TabIndex = 43
        Label1.Text = "TEACHERID"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point)
        Label7.Location = New Point(26, 287)
        Label7.Name = "Label7"
        Label7.Size = New Size(154, 25)
        Label7.TabIndex = 49
        Label7.Text = "DEPARTMENTID"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point)
        Label6.Location = New Point(20, 252)
        Label6.Name = "Label6"
        Label6.Size = New Size(0, 25)
        Label6.TabIndex = 48
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point)
        Label9.Location = New Point(26, 71)
        Label9.Name = "Label9"
        Label9.Size = New Size(110, 25)
        Label9.TabIndex = 51
        Label9.Text = "USERNAME"
        ' 
        ' Button1
        ' 
        Button1.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point)
        Button1.Location = New Point(207, 381)
        Button1.Name = "Button1"
        Button1.Size = New Size(328, 48)
        Button1.TabIndex = 52
        Button1.Text = "BACK"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(26, 339)
        Label3.Name = "Label3"
        Label3.Size = New Size(165, 25)
        Label3.TabIndex = 53
        Label3.Text = "MARITAL STATUS"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(26, 395)
        Label8.Name = "Label8"
        Label8.Size = New Size(148, 25)
        Label8.TabIndex = 54
        Label8.Text = "DATE OF BIRTH"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(25, 448)
        Label10.Name = "Label10"
        Label10.Size = New Size(143, 25)
        Label10.TabIndex = 55
        Label10.Text = "BLOOD GROUP"
        ' 
        ' maritalstatus_txt
        ' 
        maritalstatus_txt.Location = New Point(282, 339)
        maritalstatus_txt.Name = "maritalstatus_txt"
        maritalstatus_txt.Size = New Size(238, 31)
        maritalstatus_txt.TabIndex = 56
        ' 
        ' dob_txt
        ' 
        dob_txt.Location = New Point(282, 395)
        dob_txt.Name = "dob_txt"
        dob_txt.Size = New Size(238, 31)
        dob_txt.TabIndex = 57
        ' 
        ' bloodgroup_txt
        ' 
        bloodgroup_txt.Location = New Point(282, 445)
        bloodgroup_txt.Name = "bloodgroup_txt"
        bloodgroup_txt.Size = New Size(238, 31)
        bloodgroup_txt.TabIndex = 58
        ' 
        ' Panel1
        ' 
        Panel1.AutoScroll = True
        Panel1.Controls.Add(bloodgroup_txt)
        Panel1.Controls.Add(dob_txt)
        Panel1.Controls.Add(maritalstatus_txt)
        Panel1.Controls.Add(Label10)
        Panel1.Controls.Add(Label8)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(Label9)
        Panel1.Controls.Add(Label7)
        Panel1.Controls.Add(Label6)
        Panel1.Controls.Add(Label5)
        Panel1.Controls.Add(Label4)
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(Label1)
        Panel1.Controls.Add(department_txt)
        Panel1.Controls.Add(gender_txt)
        Panel1.Controls.Add(email_txt)
        Panel1.Controls.Add(teachername_txt)
        Panel1.Controls.Add(username_txt)
        Panel1.Controls.Add(teacherid_txt)
        Panel1.Location = New Point(207, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(549, 375)
        Panel1.TabIndex = 59
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(0, 0)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(208, 375)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 60
        PictureBox1.TabStop = False
        ' 
        ' Panel2
        ' 
        Panel2.Controls.Add(PictureBox1)
        Panel2.Location = New Point(-1, 0)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(208, 375)
        Panel2.TabIndex = 61
        ' 
        ' tprofile
        ' 
        AutoScaleDimensions = New SizeF(11F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Thistle
        ClientSize = New Size(760, 437)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Controls.Add(Button1)
        Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point)
        FormBorderStyle = FormBorderStyle.None
        Name = "tprofile"
        Text = "tprofile"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        Panel2.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents gender_txt As TextBox
    Friend WithEvents email_txt As TextBox
    Friend WithEvents teachername_txt As TextBox
    Friend WithEvents username_txt As TextBox
    Friend WithEvents teacherid_txt As TextBox
    Friend WithEvents department_txt As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents maritalstatus_txt As TextBox
    Friend WithEvents dob_txt As TextBox
    Friend WithEvents bloodgroup_txt As TextBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Panel2 As Panel
End Class
