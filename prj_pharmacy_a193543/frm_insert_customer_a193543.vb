Public Class frm_insert_customer_a193543
    Dim myconnection As New OleDb.OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=DB_PHARMACY_A193543.accdb;Persist Security Info=False;")
    Private Sub frm_insert_customer_a193543_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        grd_customers.DataSource = run_sql_query("SELECT * FROM TBL_CUSTOMERS_A193543 ORDER BY FLD_CUSTOMER_ID")
        txt_id.Text = generate_id()
    End Sub
    Private Function generate_id() As String
        Dim lastID As String = run_sql_query("SELECT MAX(FLD_CUSTOMER_ID) AS LASTID FROM TBL_CUSTOMERS_A193543").Rows(0).Item("LASTID")

        If Not String.IsNullOrEmpty(lastID) Then
            Dim lastNumber As Integer
            If Integer.TryParse(Mid(lastID, 2), lastNumber) Then
                Dim newID As String = "C" & (lastNumber + 1).ToString()
                Return newID
            End If
        End If
        Return "C101"
    End Function

    Private Sub btn_insert_Click(sender As Object, e As EventArgs) Handles btn_insert.Click
        Dim customerId As String = If(String.IsNullOrEmpty(txt_id.Text), generate_id(), txt_id.Text)

        Dim mysql As String = "INSERT INTO TBL_CUSTOMERS_A193543 VALUES ('" & customerId & "', '" & txt_name.Text & "', '" & txt_phone.Text & "', '" & txt_address.Text & "', '" & txt_email.Text & "', '" & txt_age.Text & "')"
        Dim mywriter As New OleDb.OleDbCommand(mysql, myconnection)

        Try
            mywriter.Connection.Open()
            mywriter.ExecuteNonQuery()
            mywriter.Connection.Close()

            txt_id.Text = generate_id()
            txt_name.Text = ""
            txt_age.Text = ""
            txt_email.Text = ""
            txt_phone.Text = ""
            txt_address.Text = ""


            grd_customers.DataSource = run_sql_query("SELECT * FROM TBL_CUSTOMERS_A193543 ORDER BY FLD_CUSTOMER_ID")

            MsgBox("The customer """ & customerId & """ has been successfully added.")

        Catch ex As Exception
            Beep()
            MsgBox("There is a mistake in the data you entered, as shown below" & vbCrLf & vbCrLf & ex.Message)
            mywriter.Connection.Close()
        End Try
    End Sub
    Private Sub btn_insert_MouseHover(sender As Object, e As EventArgs) Handles btn_insert.MouseHover

        btn_insert.BackColor = Color.LightSeaGreen
    End Sub
    Private Sub btn_insert_MouseLeave(sender As Object, e As EventArgs) Handles btn_insert.MouseLeave

        btn_insert.BackColor = Color.White
    End Sub
End Class