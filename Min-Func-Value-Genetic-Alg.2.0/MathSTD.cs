namespace Min_Func_Value_Genetic_Alg._2._0
{
    internal class MathSTD
    {
        // решение квадратного уравнения ax^2 + bx + c = 0
        static public double[] getQuadraticEquationRoots(int a, int b, int c)
        {
            double[] roots;
            double discriminant = (b * b) - (4 * a * c);

            if (discriminant > 0)
            {
                roots = new double[2];
                roots[0] = ((-b) + Math.Sqrt(discriminant)) / (2 * a);
                roots[1] = ((-b) - Math.Sqrt(discriminant)) / (2 * a);
            }
            else if (discriminant == 0)
            {
                roots = new double[1];
                roots[0] = -b / (2 * a);
            }
            else
                roots = new double[0];
            return roots;
        }

        // вычисление суммы значений массива
        static public double sum(double[] nums)
        {
            double sum = 0;
            for (int i = 0; i < nums.Count(); i++)
                sum += nums[i];
            return sum;
        }

        // вычисление среднего значения в массиве
        static public double avg(double[] nums)
        {
            double avg = 0;
            for (int i = 0; i < nums.Count(); i++)
                avg += nums[i];
            return avg / nums.Count();
        }

        // поиск минимального значения в массиве
        static public double min(double[] nums)
        {
            double min = nums[0];
            for (int i = 1; i < nums.Count(); i++)
                if (nums[i] < min) min = nums[i];
            return min;
        }

        // поиск минимального положительного значения в массиве
        static public double positiveMin(double[] nums)
        {
            double min = max(nums);
            for (int i = 0; i < nums.Count(); i++)
                if ((nums[i] < min) && (nums[i] > 0)) min = nums[i];
            if (min < 0) min = 0;
            return min;
        }

        // поиск максимального значения в массиве
        static public double max(double[] nums)
        {
            double max = nums[0];
            for (int i = 1; i < nums.Count(); i++)
                if (nums[i] > max) max = nums[i];
            return max;
        }
    }
}
