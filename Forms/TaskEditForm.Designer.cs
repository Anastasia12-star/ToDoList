namespace ToDoList.Forms
{
    partial class TaskEditForm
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
            txtTitle = new TextBox();
            txtDescription = new TextBox();
            chkHasDueDate = new CheckBox();
            dtpDueDate = new DateTimePicker();
            btnSave = new Button();
            btnCancel = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(206, 58);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(365, 27);
            txtTitle.TabIndex = 0;
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(206, 141);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(365, 26);
            txtDescription.TabIndex = 1;
            // 
            // chkHasDueDate
            // 
            chkHasDueDate.AutoSize = true;
            chkHasDueDate.Location = new Point(277, 207);
            chkHasDueDate.Name = "chkHasDueDate";
            chkHasDueDate.Size = new Size(212, 24);
            chkHasDueDate.TabIndex = 2;
            chkHasDueDate.Text = "Указать срок выполнения";
            chkHasDueDate.UseVisualStyleBackColor = true;
            // 
            // dtpDueDate
            // 
            dtpDueDate.Enabled = false;
            dtpDueDate.Location = new Point(256, 265);
            dtpDueDate.Name = "dtpDueDate";
            dtpDueDate.Size = new Size(250, 27);
            dtpDueDate.TabIndex = 3;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(477, 371);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 4;
            btnSave.Text = "Сохранить ";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(633, 371);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 29);
            btnCancel.TabIndex = 5;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(323, 24);
            label1.Name = "label1";
            label1.Size = new Size(129, 20);
            label1.TabIndex = 6;
            label1.Text = "Название задачи";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(335, 107);
            label2.Name = "label2";
            label2.Size = new Size(82, 20);
            label2.TabIndex = 7;
            label2.Text = "Описание:";
            // 
            // TaskEditForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(dtpDueDate);
            Controls.Add(chkHasDueDate);
            Controls.Add(txtDescription);
            Controls.Add(txtTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "TaskEditForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "TaskEditForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtTitle;
        private TextBox txtDescription;
        private CheckBox chkHasDueDate;
        private DateTimePicker dtpDueDate;
        private Button btnSave;
        private Button btnCancel;
        private Label label1;
        private Label label2;
    }
}