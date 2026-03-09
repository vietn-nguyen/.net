using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;



namespace NguyenQuocViet_A1
{
    public partial class FrmLop : Form
    {
        public FrmLop()
        {
            InitializeComponent();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
            //this.close(); sau nay phai viet messagebox xac nhan thoat
        }
        
        KETNOI_CSDL kn = new KETNOI_CSDL();


        public void Dulieu_BangLop()
        {
            DataTable dta = new DataTable();
            dta = kn.LayBang("Select * FROM LOP");
            dataLop.DataSource = dta;
            HIENTHIDULIEU();
        }
        private void HIENTHIDULIEU()
        {
            txtMalop.DataBindings.Clear();
            txtMalop.DataBindings.Add("Text", dataLop.DataSource, "MALOP");
            txtTenlop.DataBindings.Clear();
            txtTenlop.DataBindings.Add("Text", dataLop.DataSource, "TENLOP");
            txtSosv.DataBindings.Clear();
            txtSosv.DataBindings.Add("Text", dataLop.DataSource, "SOSV");
        }
        private void FrmLop_Load(object sender, EventArgs e)
        {
            Dulieu_BangLop();
            HIENTHIDULIEU();
        }

        private void btnTaomoi_Click(object sender, EventArgs e)
        {
            txtMalop.Text = "";
            txtSosv.Text = "";
            txtTenlop.Text = "";
            txtMalop.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string a = txtMalop.Text;
            string b = txtTenlop.Text;
            string c = txtSosv.Text;
            string sql_luu;

            string strKt = "SELECT MALOP FROM LOP WHERE MALOP = '" + a + "'";
            SqlCommand cmd = new SqlCommand(strKt, kn.cnn);
            SqlDataReader doc_DL = cmd.ExecuteReader();
            if (doc_DL.Read() == true)
            {
                MessageBox.Show("Ma Lop nay da ton tai, nhap lai ma khac", "Thong bao");
                txtMalop.Focus();
                doc_DL.Close();
                doc_DL.Dispose();
            }
            else
            {
                sql_luu = "INSERT INTO LOP VALUES('" + a + "','" + b + "','" + c + "')";
                kn.ThucThi(sql_luu);
                HIENTHIDULIEU();
            }
            }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string a = txtMalop.Text;
            string sql_xoa;

            sql_xoa = "DELETE FROM LOP WHERE MALOP = '"+ a +"'";
            kn.ThucThi(sql_xoa);
            HIENTHIDULIEU();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string a = txtMalop.Text;
            string b = txtTenlop.Text;
            string c = txtSosv.Text;
            string sql_sua;

            sql_sua = "UPDATE LOP SET TENLOP = '" + b + "', SOSV ='" + c + "' WHERE MALOP = '"+ a +"'";
            kn.ThucThi(sql_sua);
            HIENTHIDULIEU();
        }
    }
}
