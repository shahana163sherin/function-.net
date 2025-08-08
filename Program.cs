namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int Hello(string message)
            {
                return message.Length;
            }
            //int length= Hello("Hello, World!");
            Console.WriteLine(Hello("Hello, World!"));
            Console.WriteLine("-----------------------");

            string Hy(string message)
            {
                return message;
            }
            Console.WriteLine(Hy("Hello, World!"));
            void ChangeValue(ref int num1)
            {
                num1 = 20;
            }
            int x1 = 10;
            ChangeValue(ref x1);
            Console.WriteLine(x1);
            //pass by reference here the value of x changed to 20
            Console.WriteLine("-----------------------");



            void ChangeValue1(int num)
            {
                num = 20;
            }
            int x = 10;
            ChangeValue1(x);
            Console.WriteLine(x);
            //pass by value.here the value of does not changed to 20
            Console.WriteLine("-----------------------");


            void Example(out int x2)
            {
                x2 = 10;

            }
            int y = 20;
            Console.WriteLine(y);
            Example(out y);
            Console.WriteLine(y);
            Console.WriteLine("-----------------------");
            void Another (int s,out int j)
            {
                j = s * s;
            }
            int res = 20;
            Console.WriteLine("before" + res);
            Another(10,out res);
            Console.WriteLine("after" + res);

        }
    }
}
