namespace FInalProject
{
    partial class AdminProgramManagement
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
            this.usersTableAdapter = new FInalProject._SSS_FINAL_PROJECTDataSetTableAdapters.UsersTableAdapter();
            this.txtProgramID = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this._SSS_FINAL_PROJECTDataSet = new FInalProject._SSS_FINAL_PROJECTDataSet();
            this.dgvPrograms = new System.Windows.Forms.DataGridView();
            this.btnRefreshProgram = new System.Windows.Forms.Button();
            this.txtProgramName = new System.Windows.Forms.TextBox();
            this.label44 = new System.Windows.Forms.Label();
            this.label71 = new System.Windows.Forms.Label();
            this.btnDeleteProgram = new System.Windows.Forms.Button();
            this.btnEditProgram = new System.Windows.Forms.Button();
            this.btnAddProgram = new System.Windows.Forms.Button();
            this.btnSearchProgram = new System.Windows.Forms.Button();
            this.txtSearchProgram = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.ReturnToLogin = new System.Windows.Forms.LinkLabel();
            this.MaintenanceFeeAmountlb = new System.Windows.Forms.Label();
            this.MaintenanceFeelb = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.AdminHomeBt = new System.Windows.Forms.Button();
            this.usersBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.label69 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this._SSS_FINAL_PROJECTDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrograms)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.usersBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Century", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label3.Location = new System.Drawing.Point(950, 779);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 18);
            this.label3.TabIndex = 367;
            this.label3.Text = "Required *";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Century", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label2.Location = new System.Drawing.Point(950, 123);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 18);
            this.label2.TabIndex = 366;
            this.label2.Text = "Required *";
            // 
            // usersTableAdapter
            // 
            this.usersTableAdapter.ClearBeforeFill = true;
            // 
            // txtProgramID
            // 
            this.txtProgramID.AutoSize = true;
            this.txtProgramID.BackColor = System.Drawing.Color.White;
            this.txtProgramID.Font = new System.Drawing.Font("Century", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProgramID.Location = new System.Drawing.Point(646, 589);
            this.txtProgramID.Name = "txtProgramID";
            this.txtProgramID.Size = new System.Drawing.Size(60, 18);
            this.txtProgramID.TabIndex = 363;
            this.txtProgramID.Text = "Empty";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.BackColor = System.Drawing.Color.DarkGray;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(534, 589);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(94, 18);
            this.label15.TabIndex = 362;
            this.label15.Text = "Program ID";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("Century", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label12.Location = new System.Drawing.Point(118, 817);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(21, 23);
            this.label12.TabIndex = 361;
            this.label12.Text = "*";
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Century", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(226, 817);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(805, 23);
            this.textBox1.TabIndex = 360;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.DarkGray;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(136, 818);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(94, 18);
            this.label14.TabIndex = 359;
            this.label14.Text = "Program ID";
            // 
            // _SSS_FINAL_PROJECTDataSet
            // 
            this._SSS_FINAL_PROJECTDataSet.DataSetName = "_SSS_FINAL_PROJECTDataSet";
            this._SSS_FINAL_PROJECTDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // dgvPrograms
            // 
            this.dgvPrograms.AllowUserToAddRows = false;
            this.dgvPrograms.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPrograms.Location = new System.Drawing.Point(61, 218);
            this.dgvPrograms.MultiSelect = false;
            this.dgvPrograms.Name = "dgvPrograms";
            this.dgvPrograms.ReadOnly = true;
            this.dgvPrograms.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPrograms.Size = new System.Drawing.Size(943, 150);
            this.dgvPrograms.TabIndex = 364;
            this.dgvPrograms.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPrograms_CellClick);
            // 
            // btnRefreshProgram
            // 
            this.btnRefreshProgram.BackColor = System.Drawing.Color.Black;
            this.btnRefreshProgram.Font = new System.Drawing.Font("Corbel", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshProgram.ForeColor = System.Drawing.Color.White;
            this.btnRefreshProgram.Location = new System.Drawing.Point(481, 392);
            this.btnRefreshProgram.Name = "btnRefreshProgram";
            this.btnRefreshProgram.Size = new System.Drawing.Size(168, 32);
            this.btnRefreshProgram.TabIndex = 365;
            this.btnRefreshProgram.Text = "REFRESH";
            this.btnRefreshProgram.UseVisualStyleBackColor = false;
            this.btnRefreshProgram.Click += new System.EventHandler(this.btnRefreshProgram_Click_1);
            // 
            // txtProgramName
            // 
            this.txtProgramName.Font = new System.Drawing.Font("Century", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProgramName.Location = new System.Drawing.Point(180, 584);
            this.txtProgramName.Name = "txtProgramName";
            this.txtProgramName.Size = new System.Drawing.Size(332, 23);
            this.txtProgramName.TabIndex = 357;
            // 
            // label44
            // 
            this.label44.AutoSize = true;
            this.label44.BackColor = System.Drawing.Color.DarkGray;
            this.label44.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label44.Location = new System.Drawing.Point(39, 589);
            this.label44.Name = "label44";
            this.label44.Size = new System.Drawing.Size(122, 18);
            this.label44.TabIndex = 353;
            this.label44.Text = "Program Name";
            // 
            // label71
            // 
            this.label71.AutoSize = true;
            this.label71.BackColor = System.Drawing.Color.Transparent;
            this.label71.Font = new System.Drawing.Font("Century", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label71.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label71.Location = new System.Drawing.Point(94, 161);
            this.label71.Name = "label71";
            this.label71.Size = new System.Drawing.Size(21, 23);
            this.label71.TabIndex = 352;
            this.label71.Text = "*";
            // 
            // btnDeleteProgram
            // 
            this.btnDeleteProgram.BackColor = System.Drawing.Color.Red;
            this.btnDeleteProgram.Font = new System.Drawing.Font("Corbel", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteProgram.ForeColor = System.Drawing.Color.White;
            this.btnDeleteProgram.Location = new System.Drawing.Point(491, 779);
            this.btnDeleteProgram.Name = "btnDeleteProgram";
            this.btnDeleteProgram.Size = new System.Drawing.Size(144, 32);
            this.btnDeleteProgram.TabIndex = 351;
            this.btnDeleteProgram.Text = "DELETE";
            this.btnDeleteProgram.UseVisualStyleBackColor = false;
            this.btnDeleteProgram.Click += new System.EventHandler(this.btnDeleteProgram_Click_1);
            // 
            // btnEditProgram
            // 
            this.btnEditProgram.BackColor = System.Drawing.Color.Orange;
            this.btnEditProgram.Font = new System.Drawing.Font("Corbel", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditProgram.ForeColor = System.Drawing.Color.White;
            this.btnEditProgram.Location = new System.Drawing.Point(585, 447);
            this.btnEditProgram.Name = "btnEditProgram";
            this.btnEditProgram.Size = new System.Drawing.Size(144, 32);
            this.btnEditProgram.TabIndex = 350;
            this.btnEditProgram.Text = "EDIT";
            this.btnEditProgram.UseVisualStyleBackColor = false;
            this.btnEditProgram.Click += new System.EventHandler(this.btnEditProgram_Click_1);
            // 
            // btnAddProgram
            // 
            this.btnAddProgram.BackColor = System.Drawing.Color.ForestGreen;
            this.btnAddProgram.Font = new System.Drawing.Font("Corbel", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddProgram.ForeColor = System.Drawing.Color.White;
            this.btnAddProgram.Location = new System.Drawing.Point(401, 447);
            this.btnAddProgram.Name = "btnAddProgram";
            this.btnAddProgram.Size = new System.Drawing.Size(144, 32);
            this.btnAddProgram.TabIndex = 349;
            this.btnAddProgram.Text = "ADD";
            this.btnAddProgram.UseVisualStyleBackColor = false;
            this.btnAddProgram.Click += new System.EventHandler(this.btnAddProgram_Click_1);
            // 
            // btnSearchProgram
            // 
            this.btnSearchProgram.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnSearchProgram.Font = new System.Drawing.Font("Corbel", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchProgram.ForeColor = System.Drawing.Color.White;
            this.btnSearchProgram.Location = new System.Drawing.Point(491, 119);
            this.btnSearchProgram.Name = "btnSearchProgram";
            this.btnSearchProgram.Size = new System.Drawing.Size(144, 32);
            this.btnSearchProgram.TabIndex = 348;
            this.btnSearchProgram.Text = "SEARCH";
            this.btnSearchProgram.UseVisualStyleBackColor = false;
            this.btnSearchProgram.Click += new System.EventHandler(this.btnSearchProgram_Click_1);
            // 
            // txtSearchProgram
            // 
            this.txtSearchProgram.Font = new System.Drawing.Font("Century", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchProgram.Location = new System.Drawing.Point(240, 162);
            this.txtSearchProgram.Name = "txtSearchProgram";
            this.txtSearchProgram.Size = new System.Drawing.Size(805, 23);
            this.txtSearchProgram.TabIndex = 347;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.DarkGray;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(112, 162);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(122, 18);
            this.label5.TabIndex = 346;
            this.label5.Text = "Program Name";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(35, 123);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(281, 24);
            this.label6.TabIndex = 345;
            this.label6.Text = "Selected Program for Details ";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(35, 779);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(260, 24);
            this.label13.TabIndex = 344;
            this.label13.Text = "Delete a Selected Program";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.ForeColor = System.Drawing.Color.Black;
            this.label19.Location = new System.Drawing.Point(35, 451);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(192, 24);
            this.label19.TabIndex = 343;
            this.label19.Text = "Add/Edit a Program";
            // 
            // ReturnToLogin
            // 
            this.ReturnToLogin.AutoSize = true;
            this.ReturnToLogin.BackColor = System.Drawing.Color.White;
            this.ReturnToLogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ReturnToLogin.Location = new System.Drawing.Point(8, 862);
            this.ReturnToLogin.Name = "ReturnToLogin";
            this.ReturnToLogin.Size = new System.Drawing.Size(119, 20);
            this.ReturnToLogin.TabIndex = 336;
            this.ReturnToLogin.TabStop = true;
            this.ReturnToLogin.Text = "Return to Login";
            // 
            // MaintenanceFeeAmountlb
            // 
            this.MaintenanceFeeAmountlb.AutoSize = true;
            this.MaintenanceFeeAmountlb.BackColor = System.Drawing.Color.White;
            this.MaintenanceFeeAmountlb.Font = new System.Drawing.Font("Century", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MaintenanceFeeAmountlb.Location = new System.Drawing.Point(908, 331);
            this.MaintenanceFeeAmountlb.Name = "MaintenanceFeeAmountlb";
            this.MaintenanceFeeAmountlb.Size = new System.Drawing.Size(60, 18);
            this.MaintenanceFeeAmountlb.TabIndex = 341;
            this.MaintenanceFeeAmountlb.Text = "Empty";
            // 
            // MaintenanceFeelb
            // 
            this.MaintenanceFeelb.AutoSize = true;
            this.MaintenanceFeelb.BackColor = System.Drawing.Color.White;
            this.MaintenanceFeelb.Font = new System.Drawing.Font("Century", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MaintenanceFeelb.Location = new System.Drawing.Point(846, 298);
            this.MaintenanceFeelb.Name = "MaintenanceFeelb";
            this.MaintenanceFeelb.Size = new System.Drawing.Size(60, 18);
            this.MaintenanceFeelb.TabIndex = 340;
            this.MaintenanceFeelb.Text = "Empty";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Calisto MT", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(323, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(490, 28);
            this.label1.TabIndex = 335;
            this.label1.Text = "Administration Program Management Page";
            // 
            // AdminHomeBt
            // 
            this.AdminHomeBt.Font = new System.Drawing.Font("Courier New", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdminHomeBt.ForeColor = System.Drawing.Color.Blue;
            this.AdminHomeBt.Location = new System.Drawing.Point(106, 30);
            this.AdminHomeBt.Name = "AdminHomeBt";
            this.AdminHomeBt.Size = new System.Drawing.Size(104, 38);
            this.AdminHomeBt.TabIndex = 334;
            this.AdminHomeBt.Text = "Home";
            this.AdminHomeBt.UseVisualStyleBackColor = true;
            this.AdminHomeBt.Click += new System.EventHandler(this.AdminHomeBt_Click);
            // 
            // usersBindingSource
            // 
            this.usersBindingSource.DataMember = "Users";
            this.usersBindingSource.DataSource = this._SSS_FINAL_PROJECTDataSet;
            // 
            // label69
            // 
            this.label69.AutoSize = true;
            this.label69.BackColor = System.Drawing.Color.Transparent;
            this.label69.Font = new System.Drawing.Font("Century", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label69.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label69.Location = new System.Drawing.Point(950, 481);
            this.label69.Name = "label69";
            this.label69.Size = new System.Drawing.Size(95, 18);
            this.label69.TabIndex = 342;
            this.label69.Text = "Required *";
            // 
            // AdminProgramManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1061, 913);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtProgramID);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.dgvPrograms);
            this.Controls.Add(this.btnRefreshProgram);
            this.Controls.Add(this.txtProgramName);
            this.Controls.Add(this.label44);
            this.Controls.Add(this.label71);
            this.Controls.Add(this.btnDeleteProgram);
            this.Controls.Add(this.btnEditProgram);
            this.Controls.Add(this.btnAddProgram);
            this.Controls.Add(this.btnSearchProgram);
            this.Controls.Add(this.txtSearchProgram);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.ReturnToLogin);
            this.Controls.Add(this.MaintenanceFeeAmountlb);
            this.Controls.Add(this.MaintenanceFeelb);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.AdminHomeBt);
            this.Controls.Add(this.label69);
            this.Name = "AdminProgramManagement";
            this.Text = "AdminProgramManagement";
            this.Load += new System.EventHandler(this.AdminProgramManagement_Load);
            ((System.ComponentModel.ISupportInitialize)(this._SSS_FINAL_PROJECTDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrograms)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.usersBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private _SSS_FINAL_PROJECTDataSetTableAdapters.UsersTableAdapter usersTableAdapter;
        private System.Windows.Forms.Label txtProgramID;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label14;
        private _SSS_FINAL_PROJECTDataSet _SSS_FINAL_PROJECTDataSet;
        private System.Windows.Forms.DataGridView dgvPrograms;
        private System.Windows.Forms.Button btnRefreshProgram;
        private System.Windows.Forms.TextBox txtProgramName;
        private System.Windows.Forms.Label label44;
        private System.Windows.Forms.Label label71;
        private System.Windows.Forms.Button btnDeleteProgram;
        private System.Windows.Forms.Button btnEditProgram;
        private System.Windows.Forms.Button btnAddProgram;
        private System.Windows.Forms.Button btnSearchProgram;
        private System.Windows.Forms.TextBox txtSearchProgram;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.LinkLabel ReturnToLogin;
        private System.Windows.Forms.Label MaintenanceFeeAmountlb;
        private System.Windows.Forms.Label MaintenanceFeelb;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button AdminHomeBt;
        private System.Windows.Forms.BindingSource usersBindingSource;
        private System.Windows.Forms.Label label69;
    }
}