namespace Min_Func_Value_Genetic_Alg._1._0
{
    partial class AlgResultsForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.tB_startPopulation = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tB_resAlgorithm = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(152, 16);
            this.label1.TabIndex = 7;
            this.label1.Text = "Начальная популяция";
            // 
            // tB_startPopulation
            // 
            this.tB_startPopulation.Location = new System.Drawing.Point(15, 28);
            this.tB_startPopulation.Multiline = true;
            this.tB_startPopulation.Name = "tB_startPopulation";
            this.tB_startPopulation.ReadOnly = true;
            this.tB_startPopulation.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tB_startPopulation.Size = new System.Drawing.Size(588, 178);
            this.tB_startPopulation.TabIndex = 8;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(12, 223);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(219, 16);
            this.label2.TabIndex = 6;
            this.label2.Text = "Процесс выполнения алгоритма";
            // 
            // tB_resAlgorithm
            // 
            this.tB_resAlgorithm.Location = new System.Drawing.Point(15, 242);
            this.tB_resAlgorithm.Multiline = true;
            this.tB_resAlgorithm.Name = "tB_resAlgorithm";
            this.tB_resAlgorithm.ReadOnly = true;
            this.tB_resAlgorithm.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tB_resAlgorithm.Size = new System.Drawing.Size(588, 395);
            this.tB_resAlgorithm.TabIndex = 5;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(615, 649);
            this.Controls.Add(this.tB_resAlgorithm);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tB_startPopulation);
            this.Controls.Add(this.label1);
            this.Name = "Form2";
            this.Text = "Результаты выполнения алгоритма";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form2_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tB_startPopulation;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tB_resAlgorithm;
    }
}