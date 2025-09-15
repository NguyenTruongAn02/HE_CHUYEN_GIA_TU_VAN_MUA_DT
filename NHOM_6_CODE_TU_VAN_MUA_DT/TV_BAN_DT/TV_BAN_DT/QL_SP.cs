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
using System.IO;

namespace TV_BAN_DT
{
    public partial class QL_SP : Form
    {
        SqlConnection conn = new SqlConnection(@"Data Source=LAPTOP-16RMETCT\SQLEXPRESS;Initial Catalog=BTL_AI_TU_VAN_DT;Integrated Security=True");
        void LoadData()
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("select * from SanPham", conn);
            DataTable dt = new DataTable();
            SqlDataAdapter data = new SqlDataAdapter(cmd);
            data.Fill(dt);
            dataGridView1.DataSource= dt;
            conn.Close();
        }
        public QL_SP()
        {
            InitializeComponent();
            LoadData();
        }

        private void QL_SP_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            LuuSanPham();
        }
        //nút cập nhật
        private void button3_Click(object sender, EventArgs e)
        {
            CapNhat();
        }
        //Nút xóa
        private void button4_Click(object sender, EventArgs e)
        {
            XoaDuLieu();
        }
        //nút làm mới
        private void button1_Click(object sender, EventArgs e)
        {
            txt_masp.Text = "";
            txt_maluat.Text = "";
            txt_dungluong.Text = "";
            txt_gia.Text = "";
            txt_pin.Text = "";
            txt_ten.Text = "";
            pictureBox1_hinh.Image = null;
        }

        private void button_chonfile_Click(object sender, EventArgs e)
        {
            openFileDialog_mofile.ShowDialog();
            string file = openFileDialog_mofile.FileName;
            if(string.IsNullOrEmpty(file)) { return; }
            Image myImage = Image.FromFile(file);  
            pictureBox1_hinh.Image = myImage;
        }
        void LuuSanPham()
        {
            byte[] b = ImageToByteArray(pictureBox1_hinh.Image);
            //byte[] b = PathToByteArray(txt_masp.Text);
            conn.Open();
            SqlCommand cmd = new SqlCommand("insert into SanPham values(@ma, @luat, @ten, @gia, @pin, @dungluong, @hinh)", conn);
            cmd.Parameters.Add("@ma", txt_masp.Text);
            cmd.Parameters.Add("@luat", txt_maluat.Text);
            cmd.Parameters.Add("@ten", txt_ten.Text);
            cmd.Parameters.Add("@gia", txt_gia.Text);
            cmd.Parameters.Add("@pin", txt_pin.Text);
            cmd.Parameters.Add("@dungluong", txt_dungluong.Text);
            cmd.Parameters.Add("@hinh", b);

            cmd.ExecuteNonQuery();
            conn.Close();
            LoadData();
        }
        //Chuyển ảnh sanh file nhị phân
        byte[] ImageToByteArray(Image img)
        {
            MemoryStream m = new MemoryStream();
            img.Save(m,System.Drawing.Imaging.ImageFormat.Png);
            return m.ToArray();
        }
        //Chuyển fili nhị phân sang file ảnh
        byte[] PathToByteArray(string path)
        {
            MemoryStream m = new MemoryStream();
            Image img = Image.FromFile(path);
            img.Save(m, System.Drawing.Imaging.ImageFormat.Png);
            return m.ToArray();
        }
        void XoaDuLieu()
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("delete from SanPham where masp = @ma ", conn);
            cmd.Parameters.Add("@ma", txt_masp.Text);
            

            cmd.ExecuteNonQuery();
            conn.Close();
            LoadData();
        }
        void CapNhat()
        {
            byte[] b = ImageToByteArray(pictureBox1_hinh.Image);
            conn.Open();
            SqlCommand cmd = new SqlCommand("update SanPham set masp = @ma, maluat=@luat, tensp=@ten, gia=@gia, pin=@pin, dungluong=@dungluong, hinh=@hinh where masp = @ma", conn);
            cmd.Parameters.Add("@ma", txt_masp.Text);
            cmd.Parameters.Add("@luat", txt_maluat.Text);
            cmd.Parameters.Add("@ten", txt_ten.Text);
            cmd.Parameters.Add("@gia", txt_gia.Text);
            cmd.Parameters.Add("@pin", txt_pin.Text);
            cmd.Parameters.Add("@dungluong", txt_dungluong.Text);
            cmd.Parameters.Add("@hinh", b);

            cmd.ExecuteNonQuery();
            conn.Close();
            LoadData();
        }

        private void button_tk_Click(object sender, EventArgs e)
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("select * from SanPham where masp = @ma", conn);
            cmd.Parameters.Add("@ma", txt_masp.Text);
            DataTable dt = new DataTable();
            SqlDataAdapter datatk = new SqlDataAdapter(cmd);
            datatk.Fill(dt);
            dataGridView1.DataSource = dt;
            conn.Close();
        }

        private void openFileDialog_mofile_FileOk(object sender, CancelEventArgs e)
        {

        }
    }
}
