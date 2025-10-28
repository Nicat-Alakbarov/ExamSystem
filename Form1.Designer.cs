namespace Exam_System
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            notifyIcon1 = new NotifyIcon(components);
            errorProvider1 = new ErrorProvider(components);
            dataGridView1 = new DataGridView();
            studentID = new DataGridViewTextBoxColumn();
            nameSurname = new DataGridViewTextBoxColumn();
            result = new DataGridViewTextBoxColumn();
            exit = new Button();
            toolTip1 = new ToolTip(components);
            maskedTextBox3 = new MaskedTextBox();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            groupBox1 = new GroupBox();
            label8 = new Label();
            label7 = new Label();
            clear = new Button();
            hesabla = new Button();
            maskedTextBox6 = new MaskedTextBox();
            textBox1 = new TextBox();
            maskedTextBox5 = new MaskedTextBox();
            label6 = new Label();
            maskedTextBox4 = new MaskedTextBox();
            label5 = new Label();
            label4 = new Label();
            maskedTextBox2 = new MaskedTextBox();
            label3 = new Label();
            maskedTextBox1 = new MaskedTextBox();
            label2 = new Label();
            panel1 = new Panel();
            errorProvider2 = new ErrorProvider(components);
            errorProvider3 = new ErrorProvider(components);
            errorProvider4 = new ErrorProvider(components);
            errorProvider5 = new ErrorProvider(components);
            errorProvider6 = new ErrorProvider(components);
            errorProvider7 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider7).BeginInit();
            SuspendLayout();
            // 
            // notifyIcon1
            // 
            notifyIcon1.Icon = (Icon)resources.GetObject("notifyIcon1.Icon");
            notifyIcon1.Text = "notifyIcon1";
            notifyIcon1.Visible = true;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { studentID, nameSurname, result });
            dataGridView1.Cursor = Cursors.IBeam;
            dataGridView1.Location = new Point(473, 155);
            dataGridView1.Margin = new Padding(3, 4, 3, 4);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(428, 308);
            dataGridView1.TabIndex = 28;
            // 
            // studentID
            // 
            studentID.HeaderText = "Tələbə nömrəsi";
            studentID.MinimumWidth = 6;
            studentID.Name = "studentID";
            studentID.Width = 125;
            // 
            // nameSurname
            // 
            nameSurname.HeaderText = "Ad və soyad";
            nameSurname.MinimumWidth = 6;
            nameSurname.Name = "nameSurname";
            nameSurname.Width = 125;
            // 
            // result
            // 
            result.HeaderText = "Nəticə";
            result.MinimumWidth = 6;
            result.Name = "result";
            result.Width = 125;
            // 
            // exit
            // 
            exit.BackColor = Color.DarkRed;
            exit.Cursor = Cursors.Hand;
            exit.FlatStyle = FlatStyle.Popup;
            exit.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            exit.ForeColor = Color.White;
            exit.Location = new Point(805, 476);
            exit.Margin = new Padding(3, 4, 3, 4);
            exit.Name = "exit";
            exit.Size = new Size(96, 42);
            exit.TabIndex = 27;
            exit.Text = "Çıxış";
            exit.UseVisualStyleBackColor = false;
            exit.Click += exit_Click;
            // 
            // maskedTextBox3
            // 
            maskedTextBox3.Cursor = Cursors.IBeam;
            maskedTextBox3.Location = new Point(105, 293);
            maskedTextBox3.Margin = new Padding(3, 4, 3, 4);
            maskedTextBox3.Mask = "00";
            maskedTextBox3.Name = "maskedTextBox3";
            maskedTextBox3.Size = new Size(52, 27);
            maskedTextBox3.TabIndex = 21;
            maskedTextBox3.ValidatingType = typeof(int);
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Cursor = Cursors.IBeam;
            label1.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(425, 41);
            label1.Name = "label1";
            label1.Size = new Size(376, 62);
            label1.TabIndex = 1;
            label1.Text = "İmtahan sistemi";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(133, 18);
            pictureBox1.Margin = new Padding(3, 4, 3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(254, 95);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(clear);
            groupBox1.Controls.Add(hesabla);
            groupBox1.Controls.Add(maskedTextBox6);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = Color.White;
            groupBox1.Location = new Point(190, 144);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(249, 319);
            groupBox1.TabIndex = 26;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tələbənin məlumatları";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(24, 116);
            label8.Name = "label8";
            label8.Size = new Size(136, 25);
            label8.TabIndex = 22;
            label8.Text = "Tələbə nömrəsi:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(24, 43);
            label7.Name = "label7";
            label7.Size = new Size(115, 25);
            label7.TabIndex = 21;
            label7.Text = "Ad və soyad:";
            // 
            // clear
            // 
            clear.BackColor = Color.Green;
            clear.Cursor = Cursors.Hand;
            clear.FlatStyle = FlatStyle.Popup;
            clear.Location = new Point(26, 258);
            clear.Margin = new Padding(3, 4, 3, 4);
            clear.Name = "clear";
            clear.Size = new Size(199, 40);
            clear.TabIndex = 20;
            clear.Text = "Xanaları sıfırla";
            clear.UseVisualStyleBackColor = false;
            clear.Click += clear_Click;
            // 
            // hesabla
            // 
            hesabla.BackColor = Color.Navy;
            hesabla.Cursor = Cursors.Hand;
            hesabla.FlatStyle = FlatStyle.Popup;
            hesabla.Location = new Point(25, 206);
            hesabla.Margin = new Padding(3, 4, 3, 4);
            hesabla.Name = "hesabla";
            hesabla.Size = new Size(199, 40);
            hesabla.TabIndex = 19;
            hesabla.Text = "Hesabla";
            hesabla.UseVisualStyleBackColor = false;
            hesabla.Click += hesabla_Click;
            // 
            // maskedTextBox6
            // 
            maskedTextBox6.Cursor = Cursors.IBeam;
            maskedTextBox6.Location = new Point(27, 145);
            maskedTextBox6.Margin = new Padding(3, 4, 3, 4);
            maskedTextBox6.Mask = "000000000";
            maskedTextBox6.Name = "maskedTextBox6";
            maskedTextBox6.Size = new Size(198, 31);
            maskedTextBox6.TabIndex = 18;
            maskedTextBox6.ValidatingType = typeof(int);
            // 
            // textBox1
            // 
            textBox1.Cursor = Cursors.IBeam;
            textBox1.Location = new Point(26, 72);
            textBox1.Margin = new Padding(3, 4, 3, 4);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(198, 31);
            textBox1.TabIndex = 17;
            // 
            // maskedTextBox5
            // 
            maskedTextBox5.Cursor = Cursors.IBeam;
            maskedTextBox5.Location = new Point(105, 436);
            maskedTextBox5.Margin = new Padding(3, 4, 3, 4);
            maskedTextBox5.Mask = "00";
            maskedTextBox5.Name = "maskedTextBox5";
            maskedTextBox5.Size = new Size(52, 27);
            maskedTextBox5.TabIndex = 25;
            maskedTextBox5.ValidatingType = typeof(int);
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Cursor = Cursors.IBeam;
            label6.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(13, 438);
            label6.Name = "label6";
            label6.Size = new Size(64, 25);
            label6.TabIndex = 24;
            label6.Text = "Final: ";
            // 
            // maskedTextBox4
            // 
            maskedTextBox4.Cursor = Cursors.IBeam;
            maskedTextBox4.Location = new Point(105, 364);
            maskedTextBox4.Margin = new Padding(3, 4, 3, 4);
            maskedTextBox4.Mask = "00";
            maskedTextBox4.Name = "maskedTextBox4";
            maskedTextBox4.Size = new Size(52, 27);
            maskedTextBox4.TabIndex = 23;
            maskedTextBox4.ValidatingType = typeof(int);
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Cursor = Cursors.IBeam;
            label5.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(13, 364);
            label5.Name = "label5";
            label5.Size = new Size(96, 25);
            label5.TabIndex = 22;
            label5.Text = "Seminar: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Cursor = Cursors.IBeam;
            label4.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(13, 293);
            label4.Name = "label4";
            label4.Size = new Size(42, 25);
            label4.TabIndex = 20;
            label4.Text = "FF: ";
            // 
            // maskedTextBox2
            // 
            maskedTextBox2.Cursor = Cursors.IBeam;
            maskedTextBox2.Location = new Point(105, 223);
            maskedTextBox2.Margin = new Padding(3, 4, 3, 4);
            maskedTextBox2.Mask = "00";
            maskedTextBox2.Name = "maskedTextBox2";
            maskedTextBox2.Size = new Size(52, 27);
            maskedTextBox2.TabIndex = 19;
            maskedTextBox2.ValidatingType = typeof(int);
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Cursor = Cursors.IBeam;
            label3.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(13, 223);
            label3.Name = "label3";
            label3.Size = new Size(73, 25);
            label3.TabIndex = 18;
            label3.Text = "SDF 2: ";
            // 
            // maskedTextBox1
            // 
            maskedTextBox1.Cursor = Cursors.IBeam;
            maskedTextBox1.Location = new Point(105, 155);
            maskedTextBox1.Margin = new Padding(3, 4, 3, 4);
            maskedTextBox1.Mask = "00";
            maskedTextBox1.Name = "maskedTextBox1";
            maskedTextBox1.Size = new Size(52, 27);
            maskedTextBox1.TabIndex = 17;
            maskedTextBox1.ValidatingType = typeof(int);
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Cursor = Cursors.IBeam;
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(13, 154);
            label2.Name = "label2";
            label2.Size = new Size(73, 25);
            label2.TabIndex = 16;
            label2.Text = "SDF 1: ";
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkRed;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(913, 133);
            panel1.TabIndex = 15;
            // 
            // errorProvider2
            // 
            errorProvider2.ContainerControl = this;
            // 
            // errorProvider3
            // 
            errorProvider3.ContainerControl = this;
            // 
            // errorProvider4
            // 
            errorProvider4.ContainerControl = this;
            // 
            // errorProvider5
            // 
            errorProvider5.ContainerControl = this;
            // 
            // errorProvider6
            // 
            errorProvider6.ContainerControl = this;
            // 
            // errorProvider7
            // 
            errorProvider7.ContainerControl = this;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Teal;
            ClientSize = new Size(913, 531);
            Controls.Add(dataGridView1);
            Controls.Add(exit);
            Controls.Add(maskedTextBox3);
            Controls.Add(groupBox1);
            Controls.Add(maskedTextBox5);
            Controls.Add(label6);
            Controls.Add(maskedTextBox4);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(maskedTextBox2);
            Controls.Add(label3);
            Controls.Add(maskedTextBox1);
            Controls.Add(label2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider2).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider3).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider4).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider5).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider6).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider7).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NotifyIcon notifyIcon1;
        private DataGridView dataGridView1;
        private Button exit;
        private MaskedTextBox maskedTextBox3;
        private GroupBox groupBox1;
        private MaskedTextBox maskedTextBox5;
        private Label label6;
        private MaskedTextBox maskedTextBox4;
        private Label label5;
        private Label label4;
        private MaskedTextBox maskedTextBox2;
        private Label label3;
        private MaskedTextBox maskedTextBox1;
        private Label label2;
        private Panel panel1;
        private Label label1;
        private PictureBox pictureBox1;
        private ErrorProvider errorProvider1;
        private ToolTip toolTip1;
        private DataGridViewTextBoxColumn studentID;
        private DataGridViewTextBoxColumn nameSurname;
        private DataGridViewTextBoxColumn result;
        private ErrorProvider errorProvider2;
        private ErrorProvider errorProvider3;
        private ErrorProvider errorProvider4;
        private ErrorProvider errorProvider5;
        private ErrorProvider errorProvider6;
        private ErrorProvider errorProvider7;
        private Label label8;
        private Label label7;
        private Button clear;
        private Button hesabla;
        private MaskedTextBox maskedTextBox6;
        private TextBox textBox1;
    }
}
