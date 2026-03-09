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
    public partial class FrmTimKiem : Form
    {
        public FrmTimKiem()
        {
            InitializeComponent();
        }

        KETNOI_CSDL knn = new KETNOI_CSDL();

        public void Laybang_Lop()
        {
            DataTable dta = new DataTable();
            dta = knn.LayBang("Select * FROM LOP");
            cboMaLop.DataSource = dta;
            cboMaLop.ValueMember = "MALOP";
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmTimKiem_Load(object sender, EventArgs e)
        {
            Laybang_Lop();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            DataTable dta = new DataTable();
            string sql_timkiem;
            //sql_timkiem = "SELECT * FROM SV WHERE MALOP LIKE '" + cboMaLop.Text + "'";  //tim kiem theo lop
            //sql_timkiem = "SELECT * FROM SV WHERE MASV LIKE '" + txtMaSV.Text + "'";  //tim kiem tuyet doi theo masv
            sql_timkiem = "SELECT * FROM SV WHERE TENSV LIKE N'%" + txtHoTen.Text + "%'"; //tim kiem tuong doi thi co %
            MessageBox.Show(sql_timkiem);

            dta = knn.LayBang(sql_timkiem);
            dataTimKiem.DataSource = dta;
        }
    }
}
