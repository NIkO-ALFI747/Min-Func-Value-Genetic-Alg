namespace Min_Func_Value_Genetic_Alg._2._0
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btn_compute_min_Click(object sender, EventArgs e)
        {
            // получение и обработка данных, введенных пользователем
            int numOfGenerations = Convert.ToInt32(tB_numOfGenerations.Text);
            if (numOfGenerations < 1) throw new Exception("Кол-во поколений должно быть не менее 1");
            int numOfIndividuals = Convert.ToInt32(tB_numOfIndividuals.Text);
            if (numOfIndividuals < 2) throw new Exception("Кол-во особей в популяции должно быть не менее двух для возможности скрещивания");
            int numOfCrosses = Convert.ToInt32(tB_numOfCrosses.Text);
            if (numOfGenerations < 1) throw new Exception("Кол-во скрещиваний должно быть не менее 1");
            int numOfMutations = Convert.ToInt32(tB_numOfMutations.Text);
            if ((numOfMutations < 1) || (numOfMutations > (numOfCrosses * 2))) throw new Exception("Кол-во мутаций должно быть не менее 1 и не более кол-ва потомков");

            int a = Convert.ToInt32(tB_a.Text);
            int b = Convert.ToInt32(tB_b.Text);
            int c = Convert.ToInt32(tB_c.Text);
            int d = Convert.ToInt32(tB_d.Text);
            if (a == 0) throw new Exception("Параметр a не должен быть равен нулю. Уравнение должно быть кубическим.");

            int minArg = Convert.ToInt32(tB_min_x_bound.Text);
            int maxArg = Convert.ToInt32(tB_max_x_bound.Text);
            if (maxArg < minArg) throw new Exception("Максимальное значение должно быть больше минимального");

            // создание экземпляра кубической функции
            var func = new CubicFunction(a, b, c, d, minArg, maxArg);
            // создание экземпляра генетического алгоритма
            MinSearchGeneticAlgorithm minSearchGeneticAlgorithm = new MinSearchGeneticAlgorithm();
            // поиск минимума функции с помощью генетического алгоритма
            (var genAlgMinFuncValue, var logs) = minSearchGeneticAlgorithm.fit(numOfGenerations, numOfIndividuals, numOfCrosses, numOfMutations, func);
            // поиск минимума функции с помощью методов математического анализа
            var mathMinFuncValue = MinSearchMathAnalysis.getMinFuncVal(func);

            tB_startPopulation.Text = logs.getStartPopulationOutput(0);
            tB_trainingRes.Text = logs.getDetailOutput();
        }
    }
}
