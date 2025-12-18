namespace FInalProject
{
    partial class AdminCourseSectionManagement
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
            this.components = new System.ComponentModel.Container();
            this.dgvSections = new System.Windows.Forms.DataGridView();
            this.usersBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this._SSS_FINAL_PROJECTDataSet = new FInalProject._SSS_FINAL_PROJECTDataSet();
            this.label12 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.usersTableAdapter = new FInalProject._SSS_FINAL_PROJECTDataSetTableAdapters.UsersTableAdapter();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.txtStartTime = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.label40 = new System.Windows.Forms.Label();
            this.label42 = new System.Windows.Forms.Label();
            this.label43 = new System.Windows.Forms.Label();
            this.label44 = new System.Windows.Forms.Label();
            this.label71 = new System.Windows.Forms.Label();
            this.label69 = new System.Windows.Forms.Label();
            this.label41 = new System.Windows.Forms.Label();
            this.btnDeleteSection = new System.Windows.Forms.Button();
            this.btnEditSection = new System.Windows.Forms.Button();
            this.btnAddSection = new System.Windows.Forms.Button();
            this.btnSearchSection = new System.Windows.Forms.Button();
            this.txtSearchMoodle = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.ReturnToLogin = new System.Windows.Forms.LinkLabel();
            this.label1 = new System.Windows.Forms.Label();
            this.AdminHomeBt = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.cmbCourse = new System.Windows.Forms.ComboBox();
            this.cmbInstructor = new System.Windows.Forms.ComboBox();
            this.cmbYear = new System.Windows.Forms.ComboBox();
            this.cmbTerm = new System.Windows.Forms.ComboBox();
            this.cmbSession = new System.Windows.Forms.ComboBox();
            this.cmbClassroom = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtEndTime = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtOpenSeats = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtSectionID = new System.Windows.Forms.Label();
            this.txtSectionNumber = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtDay = new System.Windows.Forms.TextBox();
            this.txtDrops = new System.Windows.Forms.TextBox();
            this.txtMoodleName = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtMaterialFee = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.txtAdds = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.txtWaitList = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.txtMaterialFeeAmount = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.txtBookFeeAmount = new System.Windows.Forms.TextBox();
            this.label22 = new System.Windows.Forms.Label();
            this.txtBookFee = new System.Windows.Forms.TextBox();
            this.label23 = new System.Windows.Forms.Label();
            this.txtMaxSeats = new System.Windows.Forms.TextBox();
            this.label24 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSections)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.usersBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._SSS_FINAL_PROJECTDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvSections
            // 
            this.dgvSections.AllowUserToAddRows = false;
            this.dgvSections.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSections.Location = new System.Drawing.Point(56, 217);
            this.dgvSections.MultiSelect = false;
            this.dgvSections.Name = "dgvSections";
            this.dgvSections.ReadOnly = true;
            this.dgvSections.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSections.Size = new System.Drawing.Size(943, 150);
            this.dgvSections.TabIndex = 330;
            this.dgvSections.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSections_CellClick);
            // 
            // usersBindingSource
            // 
            this.usersBindingSource.DataMember = "Users";
            this.usersBindingSource.DataSource = this._SSS_FINAL_PROJECTDataSet;
            // 
            // _SSS_FINAL_PROJECTDataSet
            // 
            this._SSS_FINAL_PROJECTDataSet.DataSetName = "_SSS_FINAL_PROJECTDataSet";
            this._SSS_FINAL_PROJECTDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("Century", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label12.Location = new System.Drawing.Point(113, 816);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(21, 23);
            this.label12.TabIndex = 321;
            this.label12.Text = "*";
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Century", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(211, 816);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(482, 23);
            this.textBox1.TabIndex = 320;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.DarkGray;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(131, 817);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(86, 18);
            this.label14.TabIndex = 319;
            this.label14.Text = "Section ID";
            // 
            // usersTableAdapter
            // 
            this.usersTableAdapter.ClearBeforeFill = true;
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.Black;
            this.btnRefresh.Font = new System.Drawing.Font("Corbel", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(364, 390);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(363, 32);
            this.btnRefresh.TabIndex = 331;
            this.btnRefresh.Text = "REFRESH ALL COURSE SECTIONS";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // txtStartTime
            // 
            this.txtStartTime.Font = new System.Drawing.Font("Century", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStartTime.Location = new System.Drawing.Point(462, 624);
            this.txtStartTime.Name = "txtStartTime";
            this.txtStartTime.Size = new System.Drawing.Size(241, 23);
            this.txtStartTime.TabIndex = 314;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.BackColor = System.Drawing.Color.DarkGray;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(361, 625);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(86, 18);
            this.label18.TabIndex = 311;
            this.label18.Text = "Start Time";
            // 
            // label40
            // 
            this.label40.AutoSize = true;
            this.label40.BackColor = System.Drawing.Color.DarkGray;
            this.label40.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label40.Location = new System.Drawing.Point(33, 583);
            this.label40.Name = "label40";
            this.label40.Size = new System.Drawing.Size(120, 18);
            this.label40.TabIndex = 310;
            this.label40.Text = "Academic Year";
            // 
            // label42
            // 
            this.label42.AutoSize = true;
            this.label42.BackColor = System.Drawing.Color.DarkGray;
            this.label42.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label42.Location = new System.Drawing.Point(358, 494);
            this.label42.Name = "label42";
            this.label42.Size = new System.Drawing.Size(86, 18);
            this.label42.TabIndex = 309;
            this.label42.Text = "Section ID";
            // 
            // label43
            // 
            this.label43.AutoSize = true;
            this.label43.BackColor = System.Drawing.Color.DarkGray;
            this.label43.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label43.Location = new System.Drawing.Point(31, 540);
            this.label43.Name = "label43";
            this.label43.Size = new System.Drawing.Size(80, 18);
            this.label43.TabIndex = 308;
            this.label43.Text = "Instructor";
            // 
            // label44
            // 
            this.label44.AutoSize = true;
            this.label44.BackColor = System.Drawing.Color.DarkGray;
            this.label44.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label44.Location = new System.Drawing.Point(31, 494);
            this.label44.Name = "label44";
            this.label44.Size = new System.Drawing.Size(68, 18);
            this.label44.TabIndex = 307;
            this.label44.Text = "Course ";
            // 
            // label71
            // 
            this.label71.AutoSize = true;
            this.label71.BackColor = System.Drawing.Color.Transparent;
            this.label71.Font = new System.Drawing.Font("Century", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label71.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label71.Location = new System.Drawing.Point(89, 160);
            this.label71.Name = "label71";
            this.label71.Size = new System.Drawing.Size(21, 23);
            this.label71.TabIndex = 306;
            this.label71.Text = "*";
            // 
            // label69
            // 
            this.label69.AutoSize = true;
            this.label69.BackColor = System.Drawing.Color.Transparent;
            this.label69.Font = new System.Drawing.Font("Century", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label69.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label69.Location = new System.Drawing.Point(972, 454);
            this.label69.Name = "label69";
            this.label69.Size = new System.Drawing.Size(95, 18);
            this.label69.TabIndex = 304;
            this.label69.Text = "Required *";
            // 
            // label41
            // 
            this.label41.AutoSize = true;
            this.label41.BackColor = System.Drawing.Color.Transparent;
            this.label41.Font = new System.Drawing.Font("Century", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label41.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label41.Location = new System.Drawing.Point(972, 126);
            this.label41.Name = "label41";
            this.label41.Size = new System.Drawing.Size(95, 18);
            this.label41.TabIndex = 303;
            this.label41.Text = "Required *";
            // 
            // btnDeleteSection
            // 
            this.btnDeleteSection.BackColor = System.Drawing.Color.Red;
            this.btnDeleteSection.Font = new System.Drawing.Font("Corbel", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteSection.ForeColor = System.Drawing.Color.White;
            this.btnDeleteSection.Location = new System.Drawing.Point(486, 778);
            this.btnDeleteSection.Name = "btnDeleteSection";
            this.btnDeleteSection.Size = new System.Drawing.Size(144, 32);
            this.btnDeleteSection.TabIndex = 302;
            this.btnDeleteSection.Text = "DELETE";
            this.btnDeleteSection.UseVisualStyleBackColor = false;
            this.btnDeleteSection.Click += new System.EventHandler(this.btnDeleteSection_Click);
            // 
            // btnEditSection
            // 
            this.btnEditSection.BackColor = System.Drawing.Color.Orange;
            this.btnEditSection.Font = new System.Drawing.Font("Corbel", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditSection.ForeColor = System.Drawing.Color.White;
            this.btnEditSection.Location = new System.Drawing.Point(580, 446);
            this.btnEditSection.Name = "btnEditSection";
            this.btnEditSection.Size = new System.Drawing.Size(144, 32);
            this.btnEditSection.TabIndex = 301;
            this.btnEditSection.Text = "EDIT";
            this.btnEditSection.UseVisualStyleBackColor = false;
            this.btnEditSection.Click += new System.EventHandler(this.btnEditSection_Click);
            // 
            // btnAddSection
            // 
            this.btnAddSection.BackColor = System.Drawing.Color.ForestGreen;
            this.btnAddSection.Font = new System.Drawing.Font("Corbel", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddSection.ForeColor = System.Drawing.Color.White;
            this.btnAddSection.Location = new System.Drawing.Point(396, 446);
            this.btnAddSection.Name = "btnAddSection";
            this.btnAddSection.Size = new System.Drawing.Size(144, 32);
            this.btnAddSection.TabIndex = 300;
            this.btnAddSection.Text = "ADD";
            this.btnAddSection.UseVisualStyleBackColor = false;
            this.btnAddSection.Click += new System.EventHandler(this.btnAddSection_Click_1);
            // 
            // btnSearchSection
            // 
            this.btnSearchSection.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnSearchSection.Font = new System.Drawing.Font("Corbel", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchSection.ForeColor = System.Drawing.Color.White;
            this.btnSearchSection.Location = new System.Drawing.Point(486, 118);
            this.btnSearchSection.Name = "btnSearchSection";
            this.btnSearchSection.Size = new System.Drawing.Size(144, 32);
            this.btnSearchSection.TabIndex = 299;
            this.btnSearchSection.Text = "SEARCH";
            this.btnSearchSection.UseVisualStyleBackColor = false;
            this.btnSearchSection.Click += new System.EventHandler(this.btnSearchSection_Click);
            // 
            // txtSearchMoodle
            // 
            this.txtSearchMoodle.Font = new System.Drawing.Font("Century", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchMoodle.Location = new System.Drawing.Point(238, 160);
            this.txtSearchMoodle.Name = "txtSearchMoodle";
            this.txtSearchMoodle.Size = new System.Drawing.Size(805, 23);
            this.txtSearchMoodle.TabIndex = 298;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.DarkGray;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(107, 161);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(125, 18);
            this.label4.TabIndex = 297;
            this.label4.Text = "Course Section";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(30, 122);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(345, 24);
            this.label5.TabIndex = 296;
            this.label5.Text = "Selected Course Section for Details ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(30, 778);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(324, 24);
            this.label3.TabIndex = 295;
            this.label3.Text = "Delete a Selected Course Section";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(30, 450);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(268, 24);
            this.label2.TabIndex = 294;
            this.label2.Text = "Add/Edit an Course Section";
            // 
            // ReturnToLogin
            // 
            this.ReturnToLogin.AutoSize = true;
            this.ReturnToLogin.BackColor = System.Drawing.Color.White;
            this.ReturnToLogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ReturnToLogin.Location = new System.Drawing.Point(16, 870);
            this.ReturnToLogin.Name = "ReturnToLogin";
            this.ReturnToLogin.Size = new System.Drawing.Size(119, 20);
            this.ReturnToLogin.TabIndex = 293;
            this.ReturnToLogin.TabStop = true;
            this.ReturnToLogin.Text = "Return to Login";
            this.ReturnToLogin.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.ReturnToLogin_LinkClicked);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Calisto MT", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(271, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(558, 28);
            this.label1.TabIndex = 292;
            this.label1.Text = "Administration Course Section Management Page";
            // 
            // AdminHomeBt
            // 
            this.AdminHomeBt.Font = new System.Drawing.Font("Courier New", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminHomeBt.ForeColor = System.Drawing.Color.Blue;
            this.AdminHomeBt.Location = new System.Drawing.Point(110, 27);
            this.AdminHomeBt.Name = "AdminHomeBt";
            this.AdminHomeBt.Size = new System.Drawing.Size(104, 38);
            this.AdminHomeBt.TabIndex = 288;
            this.AdminHomeBt.Text = "Home";
            this.AdminHomeBt.UseVisualStyleBackColor = true;
            this.AdminHomeBt.Click += new System.EventHandler(this.AdminHomeBt_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.DarkGray;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(35, 720);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(91, 18);
            this.label6.TabIndex = 337;
            this.label6.Text = "Classroom";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.DarkGray;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(33, 677);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(147, 18);
            this.label13.TabIndex = 336;
            this.label13.Text = "Academic Session";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.BackColor = System.Drawing.Color.DarkGray;
            this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(33, 631);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(125, 18);
            this.label19.TabIndex = 335;
            this.label19.Text = "Academic Term";
            // 
            // cmbCourse
            // 
            this.cmbCourse.FormattingEnabled = true;
            this.cmbCourse.Location = new System.Drawing.Point(133, 491);
            this.cmbCourse.Name = "cmbCourse";
            this.cmbCourse.Size = new System.Drawing.Size(121, 21);
            this.cmbCourse.TabIndex = 338;
            // 
            // cmbInstructor
            // 
            this.cmbInstructor.FormattingEnabled = true;
            this.cmbInstructor.Location = new System.Drawing.Point(149, 537);
            this.cmbInstructor.Name = "cmbInstructor";
            this.cmbInstructor.Size = new System.Drawing.Size(121, 21);
            this.cmbInstructor.TabIndex = 339;
            // 
            // cmbYear
            // 
            this.cmbYear.FormattingEnabled = true;
            this.cmbYear.Location = new System.Drawing.Point(193, 580);
            this.cmbYear.Name = "cmbYear";
            this.cmbYear.Size = new System.Drawing.Size(121, 21);
            this.cmbYear.TabIndex = 340;
            // 
            // cmbTerm
            // 
            this.cmbTerm.FormattingEnabled = true;
            this.cmbTerm.Location = new System.Drawing.Point(193, 628);
            this.cmbTerm.Name = "cmbTerm";
            this.cmbTerm.Size = new System.Drawing.Size(121, 21);
            this.cmbTerm.TabIndex = 341;
            // 
            // cmbSession
            // 
            this.cmbSession.FormattingEnabled = true;
            this.cmbSession.Location = new System.Drawing.Point(210, 677);
            this.cmbSession.Name = "cmbSession";
            this.cmbSession.Size = new System.Drawing.Size(121, 21);
            this.cmbSession.TabIndex = 342;
            // 
            // cmbClassroom
            // 
            this.cmbClassroom.FormattingEnabled = true;
            this.cmbClassroom.Location = new System.Drawing.Point(164, 721);
            this.cmbClassroom.Name = "cmbClassroom";
            this.cmbClassroom.Size = new System.Drawing.Size(121, 21);
            this.cmbClassroom.TabIndex = 343;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.DarkGray;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(358, 579);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(37, 18);
            this.label9.TabIndex = 344;
            this.label9.Text = "Day";
            // 
            // txtEndTime
            // 
            this.txtEndTime.Font = new System.Drawing.Font("Century", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEndTime.Location = new System.Drawing.Point(462, 669);
            this.txtEndTime.Name = "txtEndTime";
            this.txtEndTime.Size = new System.Drawing.Size(241, 23);
            this.txtEndTime.TabIndex = 347;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.DarkGray;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(361, 670);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(79, 18);
            this.label10.TabIndex = 346;
            this.label10.Text = "End Time";
            // 
            // txtOpenSeats
            // 
            this.txtOpenSeats.Font = new System.Drawing.Font("Century", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOpenSeats.Location = new System.Drawing.Point(462, 707);
            this.txtOpenSeats.Name = "txtOpenSeats";
            this.txtOpenSeats.Size = new System.Drawing.Size(241, 23);
            this.txtOpenSeats.TabIndex = 349;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.DarkGray;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(358, 708);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(96, 18);
            this.label7.TabIndex = 348;
            this.label7.Text = "Open Seats";
            // 
            // txtSectionID
            // 
            this.txtSectionID.AutoSize = true;
            this.txtSectionID.BackColor = System.Drawing.Color.White;
            this.txtSectionID.Font = new System.Drawing.Font("Century", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSectionID.Location = new System.Drawing.Point(459, 494);
            this.txtSectionID.Name = "txtSectionID";
            this.txtSectionID.Size = new System.Drawing.Size(60, 18);
            this.txtSectionID.TabIndex = 350;
            this.txtSectionID.Text = "Empty";
            // 
            // txtSectionNumber
            // 
            this.txtSectionNumber.Font = new System.Drawing.Font("Century", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSectionNumber.Location = new System.Drawing.Point(493, 535);
            this.txtSectionNumber.Name = "txtSectionNumber";
            this.txtSectionNumber.Size = new System.Drawing.Size(210, 23);
            this.txtSectionNumber.TabIndex = 352;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.DarkGray;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(358, 536);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(129, 18);
            this.label8.TabIndex = 351;
            this.label8.Text = "Section Number";
            // 
            // txtDay
            // 
            this.txtDay.Font = new System.Drawing.Font("Century", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDay.Location = new System.Drawing.Point(410, 578);
            this.txtDay.Name = "txtDay";
            this.txtDay.Size = new System.Drawing.Size(230, 23);
            this.txtDay.TabIndex = 353;
            // 
            // txtDrops
            // 
            this.txtDrops.Font = new System.Drawing.Font("Century", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDrops.Location = new System.Drawing.Point(786, 531);
            this.txtDrops.Name = "txtDrops";
            this.txtDrops.Size = new System.Drawing.Size(241, 23);
            this.txtDrops.TabIndex = 363;
            // 
            // txtMoodleName
            // 
            this.txtMoodleName.Font = new System.Drawing.Font("Century", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMoodleName.Location = new System.Drawing.Point(676, 493);
            this.txtMoodleName.Name = "txtMoodleName";
            this.txtMoodleName.Size = new System.Drawing.Size(341, 23);
            this.txtMoodleName.TabIndex = 362;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.DarkGray;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(719, 629);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(45, 18);
            this.label11.TabIndex = 361;
            this.label11.Text = "Adds";
            // 
            // txtMaterialFee
            // 
            this.txtMaterialFee.Font = new System.Drawing.Font("Century", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaterialFee.Location = new System.Drawing.Point(828, 672);
            this.txtMaterialFee.Name = "txtMaterialFee";
            this.txtMaterialFee.Size = new System.Drawing.Size(233, 23);
            this.txtMaterialFee.TabIndex = 360;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.BackColor = System.Drawing.Color.DarkGray;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(716, 674);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(106, 18);
            this.label15.TabIndex = 359;
            this.label15.Text = "Material Fee ";
            // 
            // txtAdds
            // 
            this.txtAdds.Font = new System.Drawing.Font("Century", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAdds.Location = new System.Drawing.Point(776, 628);
            this.txtAdds.Name = "txtAdds";
            this.txtAdds.Size = new System.Drawing.Size(241, 23);
            this.txtAdds.TabIndex = 358;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.BackColor = System.Drawing.Color.DarkGray;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(547, 494);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(113, 18);
            this.label16.TabIndex = 357;
            this.label16.Text = "Moodle Name";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.BackColor = System.Drawing.Color.DarkGray;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(716, 534);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(54, 18);
            this.label17.TabIndex = 356;
            this.label17.Text = "Drops";
            // 
            // txtWaitList
            // 
            this.txtWaitList.Font = new System.Drawing.Font("Century", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtWaitList.Location = new System.Drawing.Point(820, 579);
            this.txtWaitList.Name = "txtWaitList";
            this.txtWaitList.Size = new System.Drawing.Size(241, 23);
            this.txtWaitList.TabIndex = 355;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.BackColor = System.Drawing.Color.DarkGray;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(719, 580);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(74, 18);
            this.label20.TabIndex = 354;
            this.label20.Text = "Wait List";
            // 
            // txtMaterialFeeAmount
            // 
            this.txtMaterialFeeAmount.Font = new System.Drawing.Font("Century", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaterialFeeAmount.Location = new System.Drawing.Point(896, 707);
            this.txtMaterialFeeAmount.Name = "txtMaterialFeeAmount";
            this.txtMaterialFeeAmount.Size = new System.Drawing.Size(161, 23);
            this.txtMaterialFeeAmount.TabIndex = 365;
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.BackColor = System.Drawing.Color.DarkGray;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(716, 712);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(163, 18);
            this.label21.TabIndex = 364;
            this.label21.Text = "Material Fee Amount";
            // 
            // txtBookFeeAmount
            // 
            this.txtBookFeeAmount.Font = new System.Drawing.Font("Century", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBookFeeAmount.Location = new System.Drawing.Point(882, 792);
            this.txtBookFeeAmount.Name = "txtBookFeeAmount";
            this.txtBookFeeAmount.Size = new System.Drawing.Size(161, 23);
            this.txtBookFeeAmount.TabIndex = 369;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.BackColor = System.Drawing.Color.DarkGray;
            this.label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.Location = new System.Drawing.Point(717, 793);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(143, 18);
            this.label22.TabIndex = 368;
            this.label22.Text = "Book Fee Amount";
            // 
            // txtBookFee
            // 
            this.txtBookFee.Font = new System.Drawing.Font("Century", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBookFee.Location = new System.Drawing.Point(829, 752);
            this.txtBookFee.Name = "txtBookFee";
            this.txtBookFee.Size = new System.Drawing.Size(233, 23);
            this.txtBookFee.TabIndex = 367;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.BackColor = System.Drawing.Color.DarkGray;
            this.label23.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label23.Location = new System.Drawing.Point(717, 754);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(86, 18);
            this.label23.TabIndex = 366;
            this.label23.Text = "Book Fee ";
            // 
            // txtMaxSeats
            // 
            this.txtMaxSeats.Font = new System.Drawing.Font("Century", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaxSeats.Location = new System.Drawing.Point(462, 742);
            this.txtMaxSeats.Name = "txtMaxSeats";
            this.txtMaxSeats.Size = new System.Drawing.Size(241, 23);
            this.txtMaxSeats.TabIndex = 371;
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.BackColor = System.Drawing.Color.DarkGray;
            this.label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label24.Location = new System.Drawing.Point(358, 743);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(96, 18);
            this.label24.TabIndex = 370;
            this.label24.Text = "Open Seats";
            // 
            // AdminCourseSectionManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1069, 897);
            this.Controls.Add(this.txtMaxSeats);
            this.Controls.Add(this.label24);
            this.Controls.Add(this.txtBookFeeAmount);
            this.Controls.Add(this.label22);
            this.Controls.Add(this.txtBookFee);
            this.Controls.Add(this.label23);
            this.Controls.Add(this.txtMaterialFeeAmount);
            this.Controls.Add(this.label21);
            this.Controls.Add(this.txtDrops);
            this.Controls.Add(this.txtMoodleName);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.txtMaterialFee);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.txtAdds);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.txtWaitList);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.txtDay);
            this.Controls.Add(this.txtSectionNumber);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtSectionID);
            this.Controls.Add(this.txtOpenSeats);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtEndTime);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.cmbClassroom);
            this.Controls.Add(this.cmbSession);
            this.Controls.Add(this.cmbTerm);
            this.Controls.Add(this.cmbYear);
            this.Controls.Add(this.cmbInstructor);
            this.Controls.Add(this.cmbCourse);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.dgvSections);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.txtStartTime);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.label40);
            this.Controls.Add(this.label42);
            this.Controls.Add(this.label43);
            this.Controls.Add(this.label44);
            this.Controls.Add(this.label71);
            this.Controls.Add(this.label69);
            this.Controls.Add(this.label41);
            this.Controls.Add(this.btnDeleteSection);
            this.Controls.Add(this.btnEditSection);
            this.Controls.Add(this.btnAddSection);
            this.Controls.Add(this.btnSearchSection);
            this.Controls.Add(this.txtSearchMoodle);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.ReturnToLogin);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.AdminHomeBt);
            this.Name = "AdminCourseSectionManagement";
            this.Text = "AdminCourseSectionManagement";
            this.Load += new System.EventHandler(this.AdminCourseSectionManagement_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSections)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.usersBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._SSS_FINAL_PROJECTDataSet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView dgvSections;
        private System.Windows.Forms.BindingSource usersBindingSource;
        private _SSS_FINAL_PROJECTDataSet _SSS_FINAL_PROJECTDataSet;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label14;
        private _SSS_FINAL_PROJECTDataSetTableAdapters.UsersTableAdapter usersTableAdapter;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.TextBox txtStartTime;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label40;
        private System.Windows.Forms.Label label42;
        private System.Windows.Forms.Label label43;
        private System.Windows.Forms.Label label44;
        private System.Windows.Forms.Label label71;
        private System.Windows.Forms.Label label69;
        private System.Windows.Forms.Label label41;
        private System.Windows.Forms.Button btnDeleteSection;
        private System.Windows.Forms.Button btnEditSection;
        private System.Windows.Forms.Button btnAddSection;
        private System.Windows.Forms.Button btnSearchSection;
        private System.Windows.Forms.TextBox txtSearchMoodle;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.LinkLabel ReturnToLogin;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button AdminHomeBt;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.ComboBox cmbCourse;
        private System.Windows.Forms.ComboBox cmbInstructor;
        private System.Windows.Forms.ComboBox cmbYear;
        private System.Windows.Forms.ComboBox cmbTerm;
        private System.Windows.Forms.ComboBox cmbSession;
        private System.Windows.Forms.ComboBox cmbClassroom;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtEndTime;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtOpenSeats;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label txtSectionID;
        private System.Windows.Forms.TextBox txtSectionNumber;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtDay;
        private System.Windows.Forms.TextBox txtDrops;
        private System.Windows.Forms.TextBox txtMoodleName;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtMaterialFee;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtAdds;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txtWaitList;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox txtMaterialFeeAmount;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox txtBookFeeAmount;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.TextBox txtBookFee;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.TextBox txtMaxSeats;
        private System.Windows.Forms.Label label24;
    }
}