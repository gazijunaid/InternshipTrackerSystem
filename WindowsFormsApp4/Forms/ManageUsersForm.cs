using System;
using System.Drawing;
using System.Windows.Forms;
using InternshipTrackerSystem.Utilities;
using InternshipTrackerSystem.BLL;

namespace InternshipTrackerSystem.Forms
{
    public partial class ManageUsersForm : Form
    {
        private UserBLL userBLL;

        public ManageUsersForm()
        {
            InitializeComponent();
            userBLL = new UserBLL();
            this.StartPosition = FormStartPosition.CenterParent;
            this.dgvUsers.DataBindingComplete += dgvUsers_DataBindingComplete;
            LoadUsers();
        }

        private void dgvUsers_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            var col = dgvUsers.Columns["Username"];
            if (col != null)
                col.Width = 120;

            // repeat safely for other columns...
        }
        private void LoadUsers()
        {
            try
            {
                var users = userBLL.GetAllUsers();

                // Check if users is null or empty
                if (users == null || users.Rows.Count == 0)
                {
                    MessageBox.Show("No users found or unable to load users.", "Information",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                dgvUsers.DataSource = users;

                // Add null checks before accessing columns
                if (dgvUsers.Columns.Count > 0)
                {
                    // Check if columns exist before trying to access them
                    if (dgvUsers.Columns["UserID"] != null)
                        dgvUsers.Columns["UserID"].Visible = false;

                    var usernameCol = dgvUsers.Columns["Username"];
                    if (usernameCol != null)
                        usernameCol.Width = 120;

                    if (dgvUsers.Columns["Email"] != null)
                        dgvUsers.Columns["Email"].Width = 200;

                    if (dgvUsers.Columns["UserRole"] != null)
                        dgvUsers.Columns["UserRole"].Width = 100;

                    if (dgvUsers.Columns["IsActive"] != null)
                        dgvUsers.Columns["IsActive"].Width = 60;

                    if (dgvUsers.Columns["CreatedDate"] != null)
                    {
                        dgvUsers.Columns["CreatedDate"].Width = 100;
                        dgvUsers.Columns["CreatedDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    }

                    // Color code active status with null checks
                    foreach (DataGridViewRow row in dgvUsers.Rows)
                    {
                        if (row.Cells["IsActive"]?.Value != null)
                        {
                            bool isActive = Convert.ToBoolean(row.Cells["IsActive"].Value);
                            row.DefaultCellStyle.BackColor = isActive ? Color.LightGreen : Color.LightGray;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading users: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Log the full exception details for debugging
                Console.WriteLine($"Full exception: {ex}");
            }
        }

        private void btnCreateUser_Click(object sender, EventArgs e)
        {
            CreateUserForm createForm = new CreateUserForm();
            if (createForm.ShowDialog() == DialogResult.OK)
            {
                LoadUsers(); // Refresh the list
            }
        }
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            LoadUsers();
        }
        private void btnEditUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow != null)
            {
                int userID = Convert.ToInt32(dgvUsers.CurrentRow.Cells["UserID"].Value);

                CreateUserForm editForm = new CreateUserForm(userID);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadUsers(); // Refresh the list
                }
            }
            else
            {
                MessageBox.Show("Please select a user to edit.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnToggleActive_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow != null)
            {
                int userID = Convert.ToInt32(dgvUsers.CurrentRow.Cells["UserID"].Value);
                string username = dgvUsers.CurrentRow.Cells["Username"].Value.ToString();
                bool isActive = Convert.ToBoolean(dgvUsers.CurrentRow.Cells["IsActive"].Value);

                string action = isActive ? "deactivate" : "activate";
                if (ValidationHelper.ConfirmAction($"Are you sure you want to {action} user '{username}'?"))
                {
                    try
                    {
                        if (userBLL.ToggleUserActiveStatus(userID, !isActive))
                        {
                            MessageBox.Show($"User {action}d successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadUsers(); // Refresh the list
                        }
                        else
                        {
                            MessageBox.Show($"Failed to {action} user.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error updating user status: {ex.Message}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a user to update.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow != null)
            {
                int userID = Convert.ToInt32(dgvUsers.CurrentRow.Cells["UserID"].Value);
                string username = dgvUsers.CurrentRow.Cells["Username"].Value.ToString();

                ResetPasswordForm resetForm = new ResetPasswordForm(userID, username);
                resetForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Please select a user to reset password.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.ToLower();
            foreach (DataGridViewRow row in dgvUsers.Rows)
            {
                string username = row.Cells["Username"].Value.ToString().ToLower();
                string email = row.Cells["Email"].Value.ToString().ToLower();
                string role = row.Cells["UserRole"].Value.ToString().ToLower();

                bool visible = username.Contains(searchText) || email.Contains(searchText) || role.Contains(searchText);
                row.Visible = visible;
            }
        }

        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            string filterRole = cmbFilter.SelectedItem?.ToString();
            if (filterRole == "All")
            {
                foreach (DataGridViewRow row in dgvUsers.Rows)
                {
                    row.Visible = true;
                }
            }
            else
            {
                foreach (DataGridViewRow row in dgvUsers.Rows)
                {
                    string role = row.Cells["UserRole"].Value.ToString();
                    row.Visible = role == filterRole;
                }
            }
        }

        private void dgvUsers_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvUsers.Columns[e.ColumnIndex].Name == "UserRole" && e.Value != null)
            {
                string role = e.Value.ToString();
                switch (role)
                {
                    case "Administrator":
                        e.CellStyle.ForeColor = Color.Red;
                        e.CellStyle.Font = new Font(dgvUsers.Font, FontStyle.Bold);
                        break;
                    case "Supervisor":
                        e.CellStyle.ForeColor = Color.Blue;
                        break;
                    case "CompanyHR":
                        e.CellStyle.ForeColor = Color.Green;
                        break;
                    case "Student":
                        e.CellStyle.ForeColor = Color.Black;
                        break;
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadUsers();
        }
    }
}