namespace Final_Project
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
            label1 = new Label();
            groupBox1 = new GroupBox();
            btnreset = new Button();
            btnview = new Button();
            btndelete = new Button();
            btnupdate = new Button();
            btninsert = new Button();
            txtsalary = new TextBox();
            cmbdesig = new ComboBox();
            agefield = new NumericUpDown();
            txtname = new TextBox();
            txtid = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            groupBox2 = new GroupBox();
            btnsearch = new Button();
            txtsearch = new TextBox();
            label7 = new Label();
            dataGridView1 = new DataGridView();
            errorProvider1 = new ErrorProvider(components);
            errorProvider2 = new ErrorProvider(components);
            errorProvider3 = new ErrorProvider(components);
            errorProvider4 = new ErrorProvider(components);
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)agefield).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider4).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(189, 9);
            label1.Name = "label1";
            label1.Size = new Size(416, 36);
            label1.TabIndex = 0;
            label1.Text = "Employee Registration Form";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnreset);
            groupBox1.Controls.Add(btnview);
            groupBox1.Controls.Add(btndelete);
            groupBox1.Controls.Add(btnupdate);
            groupBox1.Controls.Add(btninsert);
            groupBox1.Controls.Add(txtsalary);
            groupBox1.Controls.Add(cmbdesig);
            groupBox1.Controls.Add(agefield);
            groupBox1.Controls.Add(txtname);
            groupBox1.Controls.Add(txtid);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(2, 64);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(486, 251);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            // 
            // btnreset
            // 
            btnreset.BackColor = SystemColors.AppWorkspace;
            btnreset.Location = new Point(350, 188);
            btnreset.Name = "btnreset";
            btnreset.Size = new Size(95, 37);
            btnreset.TabIndex = 14;
            btnreset.Text = "Reset";
            btnreset.UseVisualStyleBackColor = false;
            btnreset.Click += btnreset_Click;
            // 
            // btnview
            // 
            btnview.BackColor = SystemColors.AppWorkspace;
            btnview.Location = new Point(349, 143);
            btnview.Name = "btnview";
            btnview.Size = new Size(96, 32);
            btnview.TabIndex = 13;
            btnview.Text = "View";
            btnview.UseVisualStyleBackColor = false;
            btnview.Click += btnview_Click;
            // 
            // btndelete
            // 
            btndelete.BackColor = SystemColors.AppWorkspace;
            btndelete.Location = new Point(350, 100);
            btndelete.Name = "btndelete";
            btndelete.Size = new Size(97, 33);
            btndelete.TabIndex = 12;
            btndelete.Text = "Delete";
            btndelete.UseVisualStyleBackColor = false;
            btndelete.Click += button3_Click;
            // 
            // btnupdate
            // 
            btnupdate.BackColor = SystemColors.ActiveBorder;
            btnupdate.Location = new Point(350, 57);
            btnupdate.Name = "btnupdate";
            btnupdate.Size = new Size(97, 38);
            btnupdate.TabIndex = 11;
            btnupdate.Text = "Update";
            btnupdate.UseVisualStyleBackColor = false;
            btnupdate.Click += btnupdate_Click;
            // 
            // btninsert
            // 
            btninsert.BackColor = SystemColors.ActiveBorder;
            btninsert.Location = new Point(350, 15);
            btninsert.Name = "btninsert";
            btninsert.Size = new Size(97, 36);
            btninsert.TabIndex = 10;
            btninsert.Text = "Insert";
            btninsert.UseVisualStyleBackColor = false;
            btninsert.Click += btninsert_Click;
            // 
            // txtsalary
            // 
            txtsalary.Location = new Point(170, 195);
            txtsalary.Name = "txtsalary";
            txtsalary.Size = new Size(151, 30);
            txtsalary.TabIndex = 9;
            txtsalary.TextChanged += textBox3_TextChanged;
            // 
            // cmbdesig
            // 
            cmbdesig.FormattingEnabled = true;
            cmbdesig.Items.AddRange(new object[] { "Project Manager", "HR", "Software Developer", "DevOps Engineer", "Software Tester" });
            cmbdesig.Location = new Point(172, 142);
            cmbdesig.Name = "cmbdesig";
            cmbdesig.Size = new Size(151, 33);
            cmbdesig.TabIndex = 8;
            // 
            // agefield
            // 
            agefield.Location = new Point(173, 100);
            agefield.Maximum = new decimal(new int[] { 70, 0, 0, 0 });
            agefield.Minimum = new decimal(new int[] { 18, 0, 0, 0 });
            agefield.Name = "agefield";
            agefield.Size = new Size(150, 30);
            agefield.TabIndex = 7;
            agefield.Value = new decimal(new int[] { 18, 0, 0, 0 });
            // 
            // txtname
            // 
            txtname.Location = new Point(172, 61);
            txtname.Name = "txtname";
            txtname.Size = new Size(150, 30);
            txtname.TabIndex = 6;
            // 
            // txtid
            // 
            txtid.Location = new Point(172, 17);
            txtid.Name = "txtid";
            txtid.Size = new Size(150, 30);
            txtid.TabIndex = 5;
            txtid.TextChanged += textBox1_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(25, 188);
            label6.Name = "label6";
            label6.Size = new Size(68, 25);
            label6.TabIndex = 4;
            label6.Text = "Salary";
            label6.Click += label6_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(25, 147);
            label5.Name = "label5";
            label5.Size = new Size(115, 25);
            label5.TabIndex = 3;
            label5.Text = "Designation";
            label5.Click += label5_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(25, 105);
            label4.Name = "label4";
            label4.Size = new Size(48, 25);
            label4.TabIndex = 2;
            label4.Text = "Age";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(25, 59);
            label3.Name = "label3";
            label3.Size = new Size(64, 25);
            label3.TabIndex = 1;
            label3.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(25, 20);
            label2.Name = "label2";
            label2.Size = new Size(31, 25);
            label2.TabIndex = 0;
            label2.Text = "ID";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(494, 79);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(315, 236);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnsearch);
            groupBox2.Controls.Add(txtsearch);
            groupBox2.Controls.Add(label7);
            groupBox2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(27, 321);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(422, 71);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            // 
            // btnsearch
            // 
            btnsearch.BackColor = SystemColors.AppWorkspace;
            btnsearch.BackgroundImage = (Image)resources.GetObject("btnsearch.BackgroundImage");
            btnsearch.BackgroundImageLayout = ImageLayout.Stretch;
            btnsearch.Location = new Point(345, 14);
            btnsearch.Name = "btnsearch";
            btnsearch.Size = new Size(45, 46);
            btnsearch.TabIndex = 17;
            btnsearch.UseVisualStyleBackColor = false;
            btnsearch.Click += button6_Click;
            // 
            // txtsearch
            // 
            txtsearch.Location = new Point(69, 22);
            txtsearch.Name = "txtsearch";
            txtsearch.Size = new Size(199, 30);
            txtsearch.TabIndex = 16;
            txtsearch.TextChanged += textBox4_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(-5, 25);
            label7.Name = "label7";
            label7.Size = new Size(75, 25);
            label7.TabIndex = 15;
            label7.Text = "Search";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(27, 398);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(759, 171);
            dataGridView1.TabIndex = 4;
            dataGridView1.DoubleClick += dataGridView1_DoubleClick;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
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
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(821, 581);
            Controls.Add(dataGridView1);
            Controls.Add(groupBox2);
            Controls.Add(pictureBox1);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Employee Registration";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)agefield).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider2).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider3).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider4).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox txtname;
        private TextBox txtid;
        private Button btnreset;
        private Button btnview;
        private Button btndelete;
        private Button btnupdate;
        private Button btninsert;
        private TextBox txtsalary;
        private ComboBox cmbdesig;
        private NumericUpDown agefield;
        private PictureBox pictureBox1;
        private GroupBox groupBox2;
        private Button btnsearch;
        private TextBox txtsearch;
        private Label label7;
        private DataGridView dataGridView1;
        private ErrorProvider errorProvider1;
        private ErrorProvider errorProvider2;
        private ErrorProvider errorProvider3;
        private ErrorProvider errorProvider4;
    }
}
