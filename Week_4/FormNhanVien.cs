using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static Week_4.Form1;

namespace Week_4
{
    public partial class FormNhanVien : Form
    {
        public FormNhanVien()
        {
            InitializeComponent();
        }
        public bool IsEdit = false;                     // kiểm tra thêm hay sửa
        public Employee CurrentEmployee = null;

        public delegate void SendData(Employee emp);
        public SendData Sender;


        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();   
        }

        private void FormNhanVien_Load(object sender, EventArgs e)
        {
            if (IsEdit && CurrentEmployee != null)
            {
                txtMSNV.Text = CurrentEmployee.MSNV;
                txtTenNV.Text = CurrentEmployee.TenNV;
                txtLuongCB.Text = CurrentEmployee.LuongCB.ToString();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Employee emp = new Employee(
                txtMSNV.Text.Trim(),
                txtTenNV.Text.Trim(),
                long.Parse(txtLuongCB.Text.Trim())
            );

            Sender(emp);   // gửi dữ liệu về FormMain
            this.Close();
        }
    }
}
