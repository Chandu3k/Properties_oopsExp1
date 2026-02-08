using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Properties_oopsExp1
{
    internal class Employee
    {
        private int empno;
        private static string empname;
        private double sal;
       
        //Using Properties Assigning Values to instance/Non static/fileds/data Member

        public int Empno
        {
            set { empno = value; }
            get { return empno; }
        }

        public static string Empname { 
             set{ empname = value; }
             get { return empname; } 
        }
        public double Sal
        {
            set { sal = value; }
            get { return sal; }
        }

        public void display()
        {
            Console.WriteLine("Employee number: " + empno);
            Console.WriteLine("Employee name: " + empname);
            Console.WriteLine("Employee salary: " + sal);
        }
    }
}
