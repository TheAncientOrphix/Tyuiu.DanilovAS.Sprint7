namespace Tyuiu.DanilovAS.Sprint7.Project.V8
{
    partial class FormHelp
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormHelp));
            labelInstruktion_DAS = new Label();
            SuspendLayout();
            // 
            // labelInstruktion_DAS
            // 
            labelInstruktion_DAS.BackColor = Color.DarkOrchid;
            labelInstruktion_DAS.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelInstruktion_DAS.ForeColor = SystemColors.Control;
            labelInstruktion_DAS.Location = new Point(0, 1);
            labelInstruktion_DAS.Name = "labelInstruktion_DAS";
            labelInstruktion_DAS.Size = new Size(605, 317);
            labelInstruktion_DAS.TabIndex = 0;
            labelInstruktion_DAS.Text = resources.GetString("labelInstruktion_DAS.Text");
            // 
            // FormHelp
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkOrchid;
            ClientSize = new Size(604, 318);
            Controls.Add(labelInstruktion_DAS);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormHelp";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Инструкция";
            ResumeLayout(false);
        }

        #endregion

        private Label labelInstruktion_DAS;
    }
}