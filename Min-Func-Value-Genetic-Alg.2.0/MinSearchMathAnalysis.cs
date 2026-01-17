namespace Min_Func_Value_Genetic_Alg._2._0
{
    internal class MinSearchMathAnalysis
    {
        // вычисление минимума функции методами математического анализа
        static public double getMinFuncVal(CubicFunction func)
        {
            double[] funcVals;
            var minMaxNumOfArgs = 2;

            var df = func.getDFByDX();
            var roots = MathSTD.getQuadraticEquationRoots(df.a, df.b, df.c);
            funcVals = new double[roots.Count() + minMaxNumOfArgs];

            for (int i = 0; i < roots.Count(); i++)
                funcVals[i] = func.getVal(Convert.ToInt32(roots[i]));
            funcVals[roots.Count()] = func.getVal(func.minArg);
            funcVals[roots.Count() + 1] = func.getVal(func.maxArg);

            return MathSTD.min(funcVals);
        }
    }
}
