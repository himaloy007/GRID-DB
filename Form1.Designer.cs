namespace grid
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
            gridView1 = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            NameCol = new DataGridViewTextBoxColumn();
            Dept = new DataGridViewTextBoxColumn();
            CGPA = new DataGridViewTextBoxColumn();
            Gender = new DataGridViewTextBoxColumn();
            Confirm = new DataGridViewTextBoxColumn();
            label1 = new Label();
            IDbox = new TextBox();
            Namebox = new TextBox();
            label2 = new Label();
            Deptbox = new TextBox();
            label3 = new Label();
            CGPAbox = new TextBox();
            label4 = new Label();
            submitButton = new Button();
            label5 = new Label();
            maleCheck = new CheckBox();
            femaleCheck = new CheckBox();
            confirmCheck = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            SuspendLayout();
            // 
            // gridView1
            // 
            gridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridView1.Columns.AddRange(new DataGridViewColumn[] { ID, NameCol, Dept, CGPA, Gender, Confirm });
            gridView1.Location = new Point(1, 375);
            gridView1.Name = "gridView1";
            gridView1.RowHeadersWidth = 51;
            gridView1.Size = new Size(802, 362);
            gridView1.TabIndex = 0;
            gridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // ID
            // 
            ID.HeaderText = "ID";
            ID.MinimumWidth = 6;
            ID.Name = "ID";
            ID.Width = 125;
            // 
            // NameCol
            // 
            NameCol.HeaderText = "Name";
            NameCol.MinimumWidth = 6;
            NameCol.Name = "NameCol";
            NameCol.Width = 125;
            // 
            // Dept
            // 
            Dept.HeaderText = "Dept";
            Dept.MinimumWidth = 6;
            Dept.Name = "Dept";
            Dept.Width = 125;
            // 
            // CGPA
            // 
            CGPA.HeaderText = "CGPA";
            CGPA.MinimumWidth = 6;
            CGPA.Name = "CGPA";
            CGPA.Width = 125;
            // 
            // Gender
            // 
            Gender.HeaderText = "Gender";
            Gender.MinimumWidth = 6;
            Gender.Name = "Gender";
            Gender.Width = 125;
            // 
            // Confirm
            // 
            Confirm.HeaderText = "Confirm";
            Confirm.MinimumWidth = 6;
            Confirm.Name = "Confirm";
            Confirm.Width = 125;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(129, 28);
            label1.Name = "label1";
            label1.Size = new Size(24, 20);
            label1.TabIndex = 1;
            label1.Text = "ID";
            label1.Click += label1_Click;
            // 
            // IDbox
            // 
            IDbox.Location = new Point(199, 25);
            IDbox.Name = "IDbox";
            IDbox.Size = new Size(210, 27);
            IDbox.TabIndex = 2;
            IDbox.TextChanged += textBox1_TextChanged;
            // 
            // Namebox
            // 
            Namebox.Location = new Point(199, 71);
            Namebox.Name = "Namebox";
            Namebox.Size = new Size(210, 27);
            Namebox.TabIndex = 4;
            Namebox.TextChanged += textBox2_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(129, 74);
            label2.Name = "label2";
            label2.Size = new Size(49, 20);
            label2.TabIndex = 3;
            label2.Text = "Name";
            label2.Click += label2_Click;
            // 
            // Deptbox
            // 
            Deptbox.Location = new Point(199, 115);
            Deptbox.Name = "Deptbox";
            Deptbox.Size = new Size(210, 27);
            Deptbox.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(129, 118);
            label3.Name = "label3";
            label3.Size = new Size(42, 20);
            label3.TabIndex = 5;
            label3.Text = "Dept";
            // 
            // CGPAbox
            // 
            CGPAbox.Location = new Point(199, 160);
            CGPAbox.Name = "CGPAbox";
            CGPAbox.Size = new Size(210, 27);
            CGPAbox.TabIndex = 8;
            CGPAbox.TextChanged += CGPAbox_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(129, 163);
            label4.Name = "label4";
            label4.Size = new Size(45, 20);
            label4.TabIndex = 7;
            label4.Text = "CGPA";
            // 
            // submitButton
            // 
            submitButton.Location = new Point(229, 290);
            submitButton.Name = "submitButton";
            submitButton.Size = new Size(94, 29);
            submitButton.TabIndex = 9;
            submitButton.Text = "Submit";
            submitButton.UseVisualStyleBackColor = true;
            submitButton.Click += SubmitButton_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(129, 206);
            label5.Name = "label5";
            label5.Size = new Size(57, 20);
            label5.TabIndex = 10;
            label5.Text = "Gender";
            // 
            // maleCheck
            // 
            maleCheck.AutoSize = true;
            maleCheck.Location = new Point(216, 206);
            maleCheck.Name = "maleCheck";
            maleCheck.Size = new Size(64, 24);
            maleCheck.TabIndex = 12;
            maleCheck.Text = "Male";
            maleCheck.UseVisualStyleBackColor = true;
            maleCheck.CheckedChanged += MaleCheck_CheckedChanged;
            // 
            // femaleCheck
            // 
            femaleCheck.AutoSize = true;
            femaleCheck.Location = new Point(299, 205);
            femaleCheck.Name = "femaleCheck";
            femaleCheck.Size = new Size(79, 24);
            femaleCheck.TabIndex = 13;
            femaleCheck.Text = "Female";
            femaleCheck.UseVisualStyleBackColor = true;
            femaleCheck.CheckedChanged += FemaleCheck_CheckedChanged;
            // 
            // confirmCheck
            // 
            confirmCheck.AutoSize = true;
            confirmCheck.Location = new Point(129, 246);
            confirmCheck.Name = "confirmCheck";
            confirmCheck.Size = new Size(84, 24);
            confirmCheck.TabIndex = 15;
            confirmCheck.Text = "Confirm";
            confirmCheck.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1381, 758);
            Controls.Add(confirmCheck);
            Controls.Add(femaleCheck);
            Controls.Add(maleCheck);
            Controls.Add(label5);
            Controls.Add(submitButton);
            Controls.Add(CGPAbox);
            Controls.Add(label4);
            Controls.Add(Deptbox);
            Controls.Add(label3);
            Controls.Add(Namebox);
            Controls.Add(label2);
            Controls.Add(IDbox);
            Controls.Add(label1);
            Controls.Add(gridView1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView gridView1;
        private Label label1;
        private TextBox IDbox;
        private TextBox Namebox;
        private Label label2;
        private TextBox Deptbox;
        private Label label3;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn NameCol;
        private DataGridViewTextBoxColumn Dept;
        private DataGridViewTextBoxColumn CGPA;
        private DataGridViewTextBoxColumn Gender;
        private DataGridViewTextBoxColumn Confirm;
        private TextBox CGPAbox;
        private Label label4;
        private Button submitButton;
        private Label label5;
        private CheckBox maleCheck;
        private CheckBox femaleCheck;
        private CheckBox confirmCheck;
    }
}
