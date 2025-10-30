using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Apteka1
{
    public partial class Lekarstva : Form
    {
        public Lekarstva()
        {
            InitializeComponent();
        }
        SqlConnection con;
        SqlDataAdapter da;
        SqlCommand cmd;
        DataSet ds;

        void Get_List()
        {
            con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database1.mdf;Integrated Security=True");
            da = new SqlDataAdapter("SELECT * FROM Lekarstva", con);
            SqlCommandBuilder commandBuilder = new SqlCommandBuilder(da);

            ds = new DataSet();
            con.Open();
            da.Fill(ds, "Lekarstva");

            lekarstvaDataGridView.DataSource = ds.Tables["Lekarstva"];

            lekarstvaDataGridView.Columns[0].HeaderText = "ID Лекарства";
            lekarstvaDataGridView.Columns[1].HeaderText = "Имя";
            lekarstvaDataGridView.Columns[2].HeaderText = "Код";
            lekarstvaDataGridView.Columns[3].HeaderText = "Форма";
            lekarstvaDataGridView.Columns[4].HeaderText = "Дозировка(шт.)";
            lekarstvaDataGridView.Columns[5].HeaderText = "Производитель";
            lekarstvaDataGridView.Columns[6].HeaderText = "Срок годностив(г.)";
            lekarstvaDataGridView.Columns[7].HeaderText = "Условия хранения(℃)";
            lekarstvaDataGridView.Columns[8].HeaderText = "Цена";
            con.Close();
        }

        private void lekarstvaBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {

        }

        private void Lekarstva_Load(object sender, EventArgs e)
        {
            Get_List();
        }

        private void bindingNavigatorAddNewItem_Click(object sender, EventArgs e)
        {

        }

        private void bindingNavigatorDeleteItem_Click(object sender, EventArgs e)
        {

        }

        private void fillByToolStripButton_Click(object sender, EventArgs e)
        {
            try
            {
                this.lekarstvaTableAdapter.FillBy(this.database1DataSet.Lekarstva);
            }
            catch (System.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }

        }

        private void fillBy1ToolStripButton_Click(object sender, EventArgs e)
        {
            try
            {
                this.lekarstvaTableAdapter.FillBy1(this.database1DataSet.Lekarstva);
            }
            catch (System.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }

        }
    }
}