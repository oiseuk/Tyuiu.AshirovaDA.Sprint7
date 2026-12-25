namespace Tyuiu.AshirovaDA.Sprint7.V13
{
    partial class FormMenu_ADA
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelTitle_ADA = new Label();
            buttonOpenMenu_ADA = new Button();
            buttonInfoMenu_ADA = new Button();
            SuspendLayout();
            // 
            // labelTitle_ADA
            // 
            labelTitle_ADA.AutoSize = true;
            labelTitle_ADA.Font = new Font("Segoe UI Black", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelTitle_ADA.Location = new Point(258, 44);
            labelTitle_ADA.Name = "labelTitle_ADA";
            labelTitle_ADA.Size = new Size(287, 48);
            labelTitle_ADA.TabIndex = 0;
            labelTitle_ADA.Text = "Главное меню";
            // 
            // buttonOpenMenu_ADA
            // 
            buttonOpenMenu_ADA.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonOpenMenu_ADA.Location = new Point(94, 297);
            buttonOpenMenu_ADA.Name = "buttonOpenMenu_ADA";
            buttonOpenMenu_ADA.Size = new Size(158, 74);
            buttonOpenMenu_ADA.TabIndex = 1;
            buttonOpenMenu_ADA.Text = "открыть файл";
            buttonOpenMenu_ADA.UseVisualStyleBackColor = true;
            buttonOpenMenu_ADA.Click += buttonOpenMenu_ADA_Click;
            // 
            // buttonInfoMenu_ADA
            // 
            buttonInfoMenu_ADA.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonInfoMenu_ADA.Location = new Point(517, 297);
            buttonInfoMenu_ADA.Name = "buttonInfoMenu_ADA";
            buttonInfoMenu_ADA.Size = new Size(137, 74);
            buttonInfoMenu_ADA.TabIndex = 2;
            buttonInfoMenu_ADA.Text = "?";
            buttonInfoMenu_ADA.UseVisualStyleBackColor = true;
            buttonInfoMenu_ADA.Click += buttonInfoMenu_ADA_Click;
            // 
            // FormMenu_ADA
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonInfoMenu_ADA);
            Controls.Add(buttonOpenMenu_ADA);
            Controls.Add(labelTitle_ADA);
            Name = "FormMenu_ADA";
            Text = "Спринт 7 | Вариант 13 | География | Аширова Д.А.";
            Load += Form1_Load_1;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle_ADA;
        private Button buttonOpenMenu_ADA;
        private Button buttonInfoMenu_ADA;
    }
}
