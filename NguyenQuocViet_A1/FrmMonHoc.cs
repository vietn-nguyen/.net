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
    public partial class FrmMonHoc : Form
    {
        public FrmMonHoc()
        {
            InitializeComponent();
        }

        KETNOI_CSDL knn = new KETNOI_CSDL();

        public void Dulieu_BangMonHoc()
        {
            DataTable dta = new DataTable();
            dta = knn.LayBang("Select * FROM MONHOC");
            dataMonHoc.DataSource = dta;
            HIENTHIDULIEU();
        }
        private void HIENTHIDULIEU()
        {
            txtMaMH.DataBindings.Clear();
            txtMaMH.DataBindings.Add("Text", dataMonHoc.DataSource, "MAMH");
            txtTenMH.DataBindings.Clear();
            txtTenMH.DataBindings.Add("Text", dataMonHoc.DataSource, "TENMH");
            txtSoTC.DataBindings.Clear();
            txtSoTC.DataBindings.Add("Text", dataMonHoc.DataSource, "SOTC");
        }
        private void FrmMonHoc_Load(object sender, EventArgs e)
        {
            Dulieu_BangMonHoc();
            HIENTHIDULIEU();
        }

        private void btnTaomoi_Click(object sender, EventArgs e)
        {
            txtMaMH.Focus();
            txtMaMH.Text = "";
            txtTenMH.Text = "";
            txtSoTC.Text = "";
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string a = txtMaMH.Text;
            string b = txtTenMH.Text;
            string c = txtSoTC.Text;
            string sql_luu;

            string strKt = "SELECT MAMH FROM MONHOC WHERE MALOP = '" + a + "'";
            SqlCommand cmd = new SqlCommand(strKt, knn.cnn);
            SqlDataReader doc_DL = cmd.ExecuteReader();
            if (doc_DL.Read() == true)
            {
                MessageBox.Show("Ma Lop nay da ton tai, nhap lai ma khac", "Thong bao");
                txtMaMH.Focus();
                doc_DL.Close();
                doc_DL.Dispose();
            }
            else
            {
                sql_luu = "INSERT INTO MONHOC VALUES('" + a + "','" + b + "','" + c + "')";
                knn.ThucThi(sql_luu);
                HIENTHIDULIEU();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string a = txtMaMH.Text;
            string b = txtTenMH.Text;
            string c = txtSoTC.Text;
            string sql_sua;

            sql_sua = "UPDATE MONHOC SET TENMH = '"+ b +"', SOTC = '"+ c +"' WHERE MAMH = '"+ a +"'";
            knn.ThucThi(sql_sua);
            Dulieu_BangMonHoc();
            HIENTHIDULIEU();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string a = txtMaMH.Text;
            string b = txtTenMH.Text;
            string c = txtSoTC.Text;
            string sql_xoa;

            sql_xoa = "DELETE FROM MONHOC WHERE MAMH = '" + a + "'";
            knn.ThucThi(sql_xoa);
            Dulieu_BangMonHoc();
            HIENTHIDULIEU();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
