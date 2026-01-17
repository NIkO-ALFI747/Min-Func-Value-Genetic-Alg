using System.Data;

namespace Min_Func_Value_Genetic_Alg._1._0
{
    public partial class MainForm : Form
    {
        static public AlgResultsForm form2;
        public MainForm()
        {
            InitializeComponent();
            form2 = new AlgResultsForm();
        }

        public class UniqueRandomNumbersGenerator
        {
            // массив сгенерированных чисел
            private HashSet<int> generatedNumbers;
            public UniqueRandomNumbersGenerator()
            {
                generatedNumbers = new HashSet<int>();
            }

            // генерация случайного числа между min и max,
            // которое не содержится в массиве generatedNumbers
            public int generateUniqueRandomNumber(int min, int max, Random random)
            {
                try
                {
                    int randomNumber;
                    do
                    {
                        randomNumber = random.Next(min, max + 1);
                    } while (generatedNumbers.Contains(randomNumber));

                    generatedNumbers.Add(randomNumber);
                    return randomNumber;
                }
                catch (Exception e)
                {
                    throw new Exception(e.Message + "\nНе удалось сгенерировать уникальное случайное число!");
                }
            }
        }

        // получение списка десятичных положительных чисел,
        // из списка nums, который может содержать отрицательные значения
        // min - минимальное значение в списке nums
        // nums - список, который может содержать отрицательные значения
        // positiveNums - результирующий список
        public List<int> subtractMinIfNegative(int min, List<int> nums)
        {
            try
            {
                if (min >= 0)
                {
                    return new List<int>(nums);
                }
                else
                {
                    List<int> positiveNums = new List<int>();
                    for (int i = 0; i < nums.Count(); i++)
                    {
                        positiveNums.Add(nums[i] - min);
                    }
                    return positiveNums;
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message + "\nНе удалось получить список десятичных положительных чисел!");
            }
        }

        // добавление к списку значения min, если оно отрицательное
        public List<int> addMinIfNegative(int min, List<int> nums)
        {
            try
            {
                if (min >= 0)
                {
                    return new List<int>(nums);
                }
                else
                {
                    List<int> resNums = new List<int>();
                    for (int i = 0; i < nums.Count(); i++)
                    {
                        resNums.Add(nums[i] + min);
                    }
                    return resNums;
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message + "\nНе удалось добавить минимальное значение к списку чисел!");
            }
        }

        // приведение приложения к некоторому изначальному виду
        private void startView()
        {
            try
            {
                tB_answer.Text = "";
                btn_res.Enabled = false;
                form2.Hide();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message + "\nНе удалось привести приложение в некоторый изначальный вид!");
            }
        }

        // инициализация фенотипа уникальными случайными значениями в диапазоне от min до max
        public List<int> getRandList(int min, int max, int numOfIndividuals, Random random)
        {
            try
            {
                if (numOfIndividuals > (max - min))
                {
                    throw new Exception("Кол-во особей больше размера диапазона аргументов функции.");
                }

                List<int> randNums = new List<int>();
                UniqueRandomNumbersGenerator generator = new UniqueRandomNumbersGenerator();

                for (int i = 0; i < numOfIndividuals; i++)
                {
                    randNums.Add(generator.generateUniqueRandomNumber(min, max, random));
                }

                return randNums;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message + "\nНе удалось получить список уникальных случайных чисел!");
            }
        }

        // получение кол-ва генов;
        // получение кол-ва двоичных разрядов достаточных для любого числа
        // при размере диапазона от min до max (max-min)
        public int getSufficientNumOfBits(int min, int max)
        {
            try
            {
                int maxDecValue = max - min;
                double powerOfTwo_dbl = Math.Log(maxDecValue, 2.0);
                int powerOfTwo_int = (int)Math.Truncate(powerOfTwo_dbl); // округление до меньшего целого

                // если log вернул не целое число, тогда к полученному значению powerOfTwo_int прибавляем единицу
                return ((maxDecValue + 1) % powerOfTwo_int != 0) ? powerOfTwo_int + 1 : powerOfTwo_int;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message + "\nНе удалось получить кол-во двоичных разрядов достаточных " +
                    "для любого числа при размере диапазона " + (max - min));
            }
        }

        // получение двоичного представления хромосомы (списка генов) из десятичного числа
        public List<byte> decimalToBinary(int decValue, int numOfBits)
        {
            try
            {
                List<byte> binaryNums = new List<byte>();
                byte mod;
                int i;
                for (i = 0; decValue > 0; i++)
                {
                    mod = Convert.ToByte(decValue % 2); // получение остатка от деления на 2
                    decValue = (decValue - mod) / 2;

                    // вставка элемента, остатки от деления
                    // записываются в порядке следования справа налево
                    binaryNums.Add(mod);
                }
                // если десятичное число не закрывает необходимое кол-во разрядов,
                // оставшиеся разряды будут заполнены нулями
                for (; i < numOfBits; i++)
                {
                    binaryNums.Add(0); // вставка 0 в конец списка
                }
                return binaryNums;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message + "\nНе удалось преобразовать десятичное число в двоичный набор!");
            }
        }

        public List<List<byte>> decimalToBinaryList(List<int> decValues, int numOfBits)
        {
            try {
                List<List<byte>> binaryList = new List<List<byte>>();
                for (int i = 0; i < decValues.Count(); i++)
                {
                    binaryList.Add(decimalToBinary(decValues[i], numOfBits));
                }
                return binaryList;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message + "\nНе удалось преобразовать список десятичных чисел в список двоичных чисел!");
            }
        }

        // преобразование двоичного набора в десятичное число
        public int binaryToDecimal(List<byte> binaryList)
        {
            try
            {
                int decimalNumber = 0;
                for (int i = 0; i < binaryList.Count; i++)
                {
                    decimalNumber += binaryList[i] * (int)Math.Pow(2, i);
                }
                return decimalNumber;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message + "\nНе удалось преобразовать двоичный набор в десятичное число!");
            }
        }

        // вычисление кубической функции
        public double calculateCubicFunc(int x, int a, int b, int c, int d)
        {
            try
            {
                return a + b * x + c * Math.Pow(x, 2) + d * Math.Pow(x, 3);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message + "\nНе удалось вычислить значение функции!");
            }
        }

        // получение значений кубической функции и аргументов для списка переменных 
        public List<KeyValuePair<int, double>> getCubicFuncValuesAndArgs(List<int> x, List<int> args, int a, int b, int c, int d)
        {
            try
            {
                List<KeyValuePair<int, double>> funcValues = new List<KeyValuePair<int, double>>();

                for (int i = 0; i < x.Count(); i++)
                {
                    funcValues.Add(new KeyValuePair<int, double>(args[i], calculateCubicFunc(x[i], a, b, c, d)));
                }
                return funcValues;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message + "\nНе удалось получить значения функции и аргументы для списка переменных!");
            }
        }

        // получение значений кубической функции для списка переменных
        public List<double> getCubicFuncValues(List<int> x, int a, int b, int c, int d)
        {
            try
            {
                List<double> funcValues = new List<double>();

                for (int i = 0; i < x.Count(); i++)
                {
                    funcValues.Add(calculateCubicFunc(x[i], a, b, c, d));
                }
                return funcValues;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message + "\nНе удалось получить значения функции для списка переменных!");
            }
        }
        
        // решение квадратного уравнения
        public Tuple<byte, double, double> quadraticEquation(int a, int b, int c)
        {
            double discriminant = (b * b) - (4 * a * c);

            if (discriminant > 0)
            {
                double root1 = ((-b) + Math.Sqrt(discriminant)) / (2 * a);
                double root2 = ((-b) - Math.Sqrt(discriminant)) / (2 * a);
                // MessageBox.Show(Convert.ToString(root1) + "  " + Convert.ToString(root2) + " " + Convert.ToString(-b) + " " + Convert.ToString(2*a) + " " + Convert.ToString(Math.Sqrt(discriminant)));
                return Tuple.Create((byte)2, root1, root2);
            }
            else if (discriminant == 0)
            {
                double root = -b / (2 * a);
                return Tuple.Create((byte)1, root, new double());
            }
            else
            {
                return Tuple.Create((byte)0, new double(), new double());
            }
        }

        // вычисление минимума функции методом математического анализа
        public KeyValuePair<int, double> calculateMinFuncValue(int min_x, int max_x, int a, int b, int c, int d)
        {
            var roots = quadraticEquation(3 * d, 2 * c, b);
            
            List<KeyValuePair<int, double>> funcValues = new List<KeyValuePair<int, double>>();

            if (roots.Item1 == 2)
            {
                funcValues.Add( new KeyValuePair<int, double> (Convert.ToInt32(roots.Item2), calculateCubicFunc(Convert.ToInt32(roots.Item2), a, b, c, d)) );
                funcValues.Add( new KeyValuePair<int, double>(Convert.ToInt32(roots.Item3), calculateCubicFunc(Convert.ToInt32(roots.Item3), a, b, c, d)) );
            } else if (roots.Item1 == 1)
            {
                funcValues.Add( new KeyValuePair<int, double>(Convert.ToInt32(roots.Item2), calculateCubicFunc(Convert.ToInt32(roots.Item2), a, b, c, d)) );
            }
            funcValues.Add( new KeyValuePair<int, double>(min_x, calculateCubicFunc(min_x, a, b, c, d)) );
            funcValues.Add( new KeyValuePair<int, double>(max_x, calculateCubicFunc(max_x, a, b, c, d)) );

            KeyValuePair<int, double> res = funcValues[0];
            for (int i = 1; i < funcValues.Count(); i++)
            {
                if (funcValues[i].Value < res.Value) res = funcValues[i];
            }

            return res;
        }

        // вычисление максимума функции методом математического анализа
        public KeyValuePair<int, double> calculateMaxFuncValue(int min_x, int max_x, int a, int b, int c, int d)
        {
            var roots = quadraticEquation(3 * d, 2 * c, b);

            List<KeyValuePair<int, double>> funcValues = new List<KeyValuePair<int, double>>();

            if (roots.Item1 == 2)
            {
                funcValues.Add(new KeyValuePair<int, double>(Convert.ToInt32(roots.Item2), calculateCubicFunc(Convert.ToInt32(roots.Item2), a, b, c, d)));
                funcValues.Add(new KeyValuePair<int, double>(Convert.ToInt32(roots.Item3), calculateCubicFunc(Convert.ToInt32(roots.Item3), a, b, c, d)));
            }
            else if (roots.Item1 == 1)
            {
                funcValues.Add(new KeyValuePair<int, double>(Convert.ToInt32(roots.Item2), calculateCubicFunc(Convert.ToInt32(roots.Item2), a, b, c, d)));
            }
            funcValues.Add(new KeyValuePair<int, double>(min_x, calculateCubicFunc(min_x, a, b, c, d)));
            funcValues.Add(new KeyValuePair<int, double>(max_x, calculateCubicFunc(max_x, a, b, c, d)));

            KeyValuePair<int, double> res = funcValues[0];
            for (int i = 1; i < funcValues.Count(); i++)
            {
                if (funcValues[i].Value > res.Value) res = funcValues[i];
            }
            return res;
        }

        // вычисление среднего значения в списке
        public double calculateAvg(List<double> nums)
        {
            try
            {
                double res = 0;
                for (int i = 0; i < nums.Count(); i++)
                {
                    res += nums[i];
                }
                res /= nums.Count();
                return res;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message + "\nНе удалось вычислить среднее значений в списке!");
            }
        }

        // вычисление суммы значений в списке
        public double calculateSum(List<double> nums)
        {
            try
            {
                double res = 0;
                for (int i = 0; i < nums.Count(); i++)
                {
                    res += nums[i];
                }
                return res;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message + "\nНе удалось вычислить сумму значений в списке!");
            }
        }

        // поиск минимального значения в списке
        public double calculateMin(List<double> nums)
        {
            try
            {
                double res = nums[0];
                for (int i = 1; i < nums.Count(); i++)
                {
                    if (nums[i] < res) res = nums[i];
                }
                return res;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message + "\nНе удалось найти минимальное значение в списке!");
            }
        }

        // поиск максимального значения в списке
        public double calculateMax(List<double> nums)
        {
            try
            {
                double res = nums[0];
                for (int i = 1; i < nums.Count(); i++)
                {
                    if (nums[i] > res) res = nums[i];
                }
                return res;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message + "\nНе удалось найти максимальное значение в списке!");
            }
        }

        // получение распределения вероятностей каждой особи по значениям приспособленности
        public List<double> getPs(List<double> adaptability, bool maximisationFlag)
        {
            try
            {
                List<double> Ps = new List<double>();
                int samePositiveSign = 0, sameNegativeSign = 0;

                for (int i = 0; i < adaptability.Count(); i++)
                {
                    if (adaptability[i] < 0) sameNegativeSign++;
                    else if (adaptability[i] > 0) samePositiveSign++;
                }
                
                if ((samePositiveSign == adaptability.Count()) || (sameNegativeSign == adaptability.Count()))
                {
                    if (maximisationFlag)
                    {
                        if (sameNegativeSign > 0)
                        {
                            for (int i = 0; i < adaptability.Count(); i++)
                            {
                                Ps.Add(1 / adaptability[i]);
                            }
                        }
                        else
                        {
                            for (int i = 0; i < adaptability.Count(); i++)
                            {
                                Ps.Add(adaptability[i]);
                            }
                        }
                    }
                    else
                    {
                        if (sameNegativeSign > 0)
                        {
                            for (int i = 0; i < adaptability.Count(); i++)
                            {
                                Ps.Add(adaptability[i]);
                            }
                        }
                        else
                        {
                            for (int i = 0; i < adaptability.Count(); i++)
                            {
                                Ps.Add(1 / adaptability[i]);
                            }
                        }
                            
                    }
                }
                else
                {
                    if (maximisationFlag) // если был выбран поиск максимума функции
                    {
                        // смещение диапазона приспособленностей к диапазону с положительными значениями
                        for (int i = 0; i < adaptability.Count(); i++)
                        {
                            Ps.Add(adaptability[i] - calculateMin(adaptability) + 1);
                        }
                    }
                    else
                    {
                        // смещение диапазона приспособленностей к диапазону с отрицательными значениями
                        for (int i = 0; i < adaptability.Count(); i++)
                        {
                            Ps.Add(adaptability[i] - calculateMax(adaptability) - 1);
                        }
                    }
                }
                

                double sum = calculateSum(Ps);
                // вычисление распределения вероятностей путем деления каждого
                // значения приспособленности на сумму приспособленностей
                for (int i = 0; i < Ps.Count(); i++)
                {
                    Ps[i] /= sum;
                }
                return Ps;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message + "\nНе удалось получить распределение вероятностей по значениям приспособленности!");
            }
        }

        // получение случайного индекса из списка, согласно значениям вероятностей
        public int getRandIndex(List<double> probs, Random random)
        {
            try
            {
                double max = 1, min = 0;
                // получение случайного вещественного числа в диапазоне от min до max
                double randValue = random.NextDouble() * (max - min) + min;
                Console.WriteLine(randValue);
                double upto = 0.0; // накопленная вероятность (up to - вплоть до)
                for (int i = 0; i < probs.Count(); i++)
                {
                    if (upto + probs[i] >= randValue)
                    {
                        return i;
                    }
                    upto += probs[i];
                }
                return probs.Count()-1;
                // throw new Exception();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message + "\nНе удалось получить случайный индекс!");
            }
        }

        // получение индексов особей-родителей согласно значениям вероятностей
        // при этом в любой паре родителей индексы не совпадают
        public List<int> selectParentsNums_roulette(List<double> probs, int numOfCrosses, Random random)
        {
            try
            {
                List<int> parentsIndexes = new List<int>();

                // переменные для сравнения индексов родителей между собой
                int currentIndex = -1, prevIndex = -1;

                // если кол-во особей нечетное, размер вовращаемого списка будет на единицу
                // меньше размера входного списка распределения вероятностей
                // int parentsIndexes_size = parentsIndexes.Count();
                // if (probs.Count() % 2 == 1) parentsIndexes_size -= 1;

                // определение размера списка индексов для скрещивания родителей
                int parentsIndexes_size = numOfCrosses * 2;

                for (int i = 0; i < parentsIndexes_size; i++)
                {
                    do
                    {
                        currentIndex = getRandIndex(probs, random);
                    } while (currentIndex == prevIndex);

                    parentsIndexes.Add(currentIndex);
                    prevIndex = currentIndex;
                }
                return parentsIndexes;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message + "\nНе удалось выбрать индексы родителей!");
            }
        }

        // получение списка потомков с использованием оператора скрещивания - одноточечный кроссовер
        public List<List<byte>> cross_singlePointCrossover(List<int> parentsIndexes, 
            List<List<byte>> population, int numOfGenes, Random random, ref string output)
        {
            try
            {
                List<List<byte>> descendants = new List<List<byte>>();
                List<List<byte>> parentsPopulation = new List<List<byte>>();

                List<int> breakPoints = new List<int>();

                for (int i = 0; i < parentsIndexes.Count(); i += 2)
                {
                    List<byte> binaryFirstParent = new List<byte>(population[parentsIndexes[i]]);
                    List<byte> binarySecondParent = new List<byte>(population[parentsIndexes[i+1]]);

                    // выбор точки разрыва, которая может содержать индексы [1:numOfGenes-2]
                    int randValue = random.Next(1, numOfGenes-1);
                    breakPoints.Add(randValue);

                    parentsPopulation.Add(new List<byte>(binaryFirstParent));
                    parentsPopulation.Add(new List<byte>(binarySecondParent));

                    // обмен значениями генов между родителями
                    byte temp;
                    for (int j = 0; j <= randValue; j++)
                    {
                        temp = binaryFirstParent[j];
                        binaryFirstParent[j] = binarySecondParent[j];
                        binarySecondParent[j] = temp;
                    }

                    descendants.Add(new List<byte>(binaryFirstParent));
                    descendants.Add(new List<byte>(binarySecondParent));
                }

                output += getCrossingOutput(parentsPopulation, descendants, breakPoints, parentsIndexes);

                return descendants;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message + "\nНе удалось выполнить скрещивание!");
            }
        }

        private string getCrossingOutput(List<List<byte>> binPopulation, List<List<byte>> crossedBinPopulation, List<int> breakPoints, List<int> parentsIndexes)
        {
            try
            {
                string output = 
                    "\r\nВид особей: " +
                    "\r\n№ | До скр. | № | После скр.";

                for (int i = 0, k = 0; i < binPopulation.Count(); i++)
                {
                    output += "\r\n" + (parentsIndexes[i] + 1) + " |  ";
                    for (int j = binPopulation[i].Count()-1; j >= 0; j--)
                    {
                        if (j == breakPoints[k]) output += "|";
                        output += binPopulation[i][j];
                    }
                    output += " | " + (i + 1 + binPopulation.Count()) + " |  ";
                    for (int j = crossedBinPopulation[i].Count()-1; j >= 0; j--)
                    {
                        if (j == breakPoints[k]) output += "|";
                        output += crossedBinPopulation[i][j];
                    }
                    if (i % 2 == 1) k++;
                }
                output += "\r\n";
                return output;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message + "\nНе удалось получить результаты выполнения скрещивания!");
            }
        }

        // выполнение мутации с использованием транслокации
        public List<int> mutate_translocation(List<List<byte>> binPopulation, int numOfGenes, Random random, ref string output)
        {
            try
            {
                // выбор случайной особи
                int randDescendant = random.Next(0, binPopulation.Count());
                // получение выбранной случайной особи в бинарном виде
                List<byte> individual = new List<byte>(binPopulation[randDescendant]);
                List<byte> mutatedIndividual = new List<byte>(individual);

                // выбор случайного кол-ва генов для перемещения
                int randNumOfGenes = random.Next(1, numOfGenes);
                // выбор номера случайного гена, с которого будет начинаться
                // диапазон номеров генов для перемещения
                int randStartGene = random.Next(0, numOfGenes - randNumOfGenes + 1);
                // конечный номер гена, на котором будет заканчиваться
                // диапазон номеров генов для перемещения
                int randEndGene = randStartGene + randNumOfGenes - 1;

                int shiftSize;

                if (randStartGene == 0)
                {
                    // размер сдвига справа определяется случайным выбором
                    // из диапазона от 1 до размера диапазона от случайно выбранного
                    // конечного номера гена randEndGene до конечного индекса хромосомы
                    shiftSize = random.Next(1, numOfGenes - randEndGene);
                }
                else if (randEndGene == numOfGenes-1)
                {
                    // размер сдвига справа определяется случайным выбором
                    // из диапазона от 1 до случайно выбранного
                    // начального номера гена randStartGene
                    shiftSize = -random.Next(1, randStartGene + 1);
                }
                else
                {
                    // если любой номер из диапазона генов для перемещения
                    // не совпадает с крайними индексами особи,
                    // выбирается направление сдвига случайным образом
                    int randDirection = random.Next(0, 100 + 1);

                    if (randDirection > 50)
                    {
                        // размер случайного сдвига вправо
                        shiftSize = random.Next(1, numOfGenes - randEndGene);
                    }
                    else
                    {
                        // размер случайного сдвига влево
                        shiftSize = -random.Next(1, randStartGene + 1);
                    }
                }

                int oldIndex = randStartGene;
                int newIndex = oldIndex + shiftSize;
                // output += "shiftSize: " + shiftSize;
                // output += " randNumOfGenes: " + randNumOfGenes;

                List<byte> temp = new List<byte>();

                // извлечение генов, выбранных для перемещения
                for (int i = 0; i < randNumOfGenes; i++)
                {
                    oldIndex = randStartGene;
                    temp.Add(mutatedIndividual[oldIndex]);
                    mutatedIndividual.RemoveAt(oldIndex);
                }

                // добавление извлеченных генов в новое
                // местоположение в обратном добавлению порядке
                for (int i = randNumOfGenes - 1; i >= 0; i--)
                {
                    mutatedIndividual.Insert(newIndex, temp[i]);
                }

                binPopulation[randDescendant] = new List<byte>(mutatedIndividual);

                List<int> population = new List<int>();
                for (int i = 0; i < binPopulation.Count(); i++)
                {
                    population.Add(binaryToDecimal(binPopulation[i]));
                }

                output += getMutationOutput(individual, mutatedIndividual, randStartGene, randEndGene, shiftSize, randDescendant + binPopulation.Count());

                return population;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message + "\nНе удалось выполнить мутацию!");
            }
        }

        // получение результатов выполнения мутации
        private string getMutationOutput(List<byte> individual, List<byte> mutatedIndividual, int oldIndexLeft, 
            int oldIndexRight, int shiftSize, int individualNum)
        {
            try
            {
                int newIndexLeft = oldIndexLeft + shiftSize;
                int newIndexRight = oldIndexRight + shiftSize;

                string output = 
                    "\r\nНомер случайно выбранной особи: " + (individualNum + 1) +
                    "\r\nВид особи до мутации: ";
                for (int i = individual.Count()-1; i >= 0 ; i--)
                {
                    if (i == oldIndexRight) output += "|";
                    output += individual[i];
                    if (i == oldIndexLeft) output += "|";
                }

                output +=
                    "\r\nВид особи после мутации: ";
                for (int i = mutatedIndividual.Count()-1; i >= 0 ; i--)
                {
                    if (i == newIndexRight) output += "|";
                    output += mutatedIndividual[i];
                    if (i == newIndexLeft) output += "|";
                }
                output += "\r\n";
                return output;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message + "\nНе удалось получить результаты выполнения мутации!");
            }
        }

        // отбор лучших особей для новой популяции
        public List<int> selectBestIndividuals(List<KeyValuePair<int, double>> oldPopulation, 
            List<KeyValuePair<int, double>> descendantsPopulation, bool maximisationFlag)
        {
            try
            {
                List<int> bestPopulation = new List<int>();
                
                // создание единого списка всех значений функции
                List<KeyValuePair<int, double>> funcValues = new List<KeyValuePair<int, double>>(oldPopulation);
                for (int i = 0; i < descendantsPopulation.Count(); i++)
                {
                    funcValues.Add(descendantsPopulation[i]);
                }

                if (maximisationFlag) // сортировка элементов по убыванию значения функции
                {
                    funcValues = funcValues.OrderByDescending(x => x.Value).ToList();
                }
                else // сортировка по возрастанию значения функции
                {
                    funcValues = funcValues.OrderBy(x => x.Value).ToList();
                }

                for (int i = 0; i < oldPopulation.Count(); i++)
                {
                    bestPopulation.Add(funcValues[i].Key);
                }

                return bestPopulation;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message + "\nНе удалось выполнить отбор лучших особей!");
            }
        }

        // получить текст вывода популяции
        public string getPopulationOutput(List<List<byte>> binaryPopulation, List<int> population, 
            List<int> phenotypes, List<double> funcValues, double avgFuncValue,
            double minFuncValue, double maxFuncValue, string headOutput)
        {
            try
            {
                string output = "";
                output += headOutput +
                    "\r\n№|  битовое  | дес. | фен. | зн. ф-ии |";

                for (int i = 0; i < binaryPopulation.Count(); i++)
                {
                    output += "\r\n" + (i + 1) + " |   ";
                    for (int j = binaryPopulation[i].Count()-1; j >= 0; j--)
                    {
                        output += binaryPopulation[i][j];
                    }
                    output += "   |  " + population[i] + "  |  " + phenotypes[i] + "  |  " + funcValues[i];
                }

                output += "\r\n\r\nСреднее значение целевой функции: " + avgFuncValue +
                        "\r\nМинимальное значение целевой функции: " + minFuncValue +
                        "\r\nМаксимальное значение целевой функции: " + maxFuncValue + "\r\n";

                return output;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message + "\nНе удалось получить вывод популяции!");
            }
        }

        // получить текст вывода индексов
        public string getIndexOutput(List<int> nums, string headOutput)
        {
            try
            {
                string output = headOutput;
                for (int i = 0; i < nums.Count(); i++)
                {
                    output += (nums[i]+1) + " ";
                }
                output += "\r\n";
                return output;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message + "\nНе удалось вывести список!");
            }
        }
        
        // получить текст вывода значений построчно
        public string getValuesOutput<T>(List<T> nums, string headOutput)
        {
            try
            {
                string output = headOutput;
                for (int i = 0; i < nums.Count(); i++)
                {
                    output += "\r\n" + nums[i];
                }
                output += "\r\n";
                return output;
            }
            catch (Exception e)
            {
                throw new Exception(e.Message + "\nНе удалось вывести список!");
            }
        }

        // реализация генетического алгоритма
        public void geneticAlgorithm(int numOfGenerations, int numOfIndividuals, int numOfCrosses, 
            int numOfMutations, int a, int b, int c, int d, int min_x, int max_x, 
            bool maximisationFlag, ref string startOutput, ref string resOutput)
        {
            try
            {
                startOutput = "";
                resOutput = "";

                Random random = new Random();

                // выполнение 1 шага алгоритма
                // формирование начальной популяции
                List<int> phenotypes = getRandList(min_x, max_x, numOfIndividuals, random); // генерация случайных фенотипов
                List<int> oldPopulation = subtractMinIfNegative(min_x, phenotypes); // формирование исходной популяции через фенотип
                List<double> funcValues = getCubicFuncValues(phenotypes, a, b, c, d); // получение значений функции для заданных фенотипов
                int numOfGenes = getSufficientNumOfBits(min_x, max_x); // получение достаточного кол-ва генов для любого числа из диапазона от min до max
                List<List<byte>> binaryPopulation = decimalToBinaryList(oldPopulation, numOfGenes); // получение двоичного представления исходной популяции

                double avgFuncValue = calculateAvg(funcValues); // получение среднего значений функции
                double minFuncValue = calculateMin(funcValues); // получение минимального из значений функции
                double maxFuncValue = calculateMax(funcValues); // получение максимального из значений функции

                startOutput += getPopulationOutput(binaryPopulation, oldPopulation, phenotypes, // получение вывода для начальной популяции
                    funcValues, avgFuncValue, minFuncValue, maxFuncValue, "\r\nНАЧАЛЬНАЯ ПОПУЛЯЦИЯ ");

                int k;
                // основной цикл генетического алгоритма
                for (k = 0; k < numOfGenerations; k++)
                {
                    // выполнение 2 шага алгоритма
                    // формирование бинарного представления, фенотипов, значений функции для исходной популяции
                    binaryPopulation = decimalToBinaryList(oldPopulation, numOfGenes);
                    phenotypes = new List<int>(addMinIfNegative(min_x, oldPopulation));
                    funcValues = getCubicFuncValues(phenotypes, a, b, c, d);

                    // формирование основных показателей для выбора решения
                    avgFuncValue = calculateAvg(funcValues);
                    minFuncValue = calculateMin(funcValues);
                    maxFuncValue = calculateMax(funcValues);

                    // вывод данных на шаге 2
                    resOutput += getPopulationOutput(binaryPopulation, oldPopulation, phenotypes,
                    funcValues, avgFuncValue, minFuncValue, maxFuncValue, "\r\nЭПОХА " + (k + 1) + 
                    "\r\n--------------------------------------------\r\n" +
                    "\r\n2 ШАГ. Оценка особей популяции");
                    
                    // выполнение 3 шага алгоритма
                    List<double> Ps = getPs(funcValues, maximisationFlag); // получение распределения вероятностей приспособленностей особей
                    List<int> parentsNums = selectParentsNums_roulette(Ps, numOfCrosses, random); // отбор родительских особей с использованием рулетки
                    // вывод данных на шаге 3
                    resOutput += "\r\n3 ШАГ. Отбор с использованием рулетки.";
                    resOutput += getValuesOutput(Ps, "\r\nВероятности выбора особей: ");
                    resOutput += getIndexOutput(parentsNums, "\r\nВыбранные особи для скрещивания: ");

                    // выполнение 4 шага алгоритма
                    resOutput += "\r\n4 ШАГ. Скрещивание с использованием одноточечного кроссовера.";
                    // выполнение скрещивание с использованием одноточечного кроссовера
                    List<List<byte>> descendantsBinPopulation = cross_singlePointCrossover(parentsNums, binaryPopulation, numOfGenes, random, ref resOutput);
                    
                    // выполнение 5 шага алгоритма
                    resOutput += "\r\n5 ШАГ. Мутация (транслокация).";
                    List<int> descendantsPopulation = new List<int>();
                    // выполнение мутаций случайных особей используя метод транслокации
                    for (int i = 0; i < numOfMutations; i++)
                    {
                        resOutput += "\r\n№ " + (i+1);
                        descendantsPopulation = mutate_translocation(descendantsBinPopulation, numOfGenes, random, ref resOutput);
                        descendantsBinPopulation = decimalToBinaryList(descendantsPopulation, numOfGenes);
                    }
                    
                    // выполнение 6 шага алгоритма
                    resOutput += "\r\n6 ШАГ. Формирование новой популяции.";
                    // вывод данных исходной популяции на шаге 6
                    resOutput += getPopulationOutput(binaryPopulation, oldPopulation, phenotypes,
                    funcValues, avgFuncValue, minFuncValue, maxFuncValue, "\r\nИсходная популяция");
                    
                    // формирование фенотипов, значений функции для популяции потомков
                    List<int> descendantsPhenotypes = addMinIfNegative(min_x, descendantsPopulation);
                    List<double> descendantsFuncValues = getCubicFuncValues(descendantsPhenotypes, a, b, c, d);
                    // формирование основных показателей для популяции потомков
                    double descendantsAvgFuncValue = calculateAvg(descendantsFuncValues);
                    double descendantsMinFuncValue = calculateMin(descendantsFuncValues);
                    double descendantsMaxFuncValue = calculateMax(descendantsFuncValues);
                    // вывод данных популяции потомков на шаге 6
                    resOutput += getPopulationOutput(descendantsBinPopulation, descendantsPopulation, descendantsPhenotypes,
                    descendantsFuncValues, descendantsAvgFuncValue, descendantsMinFuncValue, descendantsMaxFuncValue, "\r\nПопуляция потомков");

                    // выполнение отбора лучших особей
                    List<KeyValuePair<int, double>> oldFuncValuesArgs = getCubicFuncValuesAndArgs(phenotypes, oldPopulation, a, b, c, d);
                    List<KeyValuePair<int, double>> descendantsFuncValuesArgs = getCubicFuncValuesAndArgs(descendantsPhenotypes, descendantsPopulation, a, b, c, d);
                    List<int> newPopulation = selectBestIndividuals(oldFuncValuesArgs, descendantsFuncValuesArgs, maximisationFlag);

                    // формирование бинарного представления, фенотипов, значений функции для новой популяции
                    List<List<byte>> newBinaryPopulation = decimalToBinaryList(newPopulation, numOfGenes);
                    List<int> newPhenotypes = addMinIfNegative(min_x, newPopulation);
                    List<double> newFuncValues = getCubicFuncValues(newPhenotypes, a, b, c, d);
                    // формирование основных показателей для новой популяции
                    double newAvgFuncValue = calculateAvg(newFuncValues);
                    double newMinFuncValue = calculateMin(newFuncValues);
                    double newMaxFuncValue = calculateMax(newFuncValues);
                    // вывод данных новой популяции на шаге 6
                    resOutput += getPopulationOutput(newBinaryPopulation, newPopulation, newPhenotypes,
                    newFuncValues, newAvgFuncValue, newMinFuncValue, newMaxFuncValue, "\r\nНовая популяция");

                    // определение совпадения между результирующими популяциями двух последних эпох
                    bool coincidence = true;
                    int startPhenotype = phenotypes[0];
                    for (int i = 0; i < phenotypes.Count(); i++)
                    {
                        if ((startPhenotype != phenotypes[i]) || (phenotypes[i] != newPhenotypes[i]))
                        {
                            //MessageBox.Show(Convert.ToString(i));
                            coincidence = false;
                            break;
                        }
                    }

                    //resOutput += getIndexOutput(phenotypes, "\r\n old: ");
                    //resOutput += getIndexOutput(newPhenotypes, "\r\n new: ");

                    // если результаты эпох совпадают и найденное с помощью математического
                    // анализа решение приблизительно совпадает с решением, найденным генетическим алгоритмом
                    // выводится соответствующий ответ
                    if (maximisationFlag)
                    {
                        // MessageBox.Show("err");
                        var maxFuncValueMA = calculateMaxFuncValue(min_x, max_x, a, b, c, d);
                        //if (((startPhenotype == maxFuncValueMA.Key - 1) || (startPhenotype == maxFuncValueMA.Key) || (startPhenotype == maxFuncValueMA.Key+1)) && coincidence)
                        if ((startPhenotype == maxFuncValueMA.Key) && coincidence)
                        {
                            tB_answer.Text = "Решение найдено на " + (k + 1) + " эпохе! Fmax = " + newAvgFuncValue + "; X = " + startPhenotype;
                            break;
                        }
                    }
                    else
                    {
                        // MessageBox.Show("err");
                        var minFuncValueMA = calculateMinFuncValue(min_x, max_x, a, b, c, d);
                        // MessageBox.Show(Convert.ToString(minFuncValueMA.Key) + " " + startPhenotype);
                        // resOutput += "\r\n" + minFuncValueMA;
                        // if (((startPhenotype == minFuncValueMA.Key - 1) || (startPhenotype == minFuncValueMA.Key) || (startPhenotype == minFuncValueMA.Key+1)) && coincidence)

                        if ((startPhenotype == minFuncValueMA.Key) && coincidence)
                        {
                            tB_answer.Text = "Решение найдено на " + (k + 1) + " эпохе! Fmin = " + newAvgFuncValue + "; X = " + startPhenotype;
                            break;
                        }
                    }
                    oldPopulation = newPopulation;
                }
                if (k == numOfGenerations) tB_answer.Text = "Решение не найдено!";
            }
            catch (Exception e)
            {
                throw new Exception(e.Message + "\nНе удалось выполнить генетический алгоритм!");
            }
        }

        // запуск генетического алгоритма
        private void btn_compute_Click(object sender, EventArgs e)
        {
            try
            {
                // получение данных, введенных пользователем
                int numOfGenerations = Convert.ToInt32(tB_numOfGenerations.Text);
                if (numOfGenerations < 1) throw new Exception("Кол-во поколений должно быть не менее 1");
                int numOfIndividuals = Convert.ToInt32(tB_numOfIndividuals.Text);
                if (numOfIndividuals < 2) throw new Exception("Кол-во особей должно быть не менее двух для возможности скрещивания");
                int numOfCrosses = Convert.ToInt32(tB_numOfCrosses.Text);
                if (numOfGenerations < 1) throw new Exception("Кол-во скрещиваний должно быть не менее 1");
                int numOfMutations = Convert.ToInt32(tB_numOfMutations.Text);
                if ((numOfMutations < 1) || (numOfMutations > numOfIndividuals)) throw new Exception("Кол-во мутаций должно быть не менее 1 и не больше кол-ва особей в популяции");

                int a = Convert.ToInt32(tB_a.Text);
                int b = Convert.ToInt32(tB_b.Text);
                int c = Convert.ToInt32(tB_c.Text);
                int d = Convert.ToInt32(tB_d.Text);
                if (d == 0) throw new Exception("Параметр d не должен быть равен нулю. Уравнение должно быть кубическим.");

                int min_x = Convert.ToInt32(tB_min_x.Text);
                int max_x = Convert.ToInt32(tB_max_x.Text);
                if (max_x < min_x) throw new Exception("Максимальное значение должно быть больше минимального");

                // если пользователь выбрал найти максимум функции - флаг установлен в true, иначе в false
                bool maximisationFlag = comboBox_search.Text.Equals("Максимум");

                string startOutput = ""; // текст для вывода начальной популяции
                string resOutput = ""; // текст для вывода процесса функционирования генетического алгоритма

                // запуск генетического алгоритма
                geneticAlgorithm(numOfGenerations, numOfIndividuals, numOfCrosses, numOfMutations, 
                    a, b, c, d, min_x, max_x, maximisationFlag, ref startOutput, ref resOutput);

                // вывод полученных результатов в соответствующие поля
                form2.addTextTo_tB_startPopulation(startOutput);
                form2.addTextTo_tB_resAlgorithm(resOutput);
                btn_res.Enabled = true;
            }
            catch (Exception err)
            {
                startView();
                MessageBox.Show(err.Message + "\nНе удалось обработать нажатие на кнопку. Проверьте все параметры ввода!");
            }
        }
        // открытие второго окна
        private void btn_res_Click(object sender, EventArgs e)
        {
            form2.Show();
        }
    }
}
