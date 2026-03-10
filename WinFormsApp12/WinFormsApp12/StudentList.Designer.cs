namespace WinFormsApp12
{
    partial class StudentList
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
            label1 = new Label();
            txtList = new TextBox();
            btnSearch = new Button();
            dgvList = new DataGridView();
            btnRefresh = new Button();
            label2 = new Label();
            txtId = new TextBox();
            txtFirst = new TextBox();
            txtLast = new TextBox();
            txtAge = new TextBox();
            cbCourse = new ComboBox();
            cbSection = new ComboBox();
            btnSave = new Button();
            btnDelete = new Button();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvList).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(52, 58);
            label1.Name = "label1";
            label1.Size = new Size(185, 21);
            label1.TabIndex = 0;
            label1.Text = "STUDENT MASTER LIST";
            // 
            // txtList
            // 
            txtList.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtList.Location = new Point(52, 109);
            txtList.Name = "txtList";
            txtList.Size = new Size(198, 27);
            txtList.TabIndex = 1;
            // 
            // btnSearch
            // 
            btnSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.Location = new Point(266, 109);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(107, 27);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "SEARCH";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // dgvList
            // 
            dgvList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvList.Location = new Point(43, 209);
            dgvList.Name = "dgvList";
            dgvList.Size = new Size(542, 350);
            dgvList.TabIndex = 3;
            // 
            // btnRefresh
            // 
            btnRefresh.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefresh.Location = new Point(366, 167);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(107, 27);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "REFRESH";
            btnRefresh.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(656, 58);
            label2.Name = "label2";
            label2.Size = new Size(255, 21);
            label2.TabIndex = 5;
            label2.Text = "UPDATE STUDENT INFORMTION";
            // 
            // txtId
            // 
            txtId.Location = new Point(656, 103);
            txtId.Name = "txtId";
            txtId.Size = new Size(219, 23);
            txtId.TabIndex = 7;
            // 
            // txtFirst
            // 
            txtFirst.Location = new Point(656, 132);
            txtFirst.Name = "txtFirst";
            txtFirst.Size = new Size(219, 23);
            txtFirst.TabIndex = 8;
            // 
            // txtLast
            // 
            txtLast.Location = new Point(656, 161);
            txtLast.Name = "txtLast";
            txtLast.Size = new Size(219, 23);
            txtLast.TabIndex = 9;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(656, 252);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(219, 23);
            txtAge.TabIndex = 10;
            // 
            // cbCourse
            // 
            cbCourse.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbCourse.FormattingEnabled = true;
            cbCourse.Location = new Point(656, 190);
            cbCourse.Name = "cbCourse";
            cbCourse.Size = new Size(219, 25);
            cbCourse.TabIndex = 11;
            // 
            // cbSection
            // 
            cbSection.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbSection.FormattingEnabled = true;
            cbSection.Location = new Point(656, 221);
            cbSection.Name = "cbSection";
            cbSection.Size = new Size(219, 25);
            cbSection.TabIndex = 12;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.Location = new Point(656, 293);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(219, 37);
            btnSave.TabIndex = 13;
            btnSave.Text = "SAVE RECORD";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(656, 336);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(219, 37);
            btnDelete.TabIndex = 14;
            btnDelete.Text = "DELETE RECORD";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(624, 109);
            label3.Name = "label3";
            label3.Size = new Size(26, 17);
            label3.TabIndex = 15;
            label3.Text = "ID:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(571, 138);
            label4.Name = "label4";
            label4.Size = new Size(79, 17);
            label4.TabIndex = 16;
            label4.Text = "First Name:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(571, 167);
            label5.Name = "label5";
            label5.Size = new Size(77, 17);
            label5.TabIndex = 17;
            label5.Text = "Last Name:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(594, 198);
            label6.Name = "label6";
            label6.Size = new Size(54, 17);
            label6.TabIndex = 18;
            label6.Text = "Course:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(591, 229);
            label7.Name = "label7";
            label7.Size = new Size(57, 17);
            label7.TabIndex = 19;
            label7.Text = "Section:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(612, 258);
            label8.Name = "label8";
            label8.Size = new Size(36, 17);
            label8.TabIndex = 20;
            label8.Text = "Age:";
            // 
            // StudentList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1008, 674);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(btnDelete);
            Controls.Add(btnSave);
            Controls.Add(cbSection);
            Controls.Add(cbCourse);
            Controls.Add(txtAge);
            Controls.Add(txtLast);
            Controls.Add(txtFirst);
            Controls.Add(txtId);
            Controls.Add(label2);
            Controls.Add(btnRefresh);
            Controls.Add(dgvList);
            Controls.Add(btnSearch);
            Controls.Add(txtList);
            Controls.Add(label1);
            Name = "StudentList";
            Text = "StudentList";
            ((System.ComponentModel.ISupportInitialize)dgvList).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtList;
        private Button btnSearch;
        private DataGridView dgvList;
        private Button btnRefresh;
        private Label label2;
        private TextBox txtId;
        private TextBox txtFirst;
        private TextBox txtLast;
        private TextBox txtAge;
        private ComboBox cbCourse;
        private ComboBox cbSection;
        private Button btnSave;
        private Button btnDelete;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
    }
}