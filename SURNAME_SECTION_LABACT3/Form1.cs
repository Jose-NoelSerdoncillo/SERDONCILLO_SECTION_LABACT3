using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SURNAME_SECTION_LABACT3{

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

    private void label1_Click_1(object sender, EventArgs e)
    {

    }

    private void label2_Click(object sender, EventArgs e)
    {

    }

    private void button1_Click(object sender, EventArgs e)
    {
        textBox1.Clear();
        textBox2.Clear();
        textBox3.Clear();
        textBox4.Clear();
        textBox5.Clear();
        textBox1.Focus();
    }

    private void button3_Click(object sender, EventArgs e)
    {
        this.Close();
    }

        private void button2_Click(object sender, EventArgs e)
        {
            double v1, v2, v3, v4, v5;
            double.TryParse(textBox1.Text, out v1);
            double.TryParse(textBox2.Text, out v2);
            double.TryParse(textBox3.Text, out v3);
            double.TryParse(textBox4.Text, out v4);
            double.TryParse(textBox5.Text, out v5);

            double abs1 = Math.Abs(v1);
            double abs2 = Math.Abs(v2);
            double abs3 = Math.Abs(v3);
            double abs4 = Math.Abs(v4);
            double abs5 = Math.Abs(v5);

            double sqrt1 = Math.Sqrt(v1);
            double sqrt2 = Math.Sqrt(v2);
            double sqrt3 = Math.Sqrt(v3);
            double sqrt4 = Math.Sqrt(v4);
            double sqrt5 = Math.Sqrt(v5);

            double f1 = Math.Floor(v1);
            double f2 = Math.Floor(v2);
            double f3 = Math.Floor(v3);
            double f4 = Math.Floor(v4);
            double f5 = Math.Floor(v5);

            double max =
            Math.Max(Math.Max(Math.Max(Math.Max(v1, v2), v3), v4), v5);
            double min =
            Math.Min(Math.Min(Math.Min(Math.Min(v1, v2), v3), v4), v5);

            label6.Text = "Result\n\n" +
                   $"Absolute Values : {abs1}, {abs2}, {abs3}, {abs4}, {abs5}\n" +
                   $"Square Roots: {sqrt1:f2}, {sqrt2:f2}, {sqrt3:f2}, {sqrt4:f2}, {sqrt5:f2}\n"+
                   $"Floor Values: {f1}, {f2}, {f3}, {f4}, {f5}\n" +
                   $"Maximum Value: {max}\n" +
                   $"Minimum Value: {min}";

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}

