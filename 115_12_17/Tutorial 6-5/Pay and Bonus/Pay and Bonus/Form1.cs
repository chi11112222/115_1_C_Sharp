using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pay_and_Bonus
{
    public partial class Form1 : Form
    {
        // Constant field for the contribution rate
        private const decimal CONTRIB_RATE = 0.05m;

        public Form1()
        {
            InitializeComponent();
        }

        // The InputIsValid method converts the user input and stores
        // it in the arguments (passed by reference). If the conversion
        // is successful, the method returns true. Otherwise it returns
        // false.
        

        private void calculateButton_Click(object sender, EventArgs e)
        {
            decimal grossPay = 0m, bonus = 0m;
            if (InputIsValid(ref grossPay, ref bonus))
            {
                decimal contribution = CalculateContribution(grossPay, bonus);

                contributionLabel.Text = contribution.ToString("C");
            }
            
        }

        private bool InputIsValid(ref decimal grossPay, ref decimal bonus)
        {
            bool isValid = true;
            if (decimal.TryParse(grossPayTextBox.Text, out grossPay))
            {
                if (decimal.TryParse(bounsTextBox.Text, out bonus))
                {
                    isValid = true;
                }
                else
                {
                    isValid = false;
                    MessageBox.Show("Please enter a valid decimal number for bonus.", "Input Error");
                }
            }
            else
            {
                isValid = false;
                MessageBox.Show("Please enter a valid decimal number for gross pay.", "Input Error");
            }
            return isValid;
        }

        private void clearInterface()
        {
            // Clear the text boxes and label.
            grossPayTextBox.Clear();
            bonusTextBox.Clear();
            contributionLabel.Text = string.Empty;
            // Set focus to the gross pay text box.
            grossPayTextBox.Focus();
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }
    }
}
