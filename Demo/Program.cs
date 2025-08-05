using Demo.Interface;
using Demo.InterfaceExample01;
using Demo.InterfaceExample02;
using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Demo
{
    internal class Program
    {

        #region Part 02 Interface - Example 01

        //public static void processTypeSeries(TypeB input)
        //{
        //   for (int i = 0; i < 10; i++)
        //    {
        //        input.GetNext();
        //        Console.Write(input.Current + " ");

        //    }
        //}
        //public static void processTypeSeries(TypeC input)
        //{
        //   for (int i = 0; i < 10; i++)
        //    {
        //        input.GetNext();
        //        Console.Write(input.Current + " ");


        //    }
        //}
        //public static void processTypeSeries(TypeA input)
        //{
        //   for (int i = 0; i < 10; i++)
        //    {
        //        input.GetNext();
        //        Console.Write(input.Current+" ");

        //    }
        //}

        public static void processTypeSeries(ISeries input)
        {
            for (int i = 0; i < 10; i++)
            {
                input.GetNext();
                Console.Write(input.Current + " ");

            }
        }



        #endregion

        static void Main(string[] args)
        {
            #region Part 01 Interface Overview
            //contract 
            //implement all what in interface
            //mustn't change access modifiers
            //can't remove but you can add=> can't remove set if exist in interface
            ////can add it if not exist exist

            //what could be in interface
            //signature for property  //rare to be used
            //signature for method

            //Interface segregation  

            //base class
            //audit
            //creat at 
            //delet at  //soft or hard delet
            //updated by

            //we could create interface for only one method

            //Interface.Type type=new Interface.Type();
            ////// type.printMessage();//default method can't be accessed
            //type.print();
            //Interface.IType type2 = new Interface.Type();
            //type2.printMessage();
            //type2.print();
            //Console.WriteLine(type.GetType());
            //Console.WriteLine(type2.GetType());
            #endregion


            #region Part 02 Interface - Example 01
            //TypeA typeA=new TypeA();
            //TypeB typeB=new TypeB();
            //TypeC typeC=new TypeC();
            //processTypeSeries(typeA);
            //processTypeSeries(typeB);
            //processTypeSeries(typeC);

            //ISeries type = new TypeA();
            //processTypeSeries(type);


            #endregion

            #region Part 03 Interface - Example 02

            // AirPlane airPlane = new AirPlane();
            //airPlane.// can't access members

            //IMoveOnAir airPlane = new AirPlane();
            //airPlane.Backward();

            //IMoveOnGround MoveOnGround = new AirPlane();
            //airPlane.Backward();

            #endregion


            #region Part 04 Shallow Copy - Array of Value Type

            //array stores value type
            //shallowCopy
            //int[] arr01 = [1,2,3];
            //int[] arr02 = new int[3];
            //Console.WriteLine($"Hash Arr01 =>{arr01.GetHashCode()}"); //=>43942917
            //Console.WriteLine($"Hash Arr01 =>{arr02.GetHashCode()}"); //=>59941933
            //arr02=arr01;
            //Console.WriteLine("===================After==============");
            //Console.WriteLine($"Hash Arr01 =>{arr01.GetHashCode()}"); //=>43942917
            //Console.WriteLine($"Hash Arr01 =>{arr02.GetHashCode()}"); //=>4394291

            #endregion


            #region Part 05 Deep Copy - Array of Value Type

            //array stores value type

            //int[] arr01 = [1, 2, 3];
            //int[] arr02 = new int[3];
            //Console.WriteLine($"Hash Arr01 =>{arr01.GetHashCode()}"); //=>43942917
            //Console.WriteLine($"Hash Arr01 =>{arr02.GetHashCode()}"); //=>59941933
            ////DEEP Copy //
            ////Clone
            //arr02 = (int[])arr01.Clone(); //return new object
            //Console.WriteLine("===================After==============");
            //Console.WriteLine($"Hash Arr01 =>{arr01.GetHashCode()}"); //=>43942917
            //Console.WriteLine($"Hash Arr01 =>{arr02.GetHashCode()}"); //=>2606490
            //arr02[0] = 100;
            //Console.WriteLine(arr01[0]);
            //Array.Copy(arr01, arr02,arr01.Length);
            //Console.WriteLine($"Hash Arr01 =>{arr01.GetHashCode()}"); //=>43942917
            //Console.WriteLine($"Hash Arr01 =>{arr02.GetHashCode()}");//2606490
            //arr02[0] = 100;
            //Console.WriteLine(arr01[0]);
            ////Clone is from Interface  ICloneable
            ////which Class Array Implement

            // Creates a shallow copy of the System.Array. //If Values of Array is Reference type

            #endregion


            #region Part 06 Shallow Copy - Array of Reference Type [Immutable]

            //string[] name01 = { "ali", "aya", "mai" };
            //string[] name02 = new string[3];

            //Console.WriteLine($"Hash Arr01 =>{name01.GetHashCode()}"); //=>43942917
            //Console.WriteLine($"Hash Arr02 =>{name02.GetHashCode()}"); //=>59941933

            //name02 = name01;
            //Console.WriteLine("==========After==================");
            //Console.WriteLine($"Hash Arr01 =>{name01.GetHashCode()}"); //=>43942917
            //Console.WriteLine($"Hash Arr02 =>{name02.GetHashCode()}"); //=>43942917

            //name02[0] = "Ahmed";

            //Console.WriteLine(name01[0]);


            #endregion


            #region Part 07 Deep Copy - Array of Reference Type [Immutable]

            //string behavior is the same behavior for value type in deep or shallow copy

            //string[] name01 = { "ali", "aya", "mai" };
            //string[] name02 = new string[3];

            //Console.WriteLine($"Hash Arr01 =>{name01.GetHashCode()}"); //=>43942917
            //Console.WriteLine($"Hash Arr02 =>{name02.GetHashCode()}"); //=>59941933

            //name02 = (string[])name01.Clone();
            //Console.WriteLine("==========After==================");
            //Console.WriteLine($"Hash Arr01 =>{name01.GetHashCode()}"); //=>43942917
            //Console.WriteLine($"Hash Arr02 =>{name02.GetHashCode()}"); //=>2606490

            //name02[0] = "Ahmed";

            //Console.WriteLine(name02[0]);

            #endregion


            #region Part 08 Deep Copy - Array of Reference Type [Mutable]

            //StringBuilder [] name01 = [new StringBuilder ( "ali " )];
            //StringBuilder[] name02 = [new StringBuilder("asaad")];

            //Console.WriteLine($"Hash Arr01 =>{name01.GetHashCode()}"); //=>43942917
            //Console.WriteLine($"Hash Arr02 =>{name02.GetHashCode()}"); //=>59941933

            //name02 = name01;
            //Console.WriteLine("==========After shallow==================");
            //Console.WriteLine($"Hash Arr01 =>{name01.GetHashCode()}"); //=>43942917
            //Console.WriteLine($"Hash Arr02 =>{name02.GetHashCode()}"); //=>43942917

            //name02[0].Append("Ahmed ");

            //Console.WriteLine(name01[0]);

            //name02 = (StringBuilder[])name01.Clone();
            //Console.WriteLine("==========After deep==================");
            //Console.WriteLine($"Hash Arr01 =>{name01.GetHashCode()}"); //=>43942917
            //Console.WriteLine($"Hash Arr02 =>{name02.GetHashCode()}"); //=>2606490

            //name02[0].Append("fakhr");

            //Console.WriteLine(name02[0]);
            //Console.WriteLine($"Hash Arr01 =>{name01.GetHashCode()}"); //=>43942917
            //Console.WriteLine($"Hash Arr02 =>{name02.GetHashCode()}");//=>2606490

            //name02[0] = new StringBuilder($"{name01[0]}"); //right deep copy for mutable ✅✅✅✅✅
            //   // name02[0].Append("fakhr");

            //Console.WriteLine($"{name01[0]}");
            //Console.WriteLine($"Hash Arr01 =>{name01.GetHashCode()}"); //=>43942917
            //Console.WriteLine($"Hash Arr02 =>{name02.GetHashCode()}");//=>2606490
            //name02[0].Append("fourth");

            //Console.WriteLine(name02[0]);
            #endregion



            #region Deep Copy Of person

            Person person01 = new Person()
            {
                Id = 1,
                Name = "Ali",
                Gender=Gender.male
            };
            

            Person person02 = new Person();
            Console.WriteLine(person01.GetHashCode());
            Console.WriteLine(person02.GetHashCode());

            person01.PersonDeepCopy(out person02);
            Console.WriteLine("========After============");
            Console.WriteLine(person01.GetHashCode());
            Console.WriteLine(person02.GetHashCode());
            person02.Name = "3li";

            Console.WriteLine(person02.Name);


           Person[] arrayOfPersons01= [ person01, person02 ];
           Person[] arrayOfPersons02= new Person[arrayOfPersons01.Length];

            Console.WriteLine(arrayOfPersons01.GetHashCode());
            Console.WriteLine(arrayOfPersons02.GetHashCode());

            for (int i = 0; i< arrayOfPersons01.Length; i++)
            {
              
                arrayOfPersons01[i].PersonDeepCopy(out arrayOfPersons02[i]);
                Console.WriteLine($"Array1 =>p{i + 1} {arrayOfPersons01[i]}");
                Console.WriteLine($"Array2 =>p{i + 1} {arrayOfPersons02[i]}");
            }
            Console.WriteLine(arrayOfPersons01.GetHashCode());
            Console.WriteLine(arrayOfPersons02.GetHashCode());

            arrayOfPersons02[0].Name = "3li";

            Console.WriteLine(arrayOfPersons01[0].Name);
            Console.WriteLine(arrayOfPersons02[0].Name);



            #endregion
        }
    }
}
