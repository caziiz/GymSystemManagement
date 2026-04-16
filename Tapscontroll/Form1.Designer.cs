namespace Tapscontroll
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
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            membershipId = new TextBox();
            label10 = new Label();
            label1 = new Label();
            txtMemId = new TextBox();
            DisplayingAllMem = new DataGridView();
            btnDisplayMem = new Button();
            btnDeleteMem = new Button();
            btnUpdateMem = new Button();
            btnInsertMem = new Button();
            txtMemPhone = new TextBox();
            txtMemGender = new TextBox();
            txtMemAge = new TextBox();
            txtMemName = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            tabPage2 = new TabPage();
            txtMembershipID = new TextBox();
            label9 = new Label();
            DisplayMemberships = new DataGridView();
            btnDisplayMembership = new Button();
            btnDeleteMembership = new Button();
            btnUpdateMembership = new Button();
            btnAddMembership = new Button();
            txtPrice = new TextBox();
            txtDurationInMonth = new TextBox();
            txtMemshipType = new TextBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            tabPage3 = new TabPage();
            DisplayTrainers = new DataGridView();
            btnDisplayTrainers = new Button();
            btnRemoveTrainer = new Button();
            btnHireTrainer = new Button();
            txtTrainerPhone = new TextBox();
            txtTrainerSpec = new TextBox();
            txtTrainerName = new TextBox();
            txtTrainerID = new TextBox();
            label14 = new Label();
            label13 = new Label();
            label12 = new Label();
            label11 = new Label();
            tabPage4 = new TabPage();
            DisplayStaffs = new DataGridView();
            btnShowStaff = new Button();
            btnRemoveStaff = new Button();
            btnHireStaff = new Button();
            txtStaffPhone = new TextBox();
            txtStaffRole = new TextBox();
            txtStaffName = new TextBox();
            txtStaffID = new TextBox();
            label15 = new Label();
            label16 = new Label();
            label17 = new Label();
            label18 = new Label();
            tabPage5 = new TabPage();
            txtAttTimeOut = new TextBox();
            txtAttTimeIn = new TextBox();
            txttxtAttDate = new TextBox();
            DisplayAttendence = new DataGridView();
            btnShowlAllAtt = new Button();
            btnRemoveAtt = new Button();
            btnAddAtt = new Button();
            txtAttMemberID = new TextBox();
            label19 = new Label();
            label20 = new Label();
            label21 = new Label();
            label22 = new Label();
            tabPage6 = new TabPage();
            txtPaymentMethod = new TextBox();
            txtPaymentDate = new TextBox();
            txtPaymentAmount = new TextBox();
            DisplayPayments = new DataGridView();
            btnDeclinePayment = new Button();
            btnShowPayments = new Button();
            btnAddPayment = new Button();
            txtPayMemberId = new TextBox();
            label23 = new Label();
            label24 = new Label();
            label25 = new Label();
            label26 = new Label();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DisplayingAllMem).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DisplayMemberships).BeginInit();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DisplayTrainers).BeginInit();
            tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DisplayStaffs).BeginInit();
            tabPage5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DisplayAttendence).BeginInit();
            tabPage6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DisplayPayments).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.AccessibleName = "";
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Controls.Add(tabPage5);
            tabControl1.Controls.Add(tabPage6);
            tabControl1.Location = new Point(12, 29);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(784, 412);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.MintCream;
            tabPage1.Controls.Add(membershipId);
            tabPage1.Controls.Add(label10);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(txtMemId);
            tabPage1.Controls.Add(DisplayingAllMem);
            tabPage1.Controls.Add(btnDisplayMem);
            tabPage1.Controls.Add(btnDeleteMem);
            tabPage1.Controls.Add(btnUpdateMem);
            tabPage1.Controls.Add(btnInsertMem);
            tabPage1.Controls.Add(txtMemPhone);
            tabPage1.Controls.Add(txtMemGender);
            tabPage1.Controls.Add(txtMemAge);
            tabPage1.Controls.Add(txtMemName);
            tabPage1.Controls.Add(label5);
            tabPage1.Controls.Add(label4);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(label2);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(776, 384);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Members";
            tabPage1.Click += tabPage1_Click;
            // 
            // membershipId
            // 
            membershipId.Location = new Point(100, 247);
            membershipId.Name = "membershipId";
            membershipId.Size = new Size(152, 23);
            membershipId.TabIndex = 19;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(10, 250);
            label10.Name = "label10";
            label10.Size = new Size(84, 15);
            label10.TabIndex = 18;
            label10.Text = "MembershipId";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(31, 38);
            label1.Name = "label1";
            label1.Size = new Size(63, 15);
            label1.TabIndex = 17;
            label1.Text = "MemberID";
            // 
            // txtMemId
            // 
            txtMemId.Location = new Point(99, 30);
            txtMemId.Name = "txtMemId";
            txtMemId.Size = new Size(152, 23);
            txtMemId.TabIndex = 16;
            // 
            // DisplayingAllMem
            // 
            DisplayingAllMem.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DisplayingAllMem.Location = new Point(286, 30);
            DisplayingAllMem.Name = "DisplayingAllMem";
            DisplayingAllMem.Size = new Size(484, 227);
            DisplayingAllMem.TabIndex = 15;
            // 
            // btnDisplayMem
            // 
            btnDisplayMem.BackColor = Color.Teal;
            btnDisplayMem.ForeColor = SystemColors.Window;
            btnDisplayMem.Location = new Point(524, 300);
            btnDisplayMem.Name = "btnDisplayMem";
            btnDisplayMem.Size = new Size(115, 42);
            btnDisplayMem.TabIndex = 14;
            btnDisplayMem.Text = "Show All Members";
            btnDisplayMem.UseVisualStyleBackColor = false;
            btnDisplayMem.Click += btnDisplayMem_Click;
            // 
            // btnDeleteMem
            // 
            btnDeleteMem.BackColor = Color.Red;
            btnDeleteMem.ForeColor = SystemColors.Window;
            btnDeleteMem.Location = new Point(368, 300);
            btnDeleteMem.Name = "btnDeleteMem";
            btnDeleteMem.Size = new Size(110, 42);
            btnDeleteMem.TabIndex = 12;
            btnDeleteMem.Text = "Delete member";
            btnDeleteMem.UseVisualStyleBackColor = false;
            btnDeleteMem.Click += btnDeleteMem_Click;
            // 
            // btnUpdateMem
            // 
            btnUpdateMem.BackColor = Color.Blue;
            btnUpdateMem.ForeColor = SystemColors.Window;
            btnUpdateMem.Location = new Point(197, 300);
            btnUpdateMem.Name = "btnUpdateMem";
            btnUpdateMem.Size = new Size(121, 42);
            btnUpdateMem.TabIndex = 11;
            btnUpdateMem.Text = "Update member";
            btnUpdateMem.UseVisualStyleBackColor = false;
            btnUpdateMem.Click += btnUpdateMem_Click;
            // 
            // btnInsertMem
            // 
            btnInsertMem.BackColor = Color.Green;
            btnInsertMem.ForeColor = SystemColors.Window;
            btnInsertMem.Location = new Point(31, 300);
            btnInsertMem.Name = "btnInsertMem";
            btnInsertMem.Size = new Size(131, 42);
            btnInsertMem.TabIndex = 10;
            btnInsertMem.Text = "Add Member";
            btnInsertMem.UseVisualStyleBackColor = false;
            btnInsertMem.Click += btnInsertMem_Click;
            // 
            // txtMemPhone
            // 
            txtMemPhone.Location = new Point(99, 210);
            txtMemPhone.Name = "txtMemPhone";
            txtMemPhone.Size = new Size(152, 23);
            txtMemPhone.TabIndex = 9;
            // 
            // txtMemGender
            // 
            txtMemGender.Location = new Point(99, 155);
            txtMemGender.Name = "txtMemGender";
            txtMemGender.Size = new Size(152, 23);
            txtMemGender.TabIndex = 8;
            // 
            // txtMemAge
            // 
            txtMemAge.Location = new Point(99, 110);
            txtMemAge.Name = "txtMemAge";
            txtMemAge.Size = new Size(152, 23);
            txtMemAge.TabIndex = 7;
            // 
            // txtMemName
            // 
            txtMemName.Location = new Point(99, 68);
            txtMemName.Name = "txtMemName";
            txtMemName.Size = new Size(152, 23);
            txtMemName.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(31, 210);
            label5.Name = "label5";
            label5.Size = new Size(41, 15);
            label5.TabIndex = 4;
            label5.Text = "Phone";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(31, 158);
            label4.Name = "label4";
            label4.Size = new Size(45, 15);
            label4.TabIndex = 3;
            label4.Text = "Gender";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(31, 113);
            label3.Name = "label3";
            label3.Size = new Size(28, 15);
            label3.TabIndex = 2;
            label3.Text = "Age";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(31, 68);
            label2.Name = "label2";
            label2.Size = new Size(58, 15);
            label2.TabIndex = 1;
            label2.Text = "FullName";
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.LightSeaGreen;
            tabPage2.Controls.Add(txtMembershipID);
            tabPage2.Controls.Add(label9);
            tabPage2.Controls.Add(DisplayMemberships);
            tabPage2.Controls.Add(btnDisplayMembership);
            tabPage2.Controls.Add(btnDeleteMembership);
            tabPage2.Controls.Add(btnUpdateMembership);
            tabPage2.Controls.Add(btnAddMembership);
            tabPage2.Controls.Add(txtPrice);
            tabPage2.Controls.Add(txtDurationInMonth);
            tabPage2.Controls.Add(txtMemshipType);
            tabPage2.Controls.Add(label8);
            tabPage2.Controls.Add(label7);
            tabPage2.Controls.Add(label6);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(776, 384);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Membership";
            // 
            // txtMembershipID
            // 
            txtMembershipID.Location = new Point(126, 20);
            txtMembershipID.Name = "txtMembershipID";
            txtMembershipID.Size = new Size(166, 23);
            txtMembershipID.TabIndex = 12;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(15, 28);
            label9.Name = "label9";
            label9.Size = new Size(71, 15);
            label9.TabIndex = 11;
            label9.Text = "Memship ID";
            // 
            // DisplayMemberships
            // 
            DisplayMemberships.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DisplayMemberships.Location = new Point(307, 20);
            DisplayMemberships.Name = "DisplayMemberships";
            DisplayMemberships.Size = new Size(463, 238);
            DisplayMemberships.TabIndex = 10;
            // 
            // btnDisplayMembership
            // 
            btnDisplayMembership.BackColor = SystemColors.WindowFrame;
            btnDisplayMembership.ForeColor = SystemColors.Window;
            btnDisplayMembership.Location = new Point(547, 327);
            btnDisplayMembership.Name = "btnDisplayMembership";
            btnDisplayMembership.Size = new Size(143, 36);
            btnDisplayMembership.TabIndex = 9;
            btnDisplayMembership.Text = "Display Memberships";
            btnDisplayMembership.UseVisualStyleBackColor = false;
            btnDisplayMembership.Click += btnDisplayMembership_Click;
            // 
            // btnDeleteMembership
            // 
            btnDeleteMembership.BackColor = Color.Red;
            btnDeleteMembership.ForeColor = SystemColors.Window;
            btnDeleteMembership.Location = new Point(373, 327);
            btnDeleteMembership.Name = "btnDeleteMembership";
            btnDeleteMembership.Size = new Size(146, 36);
            btnDeleteMembership.TabIndex = 8;
            btnDeleteMembership.Text = "Delete Membership";
            btnDeleteMembership.UseVisualStyleBackColor = false;
            btnDeleteMembership.Click += btnDeleteMembership_Click;
            // 
            // btnUpdateMembership
            // 
            btnUpdateMembership.BackColor = Color.Blue;
            btnUpdateMembership.ForeColor = SystemColors.Window;
            btnUpdateMembership.Location = new Point(202, 327);
            btnUpdateMembership.Name = "btnUpdateMembership";
            btnUpdateMembership.Size = new Size(144, 36);
            btnUpdateMembership.TabIndex = 7;
            btnUpdateMembership.Text = "Update Membership";
            btnUpdateMembership.UseVisualStyleBackColor = false;
            btnUpdateMembership.Click += btnUpdateMembership_Click;
            // 
            // btnAddMembership
            // 
            btnAddMembership.BackColor = Color.Green;
            btnAddMembership.ForeColor = SystemColors.Window;
            btnAddMembership.Location = new Point(37, 327);
            btnAddMembership.Name = "btnAddMembership";
            btnAddMembership.Size = new Size(130, 36);
            btnAddMembership.TabIndex = 6;
            btnAddMembership.Text = "Add Membership";
            btnAddMembership.UseVisualStyleBackColor = false;
            btnAddMembership.Click += btnAddMembership_Click;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(81, 175);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(166, 23);
            txtPrice.TabIndex = 5;
            // 
            // txtDurationInMonth
            // 
            txtDurationInMonth.Location = new Point(126, 117);
            txtDurationInMonth.Name = "txtDurationInMonth";
            txtDurationInMonth.Size = new Size(166, 23);
            txtDurationInMonth.TabIndex = 4;
            // 
            // txtMemshipType
            // 
            txtMemshipType.Location = new Point(126, 71);
            txtMemshipType.Name = "txtMemshipType";
            txtMemshipType.Size = new Size(166, 23);
            txtMemshipType.TabIndex = 3;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(15, 178);
            label8.Name = "label8";
            label8.Size = new Size(33, 15);
            label8.TabIndex = 2;
            label8.Text = "Price";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(15, 125);
            label7.Name = "label7";
            label7.Size = new Size(105, 15);
            label7.TabIndex = 1;
            label7.Text = "Duration In Month";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(15, 74);
            label6.Name = "label6";
            label6.Size = new Size(85, 15);
            label6.TabIndex = 0;
            label6.Text = "Memship Type";
            // 
            // tabPage3
            // 
            tabPage3.BackColor = Color.Silver;
            tabPage3.Controls.Add(DisplayTrainers);
            tabPage3.Controls.Add(btnDisplayTrainers);
            tabPage3.Controls.Add(btnRemoveTrainer);
            tabPage3.Controls.Add(btnHireTrainer);
            tabPage3.Controls.Add(txtTrainerPhone);
            tabPage3.Controls.Add(txtTrainerSpec);
            tabPage3.Controls.Add(txtTrainerName);
            tabPage3.Controls.Add(txtTrainerID);
            tabPage3.Controls.Add(label14);
            tabPage3.Controls.Add(label13);
            tabPage3.Controls.Add(label12);
            tabPage3.Controls.Add(label11);
            tabPage3.Location = new Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(776, 384);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Trainers";
            // 
            // DisplayTrainers
            // 
            DisplayTrainers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DisplayTrainers.Location = new Point(265, 62);
            DisplayTrainers.Name = "DisplayTrainers";
            DisplayTrainers.Size = new Size(505, 201);
            DisplayTrainers.TabIndex = 11;
            // 
            // btnDisplayTrainers
            // 
            btnDisplayTrainers.BackColor = Color.Teal;
            btnDisplayTrainers.Font = new Font("Segoe UI", 11.25F);
            btnDisplayTrainers.ForeColor = SystemColors.Window;
            btnDisplayTrainers.Location = new Point(493, 314);
            btnDisplayTrainers.Name = "btnDisplayTrainers";
            btnDisplayTrainers.Size = new Size(150, 36);
            btnDisplayTrainers.TabIndex = 10;
            btnDisplayTrainers.Text = "Show All trainers";
            btnDisplayTrainers.UseVisualStyleBackColor = false;
            btnDisplayTrainers.Click += btnDisplayTrainers_Click;
            // 
            // btnRemoveTrainer
            // 
            btnRemoveTrainer.BackColor = Color.Red;
            btnRemoveTrainer.Font = new Font("Segoe UI", 11.25F);
            btnRemoveTrainer.ForeColor = SystemColors.Window;
            btnRemoveTrainer.Location = new Point(253, 314);
            btnRemoveTrainer.Name = "btnRemoveTrainer";
            btnRemoveTrainer.Size = new Size(137, 36);
            btnRemoveTrainer.TabIndex = 9;
            btnRemoveTrainer.Text = "Remove Trainer";
            btnRemoveTrainer.UseVisualStyleBackColor = false;
            btnRemoveTrainer.Click += btnRemoveTrainer_Click;
            // 
            // btnHireTrainer
            // 
            btnHireTrainer.BackColor = Color.Green;
            btnHireTrainer.Font = new Font("Segoe UI", 11.25F);
            btnHireTrainer.ForeColor = SystemColors.Window;
            btnHireTrainer.Location = new Point(51, 314);
            btnHireTrainer.Name = "btnHireTrainer";
            btnHireTrainer.Size = new Size(117, 36);
            btnHireTrainer.TabIndex = 8;
            btnHireTrainer.Text = "Hire Trainer";
            btnHireTrainer.UseVisualStyleBackColor = false;
            btnHireTrainer.Click += btnHireTrainer_Click;
            // 
            // txtTrainerPhone
            // 
            txtTrainerPhone.Location = new Point(97, 240);
            txtTrainerPhone.Name = "txtTrainerPhone";
            txtTrainerPhone.Size = new Size(128, 23);
            txtTrainerPhone.TabIndex = 7;
            // 
            // txtTrainerSpec
            // 
            txtTrainerSpec.Location = new Point(97, 186);
            txtTrainerSpec.Name = "txtTrainerSpec";
            txtTrainerSpec.Size = new Size(128, 23);
            txtTrainerSpec.TabIndex = 6;
            // 
            // txtTrainerName
            // 
            txtTrainerName.Location = new Point(97, 124);
            txtTrainerName.Name = "txtTrainerName";
            txtTrainerName.Size = new Size(128, 23);
            txtTrainerName.TabIndex = 5;
            // 
            // txtTrainerID
            // 
            txtTrainerID.Location = new Point(97, 62);
            txtTrainerID.Name = "txtTrainerID";
            txtTrainerID.Size = new Size(128, 23);
            txtTrainerID.TabIndex = 4;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.BackColor = Color.White;
            label14.Location = new Point(26, 240);
            label14.Name = "label14";
            label14.Size = new Size(41, 15);
            label14.TabIndex = 3;
            label14.Text = "Phone";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.BackColor = Color.White;
            label13.Location = new Point(26, 189);
            label13.Name = "label13";
            label13.Size = new Size(54, 15);
            label13.TabIndex = 2;
            label13.Text = "Specialty";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.White;
            label12.Location = new Point(26, 127);
            label12.Name = "label12";
            label12.Size = new Size(58, 15);
            label12.TabIndex = 1;
            label12.Text = "FullName";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.White;
            label11.Location = new Point(26, 65);
            label11.Name = "label11";
            label11.Size = new Size(54, 15);
            label11.TabIndex = 0;
            label11.Text = "TrainerID";
            // 
            // tabPage4
            // 
            tabPage4.BackColor = Color.LightCyan;
            tabPage4.Controls.Add(DisplayStaffs);
            tabPage4.Controls.Add(btnShowStaff);
            tabPage4.Controls.Add(btnRemoveStaff);
            tabPage4.Controls.Add(btnHireStaff);
            tabPage4.Controls.Add(txtStaffPhone);
            tabPage4.Controls.Add(txtStaffRole);
            tabPage4.Controls.Add(txtStaffName);
            tabPage4.Controls.Add(txtStaffID);
            tabPage4.Controls.Add(label15);
            tabPage4.Controls.Add(label16);
            tabPage4.Controls.Add(label17);
            tabPage4.Controls.Add(label18);
            tabPage4.Location = new Point(4, 24);
            tabPage4.Name = "tabPage4";
            tabPage4.Size = new Size(776, 384);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Staff";
            // 
            // DisplayStaffs
            // 
            DisplayStaffs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DisplayStaffs.Location = new Point(255, 48);
            DisplayStaffs.Name = "DisplayStaffs";
            DisplayStaffs.Size = new Size(505, 201);
            DisplayStaffs.TabIndex = 23;
            // 
            // btnShowStaff
            // 
            btnShowStaff.BackColor = Color.Teal;
            btnShowStaff.Font = new Font("Segoe UI", 11.25F);
            btnShowStaff.ForeColor = SystemColors.Window;
            btnShowStaff.Location = new Point(483, 300);
            btnShowStaff.Name = "btnShowStaff";
            btnShowStaff.Size = new Size(150, 36);
            btnShowStaff.TabIndex = 22;
            btnShowStaff.Text = "Show All Staffs";
            btnShowStaff.UseVisualStyleBackColor = false;
            btnShowStaff.Click += btnShowStaff_Click;
            // 
            // btnRemoveStaff
            // 
            btnRemoveStaff.BackColor = Color.Red;
            btnRemoveStaff.Font = new Font("Segoe UI", 11.25F);
            btnRemoveStaff.ForeColor = SystemColors.Window;
            btnRemoveStaff.Location = new Point(243, 300);
            btnRemoveStaff.Name = "btnRemoveStaff";
            btnRemoveStaff.Size = new Size(137, 36);
            btnRemoveStaff.TabIndex = 21;
            btnRemoveStaff.Text = "Remove Staff";
            btnRemoveStaff.UseVisualStyleBackColor = false;
            btnRemoveStaff.Click += btnRemoveStaff_Click;
            // 
            // btnHireStaff
            // 
            btnHireStaff.BackColor = Color.Green;
            btnHireStaff.Font = new Font("Segoe UI", 11.25F);
            btnHireStaff.ForeColor = SystemColors.Window;
            btnHireStaff.Location = new Point(41, 300);
            btnHireStaff.Name = "btnHireStaff";
            btnHireStaff.Size = new Size(117, 36);
            btnHireStaff.TabIndex = 20;
            btnHireStaff.Text = "Hire Staff";
            btnHireStaff.UseVisualStyleBackColor = false;
            btnHireStaff.Click += btnHireStaff_Click;
            // 
            // txtStaffPhone
            // 
            txtStaffPhone.Location = new Point(87, 226);
            txtStaffPhone.Name = "txtStaffPhone";
            txtStaffPhone.Size = new Size(128, 23);
            txtStaffPhone.TabIndex = 19;
            // 
            // txtStaffRole
            // 
            txtStaffRole.Location = new Point(87, 172);
            txtStaffRole.Name = "txtStaffRole";
            txtStaffRole.Size = new Size(128, 23);
            txtStaffRole.TabIndex = 18;
            // 
            // txtStaffName
            // 
            txtStaffName.Location = new Point(87, 110);
            txtStaffName.Name = "txtStaffName";
            txtStaffName.Size = new Size(128, 23);
            txtStaffName.TabIndex = 17;
            // 
            // txtStaffID
            // 
            txtStaffID.Location = new Point(87, 48);
            txtStaffID.Name = "txtStaffID";
            txtStaffID.Size = new Size(128, 23);
            txtStaffID.TabIndex = 16;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.BackColor = Color.White;
            label15.Location = new Point(16, 226);
            label15.Name = "label15";
            label15.Size = new Size(41, 15);
            label15.TabIndex = 15;
            label15.Text = "Phone";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.BackColor = Color.White;
            label16.Location = new Point(16, 175);
            label16.Name = "label16";
            label16.Size = new Size(30, 15);
            label16.TabIndex = 14;
            label16.Text = "Role";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.BackColor = Color.White;
            label17.Location = new Point(16, 113);
            label17.Name = "label17";
            label17.Size = new Size(58, 15);
            label17.TabIndex = 13;
            label17.Text = "FullName";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.BackColor = Color.White;
            label18.Location = new Point(16, 51);
            label18.Name = "label18";
            label18.Size = new Size(42, 15);
            label18.TabIndex = 12;
            label18.Text = "StaffID";
            // 
            // tabPage5
            // 
            tabPage5.BackColor = Color.Ivory;
            tabPage5.Controls.Add(txtAttTimeOut);
            tabPage5.Controls.Add(txtAttTimeIn);
            tabPage5.Controls.Add(txttxtAttDate);
            tabPage5.Controls.Add(DisplayAttendence);
            tabPage5.Controls.Add(btnShowlAllAtt);
            tabPage5.Controls.Add(btnRemoveAtt);
            tabPage5.Controls.Add(btnAddAtt);
            tabPage5.Controls.Add(txtAttMemberID);
            tabPage5.Controls.Add(label19);
            tabPage5.Controls.Add(label20);
            tabPage5.Controls.Add(label21);
            tabPage5.Controls.Add(label22);
            tabPage5.Location = new Point(4, 24);
            tabPage5.Name = "tabPage5";
            tabPage5.Padding = new Padding(3);
            tabPage5.Size = new Size(776, 384);
            tabPage5.TabIndex = 4;
            tabPage5.Text = "Attendance";
            // 
            // txtAttTimeOut
            // 
            txtAttTimeOut.Location = new Point(87, 223);
            txtAttTimeOut.Name = "txtAttTimeOut";
            txtAttTimeOut.Size = new Size(128, 23);
            txtAttTimeOut.TabIndex = 38;
            // 
            // txtAttTimeIn
            // 
            txtAttTimeIn.Location = new Point(87, 172);
            txtAttTimeIn.Name = "txtAttTimeIn";
            txtAttTimeIn.Size = new Size(128, 23);
            txtAttTimeIn.TabIndex = 37;
            // 
            // txttxtAttDate
            // 
            txttxtAttDate.Location = new Point(87, 110);
            txttxtAttDate.Name = "txttxtAttDate";
            txttxtAttDate.Size = new Size(128, 23);
            txttxtAttDate.TabIndex = 36;
            // 
            // DisplayAttendence
            // 
            DisplayAttendence.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DisplayAttendence.Location = new Point(268, 48);
            DisplayAttendence.Name = "DisplayAttendence";
            DisplayAttendence.Size = new Size(492, 201);
            DisplayAttendence.TabIndex = 35;
            // 
            // btnShowlAllAtt
            // 
            btnShowlAllAtt.BackColor = Color.Teal;
            btnShowlAllAtt.Font = new Font("Segoe UI", 11.25F);
            btnShowlAllAtt.ForeColor = SystemColors.Window;
            btnShowlAllAtt.Location = new Point(483, 300);
            btnShowlAllAtt.Name = "btnShowlAllAtt";
            btnShowlAllAtt.Size = new Size(176, 36);
            btnShowlAllAtt.TabIndex = 34;
            btnShowlAllAtt.Text = "Show Attendences";
            btnShowlAllAtt.UseVisualStyleBackColor = false;
            btnShowlAllAtt.Click += btnShowlAllAtt_Click;
            // 
            // btnRemoveAtt
            // 
            btnRemoveAtt.BackColor = Color.Red;
            btnRemoveAtt.Font = new Font("Segoe UI", 11.25F);
            btnRemoveAtt.ForeColor = SystemColors.Window;
            btnRemoveAtt.Location = new Point(243, 300);
            btnRemoveAtt.Name = "btnRemoveAtt";
            btnRemoveAtt.Size = new Size(182, 36);
            btnRemoveAtt.TabIndex = 33;
            btnRemoveAtt.Text = "Remove attendence";
            btnRemoveAtt.UseVisualStyleBackColor = false;
            btnRemoveAtt.Click += btnRemoveAtt_Click;
            // 
            // btnAddAtt
            // 
            btnAddAtt.BackColor = Color.Green;
            btnAddAtt.Font = new Font("Segoe UI", 11.25F);
            btnAddAtt.ForeColor = SystemColors.Window;
            btnAddAtt.Location = new Point(41, 300);
            btnAddAtt.Name = "btnAddAtt";
            btnAddAtt.Size = new Size(157, 36);
            btnAddAtt.TabIndex = 32;
            btnAddAtt.Text = "Add Attendence";
            btnAddAtt.UseVisualStyleBackColor = false;
            btnAddAtt.Click += btnAddAtt_Click;
            // 
            // txtAttMemberID
            // 
            txtAttMemberID.Location = new Point(87, 48);
            txtAttMemberID.Name = "txtAttMemberID";
            txtAttMemberID.Size = new Size(128, 23);
            txtAttMemberID.TabIndex = 28;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.BackColor = Color.White;
            label19.Location = new Point(16, 226);
            label19.Name = "label19";
            label19.Size = new Size(57, 15);
            label19.TabIndex = 27;
            label19.Text = "Time Out";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.BackColor = Color.White;
            label20.Location = new Point(16, 175);
            label20.Name = "label20";
            label20.Size = new Size(47, 15);
            label20.TabIndex = 26;
            label20.Text = "Time In";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.BackColor = Color.White;
            label21.Location = new Point(16, 113);
            label21.Name = "label21";
            label21.Size = new Size(31, 15);
            label21.TabIndex = 25;
            label21.Text = "Date";
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.BackColor = Color.White;
            label22.Location = new Point(16, 51);
            label22.Name = "label22";
            label22.Size = new Size(63, 15);
            label22.TabIndex = 24;
            label22.Text = "MemberID";
            // 
            // tabPage6
            // 
            tabPage6.BackColor = Color.Lavender;
            tabPage6.Controls.Add(txtPaymentMethod);
            tabPage6.Controls.Add(txtPaymentDate);
            tabPage6.Controls.Add(txtPaymentAmount);
            tabPage6.Controls.Add(DisplayPayments);
            tabPage6.Controls.Add(btnDeclinePayment);
            tabPage6.Controls.Add(btnShowPayments);
            tabPage6.Controls.Add(btnAddPayment);
            tabPage6.Controls.Add(txtPayMemberId);
            tabPage6.Controls.Add(label23);
            tabPage6.Controls.Add(label24);
            tabPage6.Controls.Add(label25);
            tabPage6.Controls.Add(label26);
            tabPage6.Location = new Point(4, 24);
            tabPage6.Name = "tabPage6";
            tabPage6.Size = new Size(776, 384);
            tabPage6.TabIndex = 5;
            tabPage6.Text = "Payments";
            // 
            // txtPaymentMethod
            // 
            txtPaymentMethod.Location = new Point(118, 218);
            txtPaymentMethod.Name = "txtPaymentMethod";
            txtPaymentMethod.Size = new Size(128, 23);
            txtPaymentMethod.TabIndex = 50;
            // 
            // txtPaymentDate
            // 
            txtPaymentDate.Location = new Point(100, 172);
            txtPaymentDate.Name = "txtPaymentDate";
            txtPaymentDate.Size = new Size(128, 23);
            txtPaymentDate.TabIndex = 49;
            // 
            // txtPaymentAmount
            // 
            txtPaymentAmount.Location = new Point(87, 110);
            txtPaymentAmount.Name = "txtPaymentAmount";
            txtPaymentAmount.Size = new Size(128, 23);
            txtPaymentAmount.TabIndex = 48;
            // 
            // DisplayPayments
            // 
            DisplayPayments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DisplayPayments.Location = new Point(269, 40);
            DisplayPayments.Name = "DisplayPayments";
            DisplayPayments.Size = new Size(492, 201);
            DisplayPayments.TabIndex = 47;
            // 
            // btnDeclinePayment
            // 
            btnDeclinePayment.BackColor = Color.Red;
            btnDeclinePayment.Font = new Font("Segoe UI", 11.25F);
            btnDeclinePayment.ForeColor = SystemColors.Window;
            btnDeclinePayment.Location = new Point(243, 300);
            btnDeclinePayment.Name = "btnDeclinePayment";
            btnDeclinePayment.Size = new Size(182, 36);
            btnDeclinePayment.TabIndex = 45;
            btnDeclinePayment.Text = "Decline";
            btnDeclinePayment.UseVisualStyleBackColor = false;
            btnDeclinePayment.Click += btnDeclinePayment_Click;
            // 
            // btnShowPayments
            // 
            btnShowPayments.BackColor = Color.Teal;
            btnShowPayments.Font = new Font("Segoe UI", 11.25F);
            btnShowPayments.ForeColor = SystemColors.Window;
            btnShowPayments.Location = new Point(483, 300);
            btnShowPayments.Name = "btnShowPayments";
            btnShowPayments.Size = new Size(176, 36);
            btnShowPayments.TabIndex = 46;
            btnShowPayments.Text = "Show Payments";
            btnShowPayments.UseVisualStyleBackColor = false;
            btnShowPayments.Click += btnShowPayments_Click;
            // 
            // btnAddPayment
            // 
            btnAddPayment.BackColor = Color.Green;
            btnAddPayment.Font = new Font("Segoe UI", 11.25F);
            btnAddPayment.ForeColor = SystemColors.Window;
            btnAddPayment.Location = new Point(41, 300);
            btnAddPayment.Name = "btnAddPayment";
            btnAddPayment.Size = new Size(157, 36);
            btnAddPayment.TabIndex = 44;
            btnAddPayment.Text = "Pay ";
            btnAddPayment.UseVisualStyleBackColor = false;
            btnAddPayment.Click += btnAddPayment_Click;
            // 
            // txtPayMemberId
            // 
            txtPayMemberId.Location = new Point(87, 48);
            txtPayMemberId.Name = "txtPayMemberId";
            txtPayMemberId.Size = new Size(128, 23);
            txtPayMemberId.TabIndex = 43;
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.BackColor = Color.White;
            label23.Location = new Point(16, 226);
            label23.Name = "label23";
            label23.Size = new Size(96, 15);
            label23.TabIndex = 42;
            label23.Text = "PaymentMethod";
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.BackColor = Color.White;
            label24.Location = new Point(16, 175);
            label24.Name = "label24";
            label24.Size = new Size(78, 15);
            label24.TabIndex = 41;
            label24.Text = "PaymentDate";
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.BackColor = Color.White;
            label25.Location = new Point(16, 113);
            label25.Name = "label25";
            label25.Size = new Size(51, 15);
            label25.TabIndex = 40;
            label25.Text = "Amount";
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.BackColor = Color.White;
            label26.Location = new Point(16, 51);
            label26.Name = "label26";
            label26.Size = new Size(63, 15);
            label26.TabIndex = 39;
            label26.Text = "MemberID";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 524);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DisplayingAllMem).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DisplayMemberships).EndInit();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DisplayTrainers).EndInit();
            tabPage4.ResumeLayout(false);
            tabPage4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DisplayStaffs).EndInit();
            tabPage5.ResumeLayout(false);
            tabPage5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DisplayAttendence).EndInit();
            tabPage6.ResumeLayout(false);
            tabPage6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DisplayPayments).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;   
        private TabPage tabPage2;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private Button btnDeleteMem;
        private Button btnUpdateMem;
        private Button btnInsertMem;
        private TextBox txtMemPhone;
        private TextBox txtMemGender;
        private TextBox txtMemAge;
        private TextBox txtMemName;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Button btnDisplayMem;
        private DataGridView DisplayingAllMem;
        private Label label1;
        private TextBox txtMemId;
        private TextBox txtPrice;
        private TextBox txtDurationInMonth;
        private TextBox txtMemshipType;
        private Label label8;
        private Label label7;
        private Label label6;
        private Button btnAddMembership;
        private DataGridView DisplayMemberships;
        private Button btnDisplayMembership;
        private Button btnDeleteMembership;
        private Button btnUpdateMembership;
        private Label label9;
        private TextBox txtMembershipID;
        private TextBox membershipId;
        private Label label10;
        private TabPage tabPage5;
        private TabPage tabPage6;
        private DataGridView DisplayTrainers;
        private Button btnDisplayTrainers;
        private Button btnRemoveTrainer;
        private Button btnHireTrainer;
        private TextBox txtTrainerPhone;
        private TextBox txtTrainerSpec;
        private TextBox txtTrainerName;
        private TextBox txtTrainerID;
        private Label label14;
        private Label label13;
        private Label label12;
        private Label label11;
        private DataGridView DisplayStaffs;
        private Button btnShowStaff;
        private Button btnRemoveStaff;
        private Button btnHireStaff;
        private TextBox txtStaffPhone;
        private TextBox txtStaffRole;
        private TextBox txtStaffName;
        private TextBox txtStaffID;
        private Label label15;
        private Label label16;
        private Label label17;
        private Label label18;
        private DataGridView DisplayAttendence;
        private Button btnShowlAllAtt;
        private Button btnRemoveAtt;
        private Button btnAddAtt;
        private TextBox txtAttMemberID;
        private Label label19;
        private Label label20;
        private Label label21;
        private Label label22;
        private TextBox txtAttTimeOut;
        private TextBox txtAttTimeIn;
        private TextBox txttxtAttDate;
        private TextBox txtPaymentMethod;
        private TextBox txtPaymentDate;
        private TextBox txtPaymentAmount;
        private DataGridView DisplayPayments;
        private Button btnDeclinePayment;
        private Button btnShowPayments;
        private Button btnAddPayment;
        private TextBox txtPayMemberId;
        private Label label23;
        private Label label24;
        private Label label25;
        private Label label26;
    }
}
