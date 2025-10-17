namespace L01.StatementVsExpression
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Statement
            /*
             * A statement can consist of a single line of code that ends in a semicolon, or a series of single-line statements in a block. 
             * A statement block is enclosed in {} brackets and can contain nested blocks.
            */

            // Declaration statement.
            int counter;

            // Assignment statement.
            counter = 1;

            // Declare and initialize
            const double pi = 3.14159;

            // foreach statement
            foreach (var item in new int[] { 1, 2, 3 })
            {

            }

            // for statement
            for (int i = 0; i < 10; i++)
            {

            }

            // if , if - else if -else , 
            if (true)
            {

            }

            // switch, jump, do, while  
            #endregion


            #region Expression
            /*
             * An expression is a combination of values, variables, operators, and function calls that evaluates to a single value. 
             * It produces a result.
            */

            var radius = 10;
            var area = 3.14 * (radius * radius); // Expression → 3.14 * (radius * radius) yield a value

            // Method invocation (this method yield void)
            Console.WriteLine(area);

            // new object creation 
            var names = new string[] { "ali", "ahmad", "reem" };
            #endregion
        }
    }
}