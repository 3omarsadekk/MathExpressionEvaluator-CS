
namespace ConsoleApp72
{
    internal static class ExprtionParcer
    {
        private const string MathSymbols = "+*/%^";
        public static MathExprression parse(string input)
        { 
            input = input.Trim();
            
            var expr = new MathExprression();
            string token = "";
            bool leftsideInitialized = false;
            for (var i = 0; i < input.Length; i++)
            {
                var CurrentCar = input[i];
                if (char.IsDigit(CurrentCar))
                {
                    token += CurrentCar;
                    if (i == input.Length - 1 && leftsideInitialized)
                    {
                        expr.RightSideOPerand = double.Parse(token);
                    }

                }
                else if (MathSymbols.Contains(CurrentCar))
                {
                    if (!leftsideInitialized)
                    {
                        expr.LeftSideOPerand = double.Parse(token);
                        leftsideInitialized = true;
                        expr.Opretion = ParseMathOperiton(CurrentCar.ToString());
                        token = "";

                    }
                    expr.Opretion = ParseMathOperiton(CurrentCar.ToString());
                    token = "";
                }

                else if (CurrentCar == '-' && i > 0)
                {
                    if (expr.Opretion == Math_Opretion.Non)
                    {
                        expr.Opretion = Math_Opretion.Subtract;
                        expr.LeftSideOPerand = double.Parse(token);
                        leftsideInitialized = true;
                        token = "";
                    }
                    else
                        token += CurrentCar;


                }
                else if (char.IsLetter(CurrentCar))
                {
                    token += CurrentCar;
                    leftsideInitialized = true;

                }
                else if (CurrentCar == ' ')
                {
                    if (!leftsideInitialized)
                    {
                        expr.LeftSideOPerand = double.Parse(token);
                        leftsideInitialized = true;
                        token = " ";
                    }
                    else if (expr.Opretion == Math_Opretion.Non)
                    {
                        expr.Opretion = ParseMathOperiton(token);
                        token = "";
                    }

                }
                else token += CurrentCar;
            }


            return expr;
        }

        private static Math_Opretion ParseMathOperiton(string token)
        {
            switch (token.ToLower())
            {
                case "+":
                    return Math_Opretion.Addition;
                case "*":
                    return Math_Opretion.Multiplication;
                case "/":
                    return Math_Opretion.Division;
                case "%":
                case "mod":
                    return Math_Opretion.Modulus;
                case "^":
                case "Pow":
                    return Math_Opretion.Poewr;
                case "sin":
                    return Math_Opretion.Sin;
                case "cos":
                    return Math_Opretion.Cos;
                case "Tan":
                    return Math_Opretion.Tan;

                default:
                    return Math_Opretion.Non;

            }
        }
    }
}
