namespace Tyuiu.PestrikovDD.Sprint7
{
    partial class FormAbout_PDD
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
            labelTitle = new Label();
            labelInfo = new Label();
            buttonOK_PDD = new Button();
            pictureBox1 = new PictureBox();
            labelVersion = new Label();
            labelAuthor = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelTitle.Location = new Point(160, 31);
            labelTitle.Margin = new Padding(4, 0, 4, 0);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(489, 29);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Оптовая база - Управление товарами";
            // 
            // labelInfo
            // 
            labelInfo.Location = new Point(160, 92);
            labelInfo.Margin = new Padding(4, 0, 4, 0);
            labelInfo.Name = "labelInfo";
            labelInfo.Size = new Size(333, 123);
            labelInfo.TabIndex = 1;
            labelInfo.Text = "Программа для управления товарами на оптовой базе. Позволяет добавлять, редактировать, удалять товары, а также выполнять поиск и сортировку.";
            // 
            // buttonOK_PDD
            // 
            buttonOK_PDD.Location = new Point(393, 308);
            buttonOK_PDD.Margin = new Padding(4, 5, 4, 5);
            buttonOK_PDD.Name = "buttonOK_PDD";
            buttonOK_PDD.Size = new Size(100, 46);
            buttonOK_PDD.TabIndex = 2;
            buttonOK_PDD.Text = "OK";
            buttonOK_PDD.UseVisualStyleBackColor = true;
            buttonOK_PDD.Click += ButtonOK_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(27, 31);
            pictureBox1.Margin = new Padding(4, 5, 4, 5);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(107, 123);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // labelVersion
            // 
            labelVersion.AutoSize = true;
            labelVersion.Location = new Point(160, 231);
            labelVersion.Margin = new Padding(4, 0, 4, 0);
            labelVersion.Name = "labelVersion";
            labelVersion.Size = new Size(96, 20);
            labelVersion.TabIndex = 4;
            labelVersion.Text = "Версия: 1.0.0";
            // 
            // labelAuthor
            // 
            labelAuthor.AutoSize = true;
            labelAuthor.Location = new Point(160, 262);
            labelAuthor.Margin = new Padding(4, 0, 4, 0);
            labelAuthor.Name = "labelAuthor";
            labelAuthor.Size = new Size(138, 20);
            labelAuthor.TabIndex = 5;
            labelAuthor.Text = "Автор: PestrikovDD";
            // 
            // FormAbout_PDD
            // 
            AcceptButton = buttonOK_PDD;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(732, 385);
            Controls.Add(labelAuthor);
            Controls.Add(labelVersion);
            Controls.Add(pictureBox1);
            Controls.Add(buttonOK_PDD);
            Controls.Add(labelInfo);
            Controls.Add(labelTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAbout_PDD";
            StartPosition = FormStartPosition.CenterParent;
            Text = "О программе";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelInfo;
        private System.Windows.Forms.Button buttonOK_PDD;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label labelVersion;
        private System.Windows.Forms.Label labelAuthor;
    }
}