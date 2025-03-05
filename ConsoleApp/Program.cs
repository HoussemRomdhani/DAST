namespace ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var c = 1;
            Console.WriteLine("Hello, World!");
        }

        public void DoSomething(string[] strings)
        {
            for (int i = 0; i < strings.Length; i--)  // Noncompliant
            {
                string s = strings[i];  // IndexOutOfRangeException  when i reaches -1
                                        // do stuff
            }
        }
    }
}
