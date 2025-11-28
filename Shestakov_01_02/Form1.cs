using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Shestakov_01_02
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e) // кнопка для компьютера
        {
            if (textBox1.Text != "" && textBox2.Text != "" && textBox3.Text != "")
            {
                Computer pc = new Computer(textBox1.Text, Convert.ToDouble(textBox2.Text), Convert.ToDouble(textBox3.Text));
                richTextBox1.Text = pc.Info();
            }
            else
            {
                MessageBox.Show("Заполните все поля комьютера!");
            }
        }

        private void button2_Click(object sender, EventArgs e) // кнопка для винчестера
        {
            if (textBox1.Text != "" && textBox2.Text != "" && textBox3.Text != "" && textBox4.Text != "")
            {
                Vinchester vin = new Vinchester(textBox1.Text, Convert.ToDouble(textBox2.Text), Convert.ToDouble(textBox3.Text), Convert.ToDouble(textBox4.Text));
                if (vin.Qp() == 0)
                {
                    MessageBox.Show("Неверно введен объем винчестера!");
                }
                else
                {
                    richTextBox2.Text = vin.Info();
                }
            }
            else
            {
                MessageBox.Show("Заполните все поля комьютера!");
            }
        }
    }
}
