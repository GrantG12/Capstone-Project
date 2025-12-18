namespace FInalProject
{
    partial class StudentEnrollmentForm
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
            this.label3 = new System.Windows.Forms.Label();
            this.dgvMyEnrollments = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.InstructorHomebtn = new System.Windows.Forms.Button();
            this.ReturnToLogin = new System.Windows.Forms.LinkLabel();
            this.cboSections = new System.Windows.Forms.ComboBox();
            this.btnAddEnrollment = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyEnrollments)).BeginInit();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calisto MT", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(14, 102);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(386, 36);
            this.label3.TabIndex = 337;
            this.label3.Text = "Your Course Enrollments";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // dgvMyEnrollments
            // 
            this.dgvMyEnrollments.AllowUserToAddRows = false;
            this.dgvMyEnrollments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMyEnrollments.Location = new System.Drawing.Point(14, 158);
            this.dgvMyEnrollments.MultiSelect = false;
            this.dgvMyEnrollments.Name = "dgvMyEnrollments";
            this.dgvMyEnrollments.ReadOnly = true;
            this.dgvMyEnrollments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMyEnrollments.Size = new System.Drawing.Size(943, 150);
            this.dgvMyEnrollments.TabIndex = 336;
            this.dgvMyEnrollments.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMyEnrollments_CellContentClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Calisto MT", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(237, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(496, 54);
            this.label1.TabIndex = 335;
            this.label1.Text = "Instructor Home Page";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // InstructorHomebtn
            // 
            this.InstructorHomebtn.Font = new System.Drawing.Font("Courier New", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.InstructorHomebtn.ForeColor = System.Drawing.Color.Blue;
            this.InstructorHomebtn.Location = new System.Drawing.Point(20, 25);
            this.InstructorHomebtn.Name = "InstructorHomebtn";
            this.InstructorHomebtn.Size = new System.Drawing.Size(104, 38);
            this.InstructorHomebtn.TabIndex = 338;
            this.InstructorHomebtn.Text = "Home";
            this.InstructorHomebtn.UseVisualStyleBackColor = true;
            this.InstructorHomebtn.Click += new System.EventHandler(this.InstructorHomebtn_Click);
            // 
            // ReturnToLogin
            // 
            this.ReturnToLogin.AutoSize = true;
            this.ReturnToLogin.BackColor = System.Drawing.Color.White;
            this.ReturnToLogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ReturnToLogin.Location = new System.Drawing.Point(16, 580);
            this.ReturnToLogin.Name = "ReturnToLogin";
            this.ReturnToLogin.Size = new System.Drawing.Size(119, 20);
            this.ReturnToLogin.TabIndex = 339;
            this.ReturnToLogin.TabStop = true;
            this.ReturnToLogin.Text = "Return to Login";
            this.ReturnToLogin.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.ReturnToLogin_LinkClicked);
            // 
            // cboSections
            // 
            this.cboSections.FormattingEnabled = true;
            this.cboSections.Location = new System.Drawing.Point(402, 377);
            this.cboSections.Name = "cboSections";
            this.cboSections.Size = new System.Drawing.Size(121, 21);
            this.cboSections.TabIndex = 340;
            // 
            // btnAddEnrollment
            // 
            this.btnAddEnrollment.BackColor = System.Drawing.Color.ForestGreen;
            this.btnAddEnrollment.Font = new System.Drawing.Font("Corbel", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddEnrollment.ForeColor = System.Drawing.Color.White;
            this.btnAddEnrollment.Location = new System.Drawing.Point(110, 460);
            this.btnAddEnrollment.Name = "btnAddEnrollment";
            this.btnAddEnrollment.Size = new System.Drawing.Size(144, 32);
            this.btnAddEnrollment.TabIndex = 381;
            this.btnAddEnrollment.Text = "ENROLL";
            this.btnAddEnrollment.UseVisualStyleBackColor = false;
            this.btnAddEnrollment.Click += new System.EventHandler(this.btnAddEnrollment_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Firebrick;
            this.button1.Font = new System.Drawing.Font("Corbel", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(321, 460);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(144, 32);
            this.button1.TabIndex = 382;
            this.button1.Text = "DROP";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.ForestGreen;
            this.button2.Font = new System.Drawing.Font("Corbel", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(520, 460);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(144, 32);
            this.button2.TabIndex = 383;
            this.button2.Text = "BACK";
            this.button2.UseVisualStyleBackColor = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Calisto MT", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(49, 378);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(307, 20);
            this.label2.TabIndex = 384;
            this.label2.Text = "Select a course you would like to enroll in ";
            // 
            // StudentEnrollmentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(968, 609);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnAddEnrollment);
            this.Controls.Add(this.cboSections);
            this.Controls.Add(this.ReturnToLogin);
            this.Controls.Add(this.InstructorHomebtn);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgvMyEnrollments);
            this.Controls.Add(this.label1);
            this.Name = "StudentEnrollmentForm";
            this.Text = "StudentEnrollmentForm";
            this.Load += new System.EventHandler(this.StudentEnrollmentForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyEnrollments)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvMyEnrollments;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button InstructorHomebtn;
        private System.Windows.Forms.LinkLabel ReturnToLogin;
        private System.Windows.Forms.ComboBox cboSections;
        private System.Windows.Forms.Button btnAddEnrollment;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label2;
    }
}