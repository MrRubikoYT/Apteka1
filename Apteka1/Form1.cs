using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Apteka1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename =| DataDirectory |\Database1.mdf; Integrated Security = True
        }

        private void лекарстваToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Lekarstva myForm1 = new Lekarstva();
            myForm1.Show();
        }

        private void продажиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Prodagi myForm1 = new Prodagi();
            myForm1.Show();
        }

        private void производителиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Proizvoditel myForm1 = new Proizvoditel();
            myForm1.Show();
        }

        private void складToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Sklad myForm1 = new Sklad();
            myForm1.Show();
        }
    }
}
