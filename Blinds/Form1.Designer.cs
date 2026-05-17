namespace Blinds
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
            label1 = new Label();
            label2 = new Label();
            txtWidth = new TextBox();
            txtHeight = new TextBox();
            label3 = new Label();
            label4 = new Label();
            radAluminum = new RadioButton();
            radPlastic = new RadioButton();
            label5 = new Label();
            lblCost = new Label();
            label6 = new Label();
            btnCalc = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 26);
            label1.Name = "label1";
            label1.Size = new Size(52, 15);
            label1.TabIndex = 0;
            label1.Text = "Ширина";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(26, 62);
            label2.Name = "label2";
            label2.Size = new Size(45, 15);
            label2.TabIndex = 1;
            label2.Text = "Висота";
            // 
            // txtWidth
            // 
            txtWidth.Location = new Point(105, 18);
            txtWidth.Name = "txtWidth";
            txtWidth.Size = new Size(100, 23);
            txtWidth.TabIndex = 2;
            // 
            // txtHeight
            // 
            txtHeight.Location = new Point(105, 54);
            txtHeight.Name = "txtHeight";
            txtHeight.Size = new Size(100, 23);
            txtHeight.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(233, 26);
            label3.Name = "label3";
            label3.Size = new Size(22, 15);
            label3.TabIndex = 4;
            label3.Text = "см";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(233, 62);
            label4.Name = "label4";
            label4.Size = new Size(22, 15);
            label4.TabIndex = 5;
            label4.Text = "см";
            // 
            // radAluminum
            // 
            radAluminum.AutoSize = true;
            radAluminum.Checked = true;
            radAluminum.Location = new Point(26, 98);
            radAluminum.Name = "radAluminum";
            radAluminum.Size = new Size(79, 19);
            radAluminum.TabIndex = 6;
            radAluminum.TabStop = true;
            radAluminum.Text = "Алюміній";
            radAluminum.UseVisualStyleBackColor = true;
            // 
            // radPlastic
            // 
            radPlastic.AutoSize = true;
            radPlastic.Location = new Point(161, 98);
            radPlastic.Name = "radPlastic";
            radPlastic.Size = new Size(71, 19);
            radPlastic.TabIndex = 7;
            radPlastic.Text = "Пластик";
            radPlastic.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(26, 141);
            label5.Name = "label5";
            label5.Size = new Size(55, 15);
            label5.TabIndex = 8;
            label5.Text = "Вартість:";
            // 
            // lblCost
            // 
            lblCost.AutoSize = true;
            lblCost.Location = new Point(105, 141);
            lblCost.Name = "lblCost";
            lblCost.Size = new Size(28, 15);
            lblCost.TabIndex = 9;
            lblCost.Text = "0.00";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(161, 141);
            label6.Name = "label6";
            label6.Size = new Size(29, 15);
            label6.TabIndex = 10;
            label6.Text = "грн.";
            // 
            // btnCalc
            // 
            btnCalc.Location = new Point(26, 183);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(84, 23);
            btnCalc.TabIndex = 11;
            btnCalc.Text = "Обчислити";
            btnCalc.UseVisualStyleBackColor = true;
            btnCalc.Click += btnCalc_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(139, 183);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(75, 23);
            btnExit.TabIndex = 12;
            btnExit.Text = "Вихід";
            btnExit.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnExit);
            Controls.Add(btnCalc);
            Controls.Add(label6);
            Controls.Add(lblCost);
            Controls.Add(label5);
            Controls.Add(radPlastic);
            Controls.Add(radAluminum);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txtHeight);
            Controls.Add(txtWidth);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Жалюзі";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtWidth;
        private TextBox txtHeight;
        private Label label3;
        private Label label4;
        private RadioButton radAluminum;
        private RadioButton radPlastic;
        private Label label5;
        private Label lblCost;
        private Label label6;
        private Button btnCalc;
        private Button btnExit;
    }
}
