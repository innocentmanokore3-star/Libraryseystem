
Imports MySql.Data.MySqlClient
    Public Module DatabaseConnection
    Private ReadOnly connectionString As String = "server=localhost;Port=3306;Database=Schoollibrary;Uid=root;Pwd=Manoxy@2905*;"
    Public Function Getconnection() As MySqlConnection
            Return New MySqlConnection(connectionString)
        End Function
    End Module
