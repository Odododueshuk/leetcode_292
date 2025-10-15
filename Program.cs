namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input=Console.ReadLine();
            int n = Convert.ToInt32(input);
            Console.WriteLine(canWinNim(n));
            bool canWinNim(int n)
            {
                //1.輸入石頭數量

                //2.判斷輸贏
                bool willwin;
                int remainder;
                remainder = n % 4;
                if (remainder == 0)
                {
                    willwin = false;
                }
                else
                {
                    willwin = true;
                }
                //3.輸出
                bool result;
                result = willwin;
                return result;
            }
        }
    }
}
