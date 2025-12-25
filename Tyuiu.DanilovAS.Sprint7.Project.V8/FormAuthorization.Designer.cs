namespace Tyuiu.DanilovAS.Sprint7.Project.V8
{
    partial class FormAuthorization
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
            button1 = new Button();
            button2 = new Button();
            textBoxLogin_DAS = new TextBox();
            textBoxPassword_DAS = new TextBox();
            label2 = new Label();
            label3 = new Label();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button1.Location = new Point(107, 182);
            button1.Name = "button1";
            button1.Size = new Size(155, 58);
            button1.TabIndex = 0;
            button1.Text = "Enter";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(62, 255);
            button2.Name = "button2";
            button2.Size = new Size(241, 35);
            button2.TabIndex = 1;
            button2.Text = "Войти как гость";
            button2.UseVisualStyleBackColor = true;
            // 
            // textBoxLogin_DAS
            // 
            textBoxLogin_DAS.BackColor = SystemColors.Control;
            textBoxLogin_DAS.Location = new Point(47, 50);
            textBoxLogin_DAS.Multiline = true;
            textBoxLogin_DAS.Name = "textBoxLogin_DAS";
            textBoxLogin_DAS.Size = new Size(291, 35);
            textBoxLogin_DAS.TabIndex = 2;
            // 
            // textBoxPassword_DAS
            // 
            textBoxPassword_DAS.Location = new Point(47, 131);
            textBoxPassword_DAS.Multiline = true;
            textBoxPassword_DAS.Name = "textBoxPassword_DAS";
            textBoxPassword_DAS.Size = new Size(291, 35);
            textBoxPassword_DAS.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label2.ForeColor = SystemColors.Control;
            label2.Location = new Point(47, 15);
            label2.Name = "label2";
            label2.Size = new Size(78, 32);
            label2.TabIndex = 5;
            label2.Text = "Login";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label3.ForeColor = SystemColors.Control;
            label3.Location = new Point(47, 96);
            label3.Name = "label3";
            label3.Size = new Size(122, 32);
            label3.TabIndex = 6;
            label3.Text = "Password";
            // 
            // panel1
            // 
            panel1.BackColor = Color.RoyalBlue;
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(textBoxPassword_DAS);
            panel1.Controls.Add(textBoxLogin_DAS);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Location = new Point(-5, -2);
            panel1.Name = "panel1";
            panel1.Size = new Size(365, 433);
            panel1.TabIndex = 0;
            // 
            // FormAuthorization
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(356, 307);
            Controls.Add(panel1);
            Name = "FormAuthorization";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Авторизация";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private Button button2;
        private TextBox textBoxLogin_DAS;
        private TextBox textBoxPassword_DAS;
        private Label label2;
        private Label label3;
        private Panel panel1;
    }
}