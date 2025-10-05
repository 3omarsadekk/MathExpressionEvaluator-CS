using ConsoleApp72;
using System;

public class App
{
	public static void Run(string[] args)
	{
		while (true)
		{
            Console.WriteLine("please entar Math Expretion");
            var input = Console.ReadLine();
            var expr = ExprtionParcer.parse(input);
            Console.WriteLine($"Left side ={expr.LeftSideOPerand} oprition{expr.Opretion},riget side = {expr.RightSideOPerand}");
            Console.WriteLine($"{input} = {EvaluatrExperssion(expr)}");

		}
	}

    private static object EvaluatrExperssion(MathExprression expr)
    {
        if(expr.Opretion == Math_Opretion.Addition)
            return expr.LeftSideOPerand + expr.RightSideOPerand;
        else if(expr.Opretion == Math_Opretion.Subtract)
            return expr.LeftSideOPerand - expr.RightSideOPerand;
        else if(expr.Opretion == Math_Opretion.Multiplication)
            return expr.LeftSideOPerand * expr.RightSideOPerand;
        else if(expr.Opretion == Math_Opretion.Division)
            return expr.LeftSideOPerand / expr.RightSideOPerand;
        else if(expr.Opretion == Math_Opretion.Modulus)
            return expr.LeftSideOPerand % expr.RightSideOPerand;
        else if (expr.Opretion == Math_Opretion.Poewr)
            return Math.Pow(expr.LeftSideOPerand, expr.RightSideOPerand);
        else if(expr.Opretion == Math_Opretion.Sin)
            return Math.Sin(expr.RightSideOPerand);
        else if(expr.Opretion == Math_Opretion.Cos)
            return Math.Cos(expr.RightSideOPerand);
        else if(expr.Opretion == Math_Opretion.Tan)
            return Math.Tan(expr.RightSideOPerand);

        return 0;
    }
}
