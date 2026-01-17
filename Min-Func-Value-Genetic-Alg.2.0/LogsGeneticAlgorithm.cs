namespace Min_Func_Value_Genetic_Alg._2._0
{
    internal class LogsGeneticAlgorithm
    {
        public int numOfGenes;
        public List<int[]> phenotype;
        public List<int[]> decimalIndividuals;
        public List<byte[][]> binaryIndividuals;

        public List<double[]> funcVals;
        public List<double[]> fitnessVals;
        public List<double> avgVals;

        public List<double[]> Ps;
        public List<int[]> parentsIds;

        public List<byte[][]> binaryDescendants;

        public List<byte[][]> binaryMutatedDescendants;
        public List<int[][]> mutationBoundaries;

        public List<int[]> decimalDescendants;
        public List<int[]> descendantsPhenotype;
        public List<double[]> descendantsFuncVals;
        public LogsGeneticAlgorithm() {
            phenotype = new List<int[]>();
            decimalIndividuals = new List<int[]>();
            binaryIndividuals = new List<byte[][]>();

            funcVals = new List<double[]>();
            fitnessVals = new List<double[]>();
            avgVals = new List<double>();

            Ps = new List<double[]>();
            parentsIds = new List<int[]>();

            binaryDescendants = new List<byte[][]>();

            binaryMutatedDescendants = new List<byte[][]>();
            mutationBoundaries = new List<int[][]>();

            decimalDescendants = new List<int[]>();
            descendantsPhenotype = new List<int[]>();
            descendantsFuncVals = new List<double[]>();
        }

        public string getArrayValsOutput<T>(T[] array, string separator = "")
        {
            var output = "";
            for (int i = 0; i < array.Count(); i++)
                output += array[i] + separator;
            return output;
        }
        public string getArrayIdValsOutput(int[] array, string separator = "")
        {
            var output = "";
            for (int i = 0; i < array.Count(); i++)
                output += array[i] + 1 + separator;
            return output;
        }

        // популяция
        public string getStartPopulationDetailOutput(int id)
        {
            string startPopulationData = "";
            string startPopulationTitle = "№ ос. | битовое | дес. | фен. | зн. ф-ии | присп.| Ps";
            string binaryIndividualsOutput;
            
            for (int i = 0; i < phenotype[id].Count(); i++)
            {
                binaryIndividualsOutput = getArrayValsOutput(binaryIndividuals[id][i]);
                startPopulationData += i + 1 + "        |  " + binaryIndividualsOutput + "  |  " + decimalIndividuals[id][i] + "   |   " +
                    phenotype[id][i] + "   |  " + funcVals[id][i] + " |  " + fitnessVals[id][i] + "  |  " + Ps[id][i] + "\r\n";
            }
            return startPopulationTitle + "\r\n" + startPopulationData;
        }
        public string getStartPopulationOutput(int id)
        {
            string startPopulationData = "";
            string startPopulationTitle = "№ ос. | битовое | дес. | фен. | зн. ф-ии";
            string binaryIndividualsOutput;

            for (int i = 0; i < phenotype[id].Count(); i++)
            {
                binaryIndividualsOutput = getArrayValsOutput(binaryIndividuals[id][i]);
                startPopulationData += i + 1 + "        |  " + binaryIndividualsOutput + "  |  " + decimalIndividuals[id][i] + "   |   " +
                    phenotype[id][i] + "   |  " + funcVals[id][i] + "\r\n";
            }
            return startPopulationTitle + "\r\n" + startPopulationData;
        }

        public string getDescendantsPopulationOutput(int id)
        {
            string descendantsPopulationData = "";
            string descendantsPopulationTitle = "№ ос. | битовое | дес. | фен. | зн. ф-ии";
            string binaryMutatedDescendantsOutput;

            for (int i = 0; i < descendantsPhenotype[id].Count(); i++)
            {
                binaryMutatedDescendantsOutput = getArrayValsOutput(binaryMutatedDescendants[id][i]);
                descendantsPopulationData += i + 1 + "        |  " + binaryMutatedDescendantsOutput + "  |  " + decimalDescendants[id][i] + "   |   " +
                    descendantsPhenotype[id][i] + "   |  " + descendantsFuncVals[id][i] + "\r\n";
            }
            return descendantsPopulationTitle + "\r\n" + descendantsPopulationData;
        }
        public string getDetailOutput(int startId = 0)
        {
            string detailOutput = "";
            string binaryDescendantsOutput, mutationBoundariesOutput;
            detailOutput += "Кол-во генов: " + numOfGenes + "\r\n\r\n";
            for (int i = startId; i < funcVals.Count; i++)
            {
                detailOutput += "Итерация: " + i + "\r\n\r\n";
                detailOutput += getStartPopulationDetailOutput(i) + "\r\n";
                detailOutput += "Среднее значение целевой функции: " + avgVals[i] + "\r\n\r\n";
                detailOutput += "Индексы выбранных особей для скрещивания: " + getArrayIdValsOutput(parentsIds[i], " ") + "\r\n\r\n";
                binaryDescendantsOutput = "";
                for (int j = 0; j < binaryDescendants[i].GetLength(0); j++)
                    binaryDescendantsOutput += getArrayValsOutput(binaryDescendants[i][j]) + "\r\n";
                detailOutput += "Потомки в бинарном представлении: \r\n" + binaryDescendantsOutput + "\r\n";
                mutationBoundariesOutput = "";
                for (int j = 0; j < mutationBoundaries[i].GetLength(0); j++)
                    mutationBoundariesOutput += getArrayValsOutput(mutationBoundaries[i][j], " ") + "\r\n";
                detailOutput += "Границы транслокации: \r\n" + mutationBoundariesOutput + "\r\n";
                detailOutput += "Потомки после мутации: \r\n" + getDescendantsPopulationOutput(i) + "\r\n";
                detailOutput += "Новый фенотип: \r\n" + getArrayValsOutput(phenotype[i+1], "\r\n") + "\r\n\r\n";
            }
            return detailOutput;
        }
        public string getOutput(int startId = 0)
        {
            string output = "";
            for (int i = startId; i < funcVals.Count; i++)
            {
                output += "Итерация: " + i + "\r\n\r\n";
                output += getStartPopulationOutput(i) + "\r\n";
                output += "Среднее значение целевой функции: " + avgVals[i] + "\r\n\r\n";
            }
            return output;
        }
    }
}