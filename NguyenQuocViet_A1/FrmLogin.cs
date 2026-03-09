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



namespace NguyenQuocViet_A1
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        KETNOI_CSDL kn = new KETNOI_CSDL(); //khoi tao class ket noi csDL

        private void btnLogin_Click(object sender, EventArgs e)
        {
            kn.KetNoi_Dulieu();

            string S1 = txtTenDangNhap.Text;
            string S2 = txtPassword.Text;
            string sql_login;
            sql_login = "SELECT * FROM LOGIN1 WHERE MADN = '" + S1 + "' AND TENDN ='" + S2 + "'";


            SqlCommand cmd = new SqlCommand(sql_login, kn.cnn);
            SqlDataReader datRed = cmd.ExecuteReader();
            if (datRed.Read() == true) {
                MessageBox.Show("Dang nhap thanh cong!");
                FrmQLSV Fmain = new FrmQLSV();
                Fmain.Show();
            }
            else
            {
                MessageBox.Show("Ten dang nhap hoac mat khau chua chinh xac!");
            }

        }
    }
}
