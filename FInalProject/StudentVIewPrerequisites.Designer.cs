namespace FInalProject
{
    partial class StudentVIewPrerequisites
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
            this.InstructorHomebtn = new System.Windows.Forms.Button();
            this.dgvPrereqs = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrereqs)).BeginInit();
            this.SuspendLayout();
            // 
            // InstructorHomebtn
            // 
            this.InstructorHomebtn.Font = new System.Drawing.Font("Courier New", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.InstructorHomebtn.ForeColor = System.Drawing.Color.Blue;
            this.InstructorHomebtn.Location = new System.Drawing.Point(24, 36);
            this.InstructorHomebtn.Name = "InstructorHomebtn";
            this.InstructorHomebtn.Size = new System.Drawing.Size(104, 38);
            this.InstructorHomebtn.TabIndex = 346;
            this.InstructorHomebtn.Text = "Home";
            this.InstructorHomebtn.UseVisualStyleBackColor = true;
            this.InstructorHomebtn.Click += new System.EventHandler(this.InstructorHomebtn_Click);
            // 
            // dgvPrereqs
            // 
            this.dgvPrereqs.AllowUserToAddRows = false;
            this.dgvPrereqs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPrereqs.Location = new System.Drawing.Point(28, 169);
            this.dgvPrereqs.MultiSelect = false;
            this.dgvPrereqs.Name = "dgvPrereqs";
            this.dgvPrereqs.ReadOnly = true;
            this.dgvPrereqs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPrereqs.Size = new System.Drawing.Size(943, 241);
            this.dgvPrereqs.TabIndex = 344;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Calisto MT", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(248, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(378, 54);
            this.label1.TabIndex = 343;
            this.label1.Text = "All Prerequisites";
            // 
            // StudentVIewPrerequisites
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1024, 529);
            this.Controls.Add(this.InstructorHomebtn);
            this.Controls.Add(this.dgvPrereqs);
            this.Controls.Add(this.label1);
            this.Name = "StudentVIewPrerequisites";
            this.Text = "StudentVIewPrerequisites";
            this.Load += new System.EventHandler(this.StudentVIewPrerequisites_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrereqs)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button InstructorHomebtn;
        private System.Windows.Forms.DataGridView dgvPrereqs;
        private System.Windows.Forms.Label label1;
    }
}