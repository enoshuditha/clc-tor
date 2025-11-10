using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace clc_tor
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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                double num1 = double.Parse(txtNum1.Text);
                double num2 = double.Parse(txtNum2.Text);
                double result = num1 + num2;
                lblResult.Text = "Result: " + result.ToString();
            }
            catch
            {
                lblResult.Text = "Please enter valid numbers!";
            }
        }

        private void btnSub_Click(object sender, EventArgs e)
        {
            try
            {
                double num1 = double.Parse(txtNum1.Text);
                double num2 = double.Parse(txtNum2.Text);
                double result = num1 - num2;
                lblResult.Text = "Result: " + result.ToString();
            }
            catch
            {
                lblResult.Text = "Please enter valid numbers!";
            }
        }

        private void btnMul_Click(object sender, EventArgs e)
        {
            try
            {
                double num1 = double.Parse(txtNum1.Text);
                double num2 = double.Parse(txtNum2.Text);
                double result = num1 * num2;
                lblResult.Text = "Result: " + result.ToString();
            }
            catch
            {
                lblResult.Text = "Please enter valid numbers!";
            }
        }

        private void btnDiv_Click(object sender, EventArgs e)
        {
            try
            {
                double num1 = double.Parse(txtNum1.Text);
                double num2 = double.Parse(txtNum2.Text);

                if (num2 == 0)
                {
                    lblResult.Text = "Cannot divide by zero!";
                    return;
                }

                double result = num1 / num2;
                lblResult.Text = "Result: " + result.ToString();
            }
            catch
            {
                lblResult.Text = "Please enter valid numbers!";
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            txtNum1.Clear();
            txtNum2.Clear();
            lblResult.Text = "Result:";
            txtNum1.Focus();
        }
    }
}
