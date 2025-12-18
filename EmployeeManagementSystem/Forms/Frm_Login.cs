using EmployeeManagementSystem.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeeManagementSystem
{
    public partial class Frm_Login : Form
    {
        
        SqlConnection con = new SqlConnection("server=DESKTOP-NUASL9N\\SQLEXPRESSS;database=EmployeeManagementDB;integrated security=true");
        public Frm_Login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {


            SqlCommand cmd = new SqlCommand(
                "SELECT UserID FROM Users WHERE UserName=@u AND Password=@p", con);

            cmd.Parameters.AddWithValue("@u", txtUsername.Text);
            cmd.Parameters.AddWithValue("@p", txtPassword.Text);

            con.Open();
            Object result = cmd.ExecuteScalar();
            con.Close();

            if(result != null)
    {
                int userId = Convert.ToInt32(result);
                Frm_Employee frm = new Frm_Employee(userId);
                frm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("بيانات الدخول غير صحيحة");
            }


        }

        private void btnRegister_Click(object sender, EventArgs e)
        {

            Frm_Register frm = new Frm_Register();
            frm.Show();

        }
    }
}
