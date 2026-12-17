<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmBooks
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
        pnlbooksHeader = New Panel()
        lblBooksTitle = New Label()
        pnlBookDetails = New Panel()
        Panel1 = New Panel()
        Label7 = New Label()
        nudQuantity = New NumericUpDown()
        Label6 = New Label()
        cmbCATEGORY = New ComboBox()
        txtBookTitle = New TextBox()
        txtAuthor = New TextBox()
        txtISBN = New TextBox()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        txtBookID = New TextBox()
        Label2 = New Label()
        TextBox1 = New TextBox()
        Label1 = New Label()
        btnAddBook = New Button()
        btnclear = New Button()
        btnDelete = New Button()
        btnUpdateBook = New Button()
        dgvBooks = New DataGridView()
        pnlbooksHeader.SuspendLayout()
        pnlBookDetails.SuspendLayout()
        Panel1.SuspendLayout()
        CType(nudQuantity, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvBooks, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlbooksHeader
        ' 
        pnlbooksHeader.BackColor = Color.FromArgb(CByte(31), CByte(58), CByte(95))
        pnlbooksHeader.Controls.Add(lblBooksTitle)
        pnlbooksHeader.Dock = DockStyle.Top
        pnlbooksHeader.Location = New Point(0, 0)
        pnlbooksHeader.Name = "pnlbooksHeader"
        pnlbooksHeader.Size = New Size(1082, 70)
        pnlbooksHeader.TabIndex = 0
        ' 
        ' lblBooksTitle
        ' 
        lblBooksTitle.AutoSize = True
        lblBooksTitle.Font = New Font("Segoe UI", 16F)
        lblBooksTitle.ForeColor = Color.White
        lblBooksTitle.Location = New Point(25, 20)
        lblBooksTitle.Name = "lblBooksTitle"
        lblBooksTitle.Size = New Size(277, 37)
        lblBooksTitle.TabIndex = 0
        lblBooksTitle.Text = "BOOK MANAGEMENT"
        ' 
        ' pnlBookDetails
        ' 
        pnlBookDetails.BackColor = Color.White
        pnlBookDetails.BorderStyle = BorderStyle.FixedSingle
        pnlBookDetails.Controls.Add(Panel1)
        pnlBookDetails.Controls.Add(TextBox1)
        pnlBookDetails.Controls.Add(Label1)
        pnlBookDetails.Location = New Point(20, 90)
        pnlBookDetails.Name = "pnlBookDetails"
        pnlBookDetails.Size = New Size(1040, 190)
        pnlBookDetails.TabIndex = 1
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.White
        Panel1.BorderStyle = BorderStyle.FixedSingle
        Panel1.Controls.Add(Label7)
        Panel1.Controls.Add(nudQuantity)
        Panel1.Controls.Add(Label6)
        Panel1.Controls.Add(cmbCATEGORY)
        Panel1.Controls.Add(txtBookTitle)
        Panel1.Controls.Add(txtAuthor)
        Panel1.Controls.Add(txtISBN)
        Panel1.Controls.Add(Label5)
        Panel1.Controls.Add(Label4)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(txtBookID)
        Panel1.Controls.Add(Label2)
        Panel1.Location = New Point(-1, -1)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1040, 190)
        Panel1.TabIndex = 2
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(714, 154)
        Label7.Name = "Label7"
        Label7.Size = New Size(79, 20)
        Label7.TabIndex = 11
        Label7.Text = "QUANTITY"
        ' 
        ' nudQuantity
        ' 
        nudQuantity.Location = New Point(889, 147)
        nudQuantity.Name = "nudQuantity"
        nudQuantity.Size = New Size(150, 27)
        nudQuantity.TabIndex = 10
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(712, 84)
        Label6.Name = "Label6"
        Label6.Size = New Size(81, 20)
        Label6.TabIndex = 9
        Label6.Text = "CATEGORY"
        ' 
        ' cmbCATEGORY
        ' 
        cmbCATEGORY.FormattingEnabled = True
        cmbCATEGORY.Location = New Point(888, 81)
        cmbCATEGORY.Name = "cmbCATEGORY"
        cmbCATEGORY.Size = New Size(151, 28)
        cmbCATEGORY.TabIndex = 8
        ' 
        ' txtBookTitle
        ' 
        txtBookTitle.Location = New Point(156, 81)
        txtBookTitle.Name = "txtBookTitle"
        txtBookTitle.Size = New Size(125, 27)
        txtBookTitle.TabIndex = 7
        ' 
        ' txtAuthor
        ' 
        txtAuthor.Location = New Point(156, 151)
        txtAuthor.Name = "txtAuthor"
        txtAuthor.Size = New Size(125, 27)
        txtAuthor.TabIndex = 6
        ' 
        ' txtISBN
        ' 
        txtISBN.Location = New Point(885, 19)
        txtISBN.Name = "txtISBN"
        txtISBN.Size = New Size(125, 27)
        txtISBN.TabIndex = 5
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(4, 84)
        Label5.Name = "Label5"
        Label5.Size = New Size(88, 20)
        Label5.TabIndex = 4
        Label5.Text = "BOOK TITLE"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(4, 154)
        Label4.Name = "Label4"
        Label4.Size = New Size(68, 20)
        Label4.TabIndex = 3
        Label4.Text = "AUTHOR"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(712, 22)
        Label3.Name = "Label3"
        Label3.Size = New Size(41, 20)
        Label3.TabIndex = 2
        Label3.Text = "ISBN"
        ' 
        ' txtBookID
        ' 
        txtBookID.Location = New Point(156, 19)
        txtBookID.Name = "txtBookID"
        txtBookID.ReadOnly = True
        txtBookID.Size = New Size(125, 27)
        txtBookID.TabIndex = 1
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(4, 22)
        Label2.Name = "Label2"
        Label2.Size = New Size(64, 20)
        Label2.TabIndex = 0
        Label2.Text = "BOOKID"
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(156, 3)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(125, 27)
        TextBox1.TabIndex = 1
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(17, 6)
        Label1.Name = "Label1"
        Label1.Size = New Size(53, 20)
        Label1.TabIndex = 0
        Label1.Text = "Label1"
        ' 
        ' btnAddBook
        ' 
        btnAddBook.BackColor = Color.SteelBlue
        btnAddBook.Cursor = Cursors.Hand
        btnAddBook.FlatStyle = FlatStyle.Flat
        btnAddBook.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnAddBook.ForeColor = Color.White
        btnAddBook.Location = New Point(39, 285)
        btnAddBook.Name = "btnAddBook"
        btnAddBook.Size = New Size(110, 35)
        btnAddBook.TabIndex = 2
        btnAddBook.Text = "ADD BOOK"
        btnAddBook.UseVisualStyleBackColor = False
        ' 
        ' btnclear
        ' 
        btnclear.BackColor = Color.DimGray
        btnclear.Cursor = Cursors.Hand
        btnclear.FlatStyle = FlatStyle.Flat
        btnclear.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnclear.ForeColor = Color.White
        btnclear.Location = New Point(684, 285)
        btnclear.Name = "btnclear"
        btnclear.Size = New Size(110, 35)
        btnclear.TabIndex = 3
        btnclear.Text = "CLEAR"
        btnclear.UseVisualStyleBackColor = False
        ' 
        ' btnDelete
        ' 
        btnDelete.BackColor = Color.IndianRed
        btnDelete.Cursor = Cursors.Hand
        btnDelete.FlatStyle = FlatStyle.Flat
        btnDelete.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnDelete.ForeColor = Color.White
        btnDelete.Location = New Point(446, 285)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(110, 35)
        btnDelete.TabIndex = 4
        btnDelete.Text = "DELETE"
        btnDelete.UseVisualStyleBackColor = False
        ' 
        ' btnUpdateBook
        ' 
        btnUpdateBook.BackColor = Color.SeaGreen
        btnUpdateBook.Cursor = Cursors.Hand
        btnUpdateBook.FlatStyle = FlatStyle.Flat
        btnUpdateBook.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnUpdateBook.ForeColor = Color.White
        btnUpdateBook.Location = New Point(260, 285)
        btnUpdateBook.Name = "btnUpdateBook"
        btnUpdateBook.Size = New Size(110, 35)
        btnUpdateBook.TabIndex = 5
        btnUpdateBook.Text = "UPDATE"
        btnUpdateBook.UseVisualStyleBackColor = False
        ' 
        ' dgvBooks
        ' 
        dgvBooks.AllowUserToAddRows = False
        dgvBooks.AllowUserToDeleteRows = False
        dgvBooks.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvBooks.Location = New Point(12, 326)
        dgvBooks.MultiSelect = False
        dgvBooks.Name = "dgvBooks"
        dgvBooks.ReadOnly = True
        dgvBooks.RowHeadersVisible = False
        dgvBooks.RowHeadersWidth = 51
        dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvBooks.Size = New Size(1000, 405)
        dgvBooks.TabIndex = 6
        ' 
        ' frmBooks
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(1082, 743)
        Controls.Add(dgvBooks)
        Controls.Add(btnUpdateBook)
        Controls.Add(btnDelete)
        Controls.Add(btnclear)
        Controls.Add(btnAddBook)
        Controls.Add(pnlBookDetails)
        Controls.Add(pnlbooksHeader)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "frmBooks"
        StartPosition = FormStartPosition.CenterScreen
        Text = "BOOK MANAGER - SCHOOL LIBRARY"
        pnlbooksHeader.ResumeLayout(False)
        pnlbooksHeader.PerformLayout()
        pnlBookDetails.ResumeLayout(False)
        pnlBookDetails.PerformLayout()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(nudQuantity, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvBooks, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlbooksHeader As Panel
    Friend WithEvents lblBooksTitle As Label
    Friend WithEvents pnlBookDetails As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label7 As Label
    Friend WithEvents nudQuantity As NumericUpDown
    Friend WithEvents Label6 As Label
    Friend WithEvents cmbCATEGORY As ComboBox
    Friend WithEvents txtBookTitle As TextBox
    Friend WithEvents txtAuthor As TextBox
    Friend WithEvents txtISBN As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtBookID As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents btnAddBook As Button
    Friend WithEvents btnclear As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnUpdateBook As Button
    Friend WithEvents dgvBooks As DataGridView
End Class
