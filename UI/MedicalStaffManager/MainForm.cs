using System;
using System.Windows.Forms;

namespace MedicalStaffManager
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnAddDoctor_Click(object sender, EventArgs e)
        {
            string name = txtFullName.Text.Trim();
            string salary = txtSalary.Text.Trim();
            string position = txtPosition.Text.Trim();
            string hours = txtWorkHours.Text.Trim();

            if (!IsTextOnly(name))
            {
                MessageBox.Show("ФИО должно содержать только буквы!");
                return;
            }
            if (!IsTextOnly(position))
            {
                MessageBox.Show("Должность должна содержать только буквы!");
                return;
            }
            if (!IsNumber(salary))
            {
                MessageBox.Show("Оклад должен быть числом!");
                return;
            }
            if (!IsNumber(hours))
            {
                MessageBox.Show("Часы должны быть числом!");
                return;
            }
            dgvDoctors.Rows.Add(name, salary, position, hours);
        }

        private void btnDeleteDoctor_Click(object sender, EventArgs e)
        {
            if (dgvDoctors.CurrentRow != null)
                dgvDoctors.Rows.Remove(dgvDoctors.CurrentRow);
        }

        private void btnClearFields_Click(object sender, EventArgs e)
        {
            txtFullName.Clear();
            txtSalary.Clear();
            txtPosition.Clear();
            txtWorkHours.Clear();
        }

        private void btnShowStatistics_Click(object sender, EventArgs e)
        {
            double sum = 0;
            int count = 0;

            foreach (DataGridViewRow row in dgvDoctors.Rows)
            {
                if (row.Cells[1].Value != null && double.TryParse(row.Cells[1].Value.ToString(), out double salary))
                {
                    sum += salary;
                    count++;
                }
            }

            MessageBox.Show(count > 0 ? $"Средний оклад: {sum / count}" : "Нет данных");
        }

        private void dgvDoctors_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvDoctors.Rows[e.RowIndex];
                
                var form = new FIO(
                    row.Cells[0].Value?.ToString(),
                    row.Cells[1].Value?.ToString(),
                    row.Cells[2].Value?.ToString(),
                    row.Cells[3].Value?.ToString()
                );

                if (form.ShowDialog() == DialogResult.OK)
                {
                    row.Cells[0].Value = form.FullName;
                    row.Cells[1].Value = form.Salary;
                    row.Cells[2].Value = form.Position;
                    row.Cells[3].Value = form.WorkHours;
                }
            }
        }

        private bool IsTextOnly(string text)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(text, @"^[a-zA-Zа-яА-ЯёЁ\s]+$");
        }

        private bool IsNumber(string text)
        {
            return double.TryParse(text, out _);
        }

        private void dgvDoctors_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
