namespace Program
{
    class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Main thread started..");

            //create two instances of thread
            Thread NumberThread = new Thread(PrintNumbers);
            Thread AlphabetThread = new Thread(PrintAlphabets);

            NumberThread.Name = "Thread 1";
            AlphabetThread.Name = "Thread 2";

            NumberThread.Start();
            AlphabetThread.Start();

            NumberThread.Join();
            AlphabetThread.Join();

            Console.WriteLine("Main thread Completed!");

        }

        public static void PrintNumbers()
        {
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine("[thread:1] -> Number:" + i);
                Thread.Sleep(300);
            }
        }

        public static void PrintAlphabets()
        {
            for (char ch = 'A'; ch <= 'J'; ch++)
            {
                Console.WriteLine("[thread:2] -> Alphabet:" + ch);
                Thread.Sleep(300);
            }
        }
    }
}
