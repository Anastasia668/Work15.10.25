namespace Work15._10._25
{
    partial class MainForm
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
            this.entityCommand1 = new System.Data.Entity.Core.EntityClient.EntityCommand();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.motorbikeTile2 = new Work15._10._25.FolderforModel.MotorbikeTile();
            this.motorbikeTile1 = new Work15._10._25.FolderforModel.MotorbikeTile();
            this.SuspendLayout();
            // 
            // entityCommand1
            // 
            this.entityCommand1.CommandTimeout = 0;
            this.entityCommand1.CommandTree = null;
            this.entityCommand1.Connection = null;
            this.entityCommand1.EnablePlanCaching = true;
            this.entityCommand1.Transaction = null;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(31, 296);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(61, 228);
            this.button1.TabIndex = 2;
            this.button1.Text = "<";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button2_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(1089, 296);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(61, 228);
            this.button2.TabIndex = 3;
            this.button2.Text = ">";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button1_Click);
            // 
            // motorbikeTile2
            // 
            this.motorbikeTile2.Location = new System.Drawing.Point(663, 117);
            this.motorbikeTile2.Name = "motorbikeTile2";
            this.motorbikeTile2.Size = new System.Drawing.Size(317, 486);
            this.motorbikeTile2.TabIndex = 1;
            // 
            // motorbikeTile1
            // 
            this.motorbikeTile1.Location = new System.Drawing.Point(172, 117);
            this.motorbikeTile1.Name = "motorbikeTile1";
            this.motorbikeTile1.Size = new System.Drawing.Size(376, 527);
            this.motorbikeTile1.TabIndex = 0;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1181, 773);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.motorbikeTile2);
            this.Controls.Add(this.motorbikeTile1);
            this.Name = "MainForm";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Data.Entity.Core.EntityClient.EntityCommand entityCommand1;
        private FolderforModel.MotorbikeTile motorbikeTile1;
        private FolderforModel.MotorbikeTile motorbikeTile2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}

