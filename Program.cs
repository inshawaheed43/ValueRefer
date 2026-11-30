//BELOW IS THE MAIN EXAMPLE OF VALUE TYPE IN STACK AND HEAP
// ACTUALLY WHEN WE WORK WITH STRUCT AND CREATE IT'S OBEJECT IN CLASS 
// THEN BY MULTIPLYING OR REFERENCING IT'S VALUE WE WILL GET 
//DIFFERENT DATA WHEN YOU UPDATE THE MAIN REFERNCE DATA!


//VALUE TYPE KA OBJECT STACK MEMORY MEIN BNTA HAI 
// JBKE REFERENCE TYPE KA OBJECT HEAP MEMORY MEIN BNTA HAI 
struct Empolyee
{
    public int Salary;
    public int Age;
}

class Program
{
    void Main()
    {


        Empolyee e = new Empolyee();
        e.Salary = 5999;
        e.Age = 13;
        Empolyee e1 = e;
        Empolyee e2 = e;
        e.Age = 23;
        System.Console.WriteLine(e.Age);
        System.Console.WriteLine(e1.Age);

        System.Console.WriteLine(e2.Age);


        // FOR VAR KEYWORD
        //VAR ONLY USES IN LOCAL OR GLOBAL DECLARATION NOT IN PARAMETERS

        VarKeyword w = new VarKeyword();
        w.varKey();



    }
}


//FOR PASS BY VALUES


class Program1
{
    static void Main()
    {

        //PHLE CLASS KA OBJECT BANEGA Q KE TM NE ALG FILE MEIN CLASS BANAI HAI 


        // ok PASS BY VALUE ASE KM KRTA HAI KE METHOD DOSRI JAGHA PRHA HO PHIR USKI
        // VALUE KA REFERENCE MAIN ME CALL KRDEIN ISKO AP PASS BY VALUE KEHTE HEIN 

        int value = 4;
        PassVal obj = new PassVal();
        obj.PassByValue(value);

        System.Console.WriteLine(value);



        //FOR PASS BY REFERENCE
        int value1 = 3;
        //   PassVal obj = new PassVal();
        obj.PassByRef(ref value1);


        System.Console.WriteLine(value1);



    }
}