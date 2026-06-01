using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RepeatPizzaProject
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        void UpdateSize()
        {
            UpdateTotalPrice();
            foreach (Control control in Grp_Size.Controls)
            {
                if (control is RadioButton Rd && Rd.Checked)
                {
                    Lb_SizeName.Text = Rd.Text;
                }
            }
        }

        void UpdateCrust()
        {
            UpdateTotalPrice();
            foreach (Control control in Grp_Crust.Controls)
            {
                if (control is RadioButton Rd && Rd.Checked)
                {
                    Lb_CrustName.Text = Rd.Text;
                }
            }
        }

        void UpdateWhereToEat()
        {
            foreach (Control control in Grp_WhereToEat.Controls)
            {
                if (control is RadioButton Rd && Rd.Checked)
                {
                    Lb_WhereToEat.Text = Rd.Text;
                }
            }
        }

        void UpdateToppings()
        {
            UpdateTotalPrice();
            string ToppingName="";
            foreach(Control control in Grp_Topping.Controls)
            {
                if (control is CheckBox Rd && Rd.Checked)
                {
                    ToppingName += Rd.Text + ", ";
                }
            }
            Lb_ToppingsName.Text = ToppingName.TrimEnd(' ', ',');
        }

        float CalculatePriceSize()
        {
            float Price = 0;
            foreach (Control control in Grp_Size.Controls)
            {
                if (control is RadioButton Rd && Rd.Checked)
                {
                    Price = Convert.ToSingle(Rd.Tag);
                }
            }
            return Price;
        }

        float CalculatePriceCrust()
        {
            float Price = 0;
            foreach (Control control in Grp_Crust.Controls)
            {
                if (control is RadioButton Rd && Rd.Checked)
                {
                    Price = Convert.ToSingle(Rd.Tag);
                }
            }
            return Price;
        }

        float CalculatePriceToppings()
        {
            float Price = 0;
            foreach (Control control in Grp_Topping.Controls)
            {
                if (control is CheckBox Rd && Rd.Checked)
                {
                    Price += Convert.ToSingle(Rd.Tag);
                }
            }
            return Price;
        }

        void UpdateTotalPrice()
        {
            float total_Price = (CalculatePriceToppings() + CalculatePriceCrust() + CalculatePriceSize());
            int Count = Convert.ToInt32(numericUpDown1.Value); 
            Lb_Price.Text = (total_Price*Count).ToString()+"$";
        }

        private void Rd_Small_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void Rd_Medium_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void Rd_Large_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void Rd_Thin_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void Rd_Thick_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void Rd_EatIn_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void Rd_TakeOut_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void Chk_ExtraChees_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void Chk_Onions_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void Chk_Mushrooms_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void Chk_Olives_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void Chk_Tomatoes_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void Chk_GreenPeppers_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void Btn_OrderPizza_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Confirm Order !", "Confrirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question)==DialogResult.OK)
            {
                if (MessageBox.Show("Order Placed Successfully", "Success", MessageBoxButtons.OK) == DialogResult.OK)
                {
                    Grp_Crust.Enabled = false;
                    Grp_Size.Enabled = false;
                    Grp_Topping.Enabled = false;
                    Grp_WhereToEat.Enabled = false;
                    Btn_OrderPizza.Enabled = false;
                }
            }
        }
        void ResetOrderSummary()
        {
            UpdateSize();
            UpdateCrust();
            UpdateToppings();
            UpdateWhereToEat();
            UpdateTotalPrice();

        }

        void ResetOrder()
        {
            Grp_Crust.Enabled = true;
            Grp_Size.Enabled = true;
            Grp_Topping.Enabled = true;
            Grp_WhereToEat.Enabled = true;
            Btn_OrderPizza.Enabled = true;

            Rd_Medium.Checked = true;
            Rd_Thin.Checked = true;

            Chk_ExtraChees.Checked = false;
            Chk_GreenPeppers.Checked = false;
            Chk_Mushrooms.Checked = false;
            Chk_Olives.Checked = false;
            Chk_Onions.Checked = false;
            Chk_Tomatoes.Checked = false;

            ResetOrderSummary();
        }

        private void Btn_ResetForm_Click(object sender, EventArgs e)
        {
            ResetOrder();
        }

        private void Lb_Price_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotalPrice();
        }
    }
}
