namespace FInalProject
{
    partial class AdminClassroomManagement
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
            this.usersTableAdapter = new FInalProject._SSS_FINAL_PROJECTDataSetTableAdapters.UsersTableAdapter();
            this._SSS_FINAL_PROJECTDataSet = new FInalProject._SSS_FINAL_PROJECTDataSet();
            this.usersBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.label2 = new System.Windows.Forms.Label();
            this.dgvClassrooms = new System.Windows.Forms.DataGridView();
            this.label12 = new System.Windows.Forms.Label();
            this.txtClassroomID = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.btnRefreshClassroom = new System.Windows.Forms.Button();
            this.txtRoomNumber = new System.Windows.Forms.TextBox();
            this.txtBuilding = new System.Windows.Forms.TextBox();
            this.label40 = new System.Windows.Forms.Label();
            this.label43 = new System.Windows.Forms.Label();
            this.label71 = new System.Windows.Forms.Label();
            this.btnDeleteClassroom = new System.Windows.Forms.Button();
            this.btnEditClassroom = new System.Windows.Forms.Button();
            this.btnAddClassroom = new System.Windows.Forms.Button();
            this.btnSearchClassroom = new System.Windows.Forms.Button();
            this.txtSearchClassroom = new System.Windows.Forms.TextBox();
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
            this.label15 = new System.Windows.Forms.Label();
            this.lbClassroomID = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this._SSS_FINAL_PROJECTDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.usersBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClassrooms)).BeginInit();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Century", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label3.Location = new System.Drawing.Point(955, 785);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 18);
            this.label3.TabIndex = 364;
            this.label3.Text = "Required *";
            // 
            // usersTableAdapter
            // 
            this.usersTableAdapter.ClearBeforeFill = true;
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
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Century", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label2.Location = new System.Drawing.Point(955, 129);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 18);
            this.label2.TabIndex = 363;
            this.label2.Text = "Required *";
            // 
            // dgvClassrooms
            // 
            this.dgvClassrooms.AllowUserToAddRows = false;
            this.dgvClassrooms.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvClassrooms.Location = new System.Drawing.Point(66, 224);
            this.dgvClassrooms.MultiSelect = false;
            this.dgvClassrooms.Name = "dgvClassrooms";
            this.dgvClassrooms.ReadOnly = true;
            this.dgvClassrooms.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvClassrooms.Size = new System.Drawing.Size(943, 150);
            this.dgvClassrooms.TabIndex = 361;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("Century", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label12.Location = new System.Drawing.Point(123, 823);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(21, 23);
            this.label12.TabIndex = 358;
            this.label12.Text = "*";
            // 
            // txtClassroomID
            // 
            this.txtClassroomID.Font = new System.Drawing.Font("Century", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtClassroomID.Location = new System.Drawing.Point(231, 823);
            this.txtClassroomID.Name = "txtClassroomID";
            this.txtClassroomID.Size = new System.Drawing.Size(805, 23);
            this.txtClassroomID.TabIndex = 357;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.DarkGray;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(141, 824);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(84, 18);
            this.label14.TabIndex = 356;
            this.label14.Text = "Course ID";
            // 
            // btnRefreshClassroom
            // 
            this.btnRefreshClassroom.BackColor = System.Drawing.Color.Black;
            this.btnRefreshClassroom.Font = new System.Drawing.Font("Corbel", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshClassroom.ForeColor = System.Drawing.Color.White;
            this.btnRefreshClassroom.Location = new System.Drawing.Point(486, 398);
            this.btnRefreshClassroom.Name = "btnRefreshClassroom";
            this.btnRefreshClassroom.Size = new System.Drawing.Size(168, 32);
            this.btnRefreshClassroom.TabIndex = 362;
            this.btnRefreshClassroom.Text = "REFRESH";
            this.btnRefreshClassroom.UseVisualStyleBackColor = false;
            this.btnRefreshClassroom.Click += new System.EventHandler(this.btnRefreshClassroom_Click_1);
            // 
            // txtRoomNumber
            // 
            this.txtRoomNumber.Font = new System.Drawing.Font("Century", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRoomNumber.Location = new System.Drawing.Point(176, 638);
            this.txtRoomNumber.Name = "txtRoomNumber";
            this.txtRoomNumber.Size = new System.Drawing.Size(317, 23);
            this.txtRoomNumber.TabIndex = 355;
            // 
            // txtBuilding
            // 
            this.txtBuilding.Font = new System.Drawing.Font("Century", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBuilding.Location = new System.Drawing.Point(144, 595);
            this.txtBuilding.Name = "txtBuilding";
            this.txtBuilding.Size = new System.Drawing.Size(333, 23);
            this.txtBuilding.TabIndex = 353;
            // 
            // label40
            // 
            this.label40.AutoSize = true;
            this.label40.BackColor = System.Drawing.Color.DarkGray;
            this.label40.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label40.Location = new System.Drawing.Point(43, 643);
            this.label40.Name = "label40";
            this.label40.Size = new System.Drawing.Size(118, 18);
            this.label40.TabIndex = 352;
            this.label40.Text = "Room Number";
            // 
            // label43
            // 
            this.label43.AutoSize = true;
            this.label43.BackColor = System.Drawing.Color.DarkGray;
            this.label43.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label43.Location = new System.Drawing.Point(41, 600);
            this.label43.Name = "label43";
            this.label43.Size = new System.Drawing.Size(67, 18);
            this.label43.TabIndex = 351;
            this.label43.Text = "Building";
            this.label43.Click += new System.EventHandler(this.label43_Click);
            // 
            // label71
            // 
            this.label71.AutoSize = true;
            this.label71.BackColor = System.Drawing.Color.Transparent;
            this.label71.Font = new System.Drawing.Font("Century", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label71.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label71.Location = new System.Drawing.Point(99, 167);
            this.label71.Name = "label71";
            this.label71.Size = new System.Drawing.Size(21, 23);
            this.label71.TabIndex = 349;
            this.label71.Text = "*";
            // 
            // btnDeleteClassroom
            // 
            this.btnDeleteClassroom.BackColor = System.Drawing.Color.Red;
            this.btnDeleteClassroom.Font = new System.Drawing.Font("Corbel", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteClassroom.ForeColor = System.Drawing.Color.White;
            this.btnDeleteClassroom.Location = new System.Drawing.Point(496, 785);
            this.btnDeleteClassroom.Name = "btnDeleteClassroom";
            this.btnDeleteClassroom.Size = new System.Drawing.Size(144, 32);
            this.btnDeleteClassroom.TabIndex = 348;
            this.btnDeleteClassroom.Text = "DELETE";
            this.btnDeleteClassroom.UseVisualStyleBackColor = false;
            this.btnDeleteClassroom.Click += new System.EventHandler(this.btnDeleteClassroom_Click_1);
            // 
            // btnEditClassroom
            // 
            this.btnEditClassroom.BackColor = System.Drawing.Color.Orange;
            this.btnEditClassroom.Font = new System.Drawing.Font("Corbel", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditClassroom.ForeColor = System.Drawing.Color.White;
            this.btnEditClassroom.Location = new System.Drawing.Point(590, 453);
            this.btnEditClassroom.Name = "btnEditClassroom";
            this.btnEditClassroom.Size = new System.Drawing.Size(144, 32);
            this.btnEditClassroom.TabIndex = 347;
            this.btnEditClassroom.Text = "EDIT";
            this.btnEditClassroom.UseVisualStyleBackColor = false;
            this.btnEditClassroom.Click += new System.EventHandler(this.btnEditClassroom_Click_1);
            // 
            // btnAddClassroom
            // 
            this.btnAddClassroom.BackColor = System.Drawing.Color.ForestGreen;
            this.btnAddClassroom.Font = new System.Drawing.Font("Corbel", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddClassroom.ForeColor = System.Drawing.Color.White;
            this.btnAddClassroom.Location = new System.Drawing.Point(406, 453);
            this.btnAddClassroom.Name = "btnAddClassroom";
            this.btnAddClassroom.Size = new System.Drawing.Size(144, 32);
            this.btnAddClassroom.TabIndex = 346;
            this.btnAddClassroom.Text = "ADD";
            this.btnAddClassroom.UseVisualStyleBackColor = false;
            this.btnAddClassroom.Click += new System.EventHandler(this.btnAddClassroom_Click_1);
            // 
            // btnSearchClassroom
            // 
            this.btnSearchClassroom.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnSearchClassroom.Font = new System.Drawing.Font("Corbel", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchClassroom.ForeColor = System.Drawing.Color.White;
            this.btnSearchClassroom.Location = new System.Drawing.Point(496, 125);
            this.btnSearchClassroom.Name = "btnSearchClassroom";
            this.btnSearchClassroom.Size = new System.Drawing.Size(144, 32);
            this.btnSearchClassroom.TabIndex = 345;
            this.btnSearchClassroom.Text = "SEARCH";
            this.btnSearchClassroom.UseVisualStyleBackColor = false;
            this.btnSearchClassroom.Click += new System.EventHandler(this.btnSearchClassroom_Click);
            // 
            // txtSearchClassroom
            // 
            this.txtSearchClassroom.Font = new System.Drawing.Font("Century", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchClassroom.Location = new System.Drawing.Point(263, 167);
            this.txtSearchClassroom.Name = "txtSearchClassroom";
            this.txtSearchClassroom.Size = new System.Drawing.Size(805, 23);
            this.txtSearchClassroom.TabIndex = 344;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.DarkGray;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(117, 168);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(140, 18);
            this.label5.TabIndex = 343;
            this.label5.Text = "Classroom Name";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(40, 129);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(300, 24);
            this.label6.TabIndex = 342;
            this.label6.Text = "Selected Classroom for Details ";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(40, 785);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(279, 24);
            this.label13.TabIndex = 341;
            this.label13.Text = "Delete a Selected Classroom";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.ForeColor = System.Drawing.Color.Black;
            this.label19.Location = new System.Drawing.Point(40, 457);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(211, 24);
            this.label19.TabIndex = 340;
            this.label19.Text = "Add/Edit a Classroom";
            // 
            // ReturnToLogin
            // 
            this.ReturnToLogin.AutoSize = true;
            this.ReturnToLogin.BackColor = System.Drawing.Color.White;
            this.ReturnToLogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ReturnToLogin.Location = new System.Drawing.Point(13, 868);
            this.ReturnToLogin.Name = "ReturnToLogin";
            this.ReturnToLogin.Size = new System.Drawing.Size(119, 20);
            this.ReturnToLogin.TabIndex = 336;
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
            this.label69.Location = new System.Drawing.Point(955, 487);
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
            this.MaintenanceFeeAmountlb.Location = new System.Drawing.Point(913, 337);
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
            this.MaintenanceFeelb.Location = new System.Drawing.Point(851, 304);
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
            this.label1.Location = new System.Drawing.Point(335, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(510, 28);
            this.label1.TabIndex = 335;
            this.label1.Text = "Administration Classroom Management Page";
            // 
            // AdminHomeBt
            // 
            this.AdminHomeBt.Font = new System.Drawing.Font("Courier New", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminHomeBt.ForeColor = System.Drawing.Color.Blue;
            this.AdminHomeBt.Location = new System.Drawing.Point(111, 36);
            this.AdminHomeBt.Name = "AdminHomeBt";
            this.AdminHomeBt.Size = new System.Drawing.Size(104, 38);
            this.AdminHomeBt.TabIndex = 334;
            this.AdminHomeBt.Text = "Home";
            this.AdminHomeBt.UseVisualStyleBackColor = true;
            this.AdminHomeBt.Click += new System.EventHandler(this.AdminHomeBt_Click);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.BackColor = System.Drawing.Color.DarkGray;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(570, 613);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(84, 18);
            this.label15.TabIndex = 359;
            this.label15.Text = "Course ID";
            // 
            // lbClassroomID
            // 
            this.lbClassroomID.AutoSize = true;
            this.lbClassroomID.BackColor = System.Drawing.Color.White;
            this.lbClassroomID.Font = new System.Drawing.Font("Century", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbClassroomID.Location = new System.Drawing.Point(660, 613);
            this.lbClassroomID.Name = "lbClassroomID";
            this.lbClassroomID.Size = new System.Drawing.Size(60, 18);
            this.lbClassroomID.TabIndex = 360;
            this.lbClassroomID.Text = "Empty";
            // 
            // AdminClassroomManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1107, 931);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dgvClassrooms);
            this.Controls.Add(this.lbClassroomID);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.txtClassroomID);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.btnRefreshClassroom);
            this.Controls.Add(this.txtRoomNumber);
            this.Controls.Add(this.txtBuilding);
            this.Controls.Add(this.label40);
            this.Controls.Add(this.label43);
            this.Controls.Add(this.label71);
            this.Controls.Add(this.btnDeleteClassroom);
            this.Controls.Add(this.btnEditClassroom);
            this.Controls.Add(this.btnAddClassroom);
            this.Controls.Add(this.btnSearchClassroom);
            this.Controls.Add(this.txtSearchClassroom);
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
            this.Name = "AdminClassroomManagement";
            this.Text = "AdminClassroomManagement";
            this.Load += new System.EventHandler(this.AdminClassroomManagement_Load);
            ((System.ComponentModel.ISupportInitialize)(this._SSS_FINAL_PROJECTDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.usersBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClassrooms)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private _SSS_FINAL_PROJECTDataSetTableAdapters.UsersTableAdapter usersTableAdapter;
        private _SSS_FINAL_PROJECTDataSet _SSS_FINAL_PROJECTDataSet;
        private System.Windows.Forms.BindingSource usersBindingSource;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvClassrooms;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtClassroomID;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Button btnRefreshClassroom;
        private System.Windows.Forms.TextBox txtRoomNumber;
        private System.Windows.Forms.TextBox txtBuilding;
        private System.Windows.Forms.Label label40;
        private System.Windows.Forms.Label label43;
        private System.Windows.Forms.Label label71;
        private System.Windows.Forms.Button btnDeleteClassroom;
        private System.Windows.Forms.Button btnEditClassroom;
        private System.Windows.Forms.Button btnAddClassroom;
        private System.Windows.Forms.Button btnSearchClassroom;
        private System.Windows.Forms.TextBox txtSearchClassroom;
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
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label lbClassroomID;
    }
}