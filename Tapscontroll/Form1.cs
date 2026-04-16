using Microsoft.Data.SqlClient;
using System.Data;
namespace Tapscontroll
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnInsertMem_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new("Data Source=DESKTOP-HNP7GTN;Initial Catalog=GymSystem;Integrated Security=True;Trust Server Certificate=True");
            SqlCommand cmd = new SqlCommand(
            "INSERT INTO Members (FullName, Age, Gender, Phone, MembershipId) " +
            "VALUES ('" + txtMemName.Text + "', '" + txtMemAge.Text + "', '" + txtMemGender.Text + "', '" + txtMemPhone.Text + "', '" + membershipId.Text + "')",
            conn);
            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Data Inserted Successfully");
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void btnUpdateMem_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new("Data Source=DESKTOP-HNP7GTN;Initial Catalog=GymSystem;Integrated Security=True;Trust Server Certificate=True");
            SqlCommand cmd = new SqlCommand("Update Members set FullName = '" + txtMemName.Text + "', Age = '" + txtMemAge.Text + "', Gender = '" + txtMemGender.Text + "', Phone = '" + txtMemPhone.Text + "' where MemberId = '" + txtMemId.Text + "'", conn);
            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Data updated Successfully");
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDeleteMem_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new("Data Source=DESKTOP-HNP7GTN;Initial Catalog=GymSystem;Integrated Security=True;Trust Server Certificate=True");
            SqlCommand cmd = new SqlCommand("delete Members where MemberId = '" + txtMemId.Text + "'", conn);
            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Data was Deleted");
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDisplayMem_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-HNP7GTN;Initial Catalog=GymSystem;Integrated Security=True;Trust Server Certificate=True");

            try
            {
                conn.Open();

                SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT 
                M.MemberId,
                M.FullName,
                M.Age,
                M.Gender,
                M.Phone,
                MS.MembershipType
                FROM Members M
                INNER JOIN Memberships MS 
                ON M.MembershipID = MS.MembershipID", conn);
                DataTable dt = new DataTable();

                da.Fill(dt);

                DisplayingAllMem.DataSource = dt; // bind to grid
                DisplayingAllMem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void btnAddMembership_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new("Data Source=DESKTOP-HNP7GTN;Initial Catalog=GymSystem;Integrated Security=True;Trust Server Certificate=True");
            SqlCommand cmd = new SqlCommand(
            "INSERT INTO Memberships (MembershipType, DurationInMonths, Price) " +
            "VALUES ('" + txtMemshipType.Text + "', '" + txtDurationInMonth.Text + "', '" + txtPrice.Text + "')",
            conn);
            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Data Inserted Successfully");
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUpdateMembership_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new("Data Source=DESKTOP-HNP7GTN;Initial Catalog=GymSystem;Integrated Security=True;Trust Server Certificate=True");
            SqlCommand cmd = new SqlCommand("Update Memberships set MembershipType = '" + txtMemshipType.Text + "', DurationInMonths = '" + txtDurationInMonth.Text + "', Price = '" + txtPrice.Text + "' where MembershipID = '" + txtMembershipID.Text + "'", conn);

            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Data Updated Successfully");
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDeleteMembership_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new("Data Source=DESKTOP-HNP7GTN;Initial Catalog=GymSystem;Integrated Security=True;Trust Server Certificate=True");
            SqlCommand cmd = new SqlCommand("delete Memberships where MembershipID = '" + txtMembershipID.Text + "'", conn);
            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Data was Deleted");
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDisplayMembership_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-HNP7GTN;Initial Catalog=GymSystem;Integrated Security=True;Trust Server Certificate=True");

            try
            {
                conn.Open();

                SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT 
            MembershipID,
            MembershipType,
            DurationInMonths,
            Price
          FROM Memberships", conn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                DisplayMemberships.DataSource = dt; // ✅ your correct DataGridView name

                // 🔥 make it look clean
                DisplayMemberships.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnHireTrainer_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new("Data Source=DESKTOP-HNP7GTN;Initial Catalog=GymSystem;Integrated Security=True;Trust Server Certificate=True");
            SqlCommand cmd = new SqlCommand(
            "INSERT INTO Trainers (FullName, Specialty, Phone) " +
            "VALUES ('" + txtTrainerName.Text + "', '" + txtTrainerSpec.Text + "', '" + txtTrainerPhone.Text + "')",
            conn);
            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Data Inserted Successfully");
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnRemoveTrainer_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new("Data Source=DESKTOP-HNP7GTN;Initial Catalog=GymSystem;Integrated Security=True;Trust Server Certificate=True");
            SqlCommand cmd = new SqlCommand("delete Trainers where TrainerID = '" + txtTrainerID.Text + "'", conn);
            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Data was Deleted");
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDisplayTrainers_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-HNP7GTN;Initial Catalog=GymSystem;Integrated Security=True;Trust Server Certificate=True");

            try
            {
                conn.Open();

                SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT 
            TrainerID,
            FullName,
            Specialty,
            Phone
          FROM Trainers", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                DisplayTrainers.DataSource = dt;


                DisplayTrainers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnHireStaff_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new("Data Source=DESKTOP-HNP7GTN;Initial Catalog=GymSystem;Integrated Security=True;Trust Server Certificate=True");
            SqlCommand cmd = new SqlCommand(
            "INSERT INTO Staff (FullName, Role, Phone) " +
            "VALUES ('" + txtStaffName.Text + "', '" + txtStaffRole.Text + "', '" + txtStaffPhone.Text + "')",
            conn);
            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Data Inserted Successfully");
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnRemoveStaff_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new("Data Source=DESKTOP-HNP7GTN;Initial Catalog=GymSystem;Integrated Security=True;Trust Server Certificate=True");
            SqlCommand cmd = new SqlCommand("delete Staff where StaffID = '" + txtStaffID.Text + "'", conn);
            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Data was Deleted");
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnShowStaff_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-HNP7GTN;Initial Catalog=GymSystem;Integrated Security=True;Trust Server Certificate=True");

            try
            {
                conn.Open();

                SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT 
            StaffID,
            FullName,
            Role,
            Phone
          FROM Staff", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                DisplayStaffs.DataSource = dt;

                DisplayStaffs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAddAtt_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new("Data Source=DESKTOP-HNP7GTN;Initial Catalog=GymSystem;Integrated Security=True;Trust Server Certificate=True");
            SqlCommand cmd = new SqlCommand(
            "INSERT INTO Attendance (MemberID, Date, TimeIn, TimeOut) " +
            "VALUES ('" + txtAttMemberID.Text + "', '" + txttxtAttDate.Text + "', '" + txtAttTimeIn.Text + "', '" + txtAttTimeOut.Text + "')",
            conn);
            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Data Inserted Successfully");
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnRemoveAtt_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new("Data Source=DESKTOP-HNP7GTN;Initial Catalog=GymSystem;Integrated Security=True;Trust Server Certificate=True");
            SqlCommand cmd = new SqlCommand("delete Attendance where AttendanceID = '" + txtAttMemberID.Text + "'", conn);
            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Data was Deleted");
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnShowlAllAtt_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-HNP7GTN;Initial Catalog=GymSystem;Integrated Security=True;Trust Server Certificate=True");

            try
            {
                conn.Open();

                SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT 
                    A.AttendanceID,
                    M.FullName,   -- 👈 this replaces MemberID
                    A.Date,
                    A.TimeIn,
                    A.TimeOut
                FROM Attendance A
                INNER JOIN Members M 
                ON A.MemberID = M.MemberId", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                DisplayAttendence.DataSource = dt;
                DisplayAttendence.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAddPayment_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new("Data Source=DESKTOP-HNP7GTN;Initial Catalog=GymSystem;Integrated Security=True;Trust Server Certificate=True");
            SqlCommand cmd = new SqlCommand(
            "INSERT INTO Payments (MemberID, Amount, PaymentDate,PaymentMethod) " +
            "VALUES ('" + txtPayMemberId.Text + "', '" + txtPaymentAmount.Text + "', '" + txtPaymentDate.Text + "', '" + txtPaymentMethod.Text + "')",
            conn);
            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("you payed " + txtPaymentAmount.Text + " using " + txtPaymentMethod.Text + "$");
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDeclinePayment_Click(object sender, EventArgs e)
        {
            // Clear all textboxes
            txtPayMemberId.Clear();
            txtPaymentAmount.Clear();
            txtPaymentDate.Clear();
            txtPaymentMethod.Clear();
            txtPayMemberId.Focus();

            // Show message
            MessageBox.Show("Payment Declined");
        }

        private void btnShowPayments_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-HNP7GTN;Initial Catalog=GymSystem;Integrated Security=True;Trust Server Certificate=True");

            try
            {
                conn.Open();

                SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT 
            P.PaymentID,
            M.FullName,
            P.Amount,
            P.PaymentDate,
            P.PaymentMethod
          FROM Payments P
          INNER JOIN Members M 
          ON P.MemberID = M.MemberId", conn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                DisplayPayments.DataSource = dt;

                // Make it look clean
                DisplayPayments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
