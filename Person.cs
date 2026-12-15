using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clinlic_System
{
    internal abstract class Person
    {



        string name;
        public string Name { get { return name; }
            set { name = value; } }
        int age;
        public int Age
        {
            get { return age;
                } 
            set {
                    if (value<0)
                        {
                            throw new ArgumentOutOfRangeException(nameof(value),"the Age must be Positive number");
                        }
                    
                    age = value; 
            } }
        string address;

        public string Address { get { return address; } set {
                address = value; } }
        public Person()
        {
            name = null;

            age = 0;
            address = null;

        }

        //protected Person(Person right,Person lift)
        //{
            
        //}
        public abstract string Role();
       



       /// <summary>
       /// 
       /// </summary>
       /// <param name="x"></param>
       /// <param name="y"></param>
       /// <returns></returns>
       /// <exception cref="Exception"></exception>

        //public double print(int x ,int y)
        //{
        //    if (x == 0 || y == 0)
        //        throw new Exception("numbers mustn't  be zerooo ");
        //    return x / (double)y;
               
        //}



    }
}
