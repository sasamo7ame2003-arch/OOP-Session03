using System.Drawing;
using System.Numerics;
using System.Reflection.Metadata;
using System.Timers;
using static System.Collections.Specialized.BitVector32;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OOP_Session03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question1

            //a) What is the difference between Method Overloading and Method Overriding?

            // Point Overloading                                                                      Overriding

            //Concept           Same method name with a different Parameter List.              	Redefining an inherited method in the Child Class.

            // Polymorphism      Static Polymorphism                                                          .Dynamic Polymorphism.


            //  Binding               Compile-                                                                    Time.Runtime.

            //  Keywords         Used Same name with different Parameters.                  virtual in the Parent Class and override in the Child Class.


            // // b) What is the difference between Static Binding and Dynamic Binding?


            // Static Binding: The method to be executed is determined at compile time, and the selection depends on the Reference Type.

            // Dynamic Binding: The method to be executed is determined at runtime, and the selection depends on the Actual Object Type.It occurs with methods that use virtual and override.
            #endregion


            #region Question2

            //a) What is the purpose of the sealed keyword when applied to a class?
            It prevents any other class from inheriting from it

        //b) What is the difference between a sealed class and a sealed method?

            sealed class : It prevents any other class from inheriting from it
            sealed method :It prevents any Child Class from overriding the method again.

            //Can a sealed method be overridden? Why?
            No, a sealed method cannot be overridden again because the sealed keyword prevents derived classes from overriding that method.]
    }


}

}
