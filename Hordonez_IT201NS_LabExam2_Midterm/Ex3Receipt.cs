using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hordonez_IT201NS_LabExam2_Midterm
{
    public partial class Ex3Receipt : Form
    {
        public Ex3Receipt(ListBox.ObjectCollection items, 
            string totalBill, string totalQty, string cash, string change)
        {
            InitializeComponent();

            foreach (var item in items)
            {
                printDisplayListbox.Items.Add(item);
            }
        }

        private void Ex3Receipt_Load(object sender, EventArgs e)
        {

        }
    }
}
