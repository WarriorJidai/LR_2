namespace LR_2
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
            this.buttonInputSize = new System.Windows.Forms.Button();
            this.buttonAuto = new System.Windows.Forms.Button();
            this.buttonLoad = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // buttonInputSize
            // 
            this.buttonInputSize.Location = new System.Drawing.Point(113, 38);
            this.buttonInputSize.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonInputSize.Name = "buttonInputSize";
            this.buttonInputSize.Size = new System.Drawing.Size(225, 62);
            this.buttonInputSize.TabIndex = 0;
            this.buttonInputSize.Text = "Ввести розміри";
            this.buttonInputSize.UseVisualStyleBackColor = true;
            this.buttonInputSize.Click += new System.EventHandler(this.buttonInputSize_Click);
            // 
            // buttonAuto
            // 
            this.buttonAuto.Location = new System.Drawing.Point(113, 128);
            this.buttonAuto.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonAuto.Name = "buttonAuto";
            this.buttonAuto.Size = new System.Drawing.Size(225, 62);
            this.buttonAuto.TabIndex = 1;
            this.buttonAuto.Text = "Автоматична генерація";
            this.buttonAuto.UseVisualStyleBackColor = true;
            this.buttonAuto.Click += new System.EventHandler(this.buttonAuto_Click);
            // 
            // buttonLoad
            // 
            this.buttonLoad.Location = new System.Drawing.Point(113, 219);
            this.buttonLoad.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonLoad.Name = "buttonLoad";
            this.buttonLoad.Size = new System.Drawing.Size(225, 62);
            this.buttonLoad.TabIndex = 2;
            this.buttonLoad.Text = "Завантажити з файлу";
            this.buttonLoad.UseVisualStyleBackColor = true;
            this.buttonLoad.Click += new System.EventHandler(this.buttonLoad_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(443, 325);
            this.Controls.Add(this.buttonInputSize);
            this.Controls.Add(this.buttonAuto);
            this.Controls.Add(this.buttonLoad);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Form1";
            this.Text = "Matrix App";
            this.ResumeLayout(false);

        }
        #endregion

        private System.Windows.Forms.Button buttonInputSize;
        private System.Windows.Forms.Button buttonAuto;
        private System.Windows.Forms.Button buttonLoad;
    }

}