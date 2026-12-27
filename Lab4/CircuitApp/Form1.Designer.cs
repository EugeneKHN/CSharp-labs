namespace CircuitApp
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
            this.addGroupBox = new System.Windows.Forms.GroupBox();
            this.typeLabel = new System.Windows.Forms.Label();
            this.typeComboBox = new System.Windows.Forms.ComboBox();
            this.nameLabel = new System.Windows.Forms.Label();
            this.nameTextBox = new System.Windows.Forms.TextBox();
            this.valueLabel = new System.Windows.Forms.Label();
            this.valueTextBox = new System.Windows.Forms.TextBox();
            this.unitLabel = new System.Windows.Forms.Label();
            this.addButton = new System.Windows.Forms.Button();
            this.listGroupBox = new System.Windows.Forms.GroupBox();
            this.elementsListBox = new System.Windows.Forms.ListBox();
            this.removeButton = new System.Windows.Forms.Button();
            this.calculateGroupBox = new System.Windows.Forms.GroupBox();
            this.frequencyLabel = new System.Windows.Forms.Label();
            this.frequencyTextBox = new System.Windows.Forms.TextBox();
            this.seriesRadioButton = new System.Windows.Forms.RadioButton();
            this.parallelRadioButton = new System.Windows.Forms.RadioButton();
            this.calculateButton = new System.Windows.Forms.Button();
            this.resultLabel = new System.Windows.Forms.Label();
            this.infoGroupBox = new System.Windows.Forms.GroupBox();
            this.infoLabel = new System.Windows.Forms.Label();
            this.addGroupBox.SuspendLayout();
            this.listGroupBox.SuspendLayout();
            this.calculateGroupBox.SuspendLayout();
            this.infoGroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // addGroupBox
            // 
            this.addGroupBox.Controls.Add(this.typeLabel);
            this.addGroupBox.Controls.Add(this.typeComboBox);
            this.addGroupBox.Controls.Add(this.nameLabel);
            this.addGroupBox.Controls.Add(this.nameTextBox);
            this.addGroupBox.Controls.Add(this.valueLabel);
            this.addGroupBox.Controls.Add(this.valueTextBox);
            this.addGroupBox.Controls.Add(this.unitLabel);
            this.addGroupBox.Controls.Add(this.addButton);
            this.addGroupBox.Location = new System.Drawing.Point(12, 12);
            this.addGroupBox.Name = "addGroupBox";
            this.addGroupBox.Size = new System.Drawing.Size(330, 190);
            this.addGroupBox.TabIndex = 0;
            this.addGroupBox.Text = "Новий елемент";
            this.addGroupBox.TabStop = false;
            // 
            // typeLabel
            // 
            this.typeLabel.Location = new System.Drawing.Point(15, 36);
            this.typeLabel.Name = "typeLabel";
            this.typeLabel.Size = new System.Drawing.Size(80, 24);
            this.typeLabel.TabIndex = 1;
            this.typeLabel.Text = "Тип:";
            // 
            // typeComboBox
            // 
            this.typeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.typeComboBox.Items.AddRange(new object[] {
            "Резистор",
            "Конденсатор",
            "Котушка індуктивності"});
            this.typeComboBox.Location = new System.Drawing.Point(100, 32);
            this.typeComboBox.Name = "typeComboBox";
            this.typeComboBox.Size = new System.Drawing.Size(210, 25);
            this.typeComboBox.TabIndex = 2;
            this.typeComboBox.SelectedIndexChanged += new System.EventHandler(this.typeComboBox_SelectedIndexChanged);
            // 
            // nameLabel
            // 
            this.nameLabel.Location = new System.Drawing.Point(15, 72);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Size = new System.Drawing.Size(80, 24);
            this.nameLabel.TabIndex = 3;
            this.nameLabel.Text = "Назва:";
            // 
            // nameTextBox
            // 
            this.nameTextBox.Location = new System.Drawing.Point(100, 68);
            this.nameTextBox.Name = "nameTextBox";
            this.nameTextBox.Size = new System.Drawing.Size(210, 25);
            this.nameTextBox.TabIndex = 4;
            // 
            // valueLabel
            // 
            this.valueLabel.Location = new System.Drawing.Point(15, 108);
            this.valueLabel.Name = "valueLabel";
            this.valueLabel.Size = new System.Drawing.Size(80, 24);
            this.valueLabel.TabIndex = 5;
            this.valueLabel.Text = "Номінал:";
            // 
            // valueTextBox
            // 
            this.valueTextBox.Location = new System.Drawing.Point(100, 104);
            this.valueTextBox.Name = "valueTextBox";
            this.valueTextBox.Size = new System.Drawing.Size(150, 25);
            this.valueTextBox.TabIndex = 6;
            // 
            // unitLabel
            // 
            this.unitLabel.Location = new System.Drawing.Point(256, 108);
            this.unitLabel.Name = "unitLabel";
            this.unitLabel.Size = new System.Drawing.Size(54, 24);
            this.unitLabel.TabIndex = 7;
            this.unitLabel.Text = "Ом";
            // 
            // addButton
            // 
            this.addButton.UseVisualStyleBackColor = true;
            this.addButton.Location = new System.Drawing.Point(100, 144);
            this.addButton.Name = "addButton";
            this.addButton.Size = new System.Drawing.Size(210, 32);
            this.addButton.TabIndex = 8;
            this.addButton.Text = "Додати";
            this.addButton.Click += new System.EventHandler(this.addButton_Click);
            // 
            // listGroupBox
            // 
            this.listGroupBox.Controls.Add(this.elementsListBox);
            this.listGroupBox.Controls.Add(this.removeButton);
            this.listGroupBox.Location = new System.Drawing.Point(354, 12);
            this.listGroupBox.Name = "listGroupBox";
            this.listGroupBox.Size = new System.Drawing.Size(370, 190);
            this.listGroupBox.TabIndex = 9;
            this.listGroupBox.Text = "Елементи кола";
            this.listGroupBox.TabStop = false;
            // 
            // elementsListBox
            // 
            this.elementsListBox.FormattingEnabled = true;
            this.elementsListBox.IntegralHeight = false;
            this.elementsListBox.Location = new System.Drawing.Point(15, 30);
            this.elementsListBox.Name = "elementsListBox";
            this.elementsListBox.Size = new System.Drawing.Size(340, 106);
            this.elementsListBox.TabIndex = 10;
            this.elementsListBox.SelectedIndexChanged += new System.EventHandler(this.elementsListBox_SelectedIndexChanged);
            // 
            // removeButton
            // 
            this.removeButton.UseVisualStyleBackColor = true;
            this.removeButton.Location = new System.Drawing.Point(15, 144);
            this.removeButton.Name = "removeButton";
            this.removeButton.Size = new System.Drawing.Size(340, 32);
            this.removeButton.TabIndex = 11;
            this.removeButton.Text = "Видалити вибраний";
            this.removeButton.Click += new System.EventHandler(this.removeButton_Click);
            // 
            // calculateGroupBox
            // 
            this.calculateGroupBox.Controls.Add(this.frequencyLabel);
            this.calculateGroupBox.Controls.Add(this.frequencyTextBox);
            this.calculateGroupBox.Controls.Add(this.seriesRadioButton);
            this.calculateGroupBox.Controls.Add(this.parallelRadioButton);
            this.calculateGroupBox.Controls.Add(this.calculateButton);
            this.calculateGroupBox.Controls.Add(this.resultLabel);
            this.calculateGroupBox.Location = new System.Drawing.Point(12, 214);
            this.calculateGroupBox.Name = "calculateGroupBox";
            this.calculateGroupBox.Size = new System.Drawing.Size(330, 220);
            this.calculateGroupBox.TabIndex = 12;
            this.calculateGroupBox.Text = "Повний опір кола";
            this.calculateGroupBox.TabStop = false;
            // 
            // frequencyLabel
            // 
            this.frequencyLabel.Location = new System.Drawing.Point(15, 36);
            this.frequencyLabel.Name = "frequencyLabel";
            this.frequencyLabel.Size = new System.Drawing.Size(100, 24);
            this.frequencyLabel.TabIndex = 13;
            this.frequencyLabel.Text = "Частота, Гц:";
            // 
            // frequencyTextBox
            // 
            this.frequencyTextBox.Location = new System.Drawing.Point(120, 32);
            this.frequencyTextBox.Name = "frequencyTextBox";
            this.frequencyTextBox.Size = new System.Drawing.Size(190, 25);
            this.frequencyTextBox.TabIndex = 14;
            this.frequencyTextBox.Text = "50";
            // 
            // seriesRadioButton
            // 
            this.seriesRadioButton.Checked = true;
            this.seriesRadioButton.TabStop = true;
            this.seriesRadioButton.UseVisualStyleBackColor = true;
            this.seriesRadioButton.Location = new System.Drawing.Point(18, 64);
            this.seriesRadioButton.Name = "seriesRadioButton";
            this.seriesRadioButton.Size = new System.Drawing.Size(140, 26);
            this.seriesRadioButton.TabIndex = 15;
            this.seriesRadioButton.Text = "Послідовне";
            // 
            // parallelRadioButton
            // 
            this.parallelRadioButton.UseVisualStyleBackColor = true;
            this.parallelRadioButton.Location = new System.Drawing.Point(170, 64);
            this.parallelRadioButton.Name = "parallelRadioButton";
            this.parallelRadioButton.Size = new System.Drawing.Size(140, 26);
            this.parallelRadioButton.TabIndex = 16;
            this.parallelRadioButton.Text = "Паралельне";
            // 
            // calculateButton
            // 
            this.calculateButton.UseVisualStyleBackColor = true;
            this.calculateButton.Location = new System.Drawing.Point(18, 96);
            this.calculateButton.Name = "calculateButton";
            this.calculateButton.Size = new System.Drawing.Size(292, 32);
            this.calculateButton.TabIndex = 17;
            this.calculateButton.Text = "Обчислити";
            this.calculateButton.Click += new System.EventHandler(this.calculateButton_Click);
            // 
            // resultLabel
            // 
            this.resultLabel.Location = new System.Drawing.Point(15, 138);
            this.resultLabel.Name = "resultLabel";
            this.resultLabel.Size = new System.Drawing.Size(300, 72);
            this.resultLabel.TabIndex = 18;
            // 
            // infoGroupBox
            // 
            this.infoGroupBox.Controls.Add(this.infoLabel);
            this.infoGroupBox.Location = new System.Drawing.Point(354, 214);
            this.infoGroupBox.Name = "infoGroupBox";
            this.infoGroupBox.Size = new System.Drawing.Size(370, 220);
            this.infoGroupBox.TabIndex = 19;
            this.infoGroupBox.Text = "Інформація про елемент";
            this.infoGroupBox.TabStop = false;
            // 
            // infoLabel
            // 
            this.infoLabel.Location = new System.Drawing.Point(15, 34);
            this.infoLabel.Name = "infoLabel";
            this.infoLabel.Size = new System.Drawing.Size(340, 170);
            this.infoLabel.TabIndex = 20;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(736, 446);
            this.Controls.Add(this.addGroupBox);
            this.Controls.Add(this.listGroupBox);
            this.Controls.Add(this.calculateGroupBox);
            this.Controls.Add(this.infoGroupBox);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Електричне коло";
            this.addGroupBox.ResumeLayout(false);
            this.addGroupBox.PerformLayout();
            this.listGroupBox.ResumeLayout(false);
            this.listGroupBox.PerformLayout();
            this.calculateGroupBox.ResumeLayout(false);
            this.calculateGroupBox.PerformLayout();
            this.infoGroupBox.ResumeLayout(false);
            this.infoGroupBox.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox addGroupBox;
        private System.Windows.Forms.Label typeLabel;
        private System.Windows.Forms.ComboBox typeComboBox;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.TextBox nameTextBox;
        private System.Windows.Forms.Label valueLabel;
        private System.Windows.Forms.TextBox valueTextBox;
        private System.Windows.Forms.Label unitLabel;
        private System.Windows.Forms.Button addButton;
        private System.Windows.Forms.GroupBox listGroupBox;
        private System.Windows.Forms.ListBox elementsListBox;
        private System.Windows.Forms.Button removeButton;
        private System.Windows.Forms.GroupBox calculateGroupBox;
        private System.Windows.Forms.Label frequencyLabel;
        private System.Windows.Forms.TextBox frequencyTextBox;
        private System.Windows.Forms.RadioButton seriesRadioButton;
        private System.Windows.Forms.RadioButton parallelRadioButton;
        private System.Windows.Forms.Button calculateButton;
        private System.Windows.Forms.Label resultLabel;
        private System.Windows.Forms.GroupBox infoGroupBox;
        private System.Windows.Forms.Label infoLabel;
    }
}
