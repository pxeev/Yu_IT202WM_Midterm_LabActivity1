using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Yu_IT202WM_Midterm_LabActivity1
{
    public partial class Form2 : Form
    {
        public Form2(string emp_name, string dep, string cutoff, string payperiod,
              string basic_pay, string otherpay, string honorarium,
              string tax, string ssscont, string philhealthcont,
              string pagibigcont, string grossincome,
              string totaldeduction, string netincome)
        {
            InitializeComponent();

            LBL_EmployeeName.Text = emp_name;

            Random rnd = new Random();
            int emp_num = rnd.Next(1000000, 9999999);
            string employee_number = emp_num.ToString();
            LBL_EmployeeCode.Text = employee_number;

            LBL_Department.Text = dep;
            LBL_Cutoff.Text = cutoff;
            LBL_PayPeriod.Text = payperiod;
            LBL_BasicPay.Text = basic_pay;
            LBL_Overtime.Text = otherpay;
            LBL_TotalOvertime.Text = otherpay;
            LBL_Honorarium.Text = honorarium;
            LBL_WithholdingTax.Text = tax;
            LBL_SSSContribution.Text = ssscont;
            LBL_PhilhealthContribution.Text = pagibigcont;
            LBL_HDMFContribution.Text = philhealthcont;

            double oldnetincome = Convert.ToDouble(netincome);
            double olddeduction = Convert.ToDouble(totaldeduction);
            double newdeduction = olddeduction + 750;
            double newnetincome = oldnetincome - 750;

            LBL_GrossIncome.Text = grossincome;
            LBL_TotalEarnings.Text = grossincome;
            LBL_Deduction.Text = newdeduction.ToString();
            LBL_TotalDeduction.Text = newdeduction.ToString();
            LBL_NetIncome.Text = newnetincome.ToString();
        }

        private void lblEmployeeCode_Click(object sender, EventArgs e)
        {

        }

        private void lblOvertime_Click(object sender, EventArgs e)
        {

        }

        private void lblTax_Click(object sender, EventArgs e)
        {

        }

        private void lblSSSCont_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void lblTotalDeduction_Click(object sender, EventArgs e)
        {

        }

        private void lblWISP_Click(object sender, EventArgs e)
        {

        }
    }
}
