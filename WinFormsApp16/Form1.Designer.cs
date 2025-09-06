namespace WinFormsApp16
{
    partial class Form1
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
            textBoxS = new TextBox();
            textBoxS1 = new TextBox();
            textBoxS2 = new TextBox();
            button1 = new Button();
            labelResult = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // textBoxS
            // 
            textBoxS.Location = new Point(12, 31);
            textBoxS.Multiline = true;
            textBoxS.Name = "textBoxS";
            textBoxS.Size = new Size(165, 89);
            textBoxS.TabIndex = 0;
            textBoxS.TextChanged += textBoxS_TextChanged;
            // 
            // textBoxS1
            // 
            textBoxS1.Location = new Point(183, 31);
            textBoxS1.Multiline = true;
            textBoxS1.Name = "textBoxS1";
            textBoxS1.Size = new Size(165, 89);
            textBoxS1.TabIndex = 1;
            textBoxS1.TextChanged += textBoxS1_TextChanged;
            // 
            // textBoxS2
            // 
            textBoxS2.Location = new Point(354, 31);
            textBoxS2.Multiline = true;
            textBoxS2.Name = "textBoxS2";
            textBoxS2.Size = new Size(165, 89);
            textBoxS2.TabIndex = 2;
            textBoxS2.TextChanged += textBoxS2_TextChanged;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button1.Location = new Point(525, 31);
            button1.Name = "button1";
            button1.Size = new Size(137, 89);
            button1.TabIndex = 3;
            button1.Text = "Замінити";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Font = new Font("Segoe UI", 14F);
            labelResult.Location = new Point(12, 135);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(44, 25);
            labelResult.TabIndex = 4;
            labelResult.Text = "____";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 13);
            label1.Name = "label1";
            label1.Size = new Size(24, 15);
            label1.TabIndex = 5;
            label1.Text = "S =";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(183, 13);
            label2.Name = "label2";
            label2.Size = new Size(30, 15);
            label2.TabIndex = 6;
            label2.Text = "S1 =";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(354, 13);
            label3.Name = "label3";
            label3.Size = new Size(30, 15);
            label3.TabIndex = 7;
            label3.Text = "S2 =";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(664, 178);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(labelResult);
            Controls.Add(button1);
            Controls.Add(textBoxS2);
            Controls.Add(textBoxS1);
            Controls.Add(textBoxS);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxS;
        private TextBox textBoxS1;
        private TextBox textBoxS2;
        private Button button1;
        private Label labelResult;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
