using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Highest_Lowest_Sorter
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'personelDataSet.Table' table. You can move, or remove it, as needed.
            this.tableTableAdapter.Fill(this.personelDataSet.Table);

        }

        private void Highest_Click(object sender, EventArgs e)
        {
            this.tableTableAdapter.Fill(this.personelDataSet.Table);
            decimal highest = personelDataSet.Table.Max(row => row.HourlyPayRate);
            MessageBox.Show("the highest pay rate is:  $" + highest.ToString("F2"));
        }

        private void Lowest_Click(object sender, EventArgs e)
        {
            this.tableTableAdapter.Fill(this.personelDataSet.Table);
            decimal low = personelDataSet.Table.Min(row => row.HourlyPayRate);
            MessageBox.Show("The lowest pay rate is: $" + low.ToString("F2"));
        }
    }
}
