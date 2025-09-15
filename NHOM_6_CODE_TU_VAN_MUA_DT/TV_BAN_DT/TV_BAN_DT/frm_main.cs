using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TV_BAN_DT
{
    public partial class frm_main : Form
    {
        public frm_main()
        {
            InitializeComponent();
        }
        private Form currentFormChild;
        private void OpenChildForm(Form childForm)
        {
            if(currentFormChild!= null)
            {
                currentFormChild.Close();
            }
            currentFormChild= childForm;
            childForm.TopLevel= false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panel_body.Controls.Add(childForm);
            panel_body.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }
        private void button_tuvan_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frm_tuvan());
            labeltrangchu.Text = button_tuvan.Text;
            label_baocao.Text = "";
            label_tritue.Text = "";
        }

        private void button_QLSP_Click(object sender, EventArgs e)
        {
            OpenChildForm(new QL_SP());
            labeltrangchu.Text= button_QLSP.Text;
            label_baocao.Text = "";
            label_tritue.Text = "";
        }

        private void button_QLL_Click(object sender, EventArgs e)
        {
            OpenChildForm(new QL_LUAT());
            labeltrangchu.Text = button_QLL.Text;
            label_baocao.Text = "";
            label_tritue.Text = "";
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (currentFormChild != null)
            {
                currentFormChild.Close();
            }
            labeltrangchu.Text = "";
            label_baocao.Text = "BÀI BÁO CÁO";
            label_tritue.Text = "TRÍ TUỆ NHÂN TẠO";
        }
    }
}
