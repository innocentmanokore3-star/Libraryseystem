<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMembers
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
        Panel1 = New Panel()
        lblMembertitle = New Label()
        pnlMemberDetails = New Panel()
        lblMemberId = New Label()
        Me.txtMemberID = New TextBox()
        dtpRegistrationDate = New DateTimePicker()
        Me.cmbGender = New ComboBox()
        Me.txtFullname = New TextBox()
        lblfullname = New Label()
        Me.txtaddress = New TextBox()
        lblgender = New Label()
        txtPhone = New TextBox()
        lblPhone = New Label()
        Me.txtemail = New TextBox()
        lblemail = New Label()
        lbladdress = New Label()
        Me.lblregedate = New Label()
        btnUpdaterembere = New Button()
        btnDeletemembers = New Button()
        btnclear = New Button()
        btnAddmember = New Button()
        dgvMembers = New DataGridView()
        Panel1.SuspendLayout()
        pnlMemberDetails.SuspendLayout()
        CType(dgvMembers, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(31), CByte(58), CByte(95))
        Panel1.Controls.Add(lblMembertitle)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1082, 70)
        Panel1.TabIndex = 0
        ' 
        ' lblMembertitle
        ' 
        lblMembertitle.AutoSize = True
        lblMembertitle.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblMembertitle.ForeColor = Color.White
        lblMembertitle.Location = New Point(25, 20)
        lblMembertitle.Name = "lblMembertitle"
        lblMembertitle.Size = New Size(349, 38)
        lblMembertitle.TabIndex = 1
        lblMembertitle.Text = "MEMBER MANAGEMENT"
        ' 
        ' pnlMemberDetails
        ' 
        pnlMemberDetails.BackColor = Color.White
        pnlMemberDetails.Controls.Add(Me.lblregedate)
        pnlMemberDetails.Controls.Add(lbladdress)
        pnlMemberDetails.Controls.Add(Me.txtemail)
        pnlMemberDetails.Controls.Add(lblemail)
        pnlMemberDetails.Controls.Add(txtPhone)
        pnlMemberDetails.Controls.Add(lblPhone)
        pnlMemberDetails.Controls.Add(Me.txtaddress)
        pnlMemberDetails.Controls.Add(lblgender)
        pnlMemberDetails.Controls.Add(Me.txtFullname)
        pnlMemberDetails.Controls.Add(lblfullname)
        pnlMemberDetails.Controls.Add(Me.cmbGender)
        pnlMemberDetails.Controls.Add(dtpRegistrationDate)
        pnlMemberDetails.Controls.Add(Me.txtMemberID)
        pnlMemberDetails.Controls.Add(lblMemberId)
        pnlMemberDetails.Location = New Point(20, 90)
        pnlMemberDetails.Name = "pnlMemberDetails"
        pnlMemberDetails.Size = New Size(1040, 220)
        pnlMemberDetails.TabIndex = 1
        ' 
        ' lblMemberId
        ' 
        lblMemberId.AutoSize = True
        lblMemberId.Location = New Point(16, 15)
        lblMemberId.Name = "lblMemberId"
        lblMemberId.Size = New Size(80, 20)
        lblMemberId.TabIndex = 0
        lblMemberId.Text = "MemberID"
        ' 
        ' txtMemberID
        ' 
        Me.txtMemberID.Location = New Point(121, 12)
        Me.txtMemberID.Name = "txtMemberID"
        Me.txtMemberID.ReadOnly = True
        Me.txtMemberID.Size = New Size(125, 27)
        Me.txtMemberID.TabIndex = 1
        ' 
        ' dtpRegistrationDate
        ' 
        dtpRegistrationDate.Format = DateTimePickerFormat.Short
        dtpRegistrationDate.Location = New Point(643, 119)
        dtpRegistrationDate.Name = "dtpRegistrationDate"
        dtpRegistrationDate.Size = New Size(250, 27)
        dtpRegistrationDate.TabIndex = 2
        ' 
        ' cmbGender
        ' 
        Me.cmbGender.DropDownStyle = ComboBoxStyle.DropDownList
        Me.cmbGender.FormattingEnabled = True
        Me.cmbGender.Items.AddRange(New Object() {"Male", "", "Female"})
        Me.cmbGender.Location = New Point(121, 66)
        Me.cmbGender.Name = "cmbGender"
        Me.cmbGender.Size = New Size(151, 28)
        Me.cmbGender.TabIndex = 3
        ' 
        ' txtFullname
        ' 
        Me.txtFullname.Location = New Point(643, 12)
        Me.txtFullname.Name = "txtFullname"
        Me.txtFullname.Size = New Size(125, 27)
        Me.txtFullname.TabIndex = 5
        ' 
        ' lblfullname
        ' 
        lblfullname.AutoSize = True
        lblfullname.Location = New Point(478, 15)
        lblfullname.Name = "lblfullname"
        lblfullname.Size = New Size(76, 20)
        lblfullname.TabIndex = 4
        lblfullname.Text = "Full Name"
        ' 
        ' txtaddress
        ' 
        Me.txtaddress.Location = New Point(121, 165)
        Me.txtaddress.Name = "txtaddress"
        Me.txtaddress.Size = New Size(125, 27)
        Me.txtaddress.TabIndex = 7
        ' 
        ' lblgender
        ' 
        lblgender.AutoSize = True
        lblgender.Location = New Point(16, 69)
        lblgender.Name = "lblgender"
        lblgender.Size = New Size(57, 20)
        lblgender.TabIndex = 6
        lblgender.Text = "Gender"
        ' 
        ' txtPhone
        ' 
        txtPhone.Location = New Point(643, 66)
        txtPhone.Name = "txtPhone"
        txtPhone.Size = New Size(125, 27)
        txtPhone.TabIndex = 9
        ' 
        ' lblPhone
        ' 
        lblPhone.AutoSize = True
        lblPhone.Location = New Point(478, 69)
        lblPhone.Name = "lblPhone"
        lblPhone.Size = New Size(50, 20)
        lblPhone.TabIndex = 8
        lblPhone.Text = "Phone"
        ' 
        ' txtemail
        ' 
        Me.txtemail.Location = New Point(121, 119)
        Me.txtemail.Name = "txtemail"
        Me.txtemail.Size = New Size(125, 27)
        Me.txtemail.TabIndex = 11
        ' 
        ' lblemail
        ' 
        lblemail.AutoSize = True
        lblemail.Location = New Point(20, 122)
        lblemail.Name = "lblemail"
        lblemail.Size = New Size(46, 20)
        lblemail.TabIndex = 10
        lblemail.Text = "Email"
        ' 
        ' lbladdress
        ' 
        lbladdress.AutoSize = True
        lbladdress.Location = New Point(20, 172)
        lbladdress.Name = "lbladdress"
        lbladdress.Size = New Size(62, 20)
        lbladdress.TabIndex = 12
        lbladdress.Text = "Address"
        ' 
        ' lblregedate
        ' 
        Me.lblregedate.AutoSize = True
        Me.lblregedate.Location = New Point(478, 124)
        Me.lblregedate.Name = "lblregedate"
        Me.lblregedate.Size = New Size(125, 20)
        Me.lblregedate.TabIndex = 13
        Me.lblregedate.Text = "Registration Date"
        ' 
        ' btnUpdaterembere
        ' 
        btnUpdaterembere.BackColor = Color.SeaGreen
        btnUpdaterembere.Cursor = Cursors.Hand
        btnUpdaterembere.FlatStyle = FlatStyle.Flat
        btnUpdaterembere.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnUpdaterembere.ForeColor = Color.White
        btnUpdaterembere.Location = New Point(241, 316)
        btnUpdaterembere.Name = "btnUpdaterembere"
        btnUpdaterembere.Size = New Size(110, 35)
        btnUpdaterembere.TabIndex = 9
        btnUpdaterembere.Text = "UPDATE"
        btnUpdaterembere.UseVisualStyleBackColor = False
        ' 
        ' btnDeletemembers
        ' 
        btnDeletemembers.BackColor = Color.IndianRed
        btnDeletemembers.Cursor = Cursors.Hand
        btnDeletemembers.FlatStyle = FlatStyle.Flat
        btnDeletemembers.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnDeletemembers.ForeColor = Color.White
        btnDeletemembers.Location = New Point(427, 316)
        btnDeletemembers.Name = "btnDeletemembers"
        btnDeletemembers.Size = New Size(110, 35)
        btnDeletemembers.TabIndex = 8
        btnDeletemembers.Text = "DELETE"
        btnDeletemembers.UseVisualStyleBackColor = False
        ' 
        ' btnclear
        ' 
        btnclear.BackColor = Color.DimGray
        btnclear.Cursor = Cursors.Hand
        btnclear.FlatStyle = FlatStyle.Flat
        btnclear.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnclear.ForeColor = Color.White
        btnclear.Location = New Point(665, 316)
        btnclear.Name = "btnclear"
        btnclear.Size = New Size(110, 35)
        btnclear.TabIndex = 7
        btnclear.Text = "CLEAR"
        btnclear.UseVisualStyleBackColor = False
        ' 
        ' btnAddmember
        ' 
        btnAddmember.BackColor = Color.SteelBlue
        btnAddmember.Cursor = Cursors.Hand
        btnAddmember.FlatStyle = FlatStyle.Flat
        btnAddmember.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnAddmember.ForeColor = Color.White
        btnAddmember.Location = New Point(20, 316)
        btnAddmember.Name = "btnAddmember"
        btnAddmember.Size = New Size(110, 35)
        btnAddmember.TabIndex = 6
        btnAddmember.Text = "ADD MEMBER"
        btnAddmember.UseVisualStyleBackColor = False
        ' 
        ' dgvMembers
        ' 
        dgvMembers.AllowUserToAddRows = False
        dgvMembers.AllowUserToDeleteRows = False
        dgvMembers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvMembers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvMembers.Location = New Point(20, 367)
        dgvMembers.MultiSelect = False
        dgvMembers.Name = "dgvMembers"
        dgvMembers.RowHeadersVisible = False
        dgvMembers.RowHeadersWidth = 51
        dgvMembers.Size = New Size(1040, 274)
        dgvMembers.TabIndex = 10
        ' 
        ' frmMembers
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(1082, 653)
        Controls.Add(dgvMembers)
        Controls.Add(btnUpdaterembere)
        Controls.Add(btnDeletemembers)
        Controls.Add(btnclear)
        Controls.Add(btnAddmember)
        Controls.Add(pnlMemberDetails)
        Controls.Add(Panel1)
        MaximizeBox = False
        Name = "frmMembers"
        StartPosition = FormStartPosition.CenterScreen
        Text = "MANAGE STUDENTS AND MEMBERS"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        pnlMemberDetails.ResumeLayout(False)
        pnlMemberDetails.PerformLayout()
        CType(dgvMembers, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Private Sub TextBox3_BackgroundImageLayoutChanged(sender As Object, e As EventArgs) Handles TextBox3.BackgroundImageLayoutChanged

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents lblMembertitle As Label
    Friend WithEvents pnlMemberDetails As Panel
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents lblgender As Label
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents lblfullname As Label
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents dtpRegistrationDate As DateTimePicker
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents lblMemberId As Label
    Friend WithEvents TextBox6 As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents lbladdress As Label
    Friend WithEvents TextBox5 As TextBox
    Friend WithEvents lblemail As Label
    Friend WithEvents txtPhone As TextBox
    Friend WithEvents lblPhone As Label
    Friend WithEvents btnUpdaterembere As Button
    Friend WithEvents btnDeletemembers As Button
    Friend WithEvents btnclear As Button
    Friend WithEvents btnAddmember As Button
    Friend WithEvents dgvMembers As DataGridView
End Class
