namespace Min_Func_Value_Genetic_Alg._2._0
{
    internal class MinSearchGeneticAlgorithm
    {
        Random random;
        UniqueRandomNumbersGenerator uniqueRandomNumbersGenerator;
        public MinSearchGeneticAlgorithm(){
            random = new Random();
            uniqueRandomNumbersGenerator = new UniqueRandomNumbersGenerator(random);
        }

        // генерация фенотипа уникальными случайными значениями в диапазоне от
        // minPossibleArgValue до maxPossibleArgValue
        int[] generatePhenotype(int minPossibleArgValue, int maxPossibleArgValue, int numOfIndividuals)
        {
            if ((maxPossibleArgValue - minPossibleArgValue) < numOfIndividuals)
                throw new Exception("Кол-во особей в популяции больше размера диапазона значений аргумента функции.");
            return uniqueRandomNumbersGenerator.generateArray(numOfIndividuals, minPossibleArgValue, maxPossibleArgValue);
        }
        // преобразование фенотипа phenotype, который может содержать как отрицательные,
        // так и положительные числа, в особь в десятичном представлении начиная от 0, путем вычитания минимально
        // возможного числа из каждого элемента
        int[] phenotypeToDecimalIndividuals(int minPossibleArgValue, int[] phenotype)
        {
            int[] decimalIndividuals = new int[phenotype.Count()];
            for (int i = 0; i < phenotype.Count(); i++)
                decimalIndividuals[i] = phenotype[i] - minPossibleArgValue;
            return decimalIndividuals;
        }
        // преобразование особи в десятичном представлении positivePh в фенотип, который может
        // содержать как отрицательные, так и положительные числа, путем добавления минимально
        // возможного числа к каждому элементу
        int[] decimalIndividualsToPhenotype(int minPossibleArgValue, int[] decimalIndividuals)
        {
            int[] phenotype = new int[decimalIndividuals.Count()];
            for (int i = 0; i < decimalIndividuals.Count(); i++)
                phenotype[i] = decimalIndividuals[i] + minPossibleArgValue;
            return phenotype;
        }
        // получение кол-ва генов
        int getNumOfGenes(int maxPositiveValue)
        {
            double powerOfTwo_dbl = Math.Log(maxPositiveValue, 2.0);
            int powerOfTwo_int = (int)Math.Truncate(powerOfTwo_dbl); // округление до меньшего целого
            // если log вернул не целое число, тогда к полученному значению powerOfTwo_int прибавляем единицу
            return ((maxPositiveValue + 1) % powerOfTwo_int != 0) ? powerOfTwo_int + 1 : powerOfTwo_int;
        }
        // преобразование особи из десятичного представления в двоичное (массив генов)
        byte[] decimalToBinaryIndividual(int decimalIndividual, int numOfGenes)
        {
            byte[] binaryIndividual = new byte[numOfGenes];
            byte mod;
            int i, j = 0;
            for (i = decimalIndividual; i > 0; i = (i - mod) / 2, j++)
            {
                mod = Convert.ToByte(i % 2);
                // остатки от деления записываются в порядке следования справа налево
                binaryIndividual[j] = mod;
            }
            // если десятичное число не покрывает необходимое кол-во разрядов,
            // оставшиеся разряды будут заполнены нулями
            for (; j < numOfGenes; j++)
                binaryIndividual[j] = 0;
            return binaryIndividual;
        }
        // преобразование двоичного представления особи в десятичное
        int binaryToDecimalIndividual(byte[] binaryIndividual)
        {
            int decimalIndividual = 0;
            for (int i = 0; i < binaryIndividual.Count(); i++)
                decimalIndividual += binaryIndividual[i] * (int)Math.Pow(2, i);
            return decimalIndividual;
        }
        byte[][] decimalToBinaryIndividuals(int[] decimalIndividuals, int numOfGenes)
        {
            var binaryIndividuals = new byte[decimalIndividuals.Count()][];
            for (int i = 0; i < decimalIndividuals.Count(); i++)
                binaryIndividuals[i] = decimalToBinaryIndividual(decimalIndividuals[i], numOfGenes);
            return binaryIndividuals;
        }
        int[] binaryToDecimalIndividuals(byte[][] binaryIndividuals)
        {
            var decimalIndividuals = new int[binaryIndividuals.Count()];
            for (int i = 0; i < binaryIndividuals.Count(); i++)
                decimalIndividuals[i] = binaryToDecimalIndividual(binaryIndividuals[i]);
            return decimalIndividuals;
        }

        double[] getFitness(List<double[]> funcVals)
        {
            double startingPoint;
            if (funcVals.Count == 1)
                // для поиска минимума отсчитываем приспособленности значений от максимума
                startingPoint = MathSTD.max(funcVals[0]);
            else
            {
                // по мере увеличения размера списка funcVals точка отсчета (граница) будет приближаться к точке минимума;

                // для того, чтобы приспособленность худшей особи на текущей итерации обучения была ненулевой за точку
                // отчета startingPoint берется значение функции, полученное на предыдущей итерации обучения, такое,
                // что для любого i положительная разница между значением funcVals[funcVals.Count-2][i]
                // и max(funcVals[funcVals.Count-1]) является минимальной;
                // если такого числа не найдется то startingPoint = max(funcVals[funcVals.Count-1])
                var maxLastFuncVals = MathSTD.max(funcVals[funcVals.Count - 1]);
                double[] differences = new double[funcVals[funcVals.Count - 2].Count()];
                for (int i = 0; i < differences.Count(); i++)
                {
                    differences[i] = funcVals[funcVals.Count - 2][i] - maxLastFuncVals;
                }
                var positiveMinDifference = MathSTD.positiveMin(differences);
                startingPoint = positiveMinDifference > 0 ? positiveMinDifference : maxLastFuncVals;
            }
            var fitness = new double[funcVals[funcVals.Count - 1].Count()];
            for (int i = 0; i < funcVals[funcVals.Count - 1].Count(); i++)
                // отнимаем значение точки отсчета от каждого значения функции
                fitness[i] = Math.Abs(funcVals[funcVals.Count - 1][i] - startingPoint);
            return fitness;
        }
        // получение распределения вероятностей выбора особей путем
        // деления каждого значения приспособленности на сумму всех приспособленностей
        double[] getPs(double[] fitness)
        {
            var Ps = new double[fitness.Count()];
            var fitnessSum = MathSTD.sum(fitness);
            for (int i = 0; i < fitness.Count(); i++)
            {
                if (fitness[i] != 0)
                    Ps[i] = fitness[i] / fitnessSum;
                else
                    Ps[i] = 0;
            }
            return Ps;
        }
        // получение индексов особей-родителей согласно значениям вероятностей
        // с использованием отбора "Рулетка",
        // при этом в любой паре родителей индексы не совпадают
        int[] selectionByRoulette(double[] Ps, int numOfCrosses)
        {
            var numOfParents = numOfCrosses * 2; // при любом numOfCrosses кол-во особей-родителей будет четным
            var parentsAllIds = new int[numOfParents];
            int[] parents2Ids; // для сравнения индексов родителей между собой

            int numOfNonZeroPs = 0;
            for (int i = 0; i < Ps.Count(); i++)
                if (Ps[i] != 0)
                    numOfNonZeroPs++;
            if (numOfNonZeroPs > 1)
            {
                for (int i = 0; i < numOfCrosses; i++)
                {
                    parents2Ids = uniqueRandomNumbersGenerator.generateIdsByProbs(2, Ps);
                    for (int j = 0; j < parents2Ids.Count(); j++)
                        parentsAllIds[i * parents2Ids.Count() + j] = parents2Ids[j];
                }
            }
            else if (numOfNonZeroPs == 1)
            {
                parents2Ids = new int[2];
                for (int i = 0; i < parents2Ids.Count(); i++)
                    parents2Ids[i] = -1;
                for (int i = 0; i < Ps.Count(); i++)
                {
                    if (Ps[i] != 0)
                    {
                        parents2Ids[0] = i;
                        if (parents2Ids[1] != -1) break;
                    }
                    else
                    {
                        parents2Ids[1] = i;
                        if (parents2Ids[0] != -1) break;
                    }
                }
                for (int i = 0; i < numOfCrosses; i++)
                    for (int j = 0; j < parents2Ids.Count(); j++)
                        parentsAllIds[i * parents2Ids.Count() + j] = parents2Ids[j];
            }
            else
            {
                int parentId = 0;
                for (int i = 0; i < numOfCrosses; i++)
                    for (int j = 0; j < 2; j++)
                        parentsAllIds[i * 2 + j] = parentId;
            }
            
            return parentsAllIds;
        }
        // отбор oldPhenotype.Count() лучших особей для новой популяции
        int[] selectionByPriority(int[] descendantsPhenotype, int[] oldPhenotype, double[] descendantsFuncVals, double[] oldFuncVals)
        {
            var newPhenotype = new int[oldPhenotype.Count()];
            var sortableArraySize = oldPhenotype.Count() + descendantsPhenotype.Count();
            var sortableArray = new KeyValuePair<int, double>[sortableArraySize];
            int j = 0;
            for (int i = 0; i < sortableArraySize; i++)
            {
                if (i < oldPhenotype.Count())
                {
                    sortableArray[i] = new KeyValuePair<int, double>(oldPhenotype[i], oldFuncVals[i]);
                }
                else
                {
                    sortableArray[i] = new KeyValuePair<int, double>(descendantsPhenotype[j], descendantsFuncVals[j]);
                    j++;
                }
            }
            sortableArray = STD.selectionSort(sortableArray);
            for (int i = 0; i < oldPhenotype.Count(); i++)
                newPhenotype[i] = sortableArray[i].Key;
            return newPhenotype;
        }
        // получение массива потомков в бинарной форме с использованием оператора скрещивания одноточечный кроссовер
        byte[][] singlePointCrossover(byte[][] binaryIndividuals, int[] parentsIds)
        {
            var binaryParents = new byte[parentsIds.Count()][];
            var binaryDescendants = new byte[parentsIds.Count()][];
            var breakPoints = new int[parentsIds.Count() / 2];
            var numOfGenes = binaryIndividuals[0].Count();

            for (int i = 0; i < parentsIds.Count(); i += 2)
            {
                binaryParents[i] = new byte[numOfGenes];
                binaryParents[i + 1] = new byte[numOfGenes];
                binaryDescendants[i] = new byte[numOfGenes];
                binaryDescendants[i + 1] = new byte[numOfGenes];

                // выбор точки разрыва, которая может содержать индексы в диапазоне [1:numOfGenes-2]
                int randValue = random.Next(1, numOfGenes - 1);
                breakPoints[i / 2] = randValue;

                // обмен значениями генов между особями-родителями
                int j;
                for (j = 0; j <= randValue; j++)
                {
                    binaryParents[i][j] = binaryIndividuals[parentsIds[i]][j];
                    binaryParents[i + 1][j] = binaryIndividuals[parentsIds[i + 1]][j];
                    binaryDescendants[i][j] = binaryParents[i + 1][j];
                    binaryDescendants[i + 1][j] = binaryParents[i][j];
                }
                for (; j < numOfGenes; j++)
                {
                    binaryParents[i][j] = binaryIndividuals[parentsIds[i]][j];
                    binaryParents[i + 1][j] = binaryIndividuals[parentsIds[i + 1]][j];
                    binaryDescendants[i][j] = binaryParents[i][j];
                    binaryDescendants[i + 1][j] = binaryParents[i + 1][j];
                }
            }
            return binaryDescendants;
        }
        (byte[] binaryMutatedDescendant, int[] mutationBoundary) mutationByTranslocation(byte[] binaryDescendant)
        {
            byte[] binaryMutatedDescendant = new byte[binaryDescendant.Count()];
            // выбор случайного кол-ва генов для перемещения
            int rangeSize = random.Next(1, binaryDescendant.Count());
            // выбор границ диапазона генов для перемещения
            int leftBoundary = random.Next(0, binaryDescendant.Count() - rangeSize + 1);
            int rightBoundary = leftBoundary + rangeSize - 1;
            int shiftSize;
            
            if (leftBoundary == 0)
            {
                // размер сдвига вправо определяется случайным выбором из диапазона от 1 до
                // размера диапазона (правая граница: конечный индекс хромосомы)
                shiftSize = random.Next(1, binaryDescendant.Count() - rightBoundary);
            }
            else if (rightBoundary == binaryDescendant.Count() - 1)
            {
                // размер сдвига влево определяется случайным выбором из диапазона от 1 до
                // левой границы + 1
                shiftSize = -random.Next(1, leftBoundary + 1);
            }
            else
            {
                // если диапазон генов для перемещения
                // не включает крайние гены хромосомы,
                // выбирается направление сдвига случайным образом
                int direction = random.Next(0, 2);
                shiftSize = (direction == 0) ? -random.Next(1, leftBoundary + 1) : random.Next(1, binaryDescendant.Count() - rightBoundary);
            }
            int newLeftBoundary = leftBoundary + shiftSize;
            int newRightBoundary = rightBoundary + shiftSize;
            // запись генов на новые позиции
            for (int i = 0, j = leftBoundary, k = 0; i < binaryDescendant.Count(); i++)
            {
                if ((i >= newLeftBoundary) && (i <= newRightBoundary))
                {
                    binaryMutatedDescendant[i] = binaryDescendant[j];
                    j++;
                }
                else
                {
                    if ((k >= leftBoundary) && (k <= rightBoundary)) k += rangeSize;
                    binaryMutatedDescendant[i] = binaryDescendant[k];
                    k++;
                }
            }
            int[] mutationBoundary = new int[] { leftBoundary, rightBoundary, newLeftBoundary, newRightBoundary };
            return (binaryMutatedDescendant, mutationBoundary);
        }
        (byte[][], int[][] mutationBoundaries) mutations(byte[][] binaryDescendants, int numOfMutations)
        {
            byte[][] binaryMutatedDescendants = new byte[binaryDescendants.Count()][];
            int[][] mutationBoundaries = new int[numOfMutations][];
            var numOfGenes = binaryDescendants[0].Count();

            // выбор случайных индексов потомков для мутации
            int[] descendantsIdsArr = uniqueRandomNumbersGenerator.generateArray(numOfMutations, 0, binaryDescendants.Count()-1);
            HashSet<int> descendantsIds = new HashSet<int>();
            
            for (int i = 0; i < descendantsIdsArr.Count(); i++)
            {
                descendantsIds.Add(descendantsIdsArr[i]);
                (var binaryMutatedDescendantsRes, var mutationBoundariesRes) = mutationByTranslocation(binaryDescendants[descendantsIdsArr[i]]);
                binaryMutatedDescendants[descendantsIdsArr[i]] = binaryMutatedDescendantsRes;
                mutationBoundaries[i] = mutationBoundariesRes;
            }
            for (int i = 0; i < binaryDescendants.Count(); i++)
            {
                if (!descendantsIds.Contains(i))
                {
                    binaryMutatedDescendants[i] = new byte[numOfGenes];
                    for (int k = 0; k < numOfGenes; k++)
                        binaryMutatedDescendants[i][k] = binaryDescendants[i][k];
                }
            }

            return (binaryMutatedDescendants, mutationBoundaries);
        }
        bool stopСondition(List<int[]> phenotype)
        {
            var solution = phenotype[phenotype.Count - 1][0];
            for (int i = phenotype.Count - 1; i >= phenotype.Count - 2; i--)
                for (int j = 0; j < phenotype[i].Count(); j++)
                    if (phenotype[i][j] != solution) return false;
            return true;
        }
        public (double min, LogsGeneticAlgorithm logs) fit(int numOfGenerations, int numOfIndividuals, int numOfCrosses,
            int numOfMutations, CubicFunction func)
        {
            random = new Random();
            uniqueRandomNumbersGenerator = new UniqueRandomNumbersGenerator(random);
            var logs = new LogsGeneticAlgorithm();
            logs.numOfGenes = getNumOfGenes(func.maxArg);

            int i = 0;
            // 1 шаг. Формирование популяции
            logs.phenotype.Add(generatePhenotype(func.minArg, func.maxArg, numOfIndividuals)); // генерация случайного фенотипа
            // Основной цикл генетического алгоритма
            for (; i < numOfGenerations; i++)
            {
                logs.decimalIndividuals.Add(phenotypeToDecimalIndividuals(func.minArg, logs.phenotype[i]));
                logs.binaryIndividuals.Add(decimalToBinaryIndividuals(logs.decimalIndividuals[i], logs.numOfGenes)); // получение двоичного представления исходной популяции

                // 2 шаг. Оценка особей популяции
                logs.funcVals.Add(func.getVals(logs.phenotype[i])); // формирование значений функции
                logs.fitnessVals.Add(getFitness(logs.funcVals)); // формирование приспособленности особей
                logs.avgVals.Add(MathSTD.avg(logs.funcVals[i])); // формирование среднего значения

                // 3 шаг. Отбор
                logs.Ps.Add(getPs(logs.fitnessVals[i])); // получение распределения вероятностей приспособленностей особей
                logs.parentsIds.Add(selectionByRoulette(logs.Ps[i], numOfCrosses)); // отбор индексов родительских особей с использованием рулетки

                // 4 шаг. Скрещивание
                logs.binaryDescendants.Add(singlePointCrossover(logs.binaryIndividuals[i], logs.parentsIds[i]));

                // 5 шаг. Мутация
                (var binaryMutatedDescendants, var mutationBoundaries) = mutations(logs.binaryDescendants[i], numOfMutations);
                logs.binaryMutatedDescendants.Add(binaryMutatedDescendants);
                logs.mutationBoundaries.Add(mutationBoundaries);

                // 6 шаг. Формирование новой популяции
                logs.decimalDescendants.Add(binaryToDecimalIndividuals(logs.binaryMutatedDescendants[i]));
                logs.descendantsPhenotype.Add(decimalIndividualsToPhenotype(func.minArg, logs.decimalDescendants[i]));
                logs.descendantsFuncVals.Add(func.getVals(logs.descendantsPhenotype[i]));

                logs.phenotype.Add(selectionByPriority(logs.descendantsPhenotype[i], logs.phenotype[i], logs.descendantsFuncVals[i], logs.funcVals[i]));

                // 7 шаг. Проверка условия останова
                if (stopСondition(logs.phenotype)) break;
            }

            return (MathSTD.min(logs.funcVals[logs.funcVals.Count - 1]), logs);
        }

    }
}
