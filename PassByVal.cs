internal class PassVal
{
    internal void PassByValue(int a)
    {
        a = a+10;
        System.Console.WriteLine("Value is: " + a);
    }
}