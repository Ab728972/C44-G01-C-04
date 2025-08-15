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
    }
}
