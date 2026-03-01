Imports System.Windows.Forms
Public Class form_insertproduct_a193543
    Dim defaultpicture As String = Application.StartupPath & "\pictures\nophoto.png"
    Private WithEvents OpenFileDialog1 As New System.Windows.Forms.OpenFileDialog()

    Private Sub form_insertproduct_a193543_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        grd_products.DataSource = run_sql_query("SELECT * FROM TBL_PRODUCTS_A193543 ORDER BY FLD_PRODUCT_ID")
        Dim printPrevious As Boolean = False
        txt_picture.Text = defaultpicture
        pic_product.BackgroundImage = Image.FromFile(defaultpicture)

        txt_id.Text = generate_id()
    End Sub

    Private Function generate_id() As String
        Dim lastID As String = run_sql_query("SELECT MAX(FLD_PRODUCT_ID) AS LASTID FROM TBL_PRODUCTS_A193543").Rows(0).Item("LASTID")

        If Not String.IsNullOrEmpty(lastID) Then
            Dim lastNumber As Integer
            If Integer.TryParse(Mid(lastID, 2), lastNumber) Then
                Dim newID As String = "A" & (lastNumber + 1).ToString()
                Return newID
            End If
        End If
        Return "A101"
    End Function

    Private Sub btn_insert_Click(sender As Object, e As EventArgs) Handles btn_insert.Click

        Dim productId As String = If(String.IsNullOrEmpty(txt_id.Text), generate_id(), txt_id.Text)

        Dim mysql As String = "INSERT INTO TBL_PRODUCTS_A193543 VALUES ('" & productId & "', '" & txt_name.Text & "', '" & txt_price.Text & "', '" & txt_type.Text & "', '" & txt_method.Text & "', '" & txt_description.Text & "', '" & txt_date.Text & "')"
        Dim mywriter As New OleDb.OleDbCommand(mysql, myconnection2)

        Try
            mywriter.Connection.Open()
            mywriter.ExecuteNonQuery()
            mywriter.Connection.Close()

            My.Computer.FileSystem.CopyFile(txt_picture.Text, "pictures\" & productId & ".jpg")

            txt_id.Text = generate_id()
            txt_name.Text = ""
            txt_date.Text = ""
            txt_description.Text = ""
            txt_method.Text = ""
            txt_price.Text = ""
            txt_type.Text = ""

            grd_products.DataSource = run_sql_query("SELECT * FROM TBL_PRODUCTS_A193543 ORDER BY FLD_PRODUCT_ID")

            MsgBox("The product """ & productId & """ has been successfully added.")

        Catch ex As Exception
            Beep()
            MsgBox("There is a mistake in the data you entered, as shown below" & vbCrLf & vbCrLf & ex.Message)
            mywriter.Connection.Close()
        End Try
    End Sub

    Private Sub btn_picture_Click(sender As Object, e As EventArgs) Handles btn_picture.Click
        Dim mydesktop As String = My.Computer.FileSystem.SpecialDirectories.Desktop

        OpenFileDialog1.InitialDirectory = mydesktop
        OpenFileDialog1.FileName = ""
        OpenFileDialog1.Filter = "All Files|*.*|Image Files|*.jpg;*.png"

        If OpenFileDialog1.ShowDialog() = DialogResult.OK Then
            pic_product.BackgroundImage = Image.FromFile(OpenFileDialog1.FileName)
            txt_picture.Text = OpenFileDialog1.FileName
        End If
    End Sub
    Private Sub btn_insert_MouseHover(sender As Object, e As EventArgs) Handles btn_insert.MouseHover

        btn_insert.BackColor = Color.LightSeaGreen
    End Sub
    Private Sub btn_insert_MouseLeave(sender As Object, e As EventArgs) Handles btn_insert.MouseLeave

        btn_insert.BackColor = Color.White
    End Sub
End Class