namespace Week_4
{
    partial class FormNhanVien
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
            txtMSNV = new TextBox();
            txtLuongCB = new TextBox();
            txtTenNV = new TextBox();
            button1 = new Button();
            button2 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // txtMSNV
            // 
            txtMSNV.Location = new Point(245, 94);
            txtMSNV.Name = "txtMSNV";
            txtMSNV.Size = new Size(246, 27);
            txtMSNV.TabIndex = 0;
            // 
            // txtLuongCB
            // 
            txtLuongCB.Location = new Point(245, 196);
            txtLuongCB.Name = "txtLuongCB";
            txtLuongCB.Size = new Size(246, 27);
            txtLuongCB.TabIndex = 1;
            // 
            // txtTenNV
            // 
            txtTenNV.Location = new Point(245, 146);
            txtTenNV.Name = "txtTenNV";
            txtTenNV.Size = new Size(246, 27);
            txtTenNV.TabIndex = 2;
            // 
            // button1
            // 
            button1.Location = new Point(236, 271);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 3;
            button1.Text = "Đồng ý";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(410, 271);
            button2.Name = "button2";
            button2.Size = new Size(81, 29);
            button2.TabIndex = 4;
            button2.Text = "Hủy";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(125, 94);
            label1.Name = "label1";
            label1.Size = new Size(53, 20);
            label1.TabIndex = 5;
            label1.Text = "MSNV:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(116, 153);
            label2.Name = "label2";
            label2.Size = new Size(102, 20);
            label2.TabIndex = 6;
            label2.Text = "Tên nhân viên:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(125, 203);
            label3.Name = "label3";
            label3.Size = new Size(103, 20);
            label3.TabIndex = 7;
            label3.Text = "Lương cơ bản:";
            // 
            // FormNhanVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(txtTenNV);
            Controls.Add(txtLuongCB);
            Controls.Add(txtMSNV);
            Name = "FormNhanVien";
            Text = "Form2";
            Load += FormNhanVien_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtMSNV;
        private TextBox txtLuongCB;
        private TextBox txtTenNV;
        private Button button1;
        private Button button2;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}