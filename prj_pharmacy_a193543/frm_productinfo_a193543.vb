Imports System.IO
Public Class frm_productinfo_a193543
    Dim mydatatable As New DataTable
    Dim current_id As String
    Private Sub frm_product_a193543_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim myconnection As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=DB_PHARMACY_A193543.accdb;Persist Security Info=False;"
        Dim mysql As String = "SELECT FLD_PRODUCT_ID FROM TBL_PRODUCTS_A193543 ORDER BY FLD_PRODUCT_ID"
        Dim myreader As New OleDb.OleDbDataAdapter(mysql, myconnection)
        myreader.Fill(mydatatable)

        refresh_product_grid()
        get_current_id()
    End Sub
    Private Sub txt_search_TextChanged(sender As System.Object, e As System.EventArgs) Handles txt_search.TextChanged
        refresh_grid()
    End Sub
    Private Sub get_current_id()
        Dim current_row As Integer = grd_products.CurrentRow.Index
        current_id = grd_products(0, current_row).Value

        txt_name.Text = grd_products(1, current_row).Value
        txt_date.Text = grd_products(6, current_row).Value
        txt_description.Text = grd_products(5, current_row).Value
        txt_method.Text = grd_products(4, current_row).Value
        txt_price.Text = grd_products(2, current_row).Value
        txt_type.Text = grd_products(3, current_row).Value
    End Sub
    Private Sub refresh_grid()
        Dim mysql As String = "SELECT * FROM TBL_PRODUCTS_A193543 WHERE FLD_PRODUCT_NAME like '%" & txt_search.Text & "%' ORDER BY FLD_PRODUCT_ID"
        Dim mydatatable As New DataTable
        Dim myreader As New OleDb.OleDbDataAdapter(mysql, myconnection)
        myreader.Fill(mydatatable)
        grd_products.DataSource = mydatatable
    End Sub
    Private Sub refresh_product_grid()
        Dim mysql As String = "SELECT * FROM TBL_PRODUCTS_A193543 ORDER BY FLD_PRODUCT_ID"
        Dim myreader As New OleDb.OleDbDataAdapter(mysql, myconnection)
        mydatatable.Clear()
        myreader.Fill(mydatatable)
        grd_products.DataSource = mydatatable
    End Sub

    Private Sub grd_products_SelectionChanged(sender As Object, e As EventArgs) Handles grd_products.SelectionChanged
        If grd_products.SelectedRows.Count > 0 Then
            ' Get the product ID from the selected row
            Dim selectedProductId As String = grd_products.SelectedRows(0).Cells("FLD_PRODUCT_ID").Value.ToString()

            ' Call the method to refresh information based on the selected product ID
            refresh_text(selectedProductId)
        End If
    End Sub
    Private Sub refresh_text(id As String)
        Dim mysql As String = "SELECT * FROM TBL_PRODUCTS_A193543 WHERE FLD_PRODUCT_ID='" & id & "'"
        Dim jpgPath As String = $"pictures/{id}.jpg"
        Dim pngPath As String = $"pictures/{id}.png"
        Dim mydatatable As New DataTable
        Dim myreader As New OleDb.OleDbDataAdapter(mysql, myconnection)

        myreader.Fill(mydatatable)
        If mydatatable.Rows.Count > 0 Then

            Dim productID As String = mydatatable.Rows(0).Item("FLD_PRODUCT_ID").ToString()
            txt_id.Text = productID
            txt_name.Text = mydatatable.Rows(0).Item("FLD_PRODUCT_NAME").ToString()
            txt_price.Text = mydatatable.Rows(0).Item("FLD_PRICE").ToString()
            txt_description.Text = mydatatable.Rows(0).Item("FLD_DESCRIPTION").ToString()
            txt_type.Text = mydatatable.Rows(0).Item("FLD_TYPE").ToString()
            txt_method.Text = mydatatable.Rows(0).Item("FLD_METHOD_ADMIN").ToString()

            Dim manufacturingDate As DateTime = Convert.ToDateTime(mydatatable.Rows(0).Item("FLD_MANUFACTURING_DATE"))
            txt_date.Text = manufacturingDate.ToString("dd/MM/yyyy")

            ' Set the image path
            Dim picturePath As String = $"pictures/{productID}.jpg"

            If Not File.Exists(picturePath) Then
                picturePath = $"pictures/{productID}.png"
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
End Class