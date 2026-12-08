namespace ToDoList.Controls
{
    partial class TaskCard
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            chkCompleted = new CheckBox();
            lblTitle = new Label();
            lblDescription = new Label();
            lblDueDate = new Label();
            btnEdit = new Button();
            btnDelete = new Button();
            SuspendLayout();
            // 
            // chkCompleted
            // 
            chkCompleted.AutoSize = true;
            chkCompleted.Location = new Point(14, 32);
            chkCompleted.Name = "chkCompleted";
            chkCompleted.Size = new Size(18, 17);
            chkCompleted.TabIndex = 0;
            chkCompleted.UseVisualStyleBackColor = true;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.Location = new Point(47, 11);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(170, 25);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Заголовок задачи";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.BackColor = Color.Gray;
            lblDescription.Location = new Point(109, 36);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(50, 20);
            lblDescription.TabIndex = 2;
            lblDescription.Text = "label1";
            // 
            // lblDueDate
            // 
            lblDueDate.AutoSize = true;
            lblDueDate.BackColor = Color.MidnightBlue;
            lblDueDate.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblDueDate.Location = new Point(174, 56);
            lblDueDate.Name = "lblDueDate";
            lblDueDate.Size = new Size(43, 17);
            lblDueDate.TabIndex = 3;
            lblDueDate.Text = "label1";
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(338, 27);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 29);
            btnEdit.TabIndex = 4;
            btnEdit.Text = "Изменить";
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(450, 27);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Удалить";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // TaskCard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(lblDueDate);
            Controls.Add(lblDescription);
            Controls.Add(lblTitle);
            Controls.Add(chkCompleted);
            Name = "TaskCard";
            Size = new Size(558, 83);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox chkCompleted;
        private Label lblTitle;
        private Label lblDescription;
        private Label lblDueDate;
        private Button btnEdit;
        private Button btnDelete;
    }
}
