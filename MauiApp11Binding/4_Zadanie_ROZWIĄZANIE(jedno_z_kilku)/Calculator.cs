using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp7
{
    public class Calculator : BindableObject
    {
        private int valueA;
        public int ValueA
        {
            get
            {
                return valueA;
            }
            set
            {
                valueA = value;
                //OnPropertyChanged(nameof(ValueA));
                OnPropertyChanged(nameof(Result));
            }
        }
        private int valueB;
        public int ValueB
        {
            get
            {
                return valueB;
            }
            set
            {
                valueB = value;
                //OnPropertyChanged(nameof(ValueB));
                OnPropertyChanged(nameof(Result));
            }
        }
        public int Result
        {
            get
            {
                return ValueA + ValueB;
            }
        }
    }
}