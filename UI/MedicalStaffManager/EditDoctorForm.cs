using System;
using System.Windows.Forms;

namespace MedicalStaffManager
{
    public partial class FIO : Form
    {
        public string FullName { get; private set; }
        public string Salary { get; private set; }
        public string Position { get; private set; }
        public string WorkHours { get; private set; }

        public FIO(string name, string salary, string position, string hours)
        {
            InitializeComponent();
            txtFullName.Text = name;
            txtSalary.Text = salary;
            txtPosition.Text = position;
            txtWorkHours.Text = hours;
        }


        private void InitializeComponent()
        {
            txtFullName = new TextBox();
            txtSalary = new TextBox();
            txtPosition = new TextBox();
            txtWorkHours = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnSave = new Button();
            SuspendLayout();
            // 
            // txtFullName
            // 
            txtFullName.Location = new System.Drawing.Point(12, 196);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new System.Drawing.Size(125, 27);
            txtFullName.TabIndex = 0;
            // 
            // txtSalary
            // 
            txtSalary.Location = new System.Drawing.Point(185, 196);
            txtSalary.Name = "txtSalary";
            txtSalary.Size = new System.Drawing.Size(125, 27);
            txtSalary.TabIndex = 1;
            // 
            // txtPosition
            // 
            txtPosition.Location = new System.Drawing.Point(348, 196);
            txtPosition.Name = "txtPosition";
            txtPosition.Size = new System.Drawing.Size(125, 27);
            txtPosition.TabIndex = 2;
            // 
            // txtWorkHours
            // 
            txtWorkHours.Location = new System.Drawing.Point(511, 196);
            txtWorkHours.Name = "txtWorkHours";
            txtWorkHours.Size = new System.Drawing.Size(125, 27);
            txtWorkHours.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(52, 173);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(42, 20);
            label1.TabIndex = 4;
            label1.Text = "ФИО";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(211, 173);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(73, 20);
            label2.TabIndex = 5;
            label2.Text = "Зарплата";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(359, 173);
            label3.Name = "label3";
            label3.RightToLeft = RightToLeft.Yes;
            label3.Size = new System.Drawing.Size(86, 20);
            label3.TabIndex = 6;
            label3.Text = "Должность";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(555, 173);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(45, 20);
            label4.TabIndex = 7;
            label4.Text = "Часы";
            // 
            // btnSave
            // 
            btnSave.Location = new System.Drawing.Point(265, 318);
            btnSave.Name = "btnSave";
            btnSave.Size = new System.Drawing.Size(103, 39);
            btnSave.TabIndex = 8;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click_1;
            // 
            // FIO
            // 
            ClientSize = new System.Drawing.Size(648, 409);
            Controls.Add(btnSave);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtWorkHours);
            Controls.Add(txtPosition);
            Controls.Add(txtSalary);
            Controls.Add(txtFullName);
            Name = "FIO";
            Text = "ФИО";
            ResumeLayout(false);
            PerformLayout();

        }

        private TextBox txtFullName;
        private TextBox txtSalary;
        private TextBox txtPosition;
        private TextBox txtWorkHours;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnSave;
        private Label label4;

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            FullName = txtFullName.Text;
            Salary = txtSalary.Text;
            Position = txtPosition.Text;
            WorkHours = txtWorkHours.Text;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
