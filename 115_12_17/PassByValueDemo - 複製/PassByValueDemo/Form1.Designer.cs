namespace PassByValueDemo
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label originalValueLabel;
        private System.Windows.Forms.TextBox originalValueTextBox;
        private System.Windows.Forms.Label modifiedValueLabel;
        private System.Windows.Forms.Label modifiedValueOutputLabel;
        private System.Windows.Forms.Button startButton;
        private System.Windows.Forms.Label modifyingValueLabel;
        private System.Windows.Forms.Label valueContentLabel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.originalValueLabel = new System.Windows.Forms.Label();
            this.originalValueTextBox = new System.Windows.Forms.TextBox();
            this.modifiedValueLabel = new System.Windows.Forms.Label();
            this.modifiedValueOutputLabel = new System.Windows.Forms.Label();
            this.startButton = new System.Windows.Forms.Button();
            this.modifyingValueLabel = new System.Windows.Forms.Label();
            this.valueContentLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // originalValueLabel
            // 
            this.originalValueLabel.AutoSize = true;
            this.originalValueLabel.Location = new System.Drawing.Point(40, 35);
            this.originalValueLabel.Name = "originalValueLabel";
            this.originalValueLabel.Size = new System.Drawing.Size(98, 18);
            this.originalValueLabel.TabIndex = 0;
            this.originalValueLabel.Text = "原本的值：";
            // 
            // originalValueTextBox
            // 
            this.originalValueTextBox.Location = new System.Drawing.Point(150, 32);
            this.originalValueTextBox.Name = "originalValueTextBox";
            this.originalValueTextBox.Size = new System.Drawing.Size(280, 29);
            this.originalValueTextBox.TabIndex = 1;
            // 
            // modifiedValueLabel
            // 
            this.modifiedValueLabel.AutoSize = true;
            this.modifiedValueLabel.Location = new System.Drawing.Point(40, 80);
            this.modifiedValueLabel.Name = "modifiedValueLabel";
            this.modifiedValueLabel.Size = new System.Drawing.Size(134, 18);
            this.modifiedValueLabel.TabIndex = 2;
            this.modifiedValueLabel.Text = "修改過後的值：";
            // 
            // modifiedValueOutputLabel
            // 
            this.modifiedValueOutputLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.modifiedValueOutputLabel.Location = new System.Drawing.Point(180, 79);
            this.modifiedValueOutputLabel.Name = "modifiedValueOutputLabel";
            this.modifiedValueOutputLabel.Size = new System.Drawing.Size(280, 23);
            this.modifiedValueOutputLabel.TabIndex = 3;
            this.modifiedValueOutputLabel.Click += new System.EventHandler(this.modifiedValueOutputLabel_Click);
            // 
            // startButton
            // 
            this.startButton.Location = new System.Drawing.Point(190, 170);
            this.startButton.Name = "startButton";
            this.startButton.Size = new System.Drawing.Size(100, 30);
            this.startButton.TabIndex = 6;
            this.startButton.Text = "開始";
            this.startButton.UseVisualStyleBackColor = true;
            // 
            // modifyingValueLabel
            // 
            this.modifyingValueLabel.AutoSize = true;
            this.modifyingValueLabel.Location = new System.Drawing.Point(40, 125);
            this.modifyingValueLabel.Name = "modifyingValueLabel";
            this.modifyingValueLabel.Size = new System.Drawing.Size(98, 18);
            this.modifyingValueLabel.TabIndex = 4;
            this.modifyingValueLabel.Text = "修改中的值";
            // 
            // valueContentLabel
            // 
            this.valueContentLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.valueContentLabel.Location = new System.Drawing.Point(167, 120);
            this.valueContentLabel.Name = "valueContentLabel";
            this.valueContentLabel.Size = new System.Drawing.Size(280, 23);
            this.valueContentLabel.TabIndex = 5;
            this.valueContentLabel.Click += new System.EventHandler(this.valueContentLabel_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 230);
            this.Controls.Add(this.startButton);
            this.Controls.Add(this.valueContentLabel);
            this.Controls.Add(this.modifyingValueLabel);
            this.Controls.Add(this.modifiedValueOutputLabel);
            this.Controls.Add(this.modifiedValueLabel);
            this.Controls.Add(this.originalValueTextBox);
            this.Controls.Add(this.originalValueLabel);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "傳值示範";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
