using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentsRegistrationApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string firstname = FirstName.Text;
            string lastname = LastName.Text;    
            string middleName = MiddleName.Text;

            string gender = "";
            if (male.Checked)
                gender = "Male";
            else if (female.Checked)
                gender = "Female";
            else
                gender = "Not Selected";

            string birthDate = day.SelectedItem + "/" +
                               Month.SelectedItem + "/" +
                               Year.SelectedItem;

            MessageBox.Show(
             "Student Name: " + FirstName.Text + " " +
                       MiddleName.Text + " " +
                       LastName.Text + "\n" +
             "Gender: " + (male.Checked ? "Male" : "Female") + "\n" +
             "Date of birth: " + day.SelectedItem + "/" +
                       Month.SelectedItem + "/" +
                       Year.SelectedItem

            );
        }
    }
}

        
    
