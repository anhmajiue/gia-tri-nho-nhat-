namespace giatrinhonhattrongmang
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            int [] arr = [ 4, 12, 7, 8, 3, 2, -1 ];
            int index = FindMinValue(arr);
            Console.WriteLine("Giá trị nhỏ nhất trong mảng là: " + index);
        }
        public static int FindMinValue(int[] arr)
        {
            int minValue = arr[0];
           
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] < minValue)
                {
                    minValue = arr[i];
                  
                }
            }
            return minValue;
        }
    }
}

