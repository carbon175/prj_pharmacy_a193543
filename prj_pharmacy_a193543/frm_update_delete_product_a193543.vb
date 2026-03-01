Imports System.IO
Public Class frm_update_delete_product_a193543
    Dim mydatatable As New DataTable
    Dim current_id As String
    Dim defaultpicture As String = Application.StartupPath & "\pictures\default.png"
    Dim openFileDialog1 As New OpenFileDialog()
    Dim current_code As String
    Dim changedPic As Boolean = False
    Dim newPic_path As String
    Private Sub frm_update_delete_product_a193543_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim myconnection As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=DB_PHARMACY_A193543.accdb;Persist Security Info=False;"
        Dim mysql As String = "SELECT FLD_PRODUCT_ID FROM TBL_PRODUCTS_A193543 ORDER BY FLD_PRODUCT_ID"
        Dim myreader As New OleDb.OleDbDataAdapter(mysql, myconnection)
        myreader.Fill(mydatatable)
        refresh_grid()
        get_current_id()
    End Sub
    Private Sub txt_search_TextChanged(sender As System.Object, e As System.EventArgs) Handles txt_search.TextChanged
        refresh_grid(txt_search.Text)
    End Sub
    Private Sub refresh_grid(Optional searchFilter As String = "")
        Dim mysql As String
        If String.IsNullOrEmpty(searchFilter) Then
            mysql = "SELECT * FROM TBL_PRODUCTS_A193543 ORDER BY FLD_PRODUCT_ID"
        Else
            mysql = $"SELECT * FROM TBL_PRODUCTS_A193543 WHERE FLD_PRODUCT_NAME LIKE '%{searchFilter}%' ORDER BY FLD_PRODUCT_ID"
        End If

        Dim myreader As New OleDb.OleDbDataAdapter(mysql, myconnection)
        mydatatable.Clear()
        myreader.Fill(mydatatable)
        grd_products.DataSource = mydatatable
    End Sub
    Private Sub refresh_text(id As String)
        Dim mysql As String = "SELECT * FROM TBL_PRODUCTS_A193543 WHERE FLD_PRODUCT_ID='" & id & "'"
        Dim jpgPath As String = $"pictures/{id}.jpg"
        Dim pngPath As String = $"pictures/{id}.png"
        Dim mydatatable As New DataTable
        Dim myreader As New OleDb.OleDbDataAdapter(mysql, myconnection)

        myreader.Fill(mydatatable)
        Dim current_row As Integer = grd_products.CurrentRow.Index
        If mydatatable.Rows.Count > 0 Then
            current_id = If(grd_products(0, current_row).Value IsNot Nothing, grd_products(0, current_row).Value.ToString(), "")

            txt_id.Text = current_id
            txt_name.Text = mydatatable.Rows(0).Item("FLD_PRODUCT_NAME").ToString()
            txt_price.Text = mydatatable.Rows(0).Item("FLD_PRICE").ToString()
            txt_description.Text = mydatatable.Rows(0).Item("FLD_DESCRIPTION").ToString()
            txt_type.Text = mydatatable.Rows(0).Item("FLD_TYPE").ToString()
            txt_method.Text = mydatatable.Rows(0).Item("FLD_METHOD_ADMIN").ToString()

            Dim manufacturingDate As DateTime = Convert.ToDateTime(mydatatable.Rows(0).Item("FLD_MANUFACTURING_DATE"))
            txt_date.Text = manufacturingDate.ToString("dd/MM/yyyy")

            ' Set the image path
            Dim picturePath As String = $"pictures/{grd_products(0, current_row).Value}.jpg"

            If Not File.Exists(picturePath) Then
                picturePath = $"pictures/{grd_products(0, current_row).Value}.png"
            End If

            If File.Exists(picturePath) Then
                Using fs As New FileStream(picturePath, FileMode.Open, FileAccess.Read)
                    pic_product.Image = Image.FromStream(fs)
                End Using
            Else
                pic_product.Image = Image.FromFile("pictures/nophoto.png")

            End If
        End If

    End Sub
    Private Sub clear_fields()
        txt_id.Text = ""
        txt_name.Text = ""
        txt_date.Text = ""
        txt_description.Text = ""
        txt_method.Text = ""
        txt_price.Text = ""
        txt_type.Text = ""

    End Sub
    Private Sub grd_products_CellClick(sender As Object, e As System.Windows.Forms.DataGridViewCellEventArgs)
        get_current_id()
    End Sub
    Private Sub btn_update_Click(sender As System.Object, e As System.EventArgs) Handles btn_update.Click
        Dim updateCommand As String = "UPDATE TBL_PRODUCTS_A193543 SET " &
        "FLD_PRODUCT_NAME='" & txt_name.Text & "', " &
        "FLD_PRICE=" & txt_price.Text & ", " &
        "FLD_METHOD_ADMIN='" & txt_method.Text & "', " &
        "FLD_TYPE='" & txt_type.Text & "', " &
        "FLD_DESCRIPTION='" & txt_description.Text & "', " &
        "FLD_MANUFACTURING_DATE='" & txt_date.Text & "' " &
        "WHERE FLD_PRODUCT_ID='" & current_id & "'"

        If changedPic Then
            Try
                If File.Exists("pictures\" & txt_id.Text & ".jpg") Then
                    File.Delete("pictures\" & txt_id.Text & ".jpg")
                End If
            Catch ex As Exception
                Console.WriteLine("An error occurred: " & ex.Message)
            End Try
            My.Computer.FileSystem.CopyFile(newPic_path, "pictures\" & txt_id.Text & ".jpg")
        End If

        run_sql_command(updateCommand)
        Beep()
        MsgBox("You have successfully updated the product """ & current_id & """.")
        refresh_grid()
        clear_fields()
        get_current_id()
    End Sub
    Private Sub get_current_id()
        Dim current_row As Integer = grd_products.CurrentRow.Index
        current_id = grd_products(0, current_row).Value
        txt_id.Text = current_id
        txt_name.Text = grd_products(1, current_row).Value
        txt_date.Text = grd_products(6, current_row).Value
        txt_description.Text = grd_products(5, current_row).Value
        txt_method.Text = grd_products(4, current_row).Value
        txt_price.Text = grd_products(2, current_row).Value
        txt_type.Text = grd_products(3, current_row).Value
    End Sub
    Private Sub grd_products_SelectionChanged(sender As Object, e As EventArgs) Handles grd_products.SelectionChanged
        If grd_products.SelectedRows.Count > 0 Then
            Dim selectedProductId As String = grd_products.SelectedRows(0).Cells("FLD_PRODUCT_ID").Value.ToString()
            refresh_text(selectedProductId)
        End If
    End Sub
    Private Sub btn_delete_Click(sender As System.Object, e As System.EventArgs) Handles btn_delete.Click
        Dim delete_confirmation = MsgBox("Are you sure you would like to delete the product """ & current_id & """?", MsgBoxStyle.YesNo)

        If delete_confirmation = MsgBoxResult.Yes Then
            If pic_product.BackgroundImage IsNot Nothing Then

                pic_product.BackgroundImage.Dispose()
                pic_product.BackgroundImage = Nothing
                pic_product.BackgroundImage = Image.FromFile("pictures/nophoto.png")
            End If

            Dim imagePath As String = Path.Combine("pictures", txt_id.Text & ".jpg")
            Try
                If File.Exists(imagePath) Then
                    File.Delete(imagePath)
                End If
            Catch ex As Exception
                MsgBox("An error occurred: " & ex.Message)
            End Try

            run_sql_command("DELETE FROM TBL_PRODUCTS_A193543 WHERE FLD_PRODUCT_ID='" & current_id & "'")

            Beep()
            MsgBox("The product """ & current_id & """ has been successfully deleted.")
            refresh_grid()
            clear_fields()
            get_current_id()
        End If
    End Sub

    Private Sub btn_change_picture_Click(sender As Object, e As EventArgs) Handles btn_change_picture.Click

        Dim mydesktop As String = My.Computer.FileSystem.SpecialDirectories.Desktop

        openFileDialog1.InitialDirectory = mydesktop
        openFileDialog1.FileName = ""
        openFileDialog1.Filter = "JPG files (*.jpg)|*.jpg"
        openFileDialog1.ShowDialog()

        pic_product.Image = Image.FromFile(openFileDialog1.FileName)
        newPic_path = openFileDialog1.FileName
        changedPic = True
    End Sub
    Private Sub btn_delete_picture_Click(sender As Object, e As EventArgs) Handles btn_delete_picture.Click
        Dim delete_picture_confirmation = MsgBox("Are you sure you would like to delete the picture of product """ & current_id & """?", MsgBoxStyle.YesNo)

        If delete_picture_confirmation = MsgBoxResult.Yes Then
            If pic_product.BackgroundImage IsNot Nothing Then

                pic_product.BackgroundImage.Dispose()
                pic_product.BackgroundImage = Nothing

            End If

            Dim imagePath As String = Path.Combine("pictures", txt_id.Text & ".jpg")
            Try
                If File.Exists(imagePath) Then
                    File.Delete(imagePath)
                    pic_product.Image = Image.FromFile("pictures/nophoto.png")
                End If
            Catch ex As Exception
                MsgBox("An error occurred: " & ex.Message)
            End Try
        End If
    End Sub

End Class