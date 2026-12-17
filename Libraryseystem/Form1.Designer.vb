<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmNavigation
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        Label1 = New Label()
        lblLibraryName = New Label()
        Label3 = New Label()
        Label4 = New Label()
        pnlQuickActions = New Panel()
        pnlStatistics = New Panel()
        pnlRecentTransactions = New Panel()
        dgvRecentTransactions = New DataGridView()
        colBookID = New DataGridViewTextBoxColumn()
        colBookTitle = New DataGridViewTextBoxColumn()
        colMember = New DataGridViewTextBoxColumn()
        colIssueDate = New DataGridViewTextBoxColumn()
        colStatus = New DataGridViewTextBoxColumn()
        lblRecentTransactions = New Label()
        tlpStatistics = New TableLayoutPanel()
        pnlTotalBooks = New Panel()
        lblIssuedBooksCount = New Label()
        lblTotalBooksTitle = New Label()
        pnlMembers = New Panel()
        lblMembersTitle = New Label()
        lblMembersCount = New Label()
        pnlIssuedBooks = New Panel()
        lblIssuedBookTitlee = New Label()
        lblTotalBooksCount = New Label()
        pnlSidebar = New Panel()
        btnsettings = New Button()
        btnreports = New Button()
        btnreturn = New Button()
        btnmembers = New Button()
        btnbooks = New Button()
        btndashboard = New Button()
        pnlHeader = New Panel()
        lblWelcome = New Label()
        pnlQuickActions.SuspendLayout()
        pnlStatistics.SuspendLayout()
        pnlRecentTransactions.SuspendLayout()
        CType(dgvRecentTransactions, ComponentModel.ISupportInitialize).BeginInit()
        tlpStatistics.SuspendLayout()
        pnlTotalBooks.SuspendLayout()
        pnlMembers.SuspendLayout()
        pnlIssuedBooks.SuspendLayout()
        pnlSidebar.SuspendLayout()
        pnlHeader.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.White
        Label1.Font = New Font("Segoe UI", 15F)
        Label1.ForeColor = Color.FromArgb(CByte(31), CByte(58), CByte(95))
        Label1.Location = New Point(3, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(447, 35)
        Label1.TabIndex = 0
        Label1.Text = "SCHOOL LIBRARY INVENTORY SYSTEM"
        ' 
        ' lblLibraryName
        ' 
        lblLibraryName.BackColor = Color.Transparent
        lblLibraryName.Dock = DockStyle.Top
        lblLibraryName.Font = New Font("Segoe UI", 12F)
        lblLibraryName.ForeColor = Color.White
        lblLibraryName.Location = New Point(0, 0)
        lblLibraryName.Name = "lblLibraryName"
        lblLibraryName.Size = New Size(230, 20)
        lblLibraryName.TabIndex = 1
        lblLibraryName.Text = "School Library"
        lblLibraryName.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(0, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(82, 20)
        Label3.TabIndex = 2
        Label3.Text = "STATISTICS"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(3, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(117, 20)
        Label4.TabIndex = 3
        Label4.Text = "QUICK ACTIONS"
        ' 
        ' pnlQuickActions
        ' 
        pnlQuickActions.BackColor = Color.WhiteSmoke
        pnlQuickActions.Controls.Add(Label4)
        pnlQuickActions.Dock = DockStyle.Right
        pnlQuickActions.Location = New Point(740, 0)
        pnlQuickActions.Name = "pnlQuickActions"
        pnlQuickActions.Size = New Size(337, 583)
        pnlQuickActions.TabIndex = 4
        ' 
        ' pnlStatistics
        ' 
        pnlStatistics.BackColor = Color.WhiteSmoke
        pnlStatistics.Controls.Add(pnlRecentTransactions)
        pnlStatistics.Controls.Add(tlpStatistics)
        pnlStatistics.Controls.Add(Label3)
        pnlStatistics.Dock = DockStyle.Fill
        pnlStatistics.Location = New Point(0, 0)
        pnlStatistics.Name = "pnlStatistics"
        pnlStatistics.Size = New Size(740, 583)
        pnlStatistics.TabIndex = 5
        ' 
        ' pnlRecentTransactions
        ' 
        pnlRecentTransactions.BorderStyle = BorderStyle.FixedSingle
        pnlRecentTransactions.Controls.Add(dgvRecentTransactions)
        pnlRecentTransactions.Controls.Add(lblRecentTransactions)
        pnlRecentTransactions.Location = New Point(239, 224)
        pnlRecentTransactions.Name = "pnlRecentTransactions"
        pnlRecentTransactions.Padding = New Padding(10)
        pnlRecentTransactions.Size = New Size(495, 356)
        pnlRecentTransactions.TabIndex = 5
        ' 
        ' dgvRecentTransactions
        ' 
        dgvRecentTransactions.AllowUserToAddRows = False
        dgvRecentTransactions.AllowUserToDeleteRows = False
        dgvRecentTransactions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvRecentTransactions.BackgroundColor = Color.White
        dgvRecentTransactions.BorderStyle = BorderStyle.Fixed3D
        dgvRecentTransactions.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        dgvRecentTransactions.ColumnHeadersHeight = 40
        dgvRecentTransactions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgvRecentTransactions.Columns.AddRange(New DataGridViewColumn() {colBookID, colBookTitle, colMember, colIssueDate, colStatus})
        dgvRecentTransactions.EnableHeadersVisualStyles = False
        dgvRecentTransactions.GridColor = Color.Gainsboro
        dgvRecentTransactions.Location = New Point(-1, 46)
        dgvRecentTransactions.MultiSelect = False
        dgvRecentTransactions.Name = "dgvRecentTransactions"
        dgvRecentTransactions.ReadOnly = True
        dgvRecentTransactions.RowHeadersVisible = False
        dgvRecentTransactions.RowHeadersWidth = 51
        dgvRecentTransactions.RowTemplate.Height = 32
        dgvRecentTransactions.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvRecentTransactions.Size = New Size(495, 309)
        dgvRecentTransactions.TabIndex = 8
        ' 
        ' colBookID
        ' 
        colBookID.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        colBookID.HeaderText = "Book ID"
        colBookID.MinimumWidth = 6
        colBookID.Name = "colBookID"
        colBookID.ReadOnly = True
        ' 
        ' colBookTitle
        ' 
        colBookTitle.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        colBookTitle.HeaderText = "Book Title"
        colBookTitle.MinimumWidth = 6
        colBookTitle.Name = "colBookTitle"
        colBookTitle.ReadOnly = True
        ' 
        ' colMember
        ' 
        colMember.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        colMember.HeaderText = "Member Name"
        colMember.MinimumWidth = 6
        colMember.Name = "colMember"
        colMember.ReadOnly = True
        ' 
        ' colIssueDate
        ' 
        colIssueDate.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        colIssueDate.HeaderText = "Issue Date"
        colIssueDate.MinimumWidth = 6
        colIssueDate.Name = "colIssueDate"
        colIssueDate.ReadOnly = True
        ' 
        ' colStatus
        ' 
        colStatus.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        colStatus.HeaderText = "Status"
        colStatus.MinimumWidth = 6
        colStatus.Name = "colStatus"
        colStatus.ReadOnly = True
        colStatus.Resizable = DataGridViewTriState.True
        ' 
        ' lblRecentTransactions
        ' 
        lblRecentTransactions.AutoSize = True
        lblRecentTransactions.Font = New Font("Segoe UI", 12F)
        lblRecentTransactions.ForeColor = Color.FromArgb(CByte(31), CByte(58), CByte(95))
        lblRecentTransactions.Location = New Point(15, 15)
        lblRecentTransactions.Name = "lblRecentTransactions"
        lblRecentTransactions.Size = New Size(246, 28)
        lblRecentTransactions.TabIndex = 7
        lblRecentTransactions.Text = "Recent Library Transactions"
        ' 
        ' tlpStatistics
        ' 
        tlpStatistics.ColumnCount = 3
        tlpStatistics.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.3333321F))
        tlpStatistics.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.3333321F))
        tlpStatistics.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.3333321F))
        tlpStatistics.Controls.Add(pnlTotalBooks, 0, 0)
        tlpStatistics.Controls.Add(pnlMembers, 2, 0)
        tlpStatistics.Controls.Add(pnlIssuedBooks, 1, 0)
        tlpStatistics.Location = New Point(233, 63)
        tlpStatistics.Name = "tlpStatistics"
        tlpStatistics.RowCount = 1
        tlpStatistics.RowStyles.Add(New RowStyle(SizeType.Percent, 100F))
        tlpStatistics.Size = New Size(507, 155)
        tlpStatistics.TabIndex = 4
        ' 
        ' pnlTotalBooks
        ' 
        pnlTotalBooks.Controls.Add(lblIssuedBooksCount)
        pnlTotalBooks.Controls.Add(lblTotalBooksTitle)
        pnlTotalBooks.Dock = DockStyle.Fill
        pnlTotalBooks.Location = New Point(3, 3)
        pnlTotalBooks.Name = "pnlTotalBooks"
        pnlTotalBooks.Size = New Size(163, 149)
        pnlTotalBooks.TabIndex = 3
        ' 
        ' lblIssuedBooksCount
        ' 
        lblIssuedBooksCount.AutoSize = True
        lblIssuedBooksCount.ForeColor = Color.FromArgb(CByte(36), CByte(107), CByte(60))
        lblIssuedBooksCount.Location = New Point(3, 29)
        lblIssuedBooksCount.Name = "lblIssuedBooksCount"
        lblIssuedBooksCount.Size = New Size(17, 20)
        lblIssuedBooksCount.TabIndex = 3
        lblIssuedBooksCount.Text = "0"
        ' 
        ' lblTotalBooksTitle
        ' 
        lblTotalBooksTitle.AutoSize = True
        lblTotalBooksTitle.ForeColor = Color.FromArgb(CByte(52), CByte(115), CByte(72))
        lblTotalBooksTitle.Location = New Point(3, 2)
        lblTotalBooksTitle.Name = "lblTotalBooksTitle"
        lblTotalBooksTitle.Size = New Size(86, 20)
        lblTotalBooksTitle.TabIndex = 3
        lblTotalBooksTitle.Text = "Total Books"
        ' 
        ' pnlMembers
        ' 
        pnlMembers.Controls.Add(lblMembersTitle)
        pnlMembers.Controls.Add(lblMembersCount)
        pnlMembers.Dock = DockStyle.Fill
        pnlMembers.Location = New Point(341, 3)
        pnlMembers.Name = "pnlMembers"
        pnlMembers.Size = New Size(163, 149)
        pnlMembers.TabIndex = 4
        ' 
        ' lblMembersTitle
        ' 
        lblMembersTitle.AutoSize = True
        lblMembersTitle.ForeColor = Color.FromArgb(CByte(133), CByte(96), CByte(31))
        lblMembersTitle.Location = New Point(0, 2)
        lblMembersTitle.Name = "lblMembersTitle"
        lblMembersTitle.Size = New Size(65, 20)
        lblMembersTitle.TabIndex = 2
        lblMembersTitle.Text = "Member"
        ' 
        ' lblMembersCount
        ' 
        lblMembersCount.AutoSize = True
        lblMembersCount.ForeColor = Color.FromArgb(CByte(129), CByte(91), CByte(23))
        lblMembersCount.Location = New Point(3, 22)
        lblMembersCount.Name = "lblMembersCount"
        lblMembersCount.Size = New Size(17, 20)
        lblMembersCount.TabIndex = 3
        lblMembersCount.Text = "0"
        ' 
        ' pnlIssuedBooks
        ' 
        pnlIssuedBooks.Controls.Add(lblIssuedBookTitlee)
        pnlIssuedBooks.Controls.Add(lblTotalBooksCount)
        pnlIssuedBooks.Location = New Point(172, 3)
        pnlIssuedBooks.Name = "pnlIssuedBooks"
        pnlIssuedBooks.Size = New Size(163, 149)
        pnlIssuedBooks.TabIndex = 4
        ' 
        ' lblIssuedBookTitlee
        ' 
        lblIssuedBookTitlee.AutoSize = True
        lblIssuedBookTitlee.ForeColor = Color.FromArgb(CByte(31), CByte(58), CByte(95))
        lblIssuedBookTitlee.Location = New Point(3, 2)
        lblIssuedBookTitlee.Name = "lblIssuedBookTitlee"
        lblIssuedBookTitlee.Size = New Size(94, 20)
        lblIssuedBookTitlee.TabIndex = 2
        lblIssuedBookTitlee.Text = "Issued Books"
        ' 
        ' lblTotalBooksCount
        ' 
        lblTotalBooksCount.AutoSize = True
        lblTotalBooksCount.ForeColor = Color.FromArgb(CByte(31), CByte(58), CByte(95))
        lblTotalBooksCount.Location = New Point(3, 29)
        lblTotalBooksCount.Name = "lblTotalBooksCount"
        lblTotalBooksCount.Size = New Size(17, 20)
        lblTotalBooksCount.TabIndex = 2
        lblTotalBooksCount.Text = "0"
        ' 
        ' pnlSidebar
        ' 
        pnlSidebar.BackColor = Color.FromArgb(CByte(31), CByte(58), CByte(95))
        pnlSidebar.Controls.Add(btnsettings)
        pnlSidebar.Controls.Add(btnreports)
        pnlSidebar.Controls.Add(btnreturn)
        pnlSidebar.Controls.Add(btnmembers)
        pnlSidebar.Controls.Add(btnbooks)
        pnlSidebar.Controls.Add(btndashboard)
        pnlSidebar.Controls.Add(lblLibraryName)
        pnlSidebar.Dock = DockStyle.Left
        pnlSidebar.Location = New Point(0, 0)
        pnlSidebar.Name = "pnlSidebar"
        pnlSidebar.Size = New Size(230, 583)
        pnlSidebar.TabIndex = 6
        ' 
        ' btnsettings
        ' 
        btnsettings.Cursor = Cursors.Hand
        btnsettings.FlatStyle = FlatStyle.Flat
        btnsettings.Font = New Font("Segoe UI", 10F)
        btnsettings.ForeColor = Color.White
        btnsettings.Location = New Point(4, 395)
        btnsettings.Name = "btnsettings"
        btnsettings.Size = New Size(200, 48)
        btnsettings.TabIndex = 8
        btnsettings.Text = "SETTINGS"
        btnsettings.TextAlign = ContentAlignment.MiddleLeft
        btnsettings.UseVisualStyleBackColor = True
        ' 
        ' btnreports
        ' 
        btnreports.Cursor = Cursors.Hand
        btnreports.FlatStyle = FlatStyle.Flat
        btnreports.Font = New Font("Segoe UI", 10F)
        btnreports.ForeColor = Color.White
        btnreports.Location = New Point(4, 327)
        btnreports.Name = "btnreports"
        btnreports.Size = New Size(200, 48)
        btnreports.TabIndex = 7
        btnreports.Text = "REPORTS"
        btnreports.TextAlign = ContentAlignment.MiddleLeft
        btnreports.UseVisualStyleBackColor = True
        ' 
        ' btnreturn
        ' 
        btnreturn.Cursor = Cursors.Hand
        btnreturn.FlatStyle = FlatStyle.Flat
        btnreturn.Font = New Font("Segoe UI", 10F)
        btnreturn.ForeColor = Color.White
        btnreturn.Location = New Point(4, 255)
        btnreturn.Name = "btnreturn"
        btnreturn.Size = New Size(200, 48)
        btnreturn.TabIndex = 6
        btnreturn.Text = "RETURNS"
        btnreturn.TextAlign = ContentAlignment.MiddleLeft
        btnreturn.UseVisualStyleBackColor = True
        ' 
        ' btnmembers
        ' 
        btnmembers.Cursor = Cursors.Hand
        btnmembers.FlatStyle = FlatStyle.Flat
        btnmembers.Font = New Font("Segoe UI", 10F)
        btnmembers.ForeColor = Color.White
        btnmembers.Location = New Point(3, 187)
        btnmembers.Name = "btnmembers"
        btnmembers.Size = New Size(200, 48)
        btnmembers.TabIndex = 5
        btnmembers.Text = "MEMBERS MANAGEMENT"
        btnmembers.TextAlign = ContentAlignment.MiddleLeft
        btnmembers.UseVisualStyleBackColor = True
        ' 
        ' btnbooks
        ' 
        btnbooks.Cursor = Cursors.Hand
        btnbooks.FlatStyle = FlatStyle.Flat
        btnbooks.Font = New Font("Segoe UI", 10F)
        btnbooks.ForeColor = Color.White
        btnbooks.Location = New Point(3, 113)
        btnbooks.Name = "btnbooks"
        btnbooks.Size = New Size(200, 48)
        btnbooks.TabIndex = 4
        btnbooks.Text = "BOOKS MANAGEMENT"
        btnbooks.TextAlign = ContentAlignment.MiddleLeft
        btnbooks.UseVisualStyleBackColor = True
        ' 
        ' btndashboard
        ' 
        btndashboard.BackColor = Color.FromArgb(CByte(55), CByte(87), CByte(125))
        btndashboard.Cursor = Cursors.Hand
        btndashboard.FlatStyle = FlatStyle.Flat
        btndashboard.Font = New Font("Segoe UI", 10F)
        btndashboard.ForeColor = Color.White
        btndashboard.Location = New Point(4, 53)
        btndashboard.Name = "btndashboard"
        btndashboard.Size = New Size(200, 48)
        btndashboard.TabIndex = 3
        btndashboard.Text = "DASHBOARD"
        btndashboard.TextAlign = ContentAlignment.MiddleLeft
        btndashboard.UseVisualStyleBackColor = False
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.White
        pnlHeader.Controls.Add(lblWelcome)
        pnlHeader.Controls.Add(Label1)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(230, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Size = New Size(510, 65)
        pnlHeader.TabIndex = 5
        ' 
        ' lblWelcome
        ' 
        lblWelcome.AutoSize = True
        lblWelcome.BackColor = Color.DimGray
        lblWelcome.Font = New Font("Segoe UI", 10F)
        lblWelcome.Location = New Point(1, 37)
        lblWelcome.Name = "lblWelcome"
        lblWelcome.Size = New Size(90, 23)
        lblWelcome.TabIndex = 1
        lblWelcome.Text = "WELCOME"
        ' 
        ' frmNavigation
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1077, 583)
        Controls.Add(pnlHeader)
        Controls.Add(pnlSidebar)
        Controls.Add(pnlStatistics)
        Controls.Add(pnlQuickActions)
        Name = "frmNavigation"
        Text = "NAVIGATION"
        pnlQuickActions.ResumeLayout(False)
        pnlQuickActions.PerformLayout()
        pnlStatistics.ResumeLayout(False)
        pnlStatistics.PerformLayout()
        pnlRecentTransactions.ResumeLayout(False)
        pnlRecentTransactions.PerformLayout()
        CType(dgvRecentTransactions, ComponentModel.ISupportInitialize).EndInit()
        tlpStatistics.ResumeLayout(False)
        pnlTotalBooks.ResumeLayout(False)
        pnlTotalBooks.PerformLayout()
        pnlMembers.ResumeLayout(False)
        pnlMembers.PerformLayout()
        pnlIssuedBooks.ResumeLayout(False)
        pnlIssuedBooks.PerformLayout()
        pnlSidebar.ResumeLayout(False)
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents lblLibraryName As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents pnlQuickActions As Panel
    Friend WithEvents pnlStatistics As Panel
    Friend WithEvents pnlSidebar As Panel
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents btnreturn As Button
    Friend WithEvents btnmembers As Button
    Friend WithEvents btnbooks As Button
    Friend WithEvents btndashboard As Button
    Friend WithEvents lblWelcome As Label
    Friend WithEvents lblMembersTitle As Label
    Friend WithEvents lblIssuedBookTitlee As Label
    Friend WithEvents lblTotalBooksTitle As Label
    Friend WithEvents lblTotalBooksCount As Label
    Friend WithEvents lblIssuedBooksCount As Label
    Friend WithEvents lblMembersCount As Label
    Friend WithEvents tlpStatistics As TableLayoutPanel
    Friend WithEvents pnlTotalBooks As Panel
    Friend WithEvents pnlMembers As Panel
    Friend WithEvents pnlIssuedBooks As Panel
    Friend WithEvents pnlRecentTransactions As Panel
    Friend WithEvents lblRecentTransactions As Label
    Friend WithEvents dgvRecentTransactions As DataGridView
    Friend WithEvents colBookID As DataGridViewTextBoxColumn
    Friend WithEvents colBookTitle As DataGridViewTextBoxColumn
    Friend WithEvents colMember As DataGridViewTextBoxColumn
    Friend WithEvents colIssueDate As DataGridViewTextBoxColumn
    Friend WithEvents colStatus As DataGridViewTextBoxColumn
    Friend WithEvents btnsettings As Button
    Friend WithEvents btnreports As Button

End Class
