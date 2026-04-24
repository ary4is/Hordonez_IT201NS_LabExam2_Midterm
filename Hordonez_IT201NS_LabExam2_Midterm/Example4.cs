using Hordonez_IT201NS_LabExam2_Midterm;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Hordonez_IT201NS_LabExam1_Midterm
{
    public partial class Example4 : Form
    {
        Price_Item_Value priceItemValue = new Price_Item_Value();
        Variables variables = new Variables();

        public Example4()
        {
            InitializeComponent();
        }

        private void GetPriceItemValue()
        {
            txtItem.Text = priceItemValue.GetItemName();
            txtPrice.Text = priceItemValue.GetPrice();
        }

        private void Example4_Load(object sender, EventArgs e)
        {
            txtItem.ReadOnly = true;
            txtPrice.ReadOnly = true;
            txtAmtPaid.ReadOnly = true;
            txtChange.ReadOnly = true;
        }

        private void quantityTxtbox()
        {
            txtQuantity.Clear();
            txtQuantity.Focus();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Meal A", "90.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Meal B", "120.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Meal C", "88.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Meal D", "100.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Meal 1", "95.00");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Meal 2", "120.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Meal 3", "120.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Meal 4", "120.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Meal Combo A", "120.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Meal Budget A", "110.00");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Meal Solo A", "190.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Meal Double A", "220.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox13_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Meal Couple A", "100.99");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox14_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Meal Friend A", "129.70");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox15_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Meal Combo D", "220.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox16_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Meal Solo A", "190.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox17_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Meal Double A", "220.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox18_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Meal Couple A", "100.99");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox19_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Meal Friend A", "129.70");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void pictureBox20_Click(object sender, EventArgs e)
        {
            priceItemValue.SetPriceItemValue("Meal Combo D", "220.50");
            GetPriceItemValue();
            quantityTxtbox();
        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtQuantity.Text) && !string.IsNullOrEmpty(txtPrice.Text))
                {
                    variables.price = Convert.ToDouble(txtPrice.Text);
                    variables.quantity = Convert.ToInt32(txtQuantity.Text);
                    variables.amount_paid = variables.price * variables.quantity;
                    txtAmtPaid.Text = variables.amount_paid.ToString("n");
                }
            }
            catch
            {

            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                variables.amount_paid = Convert.ToDouble(txtAmtPaid.Text);
                variables.cash_given = Convert.ToDouble(txtCashGiven.Text);

                if (variables.cash_given >= variables.amount_paid)
                {
                    variables.change = variables.cash_given - variables.amount_paid;

                    txtChange.Text = variables.change.ToString("C");
                    txtAmtPaid.Text = variables.amount_paid.ToString("C");
                    txtCashGiven.Text = variables.cash_given.ToString("C");

                    MessageBox.Show("Transaction successful!", "Success");
                }
                else
                {
                    MessageBox.Show("Insufficient Cash!", "Payment Error");
                }
            }
            catch
            {
                MessageBox.Show("Please check your inputs.", "Calculation Error");
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            txtItem.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
            txtAmtPaid.Clear();
            txtCashGiven.Clear();
            txtChange.Clear();
            txtQuantity.Focus();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            btnNew_Click(sender, e);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}