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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace TV_BAN_DT
{
    public partial class frm_tuvan : Form
    {
        SqlConnection conn = new SqlConnection(@"Data Source=LAPTOP-16RMETCT\SQLEXPRESS;Initial Catalog=BTL_AI_TU_VAN_DT;Integrated Security=True");
        public frm_tuvan()
        {
            InitializeComponent();
        }

       
        string LayDULieuNgDung()
        {
            //Kết quả chính
            string kq = "";

            //Lấy màu
            if(comboBox_mau.SelectedIndex == 1 )
            {
                kq += "A1";
            }else if(comboBox_mau.SelectedIndex == 2)
            {
                kq += "A2";
            }
            else if (comboBox_mau.SelectedIndex == 3)
            {
                kq += "A3";
            }
            //Lấy pin
            if (comboBox_pin.SelectedIndex == 1)
            {
                kq += "B1";
            }
            else if (comboBox_pin.SelectedIndex == 2)
            {
                kq += "B2";
            }
            else if (comboBox_pin.SelectedIndex == 3)
            {
                kq += "B3";
            }
            //Lấy mục đích sử dụng
            if (comboBox_mucdich.SelectedIndex == 1)
            {
                kq += "C1";
            }
            else if (comboBox_mucdich.SelectedIndex == 2)
            {
                kq += "C2";
            }
            else if (comboBox_mucdich.SelectedIndex == 3)
            {
                kq += "C3";
            }
            //Lấy dung lượng
            if (comboBox_dungluong.SelectedIndex == 1)
            {
                kq += "D1";
            }
            else if (comboBox_dungluong.SelectedIndex == 2)
            {
                kq += "D2";
            }
            else if (comboBox_dungluong.SelectedIndex == 3)
            {
                kq += "D3";
            }
            //Lấy giá
            if (comboBox_gia.SelectedIndex == 1)
            {
                kq += "E1";
            }
            else if (comboBox_gia.SelectedIndex == 2)
            {
                kq += "E2";
            }
            else if (comboBox_gia.SelectedIndex == 3)
            {
                kq += "E3";
            }
            //trả về gia trị người dùng nhập
            return kq;
            
        }
        string LayMaLuat()
        {
            string chuoi = LayDULieuNgDung();
            string maLuat = "";
            //Kiểm tra người dùng nhập vào có trong tập luật
            conn.Open();
            SqlCommand cmd = new SqlCommand("select * from BangLuat where MoTa = @chuoi", conn);
            cmd.Parameters.Add("@chuoi", chuoi);
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                maLuat = dr[0].ToString();
            }
            conn.Close();
            return maLuat;
        }
        void TuVan()
        {
            string luat = LayMaLuat();
            string ten, gia, pin, dungluong;
            Image img;
            conn.Open();
            SqlCommand cmd = new SqlCommand("select tensp, gia, pin, dungluong,hinh from SanPham where MaLuat = @luat", conn);
            cmd.Parameters.Add("@luat", luat);
            //DataTable dt = new DataTable();
            //SqlDataAdapter datatk = new SqlDataAdapter(cmd);
            //datatk.Fill(dt);
            //dataGridView1.DataSource = dt;

            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                ten = dr["TenSP"].ToString();
                gia = dr["Gia"].ToString();
                pin =  dr["Pin"].ToString();
                dungluong = dr["DungLuong"].ToString();
                //img = (Image)dr["hinh"];
                label_tensp.Text = "Tên sản phẩm: "+ten;
                label_gia.Text = "Giá: "+gia;
                label_Pin.Text = "Pin: "+pin;
                label_dungluong.Text = "Dung lượng: "+dungluong;
                //pictureBox_anh.Image = img;
                
            }
            else
            {
                label_tensp.Text = "Tên sản phẩm: ";
                label_gia.Text = "Giá: " ;
                label_Pin.Text = "Pin: " ;
                label_dungluong.Text = "Dung lượng: " ;
                MessageBox.Show("Dữ liệu còn thiếu nên chưa cập nhật được sản phẩm!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            

            conn.Close();


        }
        void TuVanBangLV()
        {
            string luat = LayMaLuat();
            conn.Open();
            SqlCommand cmd = new SqlCommand("select tensp, gia, pin, dungluong,hinh from SanPham where MaLuat = @luat", conn);
            cmd.Parameters.Add("@luat", luat);
            DataTable dt = new DataTable();
            SqlDataAdapter datatk = new SqlDataAdapter(cmd);
            datatk.Fill(dt);
            dataGridView1.DataSource = dt;
            dataGridView1.Columns[0].HeaderText = "Tên SP";
            dataGridView1.Columns[1].HeaderText = "Giá";
            dataGridView1.Columns[2].HeaderText = "Pin";
            dataGridView1.Columns[3].HeaderText = "Dung lương";
            dataGridView1.Columns[4].HeaderText = "Hình";
            conn.Close();
        }
        private void button_tuvan_Click_1(object sender, EventArgs e)
        {
            if(comboBox_mau.Text =="" && comboBox_gia.Text== ""&& comboBox_dungluong.Text=="" && comboBox_mucdich.Text=="" && comboBox_pin.Text == "")
            {
                MessageBox.Show("Bạn vui lòng trả lời một trong những câu hỏi ở trên!", "CẢNH BÁO"
                    , MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                TuVan();
                TuVanBangLV();
            }
        }
    }
}
