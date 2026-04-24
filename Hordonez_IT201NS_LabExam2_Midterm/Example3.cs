using Hordonez_IT201NS_LabExam2_Midterm;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Hordonez_IT201NS_LabExam1_Midterm
{
    public partial class Example3 : Form
    {
        Price_Item_Value priceItemValue = new Price_Item_Value();
        Variables variables = new Variables();

        public Example3()
        {
            InitializeComponent();
        }

        private void Example3_Load(object sender, EventArgs e)
        {
            txtPrice.ReadOnly = true;
            txtDiscount.ReadOnly = true;
            txtDiscAmt.ReadOnly = true;
            txtTotalBills.ReadOnly = true;
            txtTotalQty.ReadOnly = true;
            txtChange.ReadOnly = true;

            grpBundleA.Enabled = false;
            grpBundleB.Enabled = false;
        }

        private void GetPriceItemValue()
        {
            txtPrice.Text = priceItemValue.GetPrice();
        }

        private void SetBundle(string bundleType)
        {
            if (string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                MessageBox.Show("Please enter quantity first!", "Input Required");
                rbnBundleA.Checked = false;
                rbnBundleB.Checked = false;
                return;
            }

            string itemName = (bundleType == "A") ? "Food Bundle A" : "Food Bundle B";
            string priceVal = (bundleType == "A") ? "1500.00" : "1200.00";

            priceItemValue.SetPriceItemValue(itemName, priceVal);
            GetPriceItemValue();

            if (bundleType == "A")
                bundleA1.Checked = bundleA2.Checked = bundleA3.Checked = bundleA4.Checked = bundleA5.Checked = true;
            else
                bundleB1.Checked = bundleB2.Checked = bundleB3.Checked = bundleB4.Checked = bundleB5.Checked = true;

            variables.price = Convert.ToDouble(priceVal);
            variables.quantity = Convert.ToInt32(txtQuantity.Text);
            double subtotal = variables.price * variables.quantity;

            displayListbox.Items.Add($"{itemName} ({variables.price:n} x {variables.quantity}) = {subtotal:n}");

            variables.qty_total += variables.quantity;
            variables.discounted_total += subtotal;

            txtTotalBills.Text = variables.discounted_total.ToString("n");
            txtTotalQty.Text = variables.qty_total.ToString();
            txtQuantity.Clear();
        }

        private void rbnBundleA_CheckedChanged(object sender, EventArgs e) { if (rbnBundleA.Checked) SetBundle("A"); }
        private void rbnBundleB_CheckedChanged(object sender, EventArgs e) { if (rbnBundleB.Checked) SetBundle("B"); }

        private void ProcessOrder(CheckBox chk, string itemPrice, Image itemImage)
        {
            if (!chk.Checked) return;
            if (string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                MessageBox.Show("Please enter quantity!");
                chk.Checked = false;
                return;
            }

            variables.price = Convert.ToDouble(itemPrice);
            variables.quantity = Convert.ToInt32(txtQuantity.Text);
            double subtotal = variables.price * variables.quantity;

            picOrderImg.Image = itemImage;
            displayListbox.Items.Add($"{chk.Text} ({variables.price:n} x {variables.quantity}) = {subtotal:n}");

            variables.qty_total += variables.quantity;
            variables.discounted_total += subtotal;

            txtTotalBills.Text = variables.discounted_total.ToString("n");
            txtTotalQty.Text = variables.qty_total.ToString();
            txtQuantity.Clear();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e) => ProcessOrder(checkBox1, "500.99", pictureBox1.Image);
        private void checkBox2_CheckedChanged(object sender, EventArgs e) => ProcessOrder(checkBox2, "550.99", pictureBox2.Image);
        private void checkBox3_CheckedChanged(object sender, EventArgs e) => ProcessOrder(checkBox3, "600.99", pictureBox3.Image);
        private void checkBox4_CheckedChanged(object sender, EventArgs e) => ProcessOrder(checkBox4, "700.50", pictureBox4.Image);
        private void checkBox5_CheckedChanged(object sender, EventArgs e) => ProcessOrder(checkBox5, "500.00", pictureBox5.Image);
        private void checkBox6_CheckedChanged(object sender, EventArgs e) => ProcessOrder(checkBox6, "750.00", pictureBox6.Image);
        private void checkBox7_CheckedChanged(object sender, EventArgs e) => ProcessOrder(checkBox7, "700.00", pictureBox7.Image);
        private void checkBox8_CheckedChanged(object sender, EventArgs e) => ProcessOrder(checkBox8, "850.00", pictureBox8.Image);
        private void checkBox9_CheckedChanged(object sender, EventArgs e) => ProcessOrder(checkBox9, "450.00", pictureBox9.Image);
        private void checkBox10_CheckedChanged(object sender, EventArgs e) => ProcessOrder(checkBox10, "650.00", pictureBox10.Image);
        private void checkBox11_CheckedChanged(object sender, EventArgs e) => ProcessOrder(checkBox11, "575.00", pictureBox11.Image);
        private void checkBox12_CheckedChanged(object sender, EventArgs e) => ProcessOrder(checkBox12, "575.00", pictureBox12.Image);
        private void checkBox13_CheckedChanged(object sender, EventArgs e) => ProcessOrder(checkBox13, "575.00", pictureBox13.Image);
        private void checkBox14_CheckedChanged(object sender, EventArgs e) => ProcessOrder(checkBox14, "575.00", pictureBox14.Image);
        private void checkBox15_CheckedChanged(object sender, EventArgs e) => ProcessOrder(checkBox15, "575.00", pictureBox15.Image);
        private void checkBox16_CheckedChanged(object sender, EventArgs e) => ProcessOrder(checkBox16, "400.00", pictureBox16.Image);
        private void checkBox17_CheckedChanged(object sender, EventArgs e) => ProcessOrder(checkBox17, "400.00", pictureBox17.Image);
        private void checkBox18_CheckedChanged(object sender, EventArgs e) => ProcessOrder(checkBox18, "400.00", pictureBox18.Image);
        private void checkBox19_CheckedChanged(object sender, EventArgs e) => ProcessOrder(checkBox19, "400.00", pictureBox19.Image);
        private void checkBox20_CheckedChanged(object sender, EventArgs e) => ProcessOrder(checkBox20, "400.00", pictureBox20.Image);

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                double totalBill = variables.discounted_total;
                double discount = string.IsNullOrEmpty(txtDiscount.Text) ? 0 : Convert.ToDouble(txtDiscount.Text);
                double amountToPay = totalBill - discount;
                double cashGiven = Convert.ToDouble(txtCashGiven.Text);

                if (cashGiven >= amountToPay)
                {
                    variables.change = cashGiven - amountToPay;
                    txtChange.Text = variables.change.ToString("n");
                    txtDiscAmt.Text = amountToPay.ToString("n");

                    displayListbox.Items.Add("--------------------------------------------------");
                    displayListbox.Items.Add("TRANSACTION SUMMARY");
                    displayListbox.Items.Add($"Total Items: {txtTotalQty.Text}");
                    displayListbox.Items.Add($"Grand Total: {amountToPay:n}");
                    displayListbox.Items.Add($"Cash Given:  {cashGiven:n}");
                    displayListbox.Items.Add($"Change:      {variables.change:n}");
                    displayListbox.TopIndex = displayListbox.Items.Count - 1;
                }
                else { MessageBox.Show("Insufficient Cash!"); }
            }
            catch
            { 
                MessageBox.Show("Invalid Input. Please ensure all fields are filled correctly."); 
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (displayListbox.SelectedIndex != -1)
            {
                if (MessageBox.Show("Remove this item?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    displayListbox.Items.RemoveAt(displayListbox.SelectedIndex);

                    variables.qty_total = 0;
                    variables.discounted_total = 0;
                    txtTotalBills.Clear();
                    txtTotalQty.Clear();
                    MessageBox.Show("Item removed. Please re-add or re-calculate.");
                }
            }
            else { MessageBox.Show("Select an item first."); }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtChange.Text))
            {
                MessageBox.Show("Calculate first!");
                return;
            }

            Ex3Receipt receiptForm = new Ex3Receipt(displayListbox.Items, txtTotalBills.Text, txtTotalQty.Text, txtCashGiven.Text, txtChange.Text);
            receiptForm.ShowDialog();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            variables.qty_total = 0;
            variables.discounted_total = 0;
            displayListbox.Items.Clear();
            txtTotalBills.Clear();
            txtTotalQty.Clear();
            txtCashGiven.Clear();
            txtChange.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
            txtDiscount.Clear();
            txtDiscAmt.Clear();
            picOrderImg.Image = null;
            rbnBundleA.Checked = rbnBundleB.Checked = false;
        }

        private void btnExit_Click(object sender, EventArgs e) { this.Close(); }
    }
}