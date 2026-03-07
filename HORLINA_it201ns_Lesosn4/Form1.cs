using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HORLINA_it201ns_Lesosn4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRatePerHour.Text) ||
                string.IsNullOrWhiteSpace(txtNoOfHours.Text) ||
                string.IsNullOrWhiteSpace(txtOtherRate.Text) ||
                string.IsNullOrWhiteSpace(txtOtherHours.Text))
            {
                MessageBox.Show("Error. Fill in all required numeric fields before calculating.",
                                "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double ratePerHour, noOfHours;
            if (!double.TryParse(txtRatePerHour.Text, out ratePerHour))
            {
                MessageBox.Show("Error. Enter a valid numeric value.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtRatePerHour.Focus();
                return;
            }
            if (!double.TryParse(txtNoOfHours.Text, out noOfHours))
            {
                MessageBox.Show("Error. Enter a valid numeric value.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNoOfHours.Focus();
                return;
            }

            double otherRate, otherHours;
            if (!double.TryParse(txtOtherRate.Text, out otherRate))
            {
                MessageBox.Show("Error. Enter a valid number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOtherRate.Focus();
                return;
            }
            if (!double.TryParse(txtOtherHours.Text, out otherHours))
            {
                MessageBox.Show("Error. Enter a valid number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOtherHours.Focus();
                return;
            }

            double incomePerCutOff = ratePerHour * noOfHours;
            txtIncomePerCutOff.Text = incomePerCutOff.ToString("N2");

            double totalOtherIncome = otherRate * otherHours;
            txtTotalOtherIncomePay.Text = totalOtherIncome.ToString("N2");
        }
    }
}
