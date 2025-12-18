namespace FInalProject
{
    partial class StudentLogin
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
            this.ReturnToLogin = new System.Windows.Forms.LinkLabel();
            this.label1 = new System.Windows.Forms.Label();
            this.btnStudentEnrollmentForm = new System.Windows.Forms.Button();
            this.btnStudentViewPrerequisites = new System.Windows.Forms.Button();
            this.btnStudentViewSchedule = new System.Windows.Forms.Button();
            this.StudentHomeBt = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // ReturnToLogin
            // 
            this.ReturnToLogin.AutoSize = true;
            this.ReturnToLogin.BackColor = System.Drawing.Color.White;
            this.ReturnToLogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ReturnToLogin.Location = new System.Drawing.Point(28, 564);
            this.ReturnToLogin.Name = "ReturnToLogin";
            this.ReturnToLogin.Size = new System.Drawing.Size(119, 20);
            this.ReturnToLogin.TabIndex = 19;
            this.ReturnToLogin.TabStop = true;
            this.ReturnToLogin.Text = "Return to Login";
            this.ReturnToLogin.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.ReturnToLogin_LinkClicked);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Calisto MT", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(167, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(446, 54);
            this.label1.TabIndex = 18;
            this.label1.Text = "Student Home Page";
            // 
            // btnStudentEnrollmentForm
            // 
            this.btnStudentEnrollmentForm.Font = new System.Drawing.Font("Courier New", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStudentEnrollmentForm.ForeColor = System.Drawing.Color.Blue;
            this.btnStudentEnrollmentForm.Location = new System.Drawing.Point(618, 145);
            this.btnStudentEnrollmentForm.Name = "btnStudentEnrollmentForm";
            this.btnStudentEnrollmentForm.Size = new System.Drawing.Size(154, 56);
            this.btnStudentEnrollmentForm.TabIndex = 17;
            this.btnStudentEnrollmentForm.Text = "Enrollment Form";
            this.btnStudentEnrollmentForm.UseVisualStyleBackColor = true;
            this.btnStudentEnrollmentForm.Click += new System.EventHandler(this.btnStudentEnrollmentForm_Click);
            // 
            // btnStudentViewPrerequisites
            // 
            this.btnStudentViewPrerequisites.Font = new System.Drawing.Font("Courier New", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStudentViewPrerequisites.ForeColor = System.Drawing.Color.Blue;
            this.btnStudentViewPrerequisites.Location = new System.Drawing.Point(390, 145);
            this.btnStudentViewPrerequisites.Name = "btnStudentViewPrerequisites";
            this.btnStudentViewPrerequisites.Size = new System.Drawing.Size(190, 58);
            this.btnStudentViewPrerequisites.TabIndex = 16;
            this.btnStudentViewPrerequisites.Text = "View Prerequisites";
            this.btnStudentViewPrerequisites.UseVisualStyleBackColor = true;
            this.btnStudentViewPrerequisites.Click += new System.EventHandler(this.btnStudentViewPrerequisites_Click);
            // 
            // btnStudentViewSchedule
            // 
            this.btnStudentViewSchedule.Font = new System.Drawing.Font("Courier New", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStudentViewSchedule.ForeColor = System.Drawing.Color.Blue;
            this.btnStudentViewSchedule.Location = new System.Drawing.Point(189, 145);
            this.btnStudentViewSchedule.Name = "btnStudentViewSchedule";
            this.btnStudentViewSchedule.Size = new System.Drawing.Size(154, 58);
            this.btnStudentViewSchedule.TabIndex = 15;
            this.btnStudentViewSchedule.Text = "View Schedule";
            this.btnStudentViewSchedule.UseVisualStyleBackColor = true;
            this.btnStudentViewSchedule.Click += new System.EventHandler(this.btnStudentViewSchedule_Click);
            // 
            // StudentHomeBt
            // 
            this.StudentHomeBt.Font = new System.Drawing.Font("Courier New", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StudentHomeBt.ForeColor = System.Drawing.Color.Blue;
            this.StudentHomeBt.Location = new System.Drawing.Point(43, 152);
            this.StudentHomeBt.Name = "StudentHomeBt";
            this.StudentHomeBt.Size = new System.Drawing.Size(104, 38);
            this.StudentHomeBt.TabIndex = 14;
            this.StudentHomeBt.Text = "Home";
            this.StudentHomeBt.UseVisualStyleBackColor = true;
            this.StudentHomeBt.Click += new System.EventHandler(this.StudentHomeBt_Click);
            // 
            // StudentLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 589);
            this.Controls.Add(this.ReturnToLogin);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnStudentEnrollmentForm);
            this.Controls.Add(this.btnStudentViewPrerequisites);
            this.Controls.Add(this.btnStudentViewSchedule);
            this.Controls.Add(this.StudentHomeBt);
            this.Name = "StudentLogin";
            this.Text = "StudentLogin";
            this.Load += new System.EventHandler(this.StudentLogin_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.LinkLabel ReturnToLogin;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnStudentEnrollmentForm;
        private System.Windows.Forms.Button btnStudentViewPrerequisites;
        private System.Windows.Forms.Button btnStudentViewSchedule;
        private System.Windows.Forms.Button StudentHomeBt;
    }
}