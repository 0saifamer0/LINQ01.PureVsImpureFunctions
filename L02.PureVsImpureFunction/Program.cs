namespace L02.PureVsImpureFunction
{
    internal class Program
    {
        static List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

        static void Main(string[] args)
        {
            //Print(numbers);

            //AddIntegerV1(2);
            //Print(numbers);

            //var x = 5;
            //AddIntegerV2(ref x);
            //Print(numbers);

            //AddIntegerV3(); // add random number
            //Print(numbers);
            //AddIntegerV3(); // add another random number
            //Print(numbers);

            //var newList = AddIntegerV4(numbers, 10);
            //Console.WriteLine("Old List");
            //Print(numbers);
            //Console.WriteLine("New List");
            //Print(newList);

            Console.ReadKey();
        }

        static void Print(List<int> source)
        {
            foreach (var item in source)
            {
                Console.Write($" {item}");
            }
            Console.WriteLine();
        }

        static void AddIntegerV1(int num)
        {
            numbers.Add(num); // impure → mutate global variable
        }

        static void AddIntegerV2(ref int num)
        {
            num++; // impure → mutate parameter
            numbers.Add(num);
        }

        static void AddIntegerV3()
        {
            numbers.Add(new Random().Next()); // impure → interaction with outside world
        }

        static List<int> AddIntegerV4(List<int> numbers, int num)
        {
            var result = new List<int>(numbers);
            result.Add(num);
            return result;
        }
    }
}
