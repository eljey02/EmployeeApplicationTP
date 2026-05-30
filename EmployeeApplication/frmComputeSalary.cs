namespace EmployeeApplication
{
	public partial class frmComputeSalary : Form
	{
		public frmComputeSalary()
		{
			InitializeComponent();
		}

		private void btnComputeSalary_Click(object sender, EventArgs e)
		{
			// Validation - check if fields are empty
			if (string.IsNullOrWhiteSpace(txtFirstName.Text))
			{
				MessageBox.Show("Please enter First Name.", "Validation Error",
					MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtFirstName.Focus();
				return;
			}

			if (string.IsNullOrWhiteSpace(txtLastName.Text))
			{
				MessageBox.Show("Please enter Last Name.", "Validation Error",
					MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtLastName.Focus();
				return;
			}

			if (string.IsNullOrWhiteSpace(txtDepartment.Text))
			{
				MessageBox.Show("Please enter Department.", "Validation Error",
					MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtDepartment.Focus();
				return;
			}

			if (string.IsNullOrWhiteSpace(txtJobTitle.Text))
			{
				MessageBox.Show("Please enter Job Title.", "Validation Error",
					MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtJobTitle.Focus();
				return;
			}

			if (string.IsNullOrWhiteSpace(txtRatePerHour.Text))
			{
				MessageBox.Show("Please enter Rate Per Hour.", "Validation Error",
					MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtRatePerHour.Focus();
				return;
			}

			if (string.IsNullOrWhiteSpace(txtTotalHours.Text))
			{
				MessageBox.Show("Please enter Total Hours Worked.", "Validation Error",
					MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtTotalHours.Focus();
				return;
			}

			double rate;
			if (!double.TryParse(txtRatePerHour.Text, out rate) || rate <= 0)
			{
				MessageBox.Show("Rate Per Hour must be a valid positive number.", "Validation Error",
					MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtRatePerHour.Clear();
				txtRatePerHour.Focus();
				return;
			}

			int hours;
			if (!int.TryParse(txtTotalHours.Text, out hours) || hours <= 0)
			{
				MessageBox.Show("Total Hours Worked must be a valid positive whole number.", "Validation Error",
					MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtTotalHours.Clear();
				txtTotalHours.Focus();
				return;
			}

		
			PartTimeEmployee emp = new PartTimeEmployee(
				txtFirstName.Text,
				txtLastName.Text,
				txtDepartment.Text,
				txtJobTitle.Text
			);

			emp.computeSalary(hours, rate);

			lblFirstName.Text = "First name: " + emp.FirstName;
			lblLastName.Text = "Last name: " + emp.LastName;
			lblBasicSalary.Text = "Basic Salary: " + emp.getSalary().ToString("F2");
		}
	}
}