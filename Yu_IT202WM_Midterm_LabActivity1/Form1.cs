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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string emp_name = TXT_EmployeeName.Text;
                string dep = TXT_Department.Text;
                string cutoff = TXT_Paydate.Text;
                string payperiod = TXT_Paydate.Text;
                string basic_pay = TXT_BI_Income.Text;
                string otherpay = TXT_OI_Income.Text;
                string honorarium = TXT_HI_Income.Text;
                string tax = TXT_IncomeTaxContribution.Text;
                string ssscont = TXT_SSSContribution.Text;
                string philhealthcont = TXT_PhilHealthContribution.Text;
                string pagibigcont = TXT_PagibigContribution.Text;
                string grossincome = TXT_SI_GrossIncome.Text;
                string totaldeduction = TXT_TotalDeduction.Text;
                string netincome = TXT_SI_NetIncome.Text;


                Form2 f2 = new Form2(emp_name, dep, cutoff, payperiod, basic_pay, otherpay, honorarium, tax, ssscont, pagibigcont, philhealthcont, grossincome, totaldeduction, netincome);
                f2.Show();
            }
            catch
            {
                MessageBox.Show("Incomplete Data.");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            TXT_BI_Rate.Clear();
            TXT_BI_NuumberOfHours.Clear();
            TXT_BI_Income.Clear();
            TXT_HI_Rate.Clear();
            TXT_HI_NumberOfHours.Clear();
            TXT_HI_Income.Clear();
            TXT_OI_Rate.Clear();
            TXT_OI_NumberOfHours.Clear();
            TXT_OI_Income.Clear();
            TXT_SI_GrossIncome.Clear();
            TXT_SI_NetIncome.Clear();
            TXT_SSSContribution.Clear();
            TXT_PhilHealthContribution.Clear();
            TXT_PagibigContribution.Clear();
            TXT_IncomeTaxContribution.Clear();
            TXT_SSSLoan.Clear();
            TXT_PagibigLoan.Clear();
            TXT_FacultySavingsDeposit.Clear();
            TXT_FacultySavingsLoan.Clear();
            TXT_SalaryLoan.Clear();
            TXT_OtherLoans.Clear();
            TXT_TotalDeduction.Clear();
            TXT_BI_Rate.Focus();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            TXT_EmployeeName.Clear();
            TXT_Department.Clear();
            TXT_FirstName.Clear();
            TXT_MiddleName.Clear();
            TXT_Surname.Clear();
            TXT_CivilStatus.Clear();
            TXT_QualifiedDependentStatus.Clear();
            TXT_Paydate.Clear();
            TXT_EmployeeStatus.Clear();
            TXT_Designation.Clear();
            TXT_BI_Rate.Clear();
            TXT_BI_NuumberOfHours.Clear();
            TXT_BI_Income.Clear();
            TXT_HI_Rate.Clear();
            TXT_HI_NumberOfHours.Clear();
            TXT_HI_Income.Clear();
            TXT_OI_Rate.Clear();
            TXT_OI_NumberOfHours.Clear();
            TXT_OI_Income.Clear();
            TXT_SI_GrossIncome.Clear();
            TXT_SI_NetIncome.Clear();
            TXT_SSSContribution.Clear();
            TXT_PhilHealthContribution.Clear();
            TXT_PagibigContribution.Clear();
            TXT_IncomeTaxContribution.Clear();
            TXT_SSSLoan.Clear();
            TXT_PagibigLoan.Clear();
            TXT_FacultySavingsDeposit.Clear();
            TXT_FacultySavingsLoan.Clear();
            TXT_SalaryLoan.Clear();
            TXT_OtherLoans.Clear();
            TXT_TotalDeduction.Clear();
            TXT_FirstName.Focus();
        }

        private void btnNetIncome_Click(object sender, EventArgs e)
        {
            try
            {
                double deduction = Convert.ToDouble(TXT_TotalDeduction.Text);
                double gross = Convert.ToDouble(TXT_SI_GrossIncome.Text);
                double net_income = gross - deduction;
                TXT_SI_NetIncome.Text = net_income.ToString();
            }
            catch (Exception)
            {
                MessageBox.Show("Please compute your gross income first.");
            }
        }

        private void btnGrossIncome_Click(object sender, EventArgs e)
        {
            double bi_rate, bi_numofhour, bi_income, hi_rate, hi_numofhour, hi_income, oi_rate, oi_numofhour, oi_income,
                   sss_loan, pagibig_loan, savings_deposit, savings_loan, salary_loan, other_loan;

            if (double.TryParse(TXT_BI_Rate.Text, out bi_rate) &&
               double.TryParse(TXT_BI_NuumberOfHours.Text, out bi_numofhour) &&
               double.TryParse(TXT_HI_Rate.Text, out hi_rate) &&
               double.TryParse(TXT_HI_NumberOfHours.Text, out hi_numofhour) &&
               double.TryParse(TXT_OI_Rate.Text, out oi_rate) &&
               double.TryParse(TXT_OI_NumberOfHours.Text, out oi_numofhour) &&
               double.TryParse(TXT_SSSLoan.Text, out sss_loan) &&
               double.TryParse(TXT_PagibigLoan.Text, out pagibig_loan) &&
               double.TryParse(TXT_FacultySavingsDeposit.Text, out savings_deposit) &&
               double.TryParse(TXT_FacultySavingsLoan.Text, out savings_loan) &&
               double.TryParse(TXT_SalaryLoan.Text, out salary_loan) &&
               double.TryParse(TXT_OtherLoans.Text, out other_loan)
               )
            {
                bi_income = bi_rate * bi_numofhour;
                hi_income = hi_rate * hi_numofhour;
                oi_income = oi_rate * oi_numofhour;

                double gross_income = bi_income + hi_income + oi_income;
                if (gross_income >= 0 &&
                    bi_income >= 0 &&
                    hi_income >= 0 &&
                    oi_income >= 0)
                {
                    string firstname, middlename, surname, fullname, department;
                    firstname = TXT_FirstName.Text;
                    middlename = TXT_MiddleName.Text;
                    surname = TXT_Surname.Text;
                    fullname = firstname + " " + middlename + " " + surname;
                    TXT_EmployeeName.Text = fullname;
                    department = TXT_Designation.Text;
                    TXT_Department.Text = department;
                    TXT_BI_Income.Text = bi_income.ToString();
                    TXT_HI_Income.Text = hi_income.ToString();
                    TXT_OI_Income.Text = oi_income.ToString();
                    TXT_SI_GrossIncome.Text = gross_income.ToString();

                    double sss_cont, philhealth_cont, pagibig_cont, incometax_cont;
                    if (gross_income < 5500)
                    {
                        sss_cont = 250.00;
                    }
                    else if (gross_income <= 6000)
                    {
                        sss_cont = 275.00;
                    }
                    else if (gross_income <= 6500)
                    {
                        sss_cont = 300.00;
                    }
                    else if (gross_income <= 7000)
                    {
                        sss_cont = 325.00;
                    }
                    else if (gross_income <= 7500)
                    {
                        sss_cont = 350.00;
                    }
                    else if (gross_income <= 8000)
                    {
                        sss_cont = 375.00;
                    }
                    else if (gross_income <= 8500)
                    {
                        sss_cont = 400.00;
                    }
                    else if (gross_income <= 9000)
                    {
                        sss_cont = 425.00;
                    }
                    else if (gross_income <= 9500)
                    {
                        sss_cont = 450.00;
                    }
                    else if (gross_income <= 10000)
                    {
                        sss_cont = 475.00;
                    }
                    else if (gross_income <= 10500)
                    {
                        sss_cont = 500.00;
                    }
                    else if (gross_income <= 11000)
                    {
                        sss_cont = 525.00;
                    }
                    else if (gross_income <= 11500)
                    {
                        sss_cont = 550.00;
                    }
                    else if (gross_income <= 12000)
                    {
                        sss_cont = 575.00;
                    }
                    else if (gross_income <= 12500)
                    {
                        sss_cont = 600.00;
                    }
                    else if (gross_income <= 13000)
                    {
                        sss_cont = 625.00;
                    }
                    else if (gross_income <= 13500)
                    {
                        sss_cont = 650.00;
                    }
                    else if (gross_income <= 14000)
                    {
                        sss_cont = 675.00;
                    }
                    else if (gross_income <= 14500)
                    {
                        sss_cont = 700.00;
                    }
                    else if (gross_income <= 15000)
                    {
                        sss_cont = 725.00;
                    }
                    else if (gross_income <= 15500)
                    {
                        sss_cont = 750.00;
                    }
                    else if (gross_income <= 16000)
                    {
                        sss_cont = 775.00;
                    }
                    else if (gross_income <= 16500)
                    {
                        sss_cont = 800.00;
                    }
                    else if (gross_income <= 17000)
                    {
                        sss_cont = 825.00;
                    }
                    else if (gross_income <= 17500)
                    {
                        sss_cont = 850.00;
                    }
                    else if (gross_income <= 18000)
                    {
                        sss_cont = 875.00;
                    }
                    else if (gross_income <= 18500)
                    {
                        sss_cont = 900.00;
                    }
                    else if (gross_income <= 19000)
                    {
                        sss_cont = 925.00;
                    }
                    else if (gross_income <= 19500)
                    {
                        sss_cont = 950.00;
                    }
                    else if (gross_income <= 20000)
                    {
                        sss_cont = 975.00;
                    }
                    else
                    {
                        sss_cont = 1000.00;
                    }

                    TXT_SSSContribution.Text = sss_cont.ToString();
                    pagibig_cont = 200;

                    if (gross_income <= 10000)
                    {
                        philhealth_cont = 500 / 2;
                    }
                    else if (gross_income < 50000)
                    {
                        philhealth_cont = 1250 / 2;
                    }
                    else if (gross_income < 100000)
                    {
                        philhealth_cont = 2500 / 2;
                    }
                    else
                    {
                        philhealth_cont = 5000 / 2;
                    }

                    TXT_PagibigContribution.Text = pagibig_cont.ToString();
                    TXT_PhilHealthContribution.Text = philhealth_cont.ToString();

                    if (gross_income <= 250000)
                    {
                        incometax_cont = 0;
                    }
                    else if (gross_income > 250000 && gross_income <= 400000)
                    {
                        incometax_cont = (gross_income - 250000) * 0.15;
                    }
                    else if (gross_income > 400000 && gross_income <= 800000)
                    {
                        incometax_cont = ((gross_income - 400000) * 0.2) + 22500;
                    }
                    else if (gross_income > 800000 && gross_income <= 2000000)
                    {
                        incometax_cont = ((gross_income - 800000) * 0.25) + 102500;
                        TXT_IncomeTaxContribution.Text = incometax_cont.ToString();
                    }
                    else if (gross_income > 200000 && gross_income <= 8000000)
                    {
                        incometax_cont = ((gross_income - 2000000) * 0.3) + 402500;
                    }
                    else
                    {
                        incometax_cont = ((gross_income - 8000000) * 0.35) + 2202500;
                    }
                    TXT_IncomeTaxContribution.Text = incometax_cont.ToString();
                    double total_deduction = sss_cont + pagibig_cont + philhealth_cont + incometax_cont + sss_loan + pagibig_loan + savings_deposit + savings_loan + salary_loan + other_loan;
                    TXT_TotalDeduction.Text = total_deduction.ToString();
                }
                else
                {
                    MessageBox.Show("Inputs should not be a negative value.");
                }
            }
            else
            {
                MessageBox.Show("Input invalid, please input a valid value.");
            }
        }

        private void TXT_Surname_TextChanged(object sender, EventArgs e)
        {

        }

        private void TXT_EmployeeStatus_TextChanged(object sender, EventArgs e)
        {

        }

        private void TXT_Designation_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
