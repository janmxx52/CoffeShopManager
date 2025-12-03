using DGVPrinterHelper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ManagementCF.AllUserControls
{
    public partial class UC_PlaceOrder : UserControl
    {
        function fn = new function();
        String query;

        public UC_PlaceOrder()
        {
            InitializeComponent();
        }

        private void comboCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            String category = comboCategory.Text;
            query = "select name from items where category =N'" + category + "'";
            showItemList(query);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            String category = comboCategory.Text;
            query = "select name from items where category =N'" + category + "' and name like N'"+txtSearch.Text+"%'";
            showItemList(query);
        }

        private void showItemList(String query)
        {
            listBox1.Items.Clear();
            DataSet ds = fn.GetData(query);
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                listBox1.Items.Add(ds.Tables[0].Rows[i][0].ToString());
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtQuantityUpDown.ResetText();
            txtTotal.Clear();

            String text = listBox1.GetItemText(listBox1.SelectedItem);
            txtItemName.Text = text;
            query = "select price from items where name = N'" + text + "'";
            DataSet ds = fn.GetData(query);

            try
            {
                txtPrice.Text = ds.Tables[0].Rows[0][0].ToString();
            }
            catch
            {

            }
        }

        private void txtQuantityUpDown_ValueChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtPrice.Text) && Int64.TryParse(txtPrice.Text, out Int64 price))
            {
                Int64 quantity = (Int64)txtQuantityUpDown.Value;
                txtTotal.Text = (quantity * price).ToString();
            }
            else
            {
                txtTotal.Text = "0";
            }
        }

        protected int n, total = 0;


        private void btnAddtoCart_Click(object sender, EventArgs e)
        {
            if (txtTotal.Text != "0" && txtTotal.Text != "")
            {
                n = guna2DataGridView1.Rows.Add();
                guna2DataGridView1.Rows[n].Cells[0].Value = txtItemName.Text;
                guna2DataGridView1.Rows[n].Cells[1].Value = txtPrice.Text;
                guna2DataGridView1.Rows[n].Cells[2].Value = txtQuantityUpDown.Text;
                guna2DataGridView1.Rows[n].Cells[3].Value = txtTotal.Text;

                total += int.Parse(txtTotal.Text);
                labelTotalAmount.Text = "" + total;
            }
            else
            {
                MessageBox.Show("Số lượng tối thiểu cần phải là 1", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }


        int amount;
        private void guna2DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                amount = int.Parse(guna2DataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString());
            }
            catch
            {

            }
        }

        

        private void btnRemove_Click(object sender, EventArgs e)
        {
            try
            {
                guna2DataGridView1.Rows.RemoveAt(this.guna2DataGridView1.SelectedRows[0].Index);
            }
            catch
            {

            }
            total -= amount;
            labelTotalAmount.Text = "" + total;
        }
        private void btnPrint_Click(object sender, EventArgs e)
        {
            int rowIndex = guna2DataGridView1.Rows.Add();
            guna2DataGridView1.Rows[rowIndex].Cells[0].Value = "TỔNG CỘNG:";
            guna2DataGridView1.Rows[rowIndex].Cells[3].Value = total.ToString("N0") + " VND";
            guna2DataGridView1.Rows[rowIndex].DefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
            guna2DataGridView1.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.Red;
            DGVPrinter printer = new DGVPrinter();
            printer.Title = "HÓA ĐƠN KHÁCH HÀNG";
            printer.TitleFont = new Font("Arial", 16, FontStyle.Bold);
            printer.TitleAlignment = StringAlignment.Center;
            printer.SubTitle = "Ngày: " + TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow,
                TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time"))
                .ToString("dd/MM/yyyy HH:mm") + " giờ";
            printer.SubTitleFormatFlags = StringFormatFlags.LineLimit | StringFormatFlags.NoClip;
            printer.SubTitleAlignment = StringAlignment.Near;
            printer.PageNumbers = true;
            printer.PageNumberInHeader = false;
            printer.PorportionalColumns = true;
            printer.HeaderCellAlignment = StringAlignment.Near;
            printer.Footer = "\n\n\nCảm ơn quý khách!";
            printer.FooterAlignment = StringAlignment.Center;
            printer.FooterSpacing = 30; 
            printer.PrintDataGridView(guna2DataGridView1);
            guna2DataGridView1.Rows.RemoveAt(rowIndex);
            total = 0;
            guna2DataGridView1.Rows.Clear();
            labelTotalAmount.Text = total.ToString("N0") + " VND";
        }

    }
}
