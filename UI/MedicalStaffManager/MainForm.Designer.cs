namespace MedicalStaffManager
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.TextBox txtSalary;
        private System.Windows.Forms.TextBox txtPosition;
        private System.Windows.Forms.TextBox txtWorkHours;
        private System.Windows.Forms.DataGridView dgvDoctors;
        private System.Windows.Forms.Button btnAddDoctor;
        private System.Windows.Forms.Button btnDeleteDoctor;
        private System.Windows.Forms.Button btnClearFields;
        private System.Windows.Forms.Button btnShowStatistics;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtFullName = new System.Windows.Forms.TextBox();
            txtSalary = new System.Windows.Forms.TextBox();
            txtPosition = new System.Windows.Forms.TextBox();
            txtWorkHours = new System.Windows.Forms.TextBox();
            dgvDoctors = new System.Windows.Forms.DataGridView();
            dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            btnAddDoctor = new System.Windows.Forms.Button();
            btnDeleteDoctor = new System.Windows.Forms.Button();
            btnClearFields = new System.Windows.Forms.Button();
            btnShowStatistics = new System.Windows.Forms.Button();
            label1 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)dgvDoctors).BeginInit();
            SuspendLayout();
            // 
            // txtFullName
            // 
            txtFullName.Location = new System.Drawing.Point(26, 45);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new System.Drawing.Size(100, 27);
            txtFullName.TabIndex = 0;
            // 
            // txtSalary
            // 
            txtSalary.Location = new System.Drawing.Point(26, 121);
            txtSalary.Name = "txtSalary";
            txtSalary.Size = new System.Drawing.Size(100, 27);
            txtSalary.TabIndex = 1;
            // 
            // txtPosition
            // 
            txtPosition.Location = new System.Drawing.Point(26, 199);
            txtPosition.Name = "txtPosition";
            txtPosition.Size = new System.Drawing.Size(100, 27);
            txtPosition.TabIndex = 2;
            // 
            // txtWorkHours
            // 
            txtWorkHours.Location = new System.Drawing.Point(26, 278);
            txtWorkHours.Name = "txtWorkHours";
            txtWorkHours.Size = new System.Drawing.Size(100, 27);
            txtWorkHours.TabIndex = 3;
            // 
            // dgvDoctors
            // 
            dgvDoctors.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvDoctors.ColumnHeadersHeight = 29;
            dgvDoctors.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4 });
            dgvDoctors.Location = new System.Drawing.Point(200, 12);
            dgvDoctors.Name = "dgvDoctors";
            dgvDoctors.RowHeadersWidth = 51;
            dgvDoctors.Size = new System.Drawing.Size(576, 293);
            dgvDoctors.TabIndex = 4;
            dgvDoctors.CellContentClick += dgvDoctors_CellContentClick;
            dgvDoctors.CellDoubleClick += dgvDoctors_CellDoubleClick;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "ФИО";
            dataGridViewTextBoxColumn1.MinimumWidth = 6;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.Width = 125;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Оклад";
            dataGridViewTextBoxColumn2.MinimumWidth = 6;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.Width = 125;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Должность";
            dataGridViewTextBoxColumn3.MinimumWidth = 6;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.Width = 125;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.HeaderText = "Часы";
            dataGridViewTextBoxColumn4.MinimumWidth = 6;
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.Width = 125;
            // 
            // btnAddDoctor
            // 
            btnAddDoctor.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnAddDoctor.Location = new System.Drawing.Point(209, 347);
            btnAddDoctor.Name = "btnAddDoctor";
            btnAddDoctor.Size = new System.Drawing.Size(100, 36);
            btnAddDoctor.TabIndex = 5;
            btnAddDoctor.Text = "Добавить";
            btnAddDoctor.Click += btnAddDoctor_Click;
            // 
            // btnDeleteDoctor
            // 
            btnDeleteDoctor.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnDeleteDoctor.Location = new System.Drawing.Point(355, 347);
            btnDeleteDoctor.Name = "btnDeleteDoctor";
            btnDeleteDoctor.Size = new System.Drawing.Size(100, 36);
            btnDeleteDoctor.TabIndex = 6;
            btnDeleteDoctor.Text = "Удалить";
            btnDeleteDoctor.Click += btnDeleteDoctor_Click;
            // 
            // btnClearFields
            // 
            btnClearFields.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnClearFields.Location = new System.Drawing.Point(509, 347);
            btnClearFields.Name = "btnClearFields";
            btnClearFields.Size = new System.Drawing.Size(100, 36);
            btnClearFields.TabIndex = 7;
            btnClearFields.Text = "Очистить";
            btnClearFields.Click += btnClearFields_Click;
            // 
            // btnShowStatistics
            // 
            btnShowStatistics.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnShowStatistics.Location = new System.Drawing.Point(645, 348);
            btnShowStatistics.Name = "btnShowStatistics";
            btnShowStatistics.Size = new System.Drawing.Size(100, 35);
            btnShowStatistics.TabIndex = 8;
            btnShowStatistics.Text = "Статистика";
            btnShowStatistics.Click += btnShowStatistics_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(53, 22);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(42, 20);
            label1.TabIndex = 9;
            label1.Text = "ФИО";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(39, 98);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(73, 20);
            label2.TabIndex = 10;
            label2.Text = "Зарплата";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(32, 175);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(86, 20);
            label3.TabIndex = 11;
            label3.Text = "Должность";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(50, 255);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(45, 20);
            label4.TabIndex = 12;
            label4.Text = "Часы";
            // 
            // MainForm
            // 
            ClientSize = new System.Drawing.Size(792, 429);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtFullName);
            Controls.Add(txtSalary);
            Controls.Add(txtPosition);
            Controls.Add(txtWorkHours);
            Controls.Add(dgvDoctors);
            Controls.Add(btnAddDoctor);
            Controls.Add(btnDeleteDoctor);
            Controls.Add(btnClearFields);
            Controls.Add(btnShowStatistics);
            Name = "MainForm";
            Text = "Учет врачей";
            ((System.ComponentModel.ISupportInitialize)dgvDoctors).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
    }
}
