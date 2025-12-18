using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeeManagementSystem.Forms
{
    public partial class Frm_Register : Form
    {
        SqlConnection con = new SqlConnection("server=DESKTOP-NUASL9N\\SQLEXPRESSS;database=EmployeeManagementDB;integrated security=true");
        public Frm_Register()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            SqlCommand cmd = new SqlCommand(
                "INSERT INTO Users (UserName, Password) VALUES (@u,@p)", con);

           cmd.Parameters.AddWithValue("@u", txtNewUsername.Text);
            cmd.Parameters.AddWithValue("@p", txtNewPassword.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("تم إنشاء الحساب بنجاح");
            this.Close();
        }

    }
}

