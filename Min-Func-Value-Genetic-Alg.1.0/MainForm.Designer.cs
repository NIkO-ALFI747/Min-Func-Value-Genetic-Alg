namespace Min_Func_Value_Genetic_Alg._1._0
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
            this.tB_a = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.comboBox_search = new System.Windows.Forms.ComboBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.tB_max_x = new System.Windows.Forms.TextBox();
            this.tB_min_x = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tB_d = new System.Windows.Forms.TextBox();
            this.tB_b = new System.Windows.Forms.TextBox();
            this.tB_c = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.tB_numOfMutations = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.tB_numOfCrosses = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.tB_numOfGenerations = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.tB_numOfIndividuals = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btn_compute = new System.Windows.Forms.Button();
            this.btn_res = new System.Windows.Forms.Button();
            this.tB_answer = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // tB_a
            // 
            this.tB_a.Location = new System.Drawing.Point(6, 37);
            this.tB_a.Name = "tB_a";
            this.tB_a.Size = new System.Drawing.Size(36, 22);
            this.tB_a.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.groupBox5);
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(467, 164);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Целевая функция";
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.comboBox_search);
            this.groupBox5.Location = new System.Drawing.Point(257, 21);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(187, 56);
            this.groupBox5.TabIndex = 4;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Найти";
            // 
            // comboBox_search
            // 
            this.comboBox_search.FormattingEnabled = true;
            this.comboBox_search.Items.AddRange(new object[] {
            "Максимум",
            "Минимум"});
            this.comboBox_search.Location = new System.Drawing.Point(6, 21);
            this.comboBox_search.Name = "comboBox_search";
            this.comboBox_search.Size = new System.Drawing.Size(147, 24);
            this.comboBox_search.TabIndex = 4;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.tB_max_x);
            this.groupBox3.Controls.Add(this.tB_min_x);
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Location = new System.Drawing.Point(257, 86);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(187, 72);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Диапазон значений аргумента x";
            // 
            // tB_max_x
            // 
            this.tB_max_x.Location = new System.Drawing.Point(109, 40);
            this.tB_max_x.Name = "tB_max_x";
            this.tB_max_x.Size = new System.Drawing.Size(36, 22);
            this.tB_max_x.TabIndex = 8;
            // 
            // tB_min_x
            // 
            this.tB_min_x.Location = new System.Drawing.Point(14, 40);
            this.tB_min_x.Name = "tB_min_x";
            this.tB_min_x.Size = new System.Drawing.Size(36, 22);
            this.tB_min_x.TabIndex = 7;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(56, 43);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(47, 16);
            this.label6.TabIndex = 7;
            this.label6.Text = "<= x <=";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.tB_d);
            this.groupBox2.Controls.Add(this.tB_a);
            this.groupBox2.Controls.Add(this.tB_b);
            this.groupBox2.Controls.Add(this.tB_c);
            this.groupBox2.Location = new System.Drawing.Point(10, 83);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(179, 72);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Параметры функции";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(142, 18);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(15, 16);
            this.label5.TabIndex = 6;
            this.label5.Text = "d";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(101, 18);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(14, 16);
            this.label4.TabIndex = 5;
            this.label4.Text = "c";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(59, 18);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(15, 16);
            this.label3.TabIndex = 4;
            this.label3.Text = "b";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(17, 18);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(15, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "a";
            // 
            // tB_d
            // 
            this.tB_d.Location = new System.Drawing.Point(132, 37);
            this.tB_d.Name = "tB_d";
            this.tB_d.Size = new System.Drawing.Size(36, 22);
            this.tB_d.TabIndex = 3;
            // 
            // tB_b
            // 
            this.tB_b.Location = new System.Drawing.Point(48, 37);
            this.tB_b.Name = "tB_b";
            this.tB_b.Size = new System.Drawing.Size(36, 22);
            this.tB_b.TabIndex = 1;
            // 
            // tB_c
            // 
            this.tB_c.Location = new System.Drawing.Point(90, 37);
            this.tB_c.Name = "tB_c";
            this.tB_c.Size = new System.Drawing.Size(36, 22);
            this.tB_c.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Palatino Linotype", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(6, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(222, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "y(x) = a + b*x + c*(x^2) + d*(x^3)";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.tB_numOfMutations);
            this.groupBox4.Controls.Add(this.label11);
            this.groupBox4.Controls.Add(this.tB_numOfCrosses);
            this.groupBox4.Controls.Add(this.label10);
            this.groupBox4.Controls.Add(this.tB_numOfGenerations);
            this.groupBox4.Controls.Add(this.label8);
            this.groupBox4.Controls.Add(this.tB_numOfIndividuals);
            this.groupBox4.Controls.Add(this.label7);
            this.groupBox4.Location = new System.Drawing.Point(12, 187);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(271, 144);
            this.groupBox4.TabIndex = 2;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Гиперпараметры ген. алгоритма";
            // 
            // tB_numOfMutations
            // 
            this.tB_numOfMutations.Location = new System.Drawing.Point(158, 109);
            this.tB_numOfMutations.Name = "tB_numOfMutations";
            this.tB_numOfMutations.Size = new System.Drawing.Size(36, 22);
            this.tB_numOfMutations.TabIndex = 15;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(8, 112);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(113, 16);
            this.label11.TabIndex = 14;
            this.label11.Text = "Кол-во мутаций:";
            // 
            // tB_numOfCrosses
            // 
            this.tB_numOfCrosses.Location = new System.Drawing.Point(158, 81);
            this.tB_numOfCrosses.Name = "tB_numOfCrosses";
            this.tB_numOfCrosses.Size = new System.Drawing.Size(36, 22);
            this.tB_numOfCrosses.TabIndex = 13;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(8, 84);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(144, 16);
            this.label10.TabIndex = 12;
            this.label10.Text = "Кол-во скрещиваний:";
            // 
            // tB_numOfGenerations
            // 
            this.tB_numOfGenerations.Location = new System.Drawing.Point(158, 53);
            this.tB_numOfGenerations.Name = "tB_numOfGenerations";
            this.tB_numOfGenerations.Size = new System.Drawing.Size(36, 22);
            this.tB_numOfGenerations.TabIndex = 11;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(8, 56);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(128, 16);
            this.label8.TabIndex = 10;
            this.label8.Text = "Кол-во поколений:";
            // 
            // tB_numOfIndividuals
            // 
            this.tB_numOfIndividuals.Location = new System.Drawing.Point(158, 25);
            this.tB_numOfIndividuals.Name = "tB_numOfIndividuals";
            this.tB_numOfIndividuals.Size = new System.Drawing.Size(36, 22);
            this.tB_numOfIndividuals.TabIndex = 9;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(7, 28);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(104, 16);
            this.label7.TabIndex = 0;
            this.label7.Text = "Кол-во особей:";
            // 
            // btn_compute
            // 
            this.btn_compute.Location = new System.Drawing.Point(291, 231);
            this.btn_compute.Name = "btn_compute";
            this.btn_compute.Size = new System.Drawing.Size(190, 28);
            this.btn_compute.TabIndex = 3;
            this.btn_compute.Text = "Вычислить значение";
            this.btn_compute.UseVisualStyleBackColor = true;
            this.btn_compute.Click += new System.EventHandler(this.btn_compute_Click);
            // 
            // btn_res
            // 
            this.btn_res.Enabled = false;
            this.btn_res.Location = new System.Drawing.Point(291, 287);
            this.btn_res.Name = "btn_res";
            this.btn_res.Size = new System.Drawing.Size(190, 28);
            this.btn_res.TabIndex = 4;
            this.btn_res.Text = "Подробные результаты";
            this.btn_res.UseVisualStyleBackColor = true;
            this.btn_res.Click += new System.EventHandler(this.btn_res_Click);
            // 
            // tB_answer
            // 
            this.tB_answer.Location = new System.Drawing.Point(12, 362);
            this.tB_answer.Multiline = true;
            this.tB_answer.Name = "tB_answer";
            this.tB_answer.ReadOnly = true;
            this.tB_answer.Size = new System.Drawing.Size(467, 64);
            this.tB_answer.TabIndex = 5;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(12, 343);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(47, 16);
            this.label9.TabIndex = 6;
            this.label9.Text = "Ответ";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(493, 438);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.tB_answer);
            this.Controls.Add(this.btn_res);
            this.Controls.Add(this.btn_compute);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "Генетический алгоритм поиска min/max значения функции";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tB_a;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox tB_c;
        private System.Windows.Forms.TextBox tB_b;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tB_d;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tB_max_x;
        private System.Windows.Forms.TextBox tB_min_x;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox tB_numOfIndividuals;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox comboBox_search;
        private System.Windows.Forms.TextBox tB_numOfGenerations;
        private System.Windows.Forms.Button btn_compute;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Button btn_res;
        private System.Windows.Forms.TextBox tB_answer;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox tB_numOfCrosses;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox tB_numOfMutations;
    }
}

