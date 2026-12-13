using System.Drawing;
using System.Numerics;
using System.Reflection.Metadata;
using System.Timers;
using static System.Collections.Specialized.BitVector32;

namespace OOP_Session03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question1

            //a) What is the difference between Method Overloading and Method Overriding?

            Point Overloading                                                                      Overriding

           Concept           Same method name with a different Parameter List.              	Redefining an inherited method in the Child Class.

            Polymorphism      Static Polymorphism                                                          .Dynamic Polymorphism.


             Binding               Compile-                                                                    Time.Runtime.

             Keywords         Used Same name with different Parameters.                  virtual in the Parent Class and override in the Child Class.


            // b) What is the difference between Static Binding and Dynamic Binding?


            Static Binding: The method to be executed is determined at compile time, and the selection depends on the Reference Type.

            Dynamic Binding: The method to be executed is determined at runtime, and the selection depends on the Actual Object Type.It occurs with methods that use virtual and override.
            #endregion



        }


}

}
