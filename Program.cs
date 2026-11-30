//BELOW IS THE MAIN EXAMPLE OF VALUE TYPE IN STACK AND HEAP
// ACTUALLY WHEN WE WORK WITH STRUCT AND CREATE IT'S OBEJECT IN CLASS 
// THEN BY MULTIPLYING OR REFERENCING IT'S VALUE WE WILL GET 
//DIFFERENT DATA WHEN YOU UPDATE THE MAIN REFERNCE DATA!


//VALUE TYPE KA OBJECT STACK MEMORY MEIN BNTA HAI 
// JBKE REFERENCE TYPE KA OBJECT HEAP MEMORY MEIN BNTA HAI 
using System.Formats.Asn1;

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

C1 obj1 = new C1();
obj1.Show();
C2 obj2 = new C2();
obj2.Show1();
C3 obj3 = new C3();
obj3.Show1();

    }
}


class VisitingEmployee : Employee1
{
    // public int VisitingSalary;
    // public int VisitingHours;
}

class PermanentEmployee : Employee1
{
    // public int PermanentSalary;
    // public int PermanentHours;


}

class Employee1
{

    public int EmpId;
    public string? EmpName;
    public int EmpAge;
    public int EmpContactNo;


     void Main()
    {

        //FOR PERMANENT STAFF
        PermanentEmployee Asad = new PermanentEmployee();
        Asad.EmpName = "Asad";
        Asad.EmpAge = 12;
        Asad.EmpContactNo = 123456789;
        Asad.EmpId = 3;
        System.Console.WriteLine(Asad.EmpName);
        System.Console.WriteLine(Asad.EmpAge);
        System.Console.WriteLine(Asad.EmpContactNo);
        System.Console.WriteLine(Asad.EmpId);
        // FOR VISITING STAFF
        VisitingEmployee Abdullah = new VisitingEmployee();
        Abdullah.EmpName = "Abdullah";
        Abdullah.EmpAge = 32;
        Abdullah.EmpContactNo = 543223554;
        Abdullah.EmpId = 2;
        System.Console.WriteLine(Abdullah.EmpName);
        System.Console.WriteLine(Abdullah.EmpAge);
        System.Console.WriteLine(Abdullah.EmpContactNo);
        System.Console.WriteLine(Abdullah.EmpId);


    }


};






//MULTI LEVEL INHERITANCE
 
//IT'S BASE CLASS
class C1
{
    public void Show()
    {
        System.Console.WriteLine("I'm from base class!");
    }
}

//IT'S INTERMEDIATE CLASS
class C2:C1
{
    public void Show1()
    {
        System.Console.WriteLine("I'm from intermediate class!");
    }
}



//IT'S DERIVED CLASS
class C3:C2
{
    public void Show2()
    {
        System.Console.WriteLine("I'm from dervied class!");
    }
}