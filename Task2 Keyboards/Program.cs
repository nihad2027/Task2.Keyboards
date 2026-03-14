class Program
{
    static void Main(string[] args)
    {
        int c = 45;
        int[] numbers = { 6, 7, 8 };

        CustomArrResize(numbers, c);
    }
    public static void CustomArrResize(int[] arr ,int num)
    {
        int[] newArr = new int[arr.Length + 1];

        for (int i = 0; i < arr.Length; i++)
        {
            newArr[i] = arr[i];
        }

        newArr[newArr.Length - 1] = num;

        for (int i = 0; i < newArr.Length; i++)
        {
            Console.WriteLine(newArr[i]);
        }
    }



}