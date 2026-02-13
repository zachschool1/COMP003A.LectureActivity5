namespace COMP003A.LectureActivity5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DisplayWelcome();

            DisplayUserInfo("Zachary", 30);

            int newSum = CalculateSum(12, 2);
            Console.WriteLine(newSum);

            if (10 > 5)
            {
                int variable = 20;
                Console.WriteLine(variable);
            }

        }
        //i am still not sure about public static void, mostly the public static part. i know it has to do with scope and what can access it but i am not certain
        public static void DisplayWelcome()
        {
            
            Console.WriteLine("Welcome to Module 5.");
        }

        public static void DisplayUserInfo(string name, int age)
        {

            Console.WriteLine($"Name: {name}, Age: {age}");
        }

        public static int CalculateSum(int num1, int num2)
        {
            int sum = num1 + num2;
            
            Console.WriteLine($"the sum is: {sum}");
            return sum;
        }
    }
}
