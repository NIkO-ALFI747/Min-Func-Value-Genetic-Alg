namespace Min_Func_Value_Genetic_Alg._2._0
{
    internal class UniqueRandomNumbersGenerator
    {
        Random random;
        public UniqueRandomNumbersGenerator(Random random)
        {
            this.random = random;
        }

        // генерация случайного числа, которое не содержится в наборе generatedNumbers
        // диапазон генерации: от minBoundary до maxBoundary
        public int generateNumber(int minBoundary, int maxBoundary, HashSet<int> generatedNumbers)
        {
            if ((maxBoundary+1 - minBoundary) <= generatedNumbers.Count)
                throw new Exception("Сгенерированы все возможные уникальные числа в диапазоне от " + minBoundary + " до " + maxBoundary);
            int randomNumber;
            do
            {
                randomNumber = random.Next(minBoundary, maxBoundary + 1);
            } while (generatedNumbers.Contains(randomNumber));
            generatedNumbers.Add(randomNumber);
            return randomNumber;
        }

        // генерация массива уникальных случайных чисел, которые не содержатся в наборе generatedNumbers
        // диапазон генерации: от minBoundary до maxBoundary
        public int[] generateArray(int numOfElements, int minBoundary, int maxBoundary)
        {
            return generateArray(numOfElements, minBoundary, maxBoundary, new HashSet<int>());
        }
        public int[] generateArray(int numOfElements, int minBoundary, int maxBoundary, HashSet<int> generatedNumbers)
        {
            if ((maxBoundary+1 - minBoundary - generatedNumbers.Count) < numOfElements)
                throw new Exception("Требуется сгенерировать больше чисел, чем доступно в диапазоне в соответсвии с набором уже сгенерированных чисел");
            int[] array = new int[numOfElements];
            for (int i = 0; i < numOfElements; i++)
                array[i] = generateNumber(minBoundary, maxBoundary, generatedNumbers);
            return array;
        }

        // получение случайного индекса из списка, согласно значениям вероятностей
        public int generateIdByProbs(double[] probs, HashSet<int> generatedNumbers)
        {
            if (probs.Count() <= generatedNumbers.Count())
                throw new Exception("Сгенерированы все возможные уникальные числа");
            
            double randomNumber, upto;
            int randomIndex = new int();
            do
            {
                // генерация случайного вещественного числа
                randomNumber = random.NextDouble();
                upto = 0.0; // накопленная вероятность (up to - вплоть до)
                for (int i = 0; i < probs.Count(); i++)
                {
                    if (upto + probs[i] >= randomNumber)
                    {
                        randomIndex = i;
                        break;
                    }
                    upto += probs[i];
                }
            } while (generatedNumbers.Contains(randomIndex));
            generatedNumbers.Add(randomIndex);
            return randomIndex;
        }
        public int[] generateIdsByProbs(int numOfIds, double[] probs)
        {
            return generateIdsByProbs(numOfIds, probs, new HashSet<int>());
        }
        public int[] generateIdsByProbs(int numOfIds, double[] probs, HashSet<int> generatedNumbers)
        {
            int[] ids = new int[numOfIds];
            for (int i = 0; i < numOfIds; i++)
                ids[i] = generateIdByProbs(probs, generatedNumbers);
            return ids;
        }
    }
}
