using MauiApp19MVVM.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MauiApp19MVVM.ViewModels
{
    public class MainViewModel : BindableObject
    {
        public int ValueA {  get; set; }

        int valueB;
        public int ValueB
        {
            get => valueB;
            set
            {
                valueB = value;
                DivCommand.ChangeCanExecute();
            }
        }

        int valueResult;
        public int ValueResult
        {
            get => valueResult;
            set
            {
                valueResult = value;
                OnPropertyChanged();
            }
        }

        public Command AddCommand { get; set; }
        public Command DivCommand { get; set; }


        void AddCommandService()
        {
            ValueResult = MyMath.Addition(ValueA, ValueB);
        }

        void DivService()
        {
            ValueResult = MyMath.Division(ValueA, ValueB);
        }

        bool CanDivService()
        {
            return MyMath.CanDivide(ValueB);
        }

        public MainViewModel()
        {
            AddCommand = new Command(AddCommandService);
            DivCommand = new Command(DivService, CanDivService);
            
            //gdyby model nie miał statycznej klasy, tylko zwykłą
            //to tu bym musiał utworzyć obiekt modelu
        }
    }
}
