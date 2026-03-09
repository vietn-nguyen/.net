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
    public partial class FrmSinhVien : Form
    {
        public FrmSinhVien()
        {
            InitializeComponent();
        }

        KETNOI_CSDL knn = new KETNOI_CSDL();

        public void Doc_DL()
        {
            DataTable dta = new DataTable();
            dta = knn.LayBang("Select * FROM SV");
            dataSV.DataSource = dta;
            HIENTHIDULIEU();
        }
        private void HIENTHIDULIEU()
        {
            txtMSV.DataBindings.Clear();
            txtMSV.DataBindings.Add("Text", dataSV.DataSource, "MSV");
            txtHoten.DataBindings.Clear();
            txtHoten.DataBindings.Add("Text", dataSV.DataSource, "TENSV");
            txtNoisinh.DataBindings.Clear();
            txtNoisinh.DataBindings.Add("Text", dataSV.DataSource, "TINH");
        }
        private void txtNoisinh_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnTaoMoi_Click(object sender, EventArgs e)
        {
            txtMSV.ResetText();
            txtHoten.ResetText();
            txtNoisinh.ResetText();
            dateNgaysinh.ResetText();
            cboMaLop.ResetText();
        }


        int gioitinh;
        private void btnLuu_Click(object sender, EventArgs e)
        {
            string s1 = txtMSV.Text;
            string s2 = txtHoten.Text;
            string s3 = txtNoisinh.Text;
            string s4 = dateNgaysinh.Text;
            string s5 = cboMaLop.Text;

            if (optNam.Checked == true)
            {
                gioitinh = 0;
            }
            if (optNu.Checked == true)
            {
                gioitinh = 1;
            }
            if (optKhac.Checked == true)
            {
                gioitinh = 2;
            }

            string strKtra = "Select MASV from SV where MASV = '" + s1 + "'";
            SqlCommand cmd = new SqlCommand(strKtra, knn.cnn);
            SqlDataReader doc_DL = cmd.ExecuteReader();
            if (doc_DL.Read() == true)
            {
                MessageBox.Show("Ma SV nay da ton tai, hay nhap lai!", "Thong bao");
                txtMSV.Focus();
                doc_DL.Close();
                doc_DL.Dispose();
            }
            else
            {
                string sql_luu;
                sql_luu = "INSERT INTO SV VALUES ('" + s1 + "','" + s2 + "' ";
                sql_luu += "'" + gioitinh + "', '" + s4 + "', '" + s5 + "', '" + numHocBong.Value + "')";
                knn.ThucThi(sql_luu);
            }
        }
    }
}
