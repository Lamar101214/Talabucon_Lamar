using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Talabucon_Lamar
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

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void EnterButton_Click(object sender, EventArgs e)
        {
            string firstName = firstnameTB.Text;
            string LastName = LastNameTB.Text;

            outputFN.Text = firstName;
            outputLN.Text = LastName;

            Form2 next = new Form2();
            this.Hide();
            next.ShowDialog();
           

         



            MessageBox.Show("User is: " + firstName + "" + LastName);

        

       
       
    

        }
    }
}

