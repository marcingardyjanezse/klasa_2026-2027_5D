using System;
using System.Collections.Generic;
using System.Text;

namespace MauiApp19MVVM.Models
{
    public class MyMath
    {
        public static int Addition(int a, int b)
        {
            return a + b; 
        }
        public static int Division(int a, int b)
        {
            return a / b;           
        }

        public static bool CanDivide(int b)
        {
            return b != 0;
        }
    }
}
