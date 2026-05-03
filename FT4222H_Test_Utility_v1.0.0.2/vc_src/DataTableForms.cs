using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace csharp_ft4222_tool_gui
{
    public partial class DataTableForms : Form
    {
        object beginCellEditValue;
        public DataTableForms()
        {
            InitializeComponent();
        }

        public void SetTableData(DataTable data, string devName)
        {
            if (devName == "I2C")
            {
                data.Columns.Add("Item", typeof(string));
                data.Columns.Add("I2CDev", typeof(string));
                data.Columns.Add("Addr", typeof(string));
                data.Columns.Add("W/R", typeof(string));
                data.Columns.Add("Len", typeof(string));
                data.Columns.Add("Data", typeof(string));
            }
            if (devName == "SPI")
            {
                data.Columns.Add("Item", typeof(string));
                data.Columns.Add("SPIDev", typeof(string));
                data.Columns.Add("Mode", typeof(string));
                data.Columns.Add("W/R", typeof(string));
                data.Columns.Add("Len", typeof(string));
                data.Columns.Add("Data", typeof(string));
            }
            dataGridView1.DataSource = data;
            dataGridView1.Columns[0].Width = 60;
            dataGridView1.Columns[1].Width = 60;
            dataGridView1.Columns[2].Width = 60;
            dataGridView1.Columns[3].Width = 60;
            dataGridView1.Columns[4].Width = 60;
            dataGridView1.Columns[5].Width = 400;
            dataGridView1.Font = new Font("Consolas", 10);
        }

        public void SetDataTableFocus()
        {
            int lastRowIndex = dataGridView1.Rows.Count - 1;
            if (lastRowIndex >= 0)
            {
                dataGridView1.ClearSelection();
                dataGridView1.Rows[lastRowIndex].Selected = true;
                dataGridView1.FirstDisplayedScrollingRowIndex = lastRowIndex;
                dataGridView1.Focus();
            }
        }

        private void dataGridView1_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            int columnIndex = e.ColumnIndex;
            int rowIndex = e.RowIndex;

            beginCellEditValue = dataGridView1.Rows[rowIndex].Cells[columnIndex].Value;
            if (dataGridView1.Columns[columnIndex].Name != "Data")
            {
                e.Cancel = true;
                beginCellEditValue = null;
                return;
            }
        }

        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            int columnIndex = e.ColumnIndex;
            int rowIndex = e.RowIndex;

            if (beginCellEditValue != null)
            {
                dataGridView1.Rows[rowIndex].Cells[columnIndex].Value = beginCellEditValue;
            }
        }
    }
}
