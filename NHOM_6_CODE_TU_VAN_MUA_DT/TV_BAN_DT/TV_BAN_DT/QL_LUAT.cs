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

namespace TV_BAN_DT
{
    public partial class QL_LUAT : Form
    {
        SqlConnection conn = new SqlConnection(@"Data Source=LAPTOP-16RMETCT\SQLEXPRESS;Initial Catalog=BTL_AI_TU_VAN_DT;Integrated Security=True");
        void LoadData()
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("select * from BangLuat", conn);
            DataTable dt = new DataTable();
            SqlDataAdapter data = new SqlDataAdapter(cmd);
            data.Fill(dt);
            dataGridView1.DataSource = dt;
            conn.Close();
        }
        public QL_LUAT()
        {
            InitializeComponent();
            LoadData();
        }

        private void button_xoa_Click(object sender, EventArgs e)
        {
            Xoa();
        }

        private void button_them_Click(object sender, EventArgs e)
        {
            Them();
        }

        private void button_capnhat_Click(object sender, EventArgs e)
        {
            CapNhat();
        }

        private void button_lammoi_Click(object sender, EventArgs e)
        {
            txt_maluat.Text = "";
            txt_mota.Text = "";
        }
        void Them()
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("insert into BangLuat values(@ma, @mota)", conn);
            cmd.Parameters.Add("@ma", txt_maluat.Text);
            cmd.Parameters.Add("@mota", txt_mota.Text);

            cmd.ExecuteNonQuery();
            conn.Close();
            LoadData();
        }
        void Xoa()
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("delete BangLuat where maluat = @ma", conn);
            cmd.Parameters.Add("@ma", txt_maluat.Text);

            cmd.ExecuteNonQuery();
            conn.Close();
            LoadData();
        }
        void CapNhat()
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("update BangLuat set maluat = @ma, mota= @mota)", conn);
            cmd.Parameters.Add("@ma", txt_maluat.Text);
            cmd.Parameters.Add("@mota", txt_mota.Text);

            cmd.ExecuteNonQuery();
            conn.Close();
            LoadData();
        }

        private void button_TK_Click(object sender, EventArgs e)
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("select * from BangLuat where maluat = @ma", conn);
            cmd.Parameters.Add("@ma", txt_maluat.Text);
            DataTable dt = new DataTable();
            SqlDataAdapter data = new SqlDataAdapter(cmd);
            data.Fill(dt);
            dataGridView1.DataSource = dt;
            conn.Close();
        }
    }
}
