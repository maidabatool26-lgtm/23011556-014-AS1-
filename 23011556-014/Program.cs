using System;


    internal class Program
    {
        static void Main(string[] args)
        {
         EVENODD obj1 = new EVENODD();
        obj1.evenodd();

        CALCULATOR obj2 = new CALCULATOR(); 
        obj2.calculator();

        GRADE_EVALUATOR obj3 = new GRADE_EVALUATOR();   
        obj3.grade();

        SumCalculator obj4 = new SumCalculator();   
        obj4.sum();

        MULTIPLICATION_TABLE obj5 = new MULTIPLICATION_TABLE();
        obj5.table();   

        FACTORIAL obj6 = new FACTORIAL();       
        obj6.factorial();   

        REVERSE obj7 = new REVERSE();   
        obj7.reverse();

        MINMAX obj8 = new MINMAX(); 
        obj8.array();

        AREVENODD obj9 = new AREVENODD();   
        obj9.EvenOdd();

        LINEARARRAY obj10 = new LINEARARRAY();  
        obj10.search();
    }
    }

