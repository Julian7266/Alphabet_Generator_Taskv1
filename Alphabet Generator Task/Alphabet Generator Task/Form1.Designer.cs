namespace Alphabet_Generator_Task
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
            this.btnAlphabet = new System.Windows.Forms.Button();
            this.btnAlpha = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.richTextBox1 = new System.Windows.Forms.TextBox();
            this.GetRandomColor = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnAlphabet
            // 
            this.btnAlphabet.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAlphabet.Location = new System.Drawing.Point(3, 12);
            this.btnAlphabet.Name = "btnAlphabet";
            this.btnAlphabet.Size = new System.Drawing.Size(217, 88);
            this.btnAlphabet.TabIndex = 0;
            this.btnAlphabet.Text = "Alphabet While Loop";
            this.btnAlphabet.UseVisualStyleBackColor = true;
            this.btnAlphabet.Click += new System.EventHandler(this.btnAlphabet_Click);
            // 
            // btnAlpha
            // 
            this.btnAlpha.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAlpha.Location = new System.Drawing.Point(3, 106);
            this.btnAlpha.Name = "btnAlpha";
            this.btnAlpha.Size = new System.Drawing.Size(217, 86);
            this.btnAlpha.TabIndex = 1;
            this.btnAlpha.Text = "Alphabet For Loop";
            this.btnAlpha.UseVisualStyleBackColor = true;
            this.btnAlpha.Click += new System.EventHandler(this.btnAlpha_Click);
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Location = new System.Drawing.Point(3, 284);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(217, 80);
            this.button3.TabIndex = 2;
            this.button3.Text = "Reset";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            this.button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.Location = new System.Drawing.Point(12, 464);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(191, 136);
            this.button4.TabIndex = 3;
            this.button4.Text = "Exit";
            this.button4.UseVisualStyleBackColor = true;
            // 
            // richTextBox1
            // 
            this.richTextBox1.Location = new System.Drawing.Point(248, 12);
            this.richTextBox1.Multiline = true;
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(1046, 588);
            this.richTextBox1.TabIndex = 4;
            // 
            // GetRandomColor
            // 
            this.GetRandomColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GetRandomColor.Location = new System.Drawing.Point(3, 198);
            this.GetRandomColor.Name = "GetRandomColor";
            this.GetRandomColor.Size = new System.Drawing.Size(217, 80);
            this.GetRandomColor.TabIndex = 5;
            this.GetRandomColor.Text = "Change Color";
            this.GetRandomColor.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.GetRandomColor.UseVisualStyleBackColor = true;
            this.GetRandomColor.Click += new System.EventHandler(this.GetRandomColor);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1325, 612);
            this.Controls.Add(this.GetRandomColor);
            this.Controls.Add(this.richTextBox1);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.btnAlpha);
            this.Controls.Add(this.btnAlphabet);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnAlphabet;
        private System.Windows.Forms.Button btnAlpha;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.TextBox richTextBox1;
        private System.Windows.Forms.Button GetRandomColor;
    }
}

