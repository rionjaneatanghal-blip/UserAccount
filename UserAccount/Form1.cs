using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UserAccount
{
    public partial class Form1 : Form
    {
        Cashier cashier = new Cashier (
          "cashier101",
          "password123",
          "Clarisa Castro",
          "Finance"
      );

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (cashier.ValidateLogin(txtUsername.Text, txtPassword.Text))
            {
                MessageBox.Show(cashier.GetUserInfo());

                frmPurchaseDiscountedItem frm = new frmPurchaseDiscountedItem();

                this.Hide();
                frm.Show();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password");
            }
        }
    }
}
      
