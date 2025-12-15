using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1st_lab_after_final
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var userName = "ashraful";
            var password = "ashraful";

            if (textBox1.Text == userName && textBox2.Text == password)
            {
                MessageBox.Show("You're logged in successfully, " + userName+ " sir!" );

                Form2 form2 = new Form2();
                form2.Text = "Welcome, " + userName;
                this.Hide();
                form2.Show();

                textBox1.Text = "";
                textBox2.Text = "";

            }
            else
            {
                MessageBox.Show("Invalid log in!");
            }
        }
    }
}
