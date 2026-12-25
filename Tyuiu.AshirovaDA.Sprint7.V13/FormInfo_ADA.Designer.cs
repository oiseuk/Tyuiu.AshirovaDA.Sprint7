namespace Tyuiu.AshirovaDA.Sprint7.V13
{
    partial class FormInfo_ADA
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormInfo_ADA));
            labelInfo_ADA = new Label();
            labelGuide_ADA = new Label();
            buttonCloseInfo_ADA = new Button();
            SuspendLayout();
            // 
            // labelInfo_ADA
            // 
            labelInfo_ADA.AutoSize = true;
            labelInfo_ADA.Location = new Point(20, 20);
            labelInfo_ADA.Name = "labelInfo_ADA";
            labelInfo_ADA.Size = new Size(466, 300);
            labelInfo_ADA.TabIndex = 0;
            labelInfo_ADA.Text = resources.GetString("labelInfo_ADA.Text");
            // 
            // labelGuide_ADA
            // 
            labelGuide_ADA.AutoSize = true;
            labelGuide_ADA.Location = new Point(20, 320);
            labelGuide_ADA.Name = "labelGuide_ADA";
            labelGuide_ADA.Size = new Size(670, 225);
            labelGuide_ADA.TabIndex = 1;
            labelGuide_ADA.Text = resources.GetString("labelGuide_ADA.Text");
            // 
            // buttonCloseInfo_ADA
            // 
            buttonCloseInfo_ADA.Location = new Point(664, 20);
            buttonCloseInfo_ADA.Name = "buttonCloseInfo_ADA";
            buttonCloseInfo_ADA.Size = new Size(112, 34);
            buttonCloseInfo_ADA.TabIndex = 2;
            buttonCloseInfo_ADA.Text = "закрыть";
            buttonCloseInfo_ADA.UseVisualStyleBackColor = true;
            buttonCloseInfo_ADA.Click += this.buttonCloseInfo_ADA_Click;
            // 
            // FormInfo_ADA
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 574);
            Controls.Add(buttonCloseInfo_ADA);
            Controls.Add(labelGuide_ADA);
            Controls.Add(labelInfo_ADA);
            Name = "FormInfo_ADA";
            Text = "О программе";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelInfo_ADA;
        private Label labelGuide_ADA;
        private Button buttonCloseInfo_ADA;
    }
}