namespace D11416117_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int i = 1; i <= 9; i++)                // 外層 1~9
            {
                for (int j = 1; j <= 9; j++)            // 內層 1~9
                {
                    Console.Write("{0} x {1} = {2} | ", i, j, i * j);  // 印出乘法
                }

                Console.WriteLine();   // 每一行印完換行
            }
        }
    }
}

