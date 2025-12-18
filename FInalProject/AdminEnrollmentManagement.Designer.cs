namespace FInalProject
{
    partial class AdminEnrollmentManagement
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
            this.usersBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this._SSS_FINAL_PROJECTDataSet = new FInalProject._SSS_FINAL_PROJECTDataSet();
            this.label44 = new System.Windows.Forms.Label();
            this.label71 = new System.Windows.Forms.Label();
            this.usersTableAdapter = new FInalProject._SSS_FINAL_PROJECTDataSetTableAdapters.UsersTableAdapter();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.AdminHomeBt = new System.Windows.Forms.Button();
            this.ReturnToLogin = new System.Windows.Forms.LinkLabel();
            this.label69 = new System.Windows.Forms.Label();
            this.btnSearchEnrollment = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.MaintenanceFeelb = new System.Windows.Forms.Label();
            this.MaintenanceFeeAmountlb = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtSearchEnrollment = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnAddEnrollment = new System.Windows.Forms.Button();
            this.btnEditEnrollment = new System.Windows.Forms.Button();
            this.btnDeleteProgram = new System.Windows.Forms.Button();
            this.btnRefreshEnrollment = new System.Windows.Forms.Button();
            this.dgvEnrollments = new System.Windows.Forms.DataGridView();
            this.label14 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.txtEnrollmentID = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cboStudents = new System.Windows.Forms.ComboBox();
            this.cboSections = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.usersBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._SSS_FINAL_PROJECTDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEnrollments)).BeginInit();
            this.SuspendLayout();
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
            // label44
            // 
            this.label44.AutoSize = true;
            this.label44.BackColor = System.Drawing.Color.DarkGray;
            this.label44.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label44.Location = new System.Drawing.Point(54, 545);
            this.label44.Name = "label44";
            this.label44.Size = new System.Drawing.Size(70, 18);
            this.label44.TabIndex = 384;
            this.label44.Text = "Student ";
            // 
            // label71
            // 
            this.label71.AutoSize = true;
            this.label71.BackColor = System.Drawing.Color.Transparent;
            this.label71.Font = new System.Drawing.Font("Century", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label71.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label71.Location = new System.Drawing.Point(-32, 39);
            this.label71.Name = "label71";
            this.label71.Size = new System.Drawing.Size(21, 23);
            this.label71.TabIndex = 383;
            this.label71.Text = "*";
            // 
            // usersTableAdapter
            // 
            this.usersTableAdapter.ClearBeforeFill = true;
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.BackColor = System.Drawing.Color.White;
            this.linkLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel1.Location = new System.Drawing.Point(-118, 740);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(119, 20);
            this.linkLabel1.TabIndex = 370;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Return to Login";
            // 
            // AdminHomeBt
            // 
            this.AdminHomeBt.Font = new System.Drawing.Font("Courier New", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminHomeBt.ForeColor = System.Drawing.Color.Blue;
            this.AdminHomeBt.Location = new System.Drawing.Point(68, 29);
            this.AdminHomeBt.Name = "AdminHomeBt";
            this.AdminHomeBt.Size = new System.Drawing.Size(104, 38);
            this.AdminHomeBt.TabIndex = 21;
            this.AdminHomeBt.Text = "Home";
            this.AdminHomeBt.UseVisualStyleBackColor = true;
            this.AdminHomeBt.Click += new System.EventHandler(this.AdminHomeBt_Click);
            // 
            // ReturnToLogin
            // 
            this.ReturnToLogin.AutoSize = true;
            this.ReturnToLogin.BackColor = System.Drawing.Color.White;
            this.ReturnToLogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ReturnToLogin.Location = new System.Drawing.Point(12, 811);
            this.ReturnToLogin.Name = "ReturnToLogin";
            this.ReturnToLogin.Size = new System.Drawing.Size(119, 20);
            this.ReturnToLogin.TabIndex = 26;
            this.ReturnToLogin.TabStop = true;
            this.ReturnToLogin.Text = "Return to Login";
            this.ReturnToLogin.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.ReturnToLogin_LinkClicked);
            // 
            // label69
            // 
            this.label69.AutoSize = true;
            this.label69.BackColor = System.Drawing.Color.Transparent;
            this.label69.Font = new System.Drawing.Font("Century", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label69.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label69.Location = new System.Drawing.Point(968, 441);
            this.label69.Name = "label69";
            this.label69.Size = new System.Drawing.Size(95, 18);
            this.label69.TabIndex = 373;
            this.label69.Text = "Required *";
            // 
            // btnSearchEnrollment
            // 
            this.btnSearchEnrollment.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnSearchEnrollment.Font = new System.Drawing.Font("Corbel", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchEnrollment.ForeColor = System.Drawing.Color.White;
            this.btnSearchEnrollment.Location = new System.Drawing.Point(509, 79);
            this.btnSearchEnrollment.Name = "btnSearchEnrollment";
            this.btnSearchEnrollment.Size = new System.Drawing.Size(144, 32);
            this.btnSearchEnrollment.TabIndex = 379;
            this.btnSearchEnrollment.Text = "SEARCH";
            this.btnSearchEnrollment.UseVisualStyleBackColor = false;
            this.btnSearchEnrollment.Click += new System.EventHandler(this.btnSearchEnrollment_Click_1);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Calisto MT", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(321, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(464, 28);
            this.label1.TabIndex = 369;
            this.label1.Text = "Administration Enrollment Management ";
            // 
            // MaintenanceFeelb
            // 
            this.MaintenanceFeelb.AutoSize = true;
            this.MaintenanceFeelb.BackColor = System.Drawing.Color.White;
            this.MaintenanceFeelb.Font = new System.Drawing.Font("Century", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MaintenanceFeelb.Location = new System.Drawing.Point(864, 258);
            this.MaintenanceFeelb.Name = "MaintenanceFeelb";
            this.MaintenanceFeelb.Size = new System.Drawing.Size(60, 18);
            this.MaintenanceFeelb.TabIndex = 371;
            this.MaintenanceFeelb.Text = "Empty";
            // 
            // MaintenanceFeeAmountlb
            // 
            this.MaintenanceFeeAmountlb.AutoSize = true;
            this.MaintenanceFeeAmountlb.BackColor = System.Drawing.Color.White;
            this.MaintenanceFeeAmountlb.Font = new System.Drawing.Font("Century", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MaintenanceFeeAmountlb.Location = new System.Drawing.Point(926, 291);
            this.MaintenanceFeeAmountlb.Name = "MaintenanceFeeAmountlb";
            this.MaintenanceFeeAmountlb.Size = new System.Drawing.Size(60, 18);
            this.MaintenanceFeeAmountlb.TabIndex = 372;
            this.MaintenanceFeeAmountlb.Text = "Empty";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.ForeColor = System.Drawing.Color.Black;
            this.label19.Location = new System.Drawing.Point(54, 412);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(214, 24);
            this.label19.TabIndex = 374;
            this.label19.Text = "Add/Edit a Enrollment";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(54, 740);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(282, 24);
            this.label13.TabIndex = 375;
            this.label13.Text = "Delete a Selected Enrollment";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(54, 84);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(303, 24);
            this.label6.TabIndex = 376;
            this.label6.Text = "Selected Enrollment for Details ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.DarkGray;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(76, 127);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(112, 18);
            this.label5.TabIndex = 377;
            this.label5.Text = "Course Name";
            // 
            // txtSearchEnrollment
            // 
            this.txtSearchEnrollment.Font = new System.Drawing.Font("Century", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchEnrollment.Location = new System.Drawing.Point(231, 126);
            this.txtSearchEnrollment.Name = "txtSearchEnrollment";
            this.txtSearchEnrollment.Size = new System.Drawing.Size(805, 23);
            this.txtSearchEnrollment.TabIndex = 378;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Century", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label3.Location = new System.Drawing.Point(968, 739);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 18);
            this.label3.TabIndex = 394;
            this.label3.Text = "Required *";
            // 
            // btnAddEnrollment
            // 
            this.btnAddEnrollment.BackColor = System.Drawing.Color.ForestGreen;
            this.btnAddEnrollment.Font = new System.Drawing.Font("Corbel", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddEnrollment.ForeColor = System.Drawing.Color.White;
            this.btnAddEnrollment.Location = new System.Drawing.Point(419, 407);
            this.btnAddEnrollment.Name = "btnAddEnrollment";
            this.btnAddEnrollment.Size = new System.Drawing.Size(144, 32);
            this.btnAddEnrollment.TabIndex = 380;
            this.btnAddEnrollment.Text = "ADD";
            this.btnAddEnrollment.UseVisualStyleBackColor = false;
            this.btnAddEnrollment.Click += new System.EventHandler(this.btnAddEnrollment_Click_1);
            // 
            // btnEditEnrollment
            // 
            this.btnEditEnrollment.BackColor = System.Drawing.Color.Orange;
            this.btnEditEnrollment.Font = new System.Drawing.Font("Corbel", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditEnrollment.ForeColor = System.Drawing.Color.White;
            this.btnEditEnrollment.Location = new System.Drawing.Point(603, 407);
            this.btnEditEnrollment.Name = "btnEditEnrollment";
            this.btnEditEnrollment.Size = new System.Drawing.Size(144, 32);
            this.btnEditEnrollment.TabIndex = 381;
            this.btnEditEnrollment.Text = "EDIT";
            this.btnEditEnrollment.UseVisualStyleBackColor = false;
            this.btnEditEnrollment.Click += new System.EventHandler(this.btnEditEnrollment_Click);
            // 
            // btnDeleteProgram
            // 
            this.btnDeleteProgram.BackColor = System.Drawing.Color.Red;
            this.btnDeleteProgram.Font = new System.Drawing.Font("Corbel", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteProgram.ForeColor = System.Drawing.Color.White;
            this.btnDeleteProgram.Location = new System.Drawing.Point(509, 739);
            this.btnDeleteProgram.Name = "btnDeleteProgram";
            this.btnDeleteProgram.Size = new System.Drawing.Size(144, 32);
            this.btnDeleteProgram.TabIndex = 382;
            this.btnDeleteProgram.Text = "DELETE";
            this.btnDeleteProgram.UseVisualStyleBackColor = false;
            this.btnDeleteProgram.Click += new System.EventHandler(this.btnDeleteProgram_Click);
            // 
            // btnRefreshEnrollment
            // 
            this.btnRefreshEnrollment.BackColor = System.Drawing.Color.Black;
            this.btnRefreshEnrollment.Font = new System.Drawing.Font("Corbel", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshEnrollment.ForeColor = System.Drawing.Color.White;
            this.btnRefreshEnrollment.Location = new System.Drawing.Point(499, 352);
            this.btnRefreshEnrollment.Name = "btnRefreshEnrollment";
            this.btnRefreshEnrollment.Size = new System.Drawing.Size(168, 32);
            this.btnRefreshEnrollment.TabIndex = 392;
            this.btnRefreshEnrollment.Text = "REFRESH";
            this.btnRefreshEnrollment.UseVisualStyleBackColor = false;
            this.btnRefreshEnrollment.Click += new System.EventHandler(this.btnRefreshEnrollment_Click);
            // 
            // dgvEnrollments
            // 
            this.dgvEnrollments.AllowUserToAddRows = false;
            this.dgvEnrollments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEnrollments.Location = new System.Drawing.Point(79, 178);
            this.dgvEnrollments.MultiSelect = false;
            this.dgvEnrollments.Name = "dgvEnrollments";
            this.dgvEnrollments.ReadOnly = true;
            this.dgvEnrollments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEnrollments.Size = new System.Drawing.Size(943, 150);
            this.dgvEnrollments.TabIndex = 391;
            this.dgvEnrollments.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvEnrollments_CellClick);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.DarkGray;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(154, 778);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(94, 18);
            this.label14.TabIndex = 386;
            this.label14.Text = "Program ID";
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Century", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(258, 778);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(805, 23);
            this.textBox1.TabIndex = 387;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.BackColor = System.Drawing.Color.DarkGray;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(553, 550);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(110, 18);
            this.label15.TabIndex = 389;
            this.label15.Text = "Enrollment ID";
            // 
            // txtEnrollmentID
            // 
            this.txtEnrollmentID.AutoSize = true;
            this.txtEnrollmentID.BackColor = System.Drawing.Color.White;
            this.txtEnrollmentID.Font = new System.Drawing.Font("Century", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEnrollmentID.Location = new System.Drawing.Point(687, 550);
            this.txtEnrollmentID.Name = "txtEnrollmentID";
            this.txtEnrollmentID.Size = new System.Drawing.Size(60, 18);
            this.txtEnrollmentID.TabIndex = 390;
            this.txtEnrollmentID.Text = "Empty";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Century", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label2.Location = new System.Drawing.Point(968, 83);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 18);
            this.label2.TabIndex = 393;
            this.label2.Text = "Required *";
            // 
            // cboStudents
            // 
            this.cboStudents.FormattingEnabled = true;
            this.cboStudents.Location = new System.Drawing.Point(147, 545);
            this.cboStudents.Name = "cboStudents";
            this.cboStudents.Size = new System.Drawing.Size(121, 21);
            this.cboStudents.TabIndex = 395;
            this.cboStudents.SelectedIndexChanged += new System.EventHandler(this.cboStudent_SelectedIndexChanged);
            // 
            // cboSections
            // 
            this.cboSections.FormattingEnabled = true;
            this.cboSections.Location = new System.Drawing.Point(185, 596);
            this.cboSections.Name = "cboSections";
            this.cboSections.Size = new System.Drawing.Size(121, 21);
            this.cboSections.TabIndex = 397;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.DarkGray;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(54, 596);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(125, 18);
            this.label4.TabIndex = 396;
            this.label4.Text = "Course Section";
            // 
            // AdminEnrollmentManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.ClientSize = new System.Drawing.Size(1119, 840);
            this.Controls.Add(this.cboSections);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cboStudents);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtEnrollmentID);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.dgvEnrollments);
            this.Controls.Add(this.btnRefreshEnrollment);
            this.Controls.Add(this.label44);
            this.Controls.Add(this.label71);
            this.Controls.Add(this.btnDeleteProgram);
            this.Controls.Add(this.btnEditEnrollment);
            this.Controls.Add(this.btnAddEnrollment);
            this.Controls.Add(this.btnSearchEnrollment);
            this.Controls.Add(this.txtSearchEnrollment);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.linkLabel1);
            this.Controls.Add(this.MaintenanceFeeAmountlb);
            this.Controls.Add(this.MaintenanceFeelb);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label69);
            this.Controls.Add(this.ReturnToLogin);
            this.Controls.Add(this.AdminHomeBt);
            this.Name = "AdminEnrollmentManagement";
            this.Text = "AdminEnrollmentManagement";
            this.Load += new System.EventHandler(this.AdminEnrollmentManagement_Load);
            ((System.ComponentModel.ISupportInitialize)(this.usersBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._SSS_FINAL_PROJECTDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEnrollments)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.BindingSource usersBindingSource;
        private _SSS_FINAL_PROJECTDataSet _SSS_FINAL_PROJECTDataSet;
        private System.Windows.Forms.Label label44;
        private System.Windows.Forms.Label label71;
        private _SSS_FINAL_PROJECTDataSetTableAdapters.UsersTableAdapter usersTableAdapter;
        private System.Windows.Forms.LinkLabel linkLabel1;
        private System.Windows.Forms.Button AdminHomeBt;
        private System.Windows.Forms.LinkLabel ReturnToLogin;
        private System.Windows.Forms.Label label69;
        private System.Windows.Forms.Button btnSearchEnrollment;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label MaintenanceFeelb;
        private System.Windows.Forms.Label MaintenanceFeeAmountlb;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtSearchEnrollment;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnAddEnrollment;
        private System.Windows.Forms.Button btnEditEnrollment;
        private System.Windows.Forms.Button btnDeleteProgram;
        private System.Windows.Forms.Button btnRefreshEnrollment;
        private System.Windows.Forms.DataGridView dgvEnrollments;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label txtEnrollmentID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cboStudents;
        private System.Windows.Forms.ComboBox cboSections;
        private System.Windows.Forms.Label label4;
    }
}