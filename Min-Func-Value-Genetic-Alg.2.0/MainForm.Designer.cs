namespace Min_Func_Value_Genetic_Alg._2._0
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
            tB_d = new TextBox();
            groupBox1 = new GroupBox();
            groupBox3 = new GroupBox();
            tB_max_x_bound = new TextBox();
            tB_min_x_bound = new TextBox();
            label6 = new Label();
            groupBox2 = new GroupBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            tB_a = new TextBox();
            tB_c = new TextBox();
            tB_b = new TextBox();
            btn_compute_min = new Button();
            label1 = new Label();
            groupBox4 = new GroupBox();
            tB_numOfMutations = new TextBox();
            label11 = new Label();
            tB_numOfCrosses = new TextBox();
            label10 = new Label();
            tB_numOfGenerations = new TextBox();
            label8 = new Label();
            tB_numOfIndividuals = new TextBox();
            label7 = new Label();
            tB_answer = new TextBox();
            groupBox5 = new GroupBox();
            groupBox6 = new GroupBox();
            tB_startPopulation = new TextBox();
            btn_res = new Button();
            groupBox7 = new GroupBox();
            tB_trainingRes = new TextBox();
            groupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox5.SuspendLayout();
            groupBox6.SuspendLayout();
            groupBox7.SuspendLayout();
            SuspendLayout();
            // 
            // tB_d
            // 
            tB_d.Location = new Point(6, 46);
            tB_d.Margin = new Padding(3, 4, 3, 4);
            tB_d.Name = "tB_d";
            tB_d.Size = new Size(36, 22);
            tB_d.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(groupBox3);
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Controls.Add(btn_compute_min);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBox1.Location = new Point(12, 15);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(437, 189);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Целевая функция";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(tB_max_x_bound);
            groupBox3.Controls.Add(tB_min_x_bound);
            groupBox3.Controls.Add(label6);
            groupBox3.Location = new Point(11, 85);
            groupBox3.Margin = new Padding(3, 4, 3, 4);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(3, 4, 3, 4);
            groupBox3.Size = new Size(187, 90);
            groupBox3.TabIndex = 3;
            groupBox3.TabStop = false;
            groupBox3.Text = "Диапазон значений аргумента x";
            // 
            // tB_max_x_bound
            // 
            tB_max_x_bound.Location = new Point(109, 50);
            tB_max_x_bound.Margin = new Padding(3, 4, 3, 4);
            tB_max_x_bound.Name = "tB_max_x_bound";
            tB_max_x_bound.Size = new Size(36, 22);
            tB_max_x_bound.TabIndex = 8;
            // 
            // tB_min_x_bound
            // 
            tB_min_x_bound.Location = new Point(14, 50);
            tB_min_x_bound.Margin = new Padding(3, 4, 3, 4);
            tB_min_x_bound.Name = "tB_min_x_bound";
            tB_min_x_bound.Size = new Size(36, 22);
            tB_min_x_bound.TabIndex = 7;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(56, 54);
            label6.Name = "label6";
            label6.Size = new Size(47, 16);
            label6.TabIndex = 7;
            label6.Text = "<= x <=";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(tB_a);
            groupBox2.Controls.Add(tB_d);
            groupBox2.Controls.Add(tB_c);
            groupBox2.Controls.Add(tB_b);
            groupBox2.Location = new Point(252, 15);
            groupBox2.Margin = new Padding(3, 4, 3, 4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 4, 3, 4);
            groupBox2.Size = new Size(179, 90);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Параметры функции";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(142, 22);
            label5.Name = "label5";
            label5.Size = new Size(15, 16);
            label5.TabIndex = 6;
            label5.Text = "d";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(101, 22);
            label4.Name = "label4";
            label4.Size = new Size(14, 16);
            label4.TabIndex = 5;
            label4.Text = "c";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(59, 22);
            label3.Name = "label3";
            label3.Size = new Size(15, 16);
            label3.TabIndex = 4;
            label3.Text = "b";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 22);
            label2.Name = "label2";
            label2.Size = new Size(15, 16);
            label2.TabIndex = 2;
            label2.Text = "a";
            // 
            // tB_a
            // 
            tB_a.Location = new Point(132, 46);
            tB_a.Margin = new Padding(3, 4, 3, 4);
            tB_a.Name = "tB_a";
            tB_a.Size = new Size(36, 22);
            tB_a.TabIndex = 3;
            // 
            // tB_c
            // 
            tB_c.Location = new Point(48, 46);
            tB_c.Margin = new Padding(3, 4, 3, 4);
            tB_c.Name = "tB_c";
            tB_c.Size = new Size(36, 22);
            tB_c.TabIndex = 1;
            // 
            // tB_b
            // 
            tB_b.Location = new Point(90, 46);
            tB_b.Margin = new Padding(3, 4, 3, 4);
            tB_b.Name = "tB_b";
            tB_b.Size = new Size(36, 22);
            tB_b.TabIndex = 2;
            // 
            // btn_compute_min
            // 
            btn_compute_min.Location = new Point(241, 139);
            btn_compute_min.Margin = new Padding(3, 4, 3, 4);
            btn_compute_min.Name = "btn_compute_min";
            btn_compute_min.Size = new Size(190, 35);
            btn_compute_min.TabIndex = 3;
            btn_compute_min.Text = "Найти минимум";
            btn_compute_min.UseVisualStyleBackColor = true;
            btn_compute_min.Click += btn_compute_min_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Palatino Linotype", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(7, 35);
            label1.Name = "label1";
            label1.Size = new Size(222, 20);
            label1.TabIndex = 2;
            label1.Text = "y(x) = d + c*x + b*(x^2) + a*(x^3)";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(tB_numOfMutations);
            groupBox4.Controls.Add(label11);
            groupBox4.Controls.Add(tB_numOfCrosses);
            groupBox4.Controls.Add(label10);
            groupBox4.Controls.Add(tB_numOfGenerations);
            groupBox4.Controls.Add(label8);
            groupBox4.Controls.Add(tB_numOfIndividuals);
            groupBox4.Controls.Add(label7);
            groupBox4.Location = new Point(455, 15);
            groupBox4.Margin = new Padding(3, 4, 3, 4);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(3, 4, 3, 4);
            groupBox4.Size = new Size(271, 189);
            groupBox4.TabIndex = 2;
            groupBox4.TabStop = false;
            groupBox4.Text = "Гиперпараметры ген. алгоритма";
            // 
            // tB_numOfMutations
            // 
            tB_numOfMutations.Location = new Point(158, 136);
            tB_numOfMutations.Margin = new Padding(3, 4, 3, 4);
            tB_numOfMutations.Name = "tB_numOfMutations";
            tB_numOfMutations.Size = new Size(36, 27);
            tB_numOfMutations.TabIndex = 15;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(8, 140);
            label11.Name = "label11";
            label11.Size = new Size(124, 20);
            label11.TabIndex = 14;
            label11.Text = "Кол-во мутаций:";
            // 
            // tB_numOfCrosses
            // 
            tB_numOfCrosses.Location = new Point(158, 101);
            tB_numOfCrosses.Margin = new Padding(3, 4, 3, 4);
            tB_numOfCrosses.Name = "tB_numOfCrosses";
            tB_numOfCrosses.Size = new Size(36, 27);
            tB_numOfCrosses.TabIndex = 13;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(8, 105);
            label10.Name = "label10";
            label10.Size = new Size(160, 20);
            label10.TabIndex = 12;
            label10.Text = "Кол-во скрещиваний:";
            // 
            // tB_numOfGenerations
            // 
            tB_numOfGenerations.Location = new Point(158, 66);
            tB_numOfGenerations.Margin = new Padding(3, 4, 3, 4);
            tB_numOfGenerations.Name = "tB_numOfGenerations";
            tB_numOfGenerations.Size = new Size(36, 27);
            tB_numOfGenerations.TabIndex = 11;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(8, 70);
            label8.Name = "label8";
            label8.Size = new Size(142, 20);
            label8.TabIndex = 10;
            label8.Text = "Кол-во поколений:";
            // 
            // tB_numOfIndividuals
            // 
            tB_numOfIndividuals.Location = new Point(158, 31);
            tB_numOfIndividuals.Margin = new Padding(3, 4, 3, 4);
            tB_numOfIndividuals.Name = "tB_numOfIndividuals";
            tB_numOfIndividuals.Size = new Size(36, 27);
            tB_numOfIndividuals.TabIndex = 9;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(8, 35);
            label7.Name = "label7";
            label7.Size = new Size(116, 20);
            label7.TabIndex = 0;
            label7.Text = "Кол-во особей:";
            // 
            // tB_answer
            // 
            tB_answer.Location = new Point(6, 26);
            tB_answer.Margin = new Padding(3, 4, 3, 4);
            tB_answer.Multiline = true;
            tB_answer.Name = "tB_answer";
            tB_answer.ReadOnly = true;
            tB_answer.Size = new Size(425, 52);
            tB_answer.TabIndex = 5;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(tB_answer);
            groupBox5.Location = new Point(12, 211);
            groupBox5.Margin = new Padding(3, 4, 3, 4);
            groupBox5.Name = "groupBox5";
            groupBox5.Padding = new Padding(3, 4, 3, 4);
            groupBox5.Size = new Size(437, 90);
            groupBox5.TabIndex = 7;
            groupBox5.TabStop = false;
            groupBox5.Text = "Ответ";
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(tB_startPopulation);
            groupBox6.Location = new Point(12, 309);
            groupBox6.Margin = new Padding(3, 4, 3, 4);
            groupBox6.Name = "groupBox6";
            groupBox6.Padding = new Padding(3, 4, 3, 4);
            groupBox6.Size = new Size(714, 224);
            groupBox6.TabIndex = 8;
            groupBox6.TabStop = false;
            groupBox6.Text = "Начальная популяция";
            // 
            // tB_startPopulation
            // 
            tB_startPopulation.Location = new Point(6, 26);
            tB_startPopulation.Margin = new Padding(3, 4, 3, 4);
            tB_startPopulation.Multiline = true;
            tB_startPopulation.Name = "tB_startPopulation";
            tB_startPopulation.ReadOnly = true;
            tB_startPopulation.ScrollBars = ScrollBars.Vertical;
            tB_startPopulation.Size = new Size(702, 189);
            tB_startPopulation.TabIndex = 5;
            // 
            // btn_res
            // 
            btn_res.Location = new Point(497, 238);
            btn_res.Margin = new Padding(3, 4, 3, 4);
            btn_res.Name = "btn_res";
            btn_res.Size = new Size(190, 52);
            btn_res.TabIndex = 9;
            btn_res.Text = "Детальные результаты обучения";
            btn_res.UseVisualStyleBackColor = true;
            // 
            // groupBox7
            // 
            groupBox7.Controls.Add(tB_trainingRes);
            groupBox7.Location = new Point(12, 540);
            groupBox7.Margin = new Padding(3, 4, 3, 4);
            groupBox7.Name = "groupBox7";
            groupBox7.Padding = new Padding(3, 4, 3, 4);
            groupBox7.Size = new Size(714, 475);
            groupBox7.TabIndex = 9;
            groupBox7.TabStop = false;
            groupBox7.Text = "Результаты обучения";
            // 
            // tB_trainingRes
            // 
            tB_trainingRes.Location = new Point(6, 26);
            tB_trainingRes.Margin = new Padding(3, 4, 3, 4);
            tB_trainingRes.Multiline = true;
            tB_trainingRes.Name = "tB_trainingRes";
            tB_trainingRes.ReadOnly = true;
            tB_trainingRes.ScrollBars = ScrollBars.Vertical;
            tB_trainingRes.Size = new Size(702, 440);
            tB_trainingRes.TabIndex = 5;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(738, 1030);
            Controls.Add(groupBox7);
            Controls.Add(btn_res);
            Controls.Add(groupBox6);
            Controls.Add(groupBox5);
            Controls.Add(groupBox4);
            Controls.Add(groupBox1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "MainForm";
            Text = "Генетический алгоритм поиска минимального значения функции";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            groupBox6.ResumeLayout(false);
            groupBox6.PerformLayout();
            groupBox7.ResumeLayout(false);
            groupBox7.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox tB_d;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox tB_b;
        private System.Windows.Forms.TextBox tB_c;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tB_a;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tB_max_x_bound;
        private System.Windows.Forms.TextBox tB_min_x_bound;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox tB_numOfIndividuals;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox tB_numOfGenerations;
        private System.Windows.Forms.Button btn_compute_min;
        private System.Windows.Forms.TextBox tB_answer;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox tB_numOfCrosses;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox tB_numOfMutations;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.TextBox tB_startPopulation;
        private System.Windows.Forms.Button btn_res;
        private System.Windows.Forms.GroupBox groupBox7;
        private System.Windows.Forms.TextBox tB_trainingRes;
    }
}

