namespace FInalProject
{
    partial class AdminPrerequisitesManagement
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
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnRefreshPrereq = new System.Windows.Forms.Button();
            this.usersTableAdapter = new FInalProject._SSS_FINAL_PROJECTDataSetTableAdapters.UsersTableAdapter();
            this.dgvPrerequisites = new System.Windows.Forms.DataGridView();
            this.label12 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label71 = new System.Windows.Forms.Label();
            this.btnDeletePrereq = new System.Windows.Forms.Button();
            this.btnEditPrereq = new System.Windows.Forms.Button();
            this.btnAddPrereq = new System.Windows.Forms.Button();
            this.btnSearchPrereq = new System.Windows.Forms.Button();
            this.txtSearchPrereq = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.ReturnToLogin = new System.Windows.Forms.LinkLabel();
            this.label69 = new System.Windows.Forms.Label();
            this.MaintenanceFeeAmountlb = new System.Windows.Forms.Label();
            this.MaintenanceFeelb = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.AdminHomeBt = new System.Windows.Forms.Button();
            this._SSS_FINAL_PROJECTDataSet = new FInalProject._SSS_FINAL_PROJECTDataSet();
            this.usersBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.cboRequiredCourse = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cboCourse = new System.Windows.Forms.ComboBox();
            this.label15 = new System.Windows.Forms.Label();
            this.label44 = new System.Windows.Forms.Label();
            this.txtPrerequisiteID = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrerequisites)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._SSS_FINAL_PROJECTDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.usersBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Century", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label3.Location = new System.Drawing.Point(957, 758);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 18);
            this.label3.TabIndex = 364;
            this.label3.Text = "Required *";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Century", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label2.Location = new System.Drawing.Point(957, 102);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 18);
            this.label2.TabIndex = 363;
            this.label2.Text = "Required *";
            // 
            // btnRefreshPrereq
            // 
            this.btnRefreshPrereq.BackColor = System.Drawing.Color.Black;
            this.btnRefreshPrereq.Font = new System.Drawing.Font("Corbel", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshPrereq.ForeColor = System.Drawing.Color.White;
            this.btnRefreshPrereq.Location = new System.Drawing.Point(488, 371);
            this.btnRefreshPrereq.Name = "btnRefreshPrereq";
            this.btnRefreshPrereq.Size = new System.Drawing.Size(168, 32);
            this.btnRefreshPrereq.TabIndex = 362;
            this.btnRefreshPrereq.Text = "REFRESH";
            this.btnRefreshPrereq.UseVisualStyleBackColor = false;
            this.btnRefreshPrereq.Click += new System.EventHandler(this.btnRefreshPrereq_Click_1);
            // 
            // usersTableAdapter
            // 
            this.usersTableAdapter.ClearBeforeFill = true;
            // 
            // dgvPrerequisites
            // 
            this.dgvPrerequisites.AllowUserToAddRows = false;
            this.dgvPrerequisites.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPrerequisites.Location = new System.Drawing.Point(68, 197);
            this.dgvPrerequisites.MultiSelect = false;
            this.dgvPrerequisites.Name = "dgvPrerequisites";
            this.dgvPrerequisites.ReadOnly = true;
            this.dgvPrerequisites.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPrerequisites.Size = new System.Drawing.Size(943, 150);
            this.dgvPrerequisites.TabIndex = 361;
            this.dgvPrerequisites.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPrerequisites_CellClick);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("Century", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label12.Location = new System.Drawing.Point(125, 796);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(21, 23);
            this.label12.TabIndex = 358;
            this.label12.Text = "*";
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Century", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(233, 796);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(805, 23);
            this.textBox1.TabIndex = 357;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.DarkGray;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(143, 797);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(84, 18);
            this.label14.TabIndex = 356;
            this.label14.Text = "Course ID";
            // 
            // label71
            // 
            this.label71.AutoSize = true;
            this.label71.BackColor = System.Drawing.Color.Transparent;
            this.label71.Font = new System.Drawing.Font("Century", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label71.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label71.Location = new System.Drawing.Point(101, 140);
            this.label71.Name = "label71";
            this.label71.Size = new System.Drawing.Size(21, 23);
            this.label71.TabIndex = 349;
            this.label71.Text = "*";
            // 
            // btnDeletePrereq
            // 
            this.btnDeletePrereq.BackColor = System.Drawing.Color.Red;
            this.btnDeletePrereq.Font = new System.Drawing.Font("Corbel", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeletePrereq.ForeColor = System.Drawing.Color.White;
            this.btnDeletePrereq.Location = new System.Drawing.Point(498, 758);
            this.btnDeletePrereq.Name = "btnDeletePrereq";
            this.btnDeletePrereq.Size = new System.Drawing.Size(144, 32);
            this.btnDeletePrereq.TabIndex = 348;
            this.btnDeletePrereq.Text = "DELETE";
            this.btnDeletePrereq.UseVisualStyleBackColor = false;
            this.btnDeletePrereq.Click += new System.EventHandler(this.btnDeletePrereq_Click_1);
            // 
            // btnEditPrereq
            // 
            this.btnEditPrereq.BackColor = System.Drawing.Color.Orange;
            this.btnEditPrereq.Font = new System.Drawing.Font("Corbel", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditPrereq.ForeColor = System.Drawing.Color.White;
            this.btnEditPrereq.Location = new System.Drawing.Point(592, 426);
            this.btnEditPrereq.Name = "btnEditPrereq";
            this.btnEditPrereq.Size = new System.Drawing.Size(144, 32);
            this.btnEditPrereq.TabIndex = 347;
            this.btnEditPrereq.Text = "EDIT";
            this.btnEditPrereq.UseVisualStyleBackColor = false;
            this.btnEditPrereq.Click += new System.EventHandler(this.btnEditPrereq_Click_1);
            // 
            // btnAddPrereq
            // 
            this.btnAddPrereq.BackColor = System.Drawing.Color.ForestGreen;
            this.btnAddPrereq.Font = new System.Drawing.Font("Corbel", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddPrereq.ForeColor = System.Drawing.Color.White;
            this.btnAddPrereq.Location = new System.Drawing.Point(408, 426);
            this.btnAddPrereq.Name = "btnAddPrereq";
            this.btnAddPrereq.Size = new System.Drawing.Size(144, 32);
            this.btnAddPrereq.TabIndex = 346;
            this.btnAddPrereq.Text = "ADD";
            this.btnAddPrereq.UseVisualStyleBackColor = false;
            this.btnAddPrereq.Click += new System.EventHandler(this.btnAddPrereq_Click_1);
            // 
            // btnSearchPrereq
            // 
            this.btnSearchPrereq.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnSearchPrereq.Font = new System.Drawing.Font("Corbel", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchPrereq.ForeColor = System.Drawing.Color.White;
            this.btnSearchPrereq.Location = new System.Drawing.Point(498, 98);
            this.btnSearchPrereq.Name = "btnSearchPrereq";
            this.btnSearchPrereq.Size = new System.Drawing.Size(144, 32);
            this.btnSearchPrereq.TabIndex = 345;
            this.btnSearchPrereq.Text = "SEARCH";
            this.btnSearchPrereq.UseVisualStyleBackColor = false;
            this.btnSearchPrereq.Click += new System.EventHandler(this.btnSearchPrereq_Click_1);
            // 
            // txtSearchPrereq
            // 
            this.txtSearchPrereq.Font = new System.Drawing.Font("Century", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchPrereq.Location = new System.Drawing.Point(247, 141);
            this.txtSearchPrereq.Name = "txtSearchPrereq";
            this.txtSearchPrereq.Size = new System.Drawing.Size(805, 23);
            this.txtSearchPrereq.TabIndex = 344;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.DarkGray;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(119, 141);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(112, 18);
            this.label5.TabIndex = 343;
            this.label5.Text = "Course Name";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(43, 102);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(387, 24);
            this.label6.TabIndex = 342;
            this.label6.Text = "Selected Course Prerequisite for Details ";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(43, 758);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(366, 24);
            this.label13.TabIndex = 341;
            this.label13.Text = "Delete a Selected Course Prerequisite";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.ForeColor = System.Drawing.Color.Black;
            this.label19.Location = new System.Drawing.Point(43, 430);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(298, 24);
            this.label19.TabIndex = 340;
            this.label19.Text = "Add/Edit a Course Prerequisite";
            // 
            // ReturnToLogin
            // 
            this.ReturnToLogin.AutoSize = true;
            this.ReturnToLogin.BackColor = System.Drawing.Color.White;
            this.ReturnToLogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ReturnToLogin.Location = new System.Drawing.Point(15, 841);
            this.ReturnToLogin.Name = "ReturnToLogin";
            this.ReturnToLogin.Size = new System.Drawing.Size(119, 20);
            this.ReturnToLogin.TabIndex = 336;
            this.ReturnToLogin.TabStop = true;
            this.ReturnToLogin.Text = "Return to Login";
            this.ReturnToLogin.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.ReturnToLogin_LinkClicked_1);
            // 
            // label69
            // 
            this.label69.AutoSize = true;
            this.label69.BackColor = System.Drawing.Color.Transparent;
            this.label69.Font = new System.Drawing.Font("Century", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label69.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label69.Location = new System.Drawing.Point(957, 460);
            this.label69.Name = "label69";
            this.label69.Size = new System.Drawing.Size(95, 18);
            this.label69.TabIndex = 339;
            this.label69.Text = "Required *";
            // 
            // MaintenanceFeeAmountlb
            // 
            this.MaintenanceFeeAmountlb.AutoSize = true;
            this.MaintenanceFeeAmountlb.BackColor = System.Drawing.Color.White;
            this.MaintenanceFeeAmountlb.Font = new System.Drawing.Font("Century", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MaintenanceFeeAmountlb.Location = new System.Drawing.Point(915, 310);
            this.MaintenanceFeeAmountlb.Name = "MaintenanceFeeAmountlb";
            this.MaintenanceFeeAmountlb.Size = new System.Drawing.Size(60, 18);
            this.MaintenanceFeeAmountlb.TabIndex = 338;
            this.MaintenanceFeeAmountlb.Text = "Empty";
            // 
            // MaintenanceFeelb
            // 
            this.MaintenanceFeelb.AutoSize = true;
            this.MaintenanceFeelb.BackColor = System.Drawing.Color.White;
            this.MaintenanceFeelb.Font = new System.Drawing.Font("Century", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MaintenanceFeelb.Location = new System.Drawing.Point(853, 277);
            this.MaintenanceFeelb.Name = "MaintenanceFeelb";
            this.MaintenanceFeelb.Size = new System.Drawing.Size(60, 18);
            this.MaintenanceFeelb.TabIndex = 337;
            this.MaintenanceFeelb.Text = "Empty";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Calisto MT", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(306, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(611, 28);
            this.label1.TabIndex = 335;
            this.label1.Text = "Administration Course Prerequisite Management Page";
            // 
            // AdminHomeBt
            // 
            this.AdminHomeBt.Font = new System.Drawing.Font("Courier New", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminHomeBt.ForeColor = System.Drawing.Color.Blue;
            this.AdminHomeBt.Location = new System.Drawing.Point(113, 9);
            this.AdminHomeBt.Name = "AdminHomeBt";
            this.AdminHomeBt.Size = new System.Drawing.Size(104, 38);
            this.AdminHomeBt.TabIndex = 334;
            this.AdminHomeBt.Text = "Home";
            this.AdminHomeBt.UseVisualStyleBackColor = true;
            // 
            // _SSS_FINAL_PROJECTDataSet
            // 
            this._SSS_FINAL_PROJECTDataSet.DataSetName = "_SSS_FINAL_PROJECTDataSet";
            this._SSS_FINAL_PROJECTDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // usersBindingSource
            // 
            this.usersBindingSource.DataMember = "Users";
            this.usersBindingSource.DataSource = this._SSS_FINAL_PROJECTDataSet;
            // 
            // cboRequiredCourse
            // 
            this.cboRequiredCourse.FormattingEnabled = true;
            this.cboRequiredCourse.Location = new System.Drawing.Point(213, 592);
            this.cboRequiredCourse.Name = "cboRequiredCourse";
            this.cboRequiredCourse.Size = new System.Drawing.Size(121, 21);
            this.cboRequiredCourse.TabIndex = 403;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.DarkGray;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(53, 592);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(135, 18);
            this.label4.TabIndex = 402;
            this.label4.Text = "Required Course";
            // 
            // cboCourse
            // 
            this.cboCourse.FormattingEnabled = true;
            this.cboCourse.Location = new System.Drawing.Point(146, 541);
            this.cboCourse.Name = "cboCourse";
            this.cboCourse.Size = new System.Drawing.Size(121, 21);
            this.cboCourse.TabIndex = 401;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.BackColor = System.Drawing.Color.DarkGray;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(431, 546);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(110, 18);
            this.label15.TabIndex = 399;
            this.label15.Text = "Enrollment ID";
            // 
            // label44
            // 
            this.label44.AutoSize = true;
            this.label44.BackColor = System.Drawing.Color.DarkGray;
            this.label44.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label44.Location = new System.Drawing.Point(53, 541);
            this.label44.Name = "label44";
            this.label44.Size = new System.Drawing.Size(63, 18);
            this.label44.TabIndex = 398;
            this.label44.Text = "Course";
            // 
            // txtPrerequisiteID
            // 
            this.txtPrerequisiteID.Font = new System.Drawing.Font("Century", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPrerequisiteID.Location = new System.Drawing.Point(547, 545);
            this.txtPrerequisiteID.Name = "txtPrerequisiteID";
            this.txtPrerequisiteID.Size = new System.Drawing.Size(156, 23);
            this.txtPrerequisiteID.TabIndex = 404;
            // 
            // AdminPrerequisitesManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1070, 864);
            this.Controls.Add(this.txtPrerequisiteID);
            this.Controls.Add(this.cboRequiredCourse);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cboCourse);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label44);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnRefreshPrereq);
            this.Controls.Add(this.dgvPrerequisites);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label71);
            this.Controls.Add(this.btnDeletePrereq);
            this.Controls.Add(this.btnEditPrereq);
            this.Controls.Add(this.btnAddPrereq);
            this.Controls.Add(this.btnSearchPrereq);
            this.Controls.Add(this.txtSearchPrereq);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.ReturnToLogin);
            this.Controls.Add(this.label69);
            this.Controls.Add(this.MaintenanceFeeAmountlb);
            this.Controls.Add(this.MaintenanceFeelb);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.AdminHomeBt);
            this.Name = "AdminPrerequisitesManagement";
            this.Text = "AdminPrerequisitesManagement";
            this.Load += new System.EventHandler(this.AdminPrerequisitesManagement_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrerequisites)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._SSS_FINAL_PROJECTDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.usersBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnRefreshPrereq;
        private _SSS_FINAL_PROJECTDataSetTableAdapters.UsersTableAdapter usersTableAdapter;
        private System.Windows.Forms.DataGridView dgvPrerequisites;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label71;
        private System.Windows.Forms.Button btnDeletePrereq;
        private System.Windows.Forms.Button btnEditPrereq;
        private System.Windows.Forms.Button btnAddPrereq;
        private System.Windows.Forms.Button btnSearchPrereq;
        private System.Windows.Forms.TextBox txtSearchPrereq;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.LinkLabel ReturnToLogin;
        private System.Windows.Forms.Label label69;
        private System.Windows.Forms.Label MaintenanceFeeAmountlb;
        private System.Windows.Forms.Label MaintenanceFeelb;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button AdminHomeBt;
        private _SSS_FINAL_PROJECTDataSet _SSS_FINAL_PROJECTDataSet;
        private System.Windows.Forms.BindingSource usersBindingSource;
        private System.Windows.Forms.ComboBox cboRequiredCourse;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cboCourse;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label44;
        private System.Windows.Forms.TextBox txtPrerequisiteID;
    }
}