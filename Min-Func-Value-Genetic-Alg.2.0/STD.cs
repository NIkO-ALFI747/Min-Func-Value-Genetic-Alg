namespace Min_Func_Value_Genetic_Alg._2._0
{
    internal class STD
    {
        static public KeyValuePair<int, double>[] selectionSort(KeyValuePair<int, double>[] array)
        {
            var sortedArray = new KeyValuePair<int, double>[array.Count()];
            for (int i = 0; i < array.Count(); i++)
                sortedArray[i] = array[i];
            for (int i = 0; i < sortedArray.Count() - 1; i++)
            {
                var smallestValId = i;
                for (int j = i + 1; j < sortedArray.Count(); j++)
                    if (sortedArray[j].Value < sortedArray[smallestValId].Value)
                        smallestValId = j;
                var temp = sortedArray[smallestValId];
                sortedArray[smallestValId] = sortedArray[i];
                sortedArray[i] = temp;
            }
            return sortedArray;
        }
    }
}
