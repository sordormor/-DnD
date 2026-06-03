namespace D_D_characters
{
    partial class Main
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

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.performanceCounter1 = new System.Diagnostics.PerformanceCounter();
            this.NewChar = new System.Windows.Forms.Button();
            this.DelChar = new System.Windows.Forms.Button();
            this.SelChar = new System.Windows.Forms.Button();
            this.CharBox = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.performanceCounter1)).BeginInit();
            this.SuspendLayout();
            // 
            // NewChar
            // 
            this.NewChar.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.NewChar.Location = new System.Drawing.Point(339, 87);
            this.NewChar.Name = "NewChar";
            this.NewChar.Size = new System.Drawing.Size(216, 50);
            this.NewChar.TabIndex = 0;
            this.NewChar.Text = "Новый";
            this.NewChar.UseVisualStyleBackColor = true;
            this.NewChar.Click += new System.EventHandler(this.NewChar_Click);
            // 
            // DelChar
            // 
            this.DelChar.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.DelChar.Location = new System.Drawing.Point(339, 435);
            this.DelChar.Name = "DelChar";
            this.DelChar.Size = new System.Drawing.Size(216, 50);
            this.DelChar.TabIndex = 1;
            this.DelChar.Text = "Удалить";
            this.DelChar.UseVisualStyleBackColor = true;
            this.DelChar.Click += new System.EventHandler(this.DelChar_Click);
            // 
            // SelChar
            // 
            this.SelChar.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.SelChar.Location = new System.Drawing.Point(339, 379);
            this.SelChar.Name = "SelChar";
            this.SelChar.Size = new System.Drawing.Size(216, 50);
            this.SelChar.TabIndex = 2;
            this.SelChar.Text = "Выбрать";
            this.SelChar.UseVisualStyleBackColor = true;
            this.SelChar.Click += new System.EventHandler(this.SelChar_Click);
            // 
            // CharBox
            // 
            this.CharBox.FormattingEnabled = true;
            this.CharBox.ItemHeight = 16;
            this.CharBox.Location = new System.Drawing.Point(225, 163);
            this.CharBox.Name = "CharBox";
            this.CharBox.Size = new System.Drawing.Size(455, 196);
            this.CharBox.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(232, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(448, 58);
            this.label1.TabIndex = 4;
            this.label1.Text = "Выбор персонажа";
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(885, 490);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.CharBox);
            this.Controls.Add(this.SelChar);
            this.Controls.Add(this.DelChar);
            this.Controls.Add(this.NewChar);
            this.Name = "Main";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            //((System.ComponentModel.ISupportInitialize)(this.performanceCounter1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Diagnostics.PerformanceCounter performanceCounter1;
        private System.Windows.Forms.Button NewChar;
        private System.Windows.Forms.Button DelChar;
        private System.Windows.Forms.Button SelChar;
        private System.Windows.Forms.ListBox CharBox;
        private System.Windows.Forms.Label label1;
    }
}

