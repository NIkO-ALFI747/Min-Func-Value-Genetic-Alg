namespace Min_Func_Value_Genetic_Alg._2._0
{
    internal class CubicFunction
    {
        int a, b, c, d;
        public int minArg, maxArg;
        public CubicFunction(int a, int b, int c, int d, int minArg, int maxArg)
        {
            this.a = a; 
            this.b = b; 
            this.c = c; 
            this.d = d;
            this.minArg = minArg;
            this.maxArg = maxArg;
        }
        // вычисление кубической функции
        public double getVal(int x)
        {
            return a * Math.Pow(x, 3) + b * Math.Pow(x, 2) + c * x + d;
        }
        public double[] getVals(int[] x)
        {
            var funcVals = new double[x.Count()];
            for (int i = 0; i < x.Count(); i++)
                funcVals[i] = getVal(x[i]);
            return funcVals;
        }
        public (int a, int b, int c) getDFByDX()
        {
            return (3 * a, 2 * b, c);
        }
    }
}
