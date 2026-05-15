namespace lab10
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.rbRow = new System.Windows.Forms.RadioButton();
            this.rbColumn = new System.Windows.Forms.RadioButton();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.rtbOutput = new System.Windows.Forms.RichTextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // rbRow (В рядок)
            // 
            this.rbRow.AutoSize = true;
            this.rbRow.Location = new System.Drawing.Point(15, 30);
            this.rbRow.Name = "rbRow";
            this.rbRow.Size = new System.Drawing.Size(100, 24);
            this.rbRow.TabIndex = 0;
            this.rbRow.TabStop = true;
            this.rbRow.Text = "В рядок";
            this.rbRow.UseVisualStyleBackColor = true;
            // 
            // rbColumn (В стовпець)
            // 
            this.rbColumn.AutoSize = true;
            this.rbColumn.Checked = true;
            this.rbColumn.Location = new System.Drawing.Point(15, 65);
            this.rbColumn.Name = "rbColumn";
            this.rbColumn.Size = new System.Drawing.Size(120, 24);
            this.rbColumn.TabIndex = 1;
            this.rbColumn.TabStop = true;
            this.rbColumn.Text = "В стовпець";
            this.rbColumn.UseVisualStyleBackColor = true;
            // 
            // btnGenerate
            // 
            this.btnGenerate.Location = new System.Drawing.Point(20, 150);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(160, 45);
            this.btnGenerate.TabIndex = 2;
            this.btnGenerate.Text = "Згенерувати";
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // rtbOutput
            // 
            this.rtbOutput.Location = new System.Drawing.Point(210, 25);
            this.rtbOutput.Name = "rtbOutput";
            this.rtbOutput.Size = new System.Drawing.Size(350, 220);
            this.rtbOutput.TabIndex = 3;
            this.rtbOutput.Text = "";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rbRow);
            this.groupBox1.Controls.Add(this.rbColumn);
            this.groupBox1.Location = new System.Drawing.Point(20, 25);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(170, 110);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Стиль абзаців";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 270);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.rtbOutput);
            this.Controls.Add(this.btnGenerate);
            this.Name = "Form1";
            this.Text = "Lab 10";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.RadioButton rbRow;
        private System.Windows.Forms.RadioButton rbColumn;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.RichTextBox rtbOutput;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}