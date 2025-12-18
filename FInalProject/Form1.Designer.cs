namespace FInalProject
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.UserNameTb = new System.Windows.Forms.TextBox();
            this.PassWordTb = new System.Windows.Forms.TextBox();
            this.LoginBt = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // UserNameTb
            // 
            this.UserNameTb.BackColor = System.Drawing.Color.White;
            this.UserNameTb.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UserNameTb.ForeColor = System.Drawing.Color.Black;
            this.UserNameTb.Location = new System.Drawing.Point(347, 451);
            this.UserNameTb.MaxLength = 50;
            this.UserNameTb.Name = "UserNameTb";
            this.UserNameTb.Size = new System.Drawing.Size(320, 32);
            this.UserNameTb.TabIndex = 9;
            this.UserNameTb.Text = "Email";
            // 
            // PassWordTb
            // 
            this.PassWordTb.Font = new System.Drawing.Font("Arial Rounded MT Bold", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PassWordTb.ForeColor = System.Drawing.Color.Black;
            this.PassWordTb.Location = new System.Drawing.Point(347, 556);
            this.PassWordTb.MaxLength = 50;
            this.PassWordTb.Name = "PassWordTb";
            this.PassWordTb.Size = new System.Drawing.Size(320, 32);
            this.PassWordTb.TabIndex = 10;
            this.PassWordTb.Text = "Password";
            // 
            // LoginBt
            // 
            this.LoginBt.BackColor = System.Drawing.Color.Transparent;
            this.LoginBt.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.LoginBt.Font = new System.Drawing.Font("Corbel", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LoginBt.ForeColor = System.Drawing.Color.White;
            this.LoginBt.Location = new System.Drawing.Point(420, 675);
            this.LoginBt.Name = "LoginBt";
            this.LoginBt.Size = new System.Drawing.Size(182, 50);
            this.LoginBt.TabIndex = 14;
            this.LoginBt.Text = "LOGIN";
            this.LoginBt.UseVisualStyleBackColor = false;
            this.LoginBt.Click += new System.EventHandler(this.LoginBt_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label1.Font = new System.Drawing.Font("Sans Serif Collection", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(328, 266);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(256, 109);
            this.label1.TabIndex = 18;
            this.label1.Text = "System Login";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkGray;
            this.BackgroundImage = global::FInalProject.Properties.Resources.Background_1_;
            this.ClientSize = new System.Drawing.Size(1023, 1021);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.LoginBt);
            this.Controls.Add(this.PassWordTb);
            this.Controls.Add(this.UserNameTb);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "SSS Login";
            this.Load += new System.EventHandler(this.Form1_Load_1);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox UserNameTb;
        private System.Windows.Forms.TextBox PassWordTb;
        private System.Windows.Forms.Button LoginBt;
        private System.Windows.Forms.Label label1;
    }
}

