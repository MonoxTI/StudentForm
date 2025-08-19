using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Exam_practice
{
    public partial class Form1 : Form
    {
        //creating an instance of the datahandler class so we can use its methodds
        datahandler handler= new datahandler();
        public Form1()
        {
            InitializeComponent();
            dataGridView1.DataSource = handler.getstudent();
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
        //update
        private void button2_Click(object sender, EventArgs e)
        {
            // storing user input
            int studentNumber = int.Parse(txtstudentnumber.Text);
            string name = txtname.Text;
            string surname = txtsurname.Text;
            string course = txtcource.Text;
            int age = int.Parse(txtage.Text);
            string phone = txtphone.Text;

            handler.updatestudent(studentNumber,name, surname, course, age, phone);

            dataGridView1.DataSource = handler.getstudent();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            // storing user input
            //int studentNumber = int.Parse(txtstudentnumber.Text);
            string name = txtname.Text;
            string surname = txtsurname.Text;
            string course = txtcource.Text;
            int age = int.Parse(txtage.Text);
            string phone = txtphone.Text;

            handler.Addstudent( name, surname, course, age, phone);

            dataGridView1.DataSource = handler.getstudent();
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            // storing user input
            int studentNumber = int.Parse(txtstudentnumber.Text);
           

            handler.delete(studentNumber);

            dataGridView1.DataSource = handler.getstudent();
        
    }
    }
}
