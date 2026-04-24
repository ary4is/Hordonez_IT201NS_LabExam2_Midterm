using Hordonez_IT201NS_LabExam2_Midterm;
using System;
using System.Windows.Forms;

namespace Hordonez_IT201NS_LabExam1_Midterm
{
    public partial class Example2 : Form
    {
        Price_Item_Value priceItemValue = new Price_Item_Value();
        Variables variables = new Variables();

        public Example2()
        {
            InitializeComponent();
        }

        private void GetPriceItemValue()
        {
            txtItem.Text = priceItemValue.GetItemName();
            txtPrice.Text = priceItemValue.GetPrice();
        }

        private void computation_Formula_and_DisplayData()
        {
            variables.discounted_amt = (variables.quantity * variables.price) - variables.discount_amt;

            txtDiscount.Text = variables.discount_amt.ToString("n");
            txtDiscAmt.Text = variables.discounted_amt.ToString("n");
        }

        private void Example2_Load(object sender, EventArgs e)
        {
            txtItem.ReadOnly = true;
            txtPrice.ReadOnly = true;
            txtDiscount.ReadOnly = true;
            txtDiscAmt.ReadOnly = true;
            txtTotalQty.ReadOnly = true;
            txtTotalDisc.ReadOnly = true;
            txtTotalDiscAmt.ReadOnly = true;
            txtChange.ReadOnly = true;
        }

        private void quantityTxtbox()
        {
            txtQuantity.Clear();
            txtQuantity.Focus();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Chickenjoy Solo", "89.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Spaghetti Solo", "101.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Palabok Solo", "100.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Yumburger Solo", "111.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Burger Steak Solo", "120.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Nuggets Solo", "90.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Pepper Cream Solo", "101.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Tomato Cheese Solo", "123.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Chickenjoy Meal", "188.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Yumburger Meal", "680.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Spaghetti Meal", "199.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Palabok Meal", "99.00");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox13_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Burger Steak Meal", "190.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox14_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Pepper Cream Meal", "121.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox15_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Tomato Cheese Meal", "599.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox16_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Four Cheese Mac", "91.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox17_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Baked Mac", "81.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox18_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Baked Carbonara", "71.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox19_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Baked Bolognese", "211.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox20_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Shrimp Ala King", "576.00");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void ApplyDiscount(double rate)
        {
            try
            {
                variables.price = Convert.ToDouble(txtPrice.Text);
                variables.quantity = Convert.ToInt32(txtQuantity.Text);

                variables.discount_amt = (variables.quantity * variables.price) * rate;
                computation_Formula_and_DisplayData();
            }
            catch { MessageBox.Show("Select an item and enter quantity first."); }
        }

        private void rbnSenior_CheckedChanged(object sender, EventArgs e)
        {
            if (rbnSenior.Checked) ApplyDiscount(0.30);
        }

        private void rbnDiscCard_CheckedChanged(object sender, EventArgs e)
        {
            if (rbnDiscCard.Checked) ApplyDiscount(0.10);
        }

        private void rbnEmpDisc_CheckedChanged(object sender, EventArgs e)
        {
            if (rbnEmpDisc.Checked) ApplyDiscount(0.15);
        }

        private void rbnNoDisc_CheckedChanged(object sender, EventArgs e)
        {
            if (rbnNoDisc.Checked) ApplyDiscount(0.00);
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                variables.quantity = Convert.ToInt32(txtQuantity.Text);
                variables.discount_amt = Convert.ToDouble(txtDiscount.Text);
                variables.discounted_amt = Convert.ToDouble(txtDiscAmt.Text);
                variables.cash_given = Convert.ToDouble(txtCash.Text);

                variables.qty_total += variables.quantity;
                variables.discount_totalgiven += variables.discount_amt;
                variables.discounted_total += variables.discounted_amt;
                variables.change = variables.cash_given - variables.discounted_amt;

                txtTotalQty.Text = variables.qty_total.ToString();
                txtTotalDisc.Text = variables.discount_totalgiven.ToString("n");
                txtTotalDiscAmt.Text = variables.discounted_total.ToString("n");
                txtChange.Text = variables.change.ToString("n");

                MessageBox.Show("Transaction Successful!");
            }
            catch { MessageBox.Show("Please complete the order details."); }
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            try
            {
                variables.quantity = Convert.ToInt32(txtQuantity.Text);
                variables.discount_amt = Convert.ToDouble(txtDiscount.Text);
                variables.discounted_amt = Convert.ToDouble(txtDiscAmt.Text);
                variables.cash_given = Convert.ToDouble(txtCash.Text);

                variables.qty_total += variables.quantity;
                variables.discount_totalgiven += variables.discount_amt;
                variables.discounted_total += variables.discounted_amt;
                variables.change = variables.cash_given - variables.discounted_amt;

                txtTotalQty.Text = variables.qty_total.ToString();
                txtTotalDisc.Text = variables.discount_totalgiven.ToString("n");
                txtTotalDiscAmt.Text = variables.discounted_total.ToString("n");
                txtChange.Text = variables.change.ToString("n");

                MessageBox.Show("Transaction Successful!");
            }
            catch { MessageBox.Show("Please complete the order details."); }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            txtItem.Clear();
            txtQuantity.Clear();
            txtPrice.Clear();
            txtCash.Clear();
            txtChange.Clear();
            txtDiscount.Clear();
            txtDiscAmt.Clear();
            rbnNoDisc.Checked = true;

            txtTotalDisc.Clear();
            txtTotalDiscAmt.Clear();
            txtTotalQty.Clear();

            quantityTxtbox();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            txtItem.Clear();
            txtQuantity.Clear();
            txtPrice.Clear();
            txtCash.Clear();
            txtChange.Clear();
            txtDiscount.Clear();
            txtDiscAmt.Clear();
            rbnNoDisc.Checked = true;

            txtTotalDisc.Clear();
            txtTotalDiscAmt.Clear();
            txtTotalQty.Clear();

            quantityTxtbox();
        }

        private void Numpad_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            txtCash.Text += btn.Text;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}