namespace AverageCalculator
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtNumbers;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblInstruction;
        private System.Windows.Forms.Label lblRangeInfo;
        private System.Windows.Forms.Label lblCountInfo;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            txtNumbers = new TextBox();
            lblResult = new Label();
            btnCalculate = new Button();
            btnClear = new Button();
            lblInstruction = new Label();
            lblRangeInfo = new Label();
            lblCountInfo = new Label();
            SuspendLayout();
            // 
            // txtNumbers
            // 
            txtNumbers.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtNumbers.Location = new Point(35, 69);
            txtNumbers.Margin = new Padding(4, 3, 4, 3);
            txtNumbers.Multiline = true;
            txtNumbers.Name = "txtNumbers";
            txtNumbers.Size = new Size(373, 69);
            txtNumbers.TabIndex = 1;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblResult.Location = new Point(35, 167);
            lblResult.Margin = new Padding(4, 0, 4, 0);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(145, 24);
            lblResult.TabIndex = 2;
            lblResult.Text = "Результат: ---";
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = Color.FromArgb(0, 192, 0);
            btnCalculate.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnCalculate.Location = new Point(35, 231);
            btnCalculate.Margin = new Padding(4, 3, 4, 3);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(175, 40);
            btnCalculate.TabIndex = 3;
            btnCalculate.Text = "Рассчитать";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.IndianRed;
            btnClear.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnClear.Location = new Point(233, 231);
            btnClear.Margin = new Padding(4, 3, 4, 3);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(175, 40);
            btnClear.TabIndex = 4;
            btnClear.Text = "Очистить";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // lblInstruction
            // 
            lblInstruction.AutoSize = true;
            lblInstruction.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblInstruction.Location = new Point(35, 23);
            lblInstruction.Margin = new Padding(4, 0, 4, 0);
            lblInstruction.Name = "lblInstruction";
            lblInstruction.Size = new Size(252, 15);
            lblInstruction.TabIndex = 0;
            lblInstruction.Text = "Введите числа через запятую или пробел:";
            // 
            // lblRangeInfo
            // 
            lblRangeInfo.AutoSize = true;
            lblRangeInfo.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Italic, GraphicsUnit.Point, 204);
            lblRangeInfo.ForeColor = Color.Blue;
            lblRangeInfo.Location = new Point(35, 44);
            lblRangeInfo.Margin = new Padding(4, 0, 4, 0);
            lblRangeInfo.Name = "lblRangeInfo";
            lblRangeInfo.Size = new Size(161, 13);
            lblRangeInfo.TabIndex = 5;
            lblRangeInfo.Text = "* Допустимые числа: от 1 до 5";
            // 
            // lblCountInfo
            // 
            lblCountInfo.AutoSize = true;
            lblCountInfo.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblCountInfo.Location = new Point(35, 195);
            lblCountInfo.Margin = new Padding(4, 0, 4, 0);
            lblCountInfo.Name = "lblCountInfo";
            lblCountInfo.Size = new Size(0, 15);
            lblCountInfo.TabIndex = 6;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(448, 306);
            Controls.Add(lblCountInfo);
            Controls.Add(lblRangeInfo);
            Controls.Add(btnClear);
            Controls.Add(btnCalculate);
            Controls.Add(lblResult);
            Controls.Add(txtNumbers);
            Controls.Add(lblInstruction);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Калькулятор среднего балла (1-5)";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}