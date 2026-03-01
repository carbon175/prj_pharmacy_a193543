Imports System.Data.OleDb

Public Class frm_orderinfo_a193543
    Dim current_date As String = Date.Now.ToString("yyyy-MM-dd HH:mm:ss")
    Dim myconnection As New OleDb.OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=DB_PHARMACY_A193543.accdb;Persist Security Info=False;")

    Private Sub frm_orderinfo_a193543_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim query As String = "SELECT TBL_ORDERS_A193543.FLD_ORDER_ID, TBL_ORDERS_A193543.FLD_CUSTOMER_ID, TBL_ORDERS_A193543.FLD_STAFF_ID, " &
                              "TBL_ORDERDETAILS_A193543.FLD_PRODUCT_ID, TBL_ORDERDETAILS_A193543.FLD_QUANTITY, TBL_ORDERDETAILS_A193543.FLD_TOTAL_AMOUNT, TBL_ORDERDETAILS_A193543.FLD_DATE_TIME " &
                              "FROM TBL_ORDERS_A193543 " &
                              "INNER JOIN TBL_ORDERDETAILS_A193543 ON TBL_ORDERS_A193543.FLD_ORDER_ID = TBL_ORDERDETAILS_A193543.FLD_ORDER_ID " &
                              "ORDER BY TBL_ORDERS_A193543.FLD_ORDER_ID"

        grd_orders.DataSource = run_sql_query(query)
        refresh_grid()
        txt_id.Text = generate_id()
        txt_time.Text = current_date
        load_customers()
        load_staffs()
        load_products()
    End Sub
    Private Sub refresh_grid()
        Dim query As String = "SELECT TBL_ORDERS_A193543.FLD_ORDER_ID, TBL_ORDERS_A193543.FLD_CUSTOMER_ID, TBL_ORDERS_A193543.FLD_STAFF_ID, " &
                          "TBL_ORDERDETAILS_A193543.FLD_PRODUCT_ID, TBL_ORDERDETAILS_A193543.FLD_QUANTITY, TBL_ORDERDETAILS_A193543.FLD_TOTAL_AMOUNT, TBL_ORDERDETAILS_A193543.FLD_DATE_TIME " &
                          "FROM TBL_ORDERS_A193543 " &
                          "INNER JOIN TBL_ORDERDETAILS_A193543 ON TBL_ORDERS_A193543.FLD_ORDER_ID = TBL_ORDERDETAILS_A193543.FLD_ORDER_ID " &
                          "ORDER BY TBL_ORDERS_A193543.FLD_ORDER_ID"

        Dim mydatatable As New DataTable
        Dim myreader As New OleDb.OleDbDataAdapter(query, myconnection)
        myreader.Fill(mydatatable)
        grd_orders.DataSource = mydatatable
    End Sub

    Private Sub load_customers()
        Dim customerQuery As String = "SELECT FLD_CUSTOMER_ID FROM TBL_CUSTOMERS_A193543 ORDER BY FLD_CUSTOMER_ID"
        Dim customerTable As New DataTable
        Dim customerAdapter As New OleDb.OleDbDataAdapter(customerQuery, myconnection)
        customerAdapter.Fill(customerTable)

        cmb_customer.DataSource = customerTable
        cmb_customer.DisplayMember = "FLD_CUSTOMER_ID"
        cmb_customer.ValueMember = "FLD_CUSTOMER_ID"
    End Sub

    Private Sub load_staffs()
        Dim staffQuery As String = "SELECT FLD_STAFF_ID FROM TBL_STAFF_A193543 ORDER BY FLD_STAFF_ID"
        Dim staffTable As New DataTable
        Dim staffAdapter As New OleDb.OleDbDataAdapter(staffQuery, myconnection)
        staffAdapter.Fill(staffTable)

        cmb_staff.DataSource = staffTable
        cmb_staff.DisplayMember = "FLD_STAFF_ID"
        cmb_staff.ValueMember = "FLD_STAFF_ID"
    End Sub

    Private Sub load_products()
        Dim productQuery As String = "SELECT FLD_PRODUCT_ID FROM TBL_PRODUCTS_A193543 ORDER BY FLD_PRODUCT_ID"
        Dim productTable As New DataTable
        Dim productAdapter As New OleDb.OleDbDataAdapter(productQuery, myconnection)
        productAdapter.Fill(productTable)

        cmb_product.DataSource = productTable
        cmb_product.DisplayMember = "FLD_PRODUCT_ID"
        cmb_product.ValueMember = "FLD_PRODUCT_ID"
    End Sub

    Private Function generate_id() As String
        Dim lastIDRow As DataRow = run_sql_query("SELECT MAX(FLD_ORDER_ID) AS LASTID FROM TBL_ORDERS_A193543").Rows(0)
        If lastIDRow("LASTID") IsNot DBNull.Value Then
            Dim lastID As String = lastIDRow("LASTID").ToString()
            Dim newID As String = "R" & Mid(lastID, 2) + 1
            Return newID
        Else
            Return "R101"
        End If
    End Function

    Private Sub btn_insert_Click(sender As Object, e As EventArgs) Handles btn_insert.Click
        Try
            Using myconnection As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=DB_PHARMACY_A193543.accdb;Persist Security Info=False;")
                myconnection.Open()
                Using mytransaction As OleDbTransaction = myconnection.BeginTransaction()
                    Try
                        Dim orderId As String = txt_id.Text
                        Dim customerId As String
                        Dim staffId As String

                        If cmb_customer.SelectedItem IsNot Nothing Then
                            customerId = cmb_customer.SelectedValue.ToString()
                        Else
                            customerId = cmb_customer.Text
                        End If

                        If cmb_staff.SelectedItem IsNot Nothing Then
                            staffId = cmb_staff.SelectedValue.ToString()
                        Else
                            staffId = cmb_staff.Text
                        End If

                        ' 检查订单是否已存在
                        Dim checkOrderQuery As String = "SELECT COUNT(*) FROM TBL_ORDERS_A193543 WHERE FLD_ORDER_ID = '" & orderId & "'"
                        Dim orderCount As Integer = CInt(run_sql_query(checkOrderQuery).Rows(0)(0))

                        If orderCount = 0 Then
                            ' 插入订单到 TBL_ORDERS_A193543 表
                            Dim orderSql As String = "INSERT INTO TBL_ORDERS_A193543 (FLD_ORDER_ID, FLD_CUSTOMER_ID, FLD_STAFF_ID) " &
                                                     "VALUES ('" & orderId & "', '" & customerId & "', '" & staffId & "')"

                            Using mywriter As New OleDbCommand(orderSql, myconnection, mytransaction)
                                mywriter.ExecuteNonQuery()
                            End Using
                        End If

                        ' 获取产品详细信息
                        Dim productId As String
                        If cmb_product.SelectedItem IsNot Nothing Then
                            productId = cmb_product.SelectedValue.ToString()
                        Else
                            productId = cmb_product.Text
                        End If

                        ' 在TBL_ORDERDETAILS_A193543表中使用Order ID和Product ID作为组合主键
                        Dim detailsSql As String = "INSERT INTO TBL_ORDERDETAILS_A193543 (FLD_ORDER_ID, FLD_PRODUCT_ID, FLD_QUANTITY, FLD_TOTAL_AMOUNT, FLD_DATE_TIME) " &
                           "VALUES ('" & orderId & "', '" & productId & "', '" & txt_quantity.Text & "', '" & txt_total.Text & "', '" & txt_time.Text & "')"

                        Using mywriter As New OleDbCommand(detailsSql, myconnection, mytransaction)
                            mywriter.ExecuteNonQuery()
                        End Using


                        mytransaction.Commit()

                        grd_orders.DataSource = run_sql_query("SELECT * FROM TBL_ORDERS_A193543 ORDER BY FLD_ORDER_ID")
                        refresh_grid()
                        txt_id.Text = generate_id()
                        cmb_customer.SelectedIndex = -1
                        cmb_product.SelectedIndex = -1
                        cmb_staff.SelectedIndex = -1
                        txt_quantity.Text = ""
                        txt_total.Text = ""
                        txt_time.Text = Date.Now.ToString("yyyy-MM-dd HH:mm:ss")

                        MsgBox("The order """ & orderId & """ has been successfully added.")
                    Catch ex As Exception
                        mytransaction.Rollback()
                        Beep()
                        MsgBox("Transaction rolled back due to an error: " & vbCrLf & vbCrLf & ex.Message)
                    End Try
                End Using
            End Using
        Catch ex As Exception
            Beep()
            MsgBox("There is a mistake in the data you entered, as shown below" & vbCrLf & vbCrLf & ex.Message)
        End Try

        txt_time.Text = current_date
        load_customers()
        load_staffs()
        load_products()
    End Sub
    Private Sub cmb_product_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmb_product.SelectedIndexChanged
        txt_total.Text = ""
        txt_quantity.Text = ""
    End Sub

    Private Sub btn_calculate_Click(sender As Object, e As EventArgs) Handles btn_calculate.Click
        calculate()
    End Sub

    Private Sub calculate()
        Dim productId As String

        ' Check if a selected value is available
        If cmb_product.SelectedItem IsNot Nothing Then
            productId = cmb_product.SelectedValue.ToString()
        Else
            ' If no selected value, use the typed text
            productId = cmb_product.Text
        End If

        ' Check if quantity is empty
        If String.IsNullOrEmpty(txt_quantity.Text) Then
            MessageBox.Show("Please enter a quantity.")
            Return
        End If

        ' Continue with the calculation
        Dim priceQuery As String = "SELECT FLD_PRICE FROM TBL_PRODUCTS_A193543 WHERE FLD_PRODUCT_ID = '" & productId & "'"
        Dim priceTable As DataTable = run_sql_query(priceQuery)

        If priceTable.Rows.Count > 0 Then ' Check if there is a matching record
            Dim quantity As Integer = Integer.Parse(txt_quantity.Text)
            Dim price As Decimal = Decimal.Parse(priceTable.Rows(0)("FLD_PRICE").ToString())

            Dim totalAmount As Double = quantity * price

            txt_total.Text = totalAmount.ToString()
        Else
            MessageBox.Show("Invalid product selection or entry.")
        End If
    End Sub
    Private Sub btn_calculate_MouseHover(sender As Object, e As EventArgs) Handles btn_calculate.MouseHover

        btn_calculate.BackColor = Color.LightSeaGreen
    End Sub
    Private Sub btn_calculate_MouseLeave(sender As Object, e As EventArgs) Handles btn_calculate.MouseLeave

        btn_calculate.BackColor = Color.White
    End Sub
    Private Sub btn_insert_MouseHover(sender As Object, e As EventArgs) Handles btn_insert.MouseHover

        btn_insert.BackColor = Color.LightSeaGreen
    End Sub
    Private Sub btn_insert_MouseLeave(sender As Object, e As EventArgs) Handles btn_insert.MouseLeave

        btn_insert.BackColor = Color.White
    End Sub
End Class
