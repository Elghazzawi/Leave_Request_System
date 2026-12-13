using System;
using System.Windows.Forms;

namespace LeaveRequestSystem
{
    public partial class NewRequestForm : Form
    {
        private Employee currentEmployee;

        public NewRequestForm(Employee employee)
        {
            InitializeComponent();
            currentEmployee = employee;
            lblSubtitle.Text = $"Submitting as: {currentEmployee.Name}";

            cmbLeaveType.Items.Clear();
            cmbLeaveType.Items.Add("Annual");
            cmbLeaveType.Items.Add("Sick");
            cmbLeaveType.Items.Add("Unpaid");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbLeaveType.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a leave type.",
                                "Validation Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtDuration.Text, out int days))
            {
                MessageBox.Show("Duration must be a valid number.",
                                "Validation Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            if (days <= 0 || days > 30)
            {
                MessageBox.Show("Leave duration must be between 1 and 30 days.",
                                "Validation Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            int rowsAffected = DatabaseHelper.AddLeaveRequest(currentEmployee.ID, cmbLeaveType.Text, days);

            if (rowsAffected > 0)
            {
                MessageBox.Show($"Leave request saved to database ({rowsAffected} row inserted).",
                                "Request Submitted",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                this.Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}