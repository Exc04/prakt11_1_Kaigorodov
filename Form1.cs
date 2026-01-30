using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pract11_Kaigorodov
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            student studik = new student((double)numericUpDown1.Value);

            studik.name = textBox1.Text;
            studik.rost = (double)numericUpDown2.Value;
            studik.Student1((double)numericUpDown1.Value);
            studik.eda = (double)numericUpDown3.Value;
            studik.SetEat(studik.eda);
            MessageBox.Show(string.Format($"Студент {studik.name} который съел {studik.eda} кг еды, станет: \nРост {studik.rost} см \nВес {studik.GetEat()} кг"));
        }

        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown3_ValueChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
