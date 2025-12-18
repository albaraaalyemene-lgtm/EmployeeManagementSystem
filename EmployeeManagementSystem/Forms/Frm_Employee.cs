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
using System.Xml.Linq;
namespace EmployeeManagementSystem.Forms
{
    public partial class Frm_Employee : Form
    {
        // رقم المستخدم الحالي

        int currentUserId;
        //لمعرفه هل تم حفظ البيانات ام لا
        bool isSave = true;
        // رقم الموظف المحدد
        int selectedEmployeeId= -1;
        SqlConnection con = new SqlConnection("server=DESKTOP-NUASL9N\\SQLEXPRESSS;database=EmployeeManagementDB;integrated security=true");
        public Frm_Employee(int userId)
        {
            InitializeComponent();
            currentUserId= userId;
            LoadEmployees();
        }
        void LoadEmployees()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT EmployeeID, EmployeeName, Department, City, BirthDate, Salary, Status " +
                "FROM Employees WHERE UserID=@uid", con);

            da.SelectCommand.Parameters.AddWithValue("@uid", currentUserId);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvEmployees.DataSource = dt;
        }

        private void btn_add_emp_Click(object sender, EventArgs e)
        {

            SqlCommand cmd = new SqlCommand(
                "INSERT INTO Employees (EmployeeName, Department, City, BirthDate, Salary, Status, UserID) " +
                "VALUES (@name,@dep,@city,@birth,@salary,@status,@uid)", con);

            cmd.Parameters.AddWithValue("@name", txtName.Text);
            cmd.Parameters.AddWithValue("@dep", txtDepartment.Text);
            cmd.Parameters.AddWithValue("@city", txtCity.Text);
            cmd.Parameters.AddWithValue("@birth", dtpBirthDate.Value);
            cmd.Parameters.AddWithValue("@salary", txtSalary.Text);
            cmd.Parameters.AddWithValue("@status", txtStatus.Text);
            cmd.Parameters.AddWithValue("@uid", currentUserId);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("تمت إضافة الموظف بنجاح");

            LoadEmployees();
            ClearFields();
        }

        void ClearFields()
        {
            txtName.Clear();
            txtSalary.Clear();
            txtCity.Clear();
           txtDepartment.Clear(); 
            
            txtStatus.Clear();
            selectedEmployeeId = -1;
        }


        private void dgvEmployees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedEmployeeId =
                    Convert.ToInt32(dgvEmployees.Rows[e.RowIndex].Cells["EmployeeID"].Value);

                txtName.Text = dgvEmployees.Rows[e.RowIndex].Cells["EmployeeName"].Value.ToString();
                txtDepartment.Text = dgvEmployees.Rows[e.RowIndex].Cells["Department"].Value.ToString();
                txtCity.Text = dgvEmployees.Rows[e.RowIndex].Cells["City"].Value.ToString();
                dtpBirthDate.Value = Convert.ToDateTime(
                    dgvEmployees.Rows[e.RowIndex].Cells["BirthDate"].Value);
                txtSalary.Text = dgvEmployees.Rows[e.RowIndex].Cells["Salary"].Value.ToString();
                txtStatus.Text = dgvEmployees.Rows[e.RowIndex].Cells["Status"].Value.ToString();
            }
        }

        private void btnUpdate_Click_Click(object sender, EventArgs e)
        {

            if (selectedEmployeeId == -1)
            {
                MessageBox.Show("اختر موظف أولاً");
                return;
            }

            SqlCommand cmd = new SqlCommand(
                "UPDATE Employees SET EmployeeName=@name, Department=@dep, City=@city, " +
                "BirthDate=@birth, Salary=@salary, Status=@status " +
                "WHERE EmployeeID=@id AND UserID=@uid", con);

            cmd.Parameters.AddWithValue("@name", txtName.Text);
            cmd.Parameters.AddWithValue("@dep", txtDepartment.Text);
            cmd.Parameters.AddWithValue("@city", txtCity.Text);
            cmd.Parameters.AddWithValue("@birth", dtpBirthDate.Value);
            cmd.Parameters.AddWithValue("@salary", txtSalary.Text);
            cmd.Parameters.AddWithValue("@status", txtStatus.Text);
            cmd.Parameters.AddWithValue("@id", selectedEmployeeId);
            cmd.Parameters.AddWithValue("@uid", currentUserId);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("تم تعديل بيانات الموظف");

            LoadEmployees();
            ClearFields();

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedEmployeeId == -1)
            {
                MessageBox.Show("اختر موظف أولاً");
                return;
            }

            SqlCommand cmd = new SqlCommand(
                "DELETE FROM Employees WHERE EmployeeID=@id AND UserID=@uid", con);

            cmd.Parameters.AddWithValue("@id", selectedEmployeeId);
            cmd.Parameters.AddWithValue("@uid", currentUserId);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("تم حذف الموظف");

            LoadEmployees();
            ClearFields();

        }

        private void btnView_Click(object sender, EventArgs e)
        {

            LoadEmployees();


            void ClearFields()
            {
                txtName.Clear();
                txtSalary.Clear();
                txtDepartment.Clear();
                txtCity.Clear();
                txtStatus.Clear();
                selectedEmployeeId = -1;
            }


        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            isSave = false;
        }

        private void txtSalary_TextChanged(object sender, EventArgs e)
        {
            isSave = false;
        }


        private void btnBack_Click(object sender, EventArgs e)
        {
            
                if(!isSave)
            {
                    DialogResult r = MessageBox.Show(
                        "يوجد بيانات غير محفوظة، هل تريد الرجوع بدون حفظ؟",
                        "تحذير",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if(r == DialogResult.No)
                    return;
                }

                Frm_Login frm = new Frm_Login();
                frm.Show();
                this.Close();
            


        }

        private void btnClose_Click(object sender, EventArgs e)
        {

            DialogResult r = MessageBox.Show(
                "هل تريد الخروج من البرنامج؟",
                "تأكيد الخروج",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if(r == DialogResult.Yes)
            {
                Application.Exit();
            }

        }

        private void btnMaximize_Click(object sender, EventArgs e)
        {

            if(this.WindowState == FormWindowState.Normal)
        this.WindowState = FormWindowState.Maximized;
            else
                this.WindowState = FormWindowState.Normal;

        }
    }

}
    


