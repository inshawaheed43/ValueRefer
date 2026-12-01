//WE'VE TWO MAIN TYPES OF POLYMORPHISM 
// STATIC AND DYNAMIC 






//_________________________________________________________
//STATIC POLYMORPHISM (COMPILE TIME POLYMORPHISM )
// THE MECHANISM OF LINKING A FUNCTON WITH AN OBJECT DURING CIMPLE TIME 
// IS CALLLED STATIC POLYMORPHISM 


// BY USING TWO METHODS WE CAN IMPLEMENT IT
//1. METHOD OVERLOADING
//2. OPERATOR OVERLOADING


//METHOD OR FUNCTION OVERLOADING: 
// YOU CAN CREATE MULTIPLE DIFFERENT FUNCTIONS WITH SAME NAME
// MEANS YOU CAN CREATE SAME NAME FUNCTIONS 
// BUT IT'S PARAMETER OR DATA TYPE MUST BE DIFFER

//BELOW IS IT'S EXAMPLE!
// THESE 3 METHODS ARE DIFFERENT IN THEIR OWN WAY
using System.ComponentModel.Design;

class Pro
{
    
    public void Show(int a =10)
    {
        System.Console.WriteLine(a);
    }

    public void Show()
    {
        
    }

    public void Show(string insha)
    {
        
    }
}
// ________________________________________________

//METHOD HIDING 
//METHOD HIDING OCURS WHEN BOTH CLASSES CONTAIN SAME NAME FUNCTIONS OR METHDOS 
class Parent
{ public void showww()
    {
        System.Console.WriteLine("I'm parent");
    }
    
}
class Child:Parent
{
    public new void showww()
    {
        System.Console.WriteLine("I'm child");
    }
}
class Poly
{

     void Main()
    {
        Child c1 = new Child();
        c1.showww();
    }
}
// _________________________________________________


// _________________________________________________
// DYNAMIC OR RUNTIME POLYMORPHISM 
//IT'S CAN BE ACHIEVED BY METHOD OVERRIDING 
// 
// METHOD OVERRIDING ALLOWS YOU TO HAVE VIRTUAL AND ABSTRACT METHODS
// METHOD OEVRRIDING INCLUDES HAVING SAME METHODS/FUNCTION IN PARENT AND 
// CHILD CLASS ALSO CONTAINING SAME PARAMETERS


//BUT THE METHOD INPARENT CLASS CAN BE VIRTUAL OR ABSTRACT

// EXAMPLE



// VIRTUAL FUNCTIONS
class Parent1
{
    public virtual void Insha()

    {
    System.Console.WriteLine("This is Parent 1 class");    
    }
    
}
class Child1:Parent1
{
    // public new void Insha()
    // {
    //     System.Console.WriteLine("Ths is Child class 1");
    // }
     public override void Insha()
    {
        System.Console.WriteLine("Ths is Child class 1");
    }
    
}

class FTP
{
    static void Main()
    {
        Parent1 p = new Child1();
        p.Insha();
        Console.ReadLine();
    }
}











// 
// 