namespace C44_G01_C_04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
        }
        #region Question 1
        static void ValueTypeExample()
        {
            int num = 10;
            ChangeValue(num);
            Console.WriteLine(num);
            ChangeValueRef(ref num);
            Console.WriteLine(num);
        }
        static void ChangeValue(int x) { x = 20; }
        static void ChangeValueRef(ref int x) { x = 20; }
        #endregion
        #region Question 2
        static void ReferenceTypeExample()
        {
            int[] arr = { 1, 2, 3 };
            ChangeArray(arr);
            Console.WriteLine(arr[0]);
            ReplaceArray(ref arr);
            Console.WriteLine(arr.Length);
        }
        static void ChangeArray(int[] a) { a[0] = 100; }
        static void ReplaceArray(ref int[] a) { a = new int[5]; }
        #endregion
        #region Question 3
        static (int sum, int diff) Calculate(int a, int b, int c, int d)
        {
            return (a + b + c + d, (a + b) - (c + d));
        }
        #endregion
        #region Question 4
        static int SumDigits(int num)
        {
            int sum = 0;
            while (num > 0)
            {
                sum += num % 10;
                num /= 10;
            }
            return sum;
        }
        #endregion
        #region Question 5
        static bool IsPrime(int num)
        {
            if (num <= 1) return false;
            for (int i = 2; i <= Math.Sqrt(num); i++)
                if (num % i == 0) return false;
            return true;
        }
        #endregion
        #region Question 6
        static void GetMinMax(int[] arr, out int min, out int max)
        {
            min = max = arr[0];
            foreach (int n in arr)
            {
                if (n < min) min = n;
                if (n > max) max = n;
            }
        }
        #endregion
        #region Question 7
        static long Factorial(int n)
        {
            long result = 1;
            for (int i = 2; i <= n; i++)
                result *= i;
            return result;
        }
        #endregion
        #region Question 8
        static string ChangeChar(string s, int pos, char c)
        {
            if (pos < 0 || pos >= s.Length) return s;
            char[] chars = s.ToCharArray();
            chars[pos] = c;
            return new string(chars);
        }
        #endregion
    }
}
