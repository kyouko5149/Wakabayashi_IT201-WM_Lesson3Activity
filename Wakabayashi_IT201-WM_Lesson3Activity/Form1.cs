using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Wakabayashi_IT201_WM_Lesson3Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string[] programs = {
                "BS Information Technology", 
                "BS Computer Engineering", 
                "BS Electrical Engineering",
                "BS Computer Science", 
                "BS Mechanical Engineering", 
                "BS Industrial Engineering"
            };
            cbProgram.Items.AddRange(programs);

            string[] levels = { 
                "1st Year", 
                "2nd Year", 
                "3rd Year", 
                "4th Year", 
            };
            cbYearLvl.Items.AddRange(levels);

            cbMode.Items.Add("Installment");
            cbMode.SelectedIndex = 0;
        }

        private void CalculateTotalUnits()
        {
            double grandTotal = 0; 
            double lec1 = 0;
            double lab1 = 0;
            double lec2 = 0;
            double lab2 = 0;
            double lec3 = 0;
            double lab3 = 0;
            double lec4 = 0;
            double lab4 = 0;
            double lec5 = 0;
            double lab5 = 0;
            double lec6 = 0;
            double lab6 = 0;
            double lec7 = 0;
            double lab7 = 0;

            double.TryParse(txtLec1.Text, out lec1);
            double.TryParse(txtLabU1.Text, out lab1);
            double.TryParse(txtLec2.Text, out lec2);
            double.TryParse(txtLabU2.Text, out lab2);
            double.TryParse(txtLec3.Text, out lec3);
            double.TryParse(txtLabU3.Text, out lab3);
            double.TryParse(txtLec4.Text, out lec4);
            double.TryParse(txtLabU4.Text, out lab4);
            double.TryParse(txtLec5.Text, out lec5);
            double.TryParse(txtLabU5.Text, out lab5);
            double.TryParse(txtLec6.Text, out lec6);
            double.TryParse(txtLabU6.Text, out lab6);
            double.TryParse(txtLec7.Text, out lec7);
            double.TryParse(txtLabU7.Text, out lab7);

            grandTotal = lec1 + lab1 + lec2 + lab2 + lec3 + lab3 + lec4 + lab4 + lec5 + lab5 + lec6 + lab6 + lec7 + lab7;
            txtTotCU.Text = grandTotal.ToString();
        }

        private void Compute_Click(object sender, EventArgs e)
        {
            CalculateTotalUnits();

            double lecRate = 1500.00;
            double labRate = 2500.00;
            double ciscoFee = 4500.00;
            double bookletFee = 450.00;
            double sapFee = 2000.00;

            txtCisco.Text = ciscoFee.ToString("N2");
            txtExam.Text = bookletFee.ToString("N2");
            txtSAP.Text = sapFee.ToString("N2");

            double.TryParse(txtTotCU.Text, out double totalLecUnits);
            double tuitionFee = totalLecUnits * lecRate;

            double lab1, lab2, lab3, lab4, lab5, lab6, lab7;
            double.TryParse(txtLabU1.Text, out lab1);
            double.TryParse(txtLabU2.Text, out lab2);
            double.TryParse(txtLabU3.Text, out lab3);
            double.TryParse(txtLabU4.Text, out lab4);
            double.TryParse(txtLabU5.Text, out lab5);
            double.TryParse(txtLabU6.Text, out lab6);
            double.TryParse(txtLabU7.Text, out lab7);

            double totalLabUnits = lab1 + lab2 + lab3 + lab4 + lab5 + lab6 + lab7;
            double compLabFee = totalLabUnits * labRate;
            txtComLab.Text = compLabFee.ToString("N2");

            double totalMisc = compLabFee + ciscoFee + sapFee + bookletFee;

            txtTuition.Text = tuitionFee.ToString("N2");
            txtMisc.Text = totalMisc.ToString("N2");

            TotalOth.Text = totalMisc.ToString("N2");
            double grandTotal = tuitionFee + totalMisc;
            Totfee.Text = grandTotal.ToString("N2");

            double downpayment = 8000.00;
            double balance = grandTotal - downpayment;
            double installment = balance / 3;

            Down.Text = downpayment.ToString("N2");
            FirstIns.Text = installment.ToString("N2");
            SecondIns.Text = installment.ToString("N2");
            ThirdIns.Text = installment.ToString("N2");

            MOP.Text = "Installment";
            InsC.Text = "0.00";

            Amount.Text = grandTotal.ToString("N2");
            GrandTotal.Text = grandTotal.ToString("N2");
        }

        private void ClrSched_Click(object sender, EventArgs e)
        {
            foreach (Control ctrl in Schedule.Controls)
            {
                if (ctrl is TextBox)
                {
                    ((TextBox)ctrl).Clear();
                }
            }
            txtTotCU.Clear();
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClrStudInfo_Click(object sender, EventArgs e)
        {
            txtSName.Clear();
            txtSNum.Clear();
            cbProgram.SelectedIndex = -1;
            dateTimePicker1.Value = DateTime.Now;
            cbYearLvl.SelectedIndex = -1;
            cbScholar.SelectedIndex = -1;
        }
    }
}
