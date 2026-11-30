//BELOW IS THE MAIN EXAMPLE OF VALUE TYPE IN STACK AND HEAP
// ACTUALLY WHEN WE WORK WITH STRUCT AND CREATE IT'S OBEJECT IN CLASS 
// THEN BY MULTIPLYING OR REFERENCING IT'S VALUE WE WILL GET 
//DIFFERENT DATA WHEN YOU UPDATE THE MAIN REFERNCE DATA!

struct Empolyee
{
    public int Salary;
    public int Age;
}

class Program
{
    static void Main()
    {


        Empolyee e = new Empolyee();
        e.Salary = 5999;
        e.Age = 13;
        Empolyee e1 = e;
        Empolyee e2 = e;
        e.Age = 23;
        System.Console.WriteLine(e1.Age);
        System.Console.WriteLine(e2.Age);

        System.Console.WriteLine(e.Age);




    }
}