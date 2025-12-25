namespace Tyuiu.DanilovAS.Sprint7.Project.V8
{
    partial class FormAbout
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAbout));
            pictureBox1 = new PictureBox();
            buttonOK_DAS = new Button();
            labelInfo_DAS = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(211, 244);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // buttonOK_DAS
            // 
            buttonOK_DAS.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonOK_DAS.Location = new Point(548, 229);
            buttonOK_DAS.Name = "buttonOK_DAS";
            buttonOK_DAS.Size = new Size(86, 29);
            buttonOK_DAS.TabIndex = 1;
            buttonOK_DAS.Text = "OK";
            buttonOK_DAS.UseVisualStyleBackColor = true;
            buttonOK_DAS.Click += buttonOK_DAS_Click;
            // 
            // labelInfo_DAS
            // 
            labelInfo_DAS.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelInfo_DAS.AutoSize = true;
            labelInfo_DAS.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelInfo_DAS.Location = new Point(247, 12);
            labelInfo_DAS.Name = "labelInfo_DAS";
            labelInfo_DAS.Size = new Size(387, 180);
            labelInfo_DAS.TabIndex = 2;
            labelInfo_DAS.Text = resources.GetString("labelInfo_DAS.Text");
            // 
            // FormAbout
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(646, 270);
            Controls.Add(labelInfo_DAS);
            Controls.Add(buttonOK_DAS);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAbout";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Справка";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Button buttonOK_DAS;
        private Label labelInfo_DAS;
    }
}