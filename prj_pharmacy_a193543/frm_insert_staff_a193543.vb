Public Class frm_insert_staff_a193543
    Dim myconnection As New OleDb.OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=DB_PHARMACY_A193543.accdb;Persist Security Info=False;")
    Private Sub frm_insert_staff_a193543_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        grd_staffs.DataSource = run_sql_query("SELECT * FROM TBL_STAFF_A193543 ORDER BY FLD_STAFF_ID")
        txt_id.Text = generate_id()
    End Sub

    Private Function generate_id() As String
        Dim lastID As String = run_sql_query("SELECT MAX(FLD_STAFF_ID) AS LASTID FROM TBL_STAFF_A193543").Rows(0).Item("LASTID")

        If Not String.IsNullOrEmpty(lastID) Then
            Dim lastNumber As Integer
            If Integer.TryParse(Mid(lastID, 2), lastNumber) Then
                Dim newID As String = "S" & (lastNumber + 1).ToString()
                Return newID
            End If
        End If
        Return "S101"
    End Function

    Private Sub btn_insert_Click(sender As Object, e As EventArgs) Handles btn_insert.Click

        Dim staffId As String = If(String.IsNullOrEmpty(txt_id.Text), generate_id(), txt_id.Text)

        Dim mysql As String = "INSERT INTO TBL_STAFF_A193543 VALUES ('" & staffId & "', '" & txt_name.Text & "', '" & txt_position.Text & "', '" & txt_salary.Text & "')"
        Dim mywriter As New OleDb.OleDbCommand(mysql, myconnection)

        Try
            mywriter.Connection.Open()
            mywriter.ExecuteNonQuery()
            mywriter.Connection.Close()

            txt_id.Text = generate_id()
            txt_name.Text = ""
            txt_position.Text = ""
            txt_salary.Text = ""

            grd_staffs.DataSource = run_sql_query("SELECT * FROM TBL_STAFF_A193543 ORDER BY FLD_STAFF_ID")

            MsgBox("The staff """ & staffId & """ has been successfully added.")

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