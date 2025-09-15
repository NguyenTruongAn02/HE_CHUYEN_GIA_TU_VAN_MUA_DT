namespace TV_BAN_DT
{
    partial class frm_tuvan
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.comboBox_gia = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.comboBox_dungluong = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.comboBox_mucdich = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.comboBox_pin = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.comboBox_mau = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label_gia = new System.Windows.Forms.Label();
            this.label_dungluong = new System.Windows.Forms.Label();
            this.label_Pin = new System.Windows.Forms.Label();
            this.label_tensp = new System.Windows.Forms.Label();
            this.button_tuvan = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.comboBox_gia);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.comboBox_dungluong);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.comboBox_mucdich);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.comboBox_pin);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.comboBox_mau);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new System.Drawing.Font("Montserrat SemiBold", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(13, 13);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(530, 556);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Câu hỏi";
            // 
            // comboBox_gia
            // 
            this.comboBox_gia.FormattingEnabled = true;
            this.comboBox_gia.Items.AddRange(new object[] {
            "---NULL---",
            "DƯỚI 5 TRIỆU",
            "TỪ 5 - 10 TRIỆU",
            "TRÊN 10 TRIỆU"});
            this.comboBox_gia.Location = new System.Drawing.Point(24, 506);
            this.comboBox_gia.Name = "comboBox_gia";
            this.comboBox_gia.Size = new System.Drawing.Size(472, 35);
            this.comboBox_gia.TabIndex = 10;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(19, 463);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(436, 27);
            this.label6.TabIndex = 9;
            this.label6.Text = "Bạn cần điện thoại có giá là bao nhiêu?";
            // 
            // comboBox_dungluong
            // 
            this.comboBox_dungluong.FormattingEnabled = true;
            this.comboBox_dungluong.Items.AddRange(new object[] {
            "---NULL---",
            "4GB RAM, 64GB ROM",
            "4GB RAM, 128GB ROM",
            "8GB RAM, 128GB ROM"});
            this.comboBox_dungluong.Location = new System.Drawing.Point(24, 414);
            this.comboBox_dungluong.Name = "comboBox_dungluong";
            this.comboBox_dungluong.Size = new System.Drawing.Size(472, 35);
            this.comboBox_dungluong.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(19, 371);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(383, 27);
            this.label5.TabIndex = 7;
            this.label5.Text = "Dung lượng bạn cần là bao nhiêu?";
            // 
            // comboBox_mucdich
            // 
            this.comboBox_mucdich.FormattingEnabled = true;
            this.comboBox_mucdich.Items.AddRange(new object[] {
            "---NULL---",
            "CHỤP HÌNH",
            "CHƠI GAME",
            "NGHE, GỌI, ĐỌC BÁO"});
            this.comboBox_mucdich.Location = new System.Drawing.Point(24, 320);
            this.comboBox_mucdich.Name = "comboBox_mucdich";
            this.comboBox_mucdich.Size = new System.Drawing.Size(472, 35);
            this.comboBox_mucdich.TabIndex = 6;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(19, 277);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(329, 27);
            this.label4.TabIndex = 5;
            this.label4.Text = "Mục đích bạn mua để làm gì?";
            // 
            // comboBox_pin
            // 
            this.comboBox_pin.FormattingEnabled = true;
            this.comboBox_pin.Items.AddRange(new object[] {
            "---NULL---",
            "3000mAH",
            "4000mAh",
            "5000mAH"});
            this.comboBox_pin.Location = new System.Drawing.Point(24, 228);
            this.comboBox_pin.Name = "comboBox_pin";
            this.comboBox_pin.Size = new System.Drawing.Size(472, 35);
            this.comboBox_pin.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(19, 185);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(445, 27);
            this.label3.TabIndex = 3;
            this.label3.Text = "Dung lượng pin bạn muốn là bao nhiêu?";
            // 
            // comboBox_mau
            // 
            this.comboBox_mau.FormattingEnabled = true;
            this.comboBox_mau.Items.AddRange(new object[] {
            "---NULL---",
            "ĐEN",
            "TRẮNG",
            "XANH"});
            this.comboBox_mau.Location = new System.Drawing.Point(24, 137);
            this.comboBox_mau.Name = "comboBox_mau";
            this.comboBox_mau.Size = new System.Drawing.Size(472, 35);
            this.comboBox_mau.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(19, 94);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(208, 27);
            this.label2.TabIndex = 1;
            this.label2.Text = "Bạn thích màu gì?";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(19, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(496, 27);
            this.label1.TabIndex = 0;
            this.label1.Text = "Bạn hãy chọn câu trả lời cho các câu hỏi sau.";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dataGridView1);
            this.groupBox2.Controls.Add(this.label_gia);
            this.groupBox2.Controls.Add(this.label_dungluong);
            this.groupBox2.Controls.Add(this.label_Pin);
            this.groupBox2.Controls.Add(this.label_tensp);
            this.groupBox2.Font = new System.Drawing.Font("Montserrat SemiBold", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(575, 70);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(607, 499);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Kết quả";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(6, 191);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(595, 293);
            this.dataGridView1.TabIndex = 7;
            // 
            // label_gia
            // 
            this.label_gia.AutoSize = true;
            this.label_gia.Location = new System.Drawing.Point(18, 146);
            this.label_gia.Name = "label_gia";
            this.label_gia.Size = new System.Drawing.Size(171, 27);
            this.label_gia.TabIndex = 5;
            this.label_gia.Text = "Giá sản phẩm: ";
            // 
            // label_dungluong
            // 
            this.label_dungluong.AutoSize = true;
            this.label_dungluong.Location = new System.Drawing.Point(323, 97);
            this.label_dungluong.Name = "label_dungluong";
            this.label_dungluong.Size = new System.Drawing.Size(143, 27);
            this.label_dungluong.TabIndex = 4;
            this.label_dungluong.Text = "Dung lương:";
            // 
            // label_Pin
            // 
            this.label_Pin.AutoSize = true;
            this.label_Pin.Location = new System.Drawing.Point(18, 97);
            this.label_Pin.Name = "label_Pin";
            this.label_Pin.Size = new System.Drawing.Size(58, 27);
            this.label_Pin.TabIndex = 3;
            this.label_Pin.Text = "Pin: ";
            // 
            // label_tensp
            // 
            this.label_tensp.AutoSize = true;
            this.label_tensp.Location = new System.Drawing.Point(18, 53);
            this.label_tensp.Name = "label_tensp";
            this.label_tensp.Size = new System.Drawing.Size(173, 27);
            this.label_tensp.TabIndex = 2;
            this.label_tensp.Text = "Tên sản phẩm: ";
            // 
            // button_tuvan
            // 
            this.button_tuvan.BackColor = System.Drawing.Color.SteelBlue;
            this.button_tuvan.Font = new System.Drawing.Font("Montserrat SemiBold", 8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_tuvan.Location = new System.Drawing.Point(575, 13);
            this.button_tuvan.Name = "button_tuvan";
            this.button_tuvan.Size = new System.Drawing.Size(154, 51);
            this.button_tuvan.TabIndex = 2;
            this.button_tuvan.Text = "TƯ VẤN";
            this.button_tuvan.UseVisualStyleBackColor = false;
            this.button_tuvan.Click += new System.EventHandler(this.button_tuvan_Click_1);
            // 
            // frm_tuvan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1193, 588);
            this.Controls.Add(this.button_tuvan);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Montserrat", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "frm_tuvan";
            this.Text = "TƯ VẤN";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox comboBox_gia;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox comboBox_dungluong;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox comboBox_mucdich;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox comboBox_pin;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox comboBox_mau;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label_gia;
        private System.Windows.Forms.Label label_dungluong;
        private System.Windows.Forms.Label label_Pin;
        private System.Windows.Forms.Label label_tensp;
        private System.Windows.Forms.Button button_tuvan;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}