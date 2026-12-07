using System.Drawing;
using System.Windows.Forms;

namespace demo_exc
{
    partial class CaptchaForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label labelTitle;
        private Label labelInstruction;
        private Label labelFragments;
        private Label labelAssembly;
        private PictureBox pictureBoxPart1;
        private PictureBox pictureBoxPart2;
        private PictureBox pictureBoxPart3;
        private PictureBox pictureBoxPart4;
        private Panel panelAssembly;
        private Button buttonCheckCaptcha;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            if (disposing)
            {
                foreach (PictureBox pictureBox in GetPictureBoxes())
                {
                    if (pictureBox.Image != null)
                    {
                        pictureBox.Image.Dispose();
                    }
                }
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.labelTitle = new Label();
            this.labelInstruction = new Label();
            this.labelFragments = new Label();
            this.labelAssembly = new Label();
            this.pictureBoxPart1 = new PictureBox();
            this.pictureBoxPart2 = new PictureBox();
            this.pictureBoxPart3 = new PictureBox();
            this.pictureBoxPart4 = new PictureBox();
            this.panelAssembly = new Panel();
            this.buttonCheckCaptcha = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPart1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPart2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPart3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPart4)).BeginInit();
            this.SuspendLayout();
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
            this.labelTitle.ForeColor = Color.FromArgb(35, 45, 55);
            this.labelTitle.Location = new Point(38, 24);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new Size(261, 37);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "Проверка капчи";
            // 
            // labelInstruction
            // 
            this.labelInstruction.AutoSize = true;
            this.labelInstruction.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            this.labelInstruction.ForeColor = Color.FromArgb(85, 92, 101);
            this.labelInstruction.Location = new Point(42, 76);
            this.labelInstruction.Name = "labelInstruction";
            this.labelInstruction.Size = new Size(488, 19);
            this.labelInstruction.TabIndex = 1;
            this.labelInstruction.Text = "Соберите фотографию: нажимайте фрагменты в правильном порядке.";
            // 
            // labelFragments
            // 
            this.labelFragments.AutoSize = true;
            this.labelFragments.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            this.labelFragments.ForeColor = Color.FromArgb(35, 45, 55);
            this.labelFragments.Location = new Point(42, 143);
            this.labelFragments.Name = "labelFragments";
            this.labelFragments.Size = new Size(94, 19);
            this.labelFragments.TabIndex = 2;
            this.labelFragments.Text = "ФРАГМЕНТЫ";
            // 
            // labelAssembly
            // 
            this.labelAssembly.AutoSize = true;
            this.labelAssembly.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            this.labelAssembly.ForeColor = Color.FromArgb(35, 45, 55);
            this.labelAssembly.Location = new Point(620, 143);
            this.labelAssembly.Name = "labelAssembly";
            this.labelAssembly.Size = new Size(148, 19);
            this.labelAssembly.TabIndex = 3;
            this.labelAssembly.Text = "ОБЛАСТЬ СБОРКИ";
            // 
            // pictureBoxPart1
            // 
            this.pictureBoxPart1.BackColor = Color.White;
            this.pictureBoxPart1.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBoxPart1.Location = new Point(42, 175);
            this.pictureBoxPart1.Name = "pictureBoxPart1";
            this.pictureBoxPart1.Size = new Size(100, 100);
            this.pictureBoxPart1.SizeMode = PictureBoxSizeMode.Zoom;
            this.pictureBoxPart1.TabIndex = 4;
            this.pictureBoxPart1.Tag = 1;
            this.pictureBoxPart1.TabStop = false;
            // 
            // pictureBoxPart2
            // 
            this.pictureBoxPart2.BackColor = Color.White;
            this.pictureBoxPart2.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBoxPart2.Location = new Point(160, 175);
            this.pictureBoxPart2.Name = "pictureBoxPart2";
            this.pictureBoxPart2.Size = new Size(100, 100);
            this.pictureBoxPart2.SizeMode = PictureBoxSizeMode.Zoom;
            this.pictureBoxPart2.TabIndex = 5;
            this.pictureBoxPart2.Tag = 2;
            this.pictureBoxPart2.TabStop = false;
            // 
            // pictureBoxPart3
            // 
            this.pictureBoxPart3.BackColor = Color.White;
            this.pictureBoxPart3.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBoxPart3.Location = new Point(42, 295);
            this.pictureBoxPart3.Name = "pictureBoxPart3";
            this.pictureBoxPart3.Size = new Size(100, 100);
            this.pictureBoxPart3.SizeMode = PictureBoxSizeMode.Zoom;
            this.pictureBoxPart3.TabIndex = 6;
            this.pictureBoxPart3.Tag = 3;
            this.pictureBoxPart3.TabStop = false;
            // 
            // pictureBoxPart4
            // 
            this.pictureBoxPart4.BackColor = Color.White;
            this.pictureBoxPart4.BorderStyle = BorderStyle.FixedSingle;
            this.pictureBoxPart4.Location = new Point(160, 295);
            this.pictureBoxPart4.Name = "pictureBoxPart4";
            this.pictureBoxPart4.Size = new Size(100, 100);
            this.pictureBoxPart4.SizeMode = PictureBoxSizeMode.Zoom;
            this.pictureBoxPart4.TabIndex = 7;
            this.pictureBoxPart4.Tag = 4;
            this.pictureBoxPart4.TabStop = false;
            // 
            // panelAssembly
            // 
            this.panelAssembly.BackColor = Color.LightGray;
            this.panelAssembly.BorderStyle = BorderStyle.FixedSingle;
            this.panelAssembly.Location = new Point(620, 175);
            this.panelAssembly.Name = "panelAssembly";
            this.panelAssembly.Size = new Size(202, 202);
            this.panelAssembly.TabIndex = 8;
            // 
            // buttonCheckCaptcha
            // 
            this.buttonCheckCaptcha.BackColor = Color.FromArgb(43, 107, 85);
            this.buttonCheckCaptcha.FlatAppearance.BorderSize = 0;
            this.buttonCheckCaptcha.FlatStyle = FlatStyle.Flat;
            this.buttonCheckCaptcha.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            this.buttonCheckCaptcha.ForeColor = Color.White;
            this.buttonCheckCaptcha.Location = new Point(620, 405);
            this.buttonCheckCaptcha.Name = "buttonCheckCaptcha";
            this.buttonCheckCaptcha.Size = new Size(202, 44);
            this.buttonCheckCaptcha.TabIndex = 9;
            this.buttonCheckCaptcha.Text = "Проверить капчу";
            this.buttonCheckCaptcha.UseVisualStyleBackColor = false;
            this.buttonCheckCaptcha.Click += new System.EventHandler(this.buttonCheckCaptcha_Click);
            // 
            // CaptchaForm
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(246, 247, 244);
            this.ClientSize = new Size(880, 500);
            this.Controls.Add(this.buttonCheckCaptcha);
            this.Controls.Add(this.panelAssembly);
            this.Controls.Add(this.pictureBoxPart4);
            this.Controls.Add(this.pictureBoxPart3);
            this.Controls.Add(this.pictureBoxPart2);
            this.Controls.Add(this.pictureBoxPart1);
            this.Controls.Add(this.labelAssembly);
            this.Controls.Add(this.labelFragments);
            this.Controls.Add(this.labelInstruction);
            this.Controls.Add(this.labelTitle);
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "CaptchaForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Книжный магазин — капча";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPart1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPart2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPart3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPart4)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
