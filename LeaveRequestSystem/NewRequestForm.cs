using System;
using System.Windows.Forms;

namespace LeaveRequestSystem
{
    public partial class NewRequestForm : Form
    {
        private Employee? currentEmployee;

        public NewRequestForm()
        {
            InitializeComponent();
        }

        public NewRequestForm(Employee employee) : this()
        {
            currentEmployee = employee;
            lblSubtitle.Text = $"Submitting as: {currentEmployee.Name} (ID: {currentEmployee.ID})";

            cmbLeaveType.Items.Clear();
            cmbLeaveType.Items.Add("Annual");
            cmbLeaveType.Items.Add("Sick");
            cmbLeaveType.Items.Add("Unpaid");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (currentEmployee == null) return;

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

            try
            {
                DatabaseHelper.AddLeaveRequest(currentEmployee.ID, cmbLeaveType.Text, days);

                MessageBox.Show("Leave request saved to database!",
                                "Request Submitted",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save request:\n{ex.Message}",
                                "Database Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}