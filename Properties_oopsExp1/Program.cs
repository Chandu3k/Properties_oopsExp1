using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Properties_oopsExp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Properties: By using Properties we Can Assign and Access Values of private instance variables from outside the class 

            //Create an Object and Initilize the values 
            Employee emp = new Employee();
            emp.Empno = 101;
            emp.Sal = 20000.0;
            Employee.Empname = "Chandu";// Static method
            emp.display();
        }

    }
    
}
