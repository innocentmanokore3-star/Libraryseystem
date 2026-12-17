Imports System.Drawing.Text
Imports System.Data
Imports MySql.Data.MySqlClient

Public Class frmBooks

    Private Sub frmBooks_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadBook()
    End Sub
    Private Sub loadBook()
        Try
            Using conn As MySqlConnection = Getconnection()
                conn.Open()
                Dim query As String = "SELECT BookID, BookTitle, Author, ISBN, Category, Quantity From Books"
                Using adapter As New MySqlDataAdapter(query, conn)
                    Dim table As New DataTable()
                    adapter.Fill(table)
                    dgvBooks.DataSource = table
                End Using

            End Using

        Catch ex As Exception
            MessageBox.Show("Unable to  books: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub dgvBooks_Cellclick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvBooks.CellClick
        If e.RowIndex < 0 Then
            Return
        End If
        Dim row As DataGridViewRow = dgvBooks.Rows(e.RowIndex)
        txtBookID.Text = row.Cells("BookID").Value.ToString()
        txtBookTitle.Text = row.Cells("BookTitle").Value.ToString()
        txtAuthor.Text = row.Cells("Author").Value.ToString()
        txtISBN.Text = row.Cells("ISBN").Value.ToString()
        cmbCATEGORY.Text = row.Cells("Category").Value.ToString()
        nudQuantity.Value = CDec(row.Cells("Quantity").Value)
    End Sub
    Private Sub TestDataBaseConnection()
        Try
            Using conn As MySql.Data.MySqlClient.MySqlConnection = Getconnection()
                conn.Open()
                MessageBox.Show("Succesfully connected to SchoolLibrary database", "Database connection", MessageBoxButtons.OK, MessageBoxIcon.Information)

            End Using
        Catch ex As Exception
            MessageBox.Show("Database connection Failed:" & ex.Message, "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnAddBook_Click(sender As Object, e As EventArgs) Handles btnAddBook.Click
        If txtBookTitle.Text.Trim() = "" OrElse txtAuthor.Text.Trim() = "" Then
            MessageBox.Show("please enter the book title and author.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Try
            Using conn As MySqlConnection = Getconnection()
                conn.Open()
                Dim query As String = "Insert Into Books (BookTitle, Author, ISBN, Category, Quantity)" & "Values(@title, @author, @isbn, @category, @quantity)"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@title", txtBookTitle.Text)
                    cmd.Parameters.AddWithValue("@author", txtAuthor.Text)
                    cmd.Parameters.AddWithValue("@isbn", txtISBN.Text)
                    cmd.Parameters.AddWithValue("@category", cmbCATEGORY.Text)
                    cmd.Parameters.AddWithValue("@quantity", nudQuantity.Value)
                    Dim rowsInserted As Integer = cmd.ExecuteNonQuery()
                    If rowsInserted > 0 Then
                        MessageBox.Show("Book added Succesfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        loadBook()
                        clearFields()
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Unable  book: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub clearFields()
        txtBookID.Clear()
        txtBookTitle.Clear()
        txtAuthor.Clear()
        txtISBN.Clear()
        cmbCategory.SelectedIndex = -1
        cmbCategory.text = ""
        nudQuantity.Value = 0

    End Sub

    Private Sub btnUpdateBook_Click(sender As Object, e As EventArgs) Handles btnUpdateBook.Click
        If txtBookID.Text.Trim() = "" Then
            MessageBox.Show("Please select a book to update.", "Missing selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Try
            Using conn As MySqlConnection = Getconnection()
                conn.Open()
                Dim query As String =
    "UPDATE Books SET BookTitle=@title, Author=@author, " &
    "ISBN=@isbn, Category=@category, Quantity=@quantity " &
    "WHERE BookID=@id"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@title", txtBookTitle.Text)
                    cmd.Parameters.AddWithValue("@author", txtAuthor.Text)
                    cmd.Parameters.AddWithValue("@isbn", txtISBN.Text)
                    cmd.Parameters.AddWithValue("@category", cmbCATEGORY.Text)
                    cmd.Parameters.AddWithValue("@quantity", nudQuantity.Value)
                    cmd.Parameters.AddWithValue("@id", txtBookID.Text)
                    Dim rowsUpdated As Integer = cmd.ExecuteNonQuery()
                    MessageBox.Show("Book updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End Using
            End Using
            loadBook()
            clearFields()
        Catch ex As Exception
            MessageBox.Show("Unable to update book: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click

        If txtBookID.Text.Trim() = "" Then
            MessageBox.Show("Please select a book to delete.",
                        "Missing Selection",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)
            Return
        End If

        Dim result As DialogResult =
        MessageBox.Show("Are you sure you want to delete this book?",
                        "Confirm Deletion",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question)

        If result = DialogResult.Yes Then

            Try
                Using conn As MySqlConnection = Getconnection()

                    conn.Open()

                    Dim query As String = "DELETE FROM Books WHERE BookID=@id"

                    Using cmd As New MySqlCommand(query, conn)

                        cmd.Parameters.AddWithValue("@id", CInt(txtBookID.Text))

                        Dim rowsDeleted As Integer = cmd.ExecuteNonQuery()

                        If rowsDeleted > 0 Then
                            MessageBox.Show("Book deleted successfully.",
                                        "Success",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Information)
                        Else
                            MessageBox.Show("No matching book was found.",
                                        "Delete Book",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Information)
                        End If

                    End Using

                End Using
                loadBook()
                clearFields()

            Catch ex As Exception

                MessageBox.Show("Unable to delete book: " & ex.Message,
                            "Database Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

            End Try

        End If

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnclear.Click

        clearFields()

    End Sub


End Class