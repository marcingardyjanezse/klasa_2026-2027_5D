using MauiApp19MVVM.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MauiApp19MVVM.ViewModels
{
    public class MainViewModel : BindableObject
    {
        public int ValueA {  get; set; }

        public int ValueB
        {
            get => field;
            set
            {
                field = value;
                DivCommand.ChangeCanExecute();
            }
        }

        public int ValueResult
        {
            get => field;
            set
            {
                field = value;
                OnPropertyChanged();
            }
        }

        public Command AddCommand { get; set; }
        public Command DivCommand { get; set; }


        public MainViewModel()
        {
            AddCommand = new Command(
                () => ValueResult = MyMath.Addition(ValueA, ValueB));
            DivCommand = new Command(
                () => ValueResult = MyMath.Division(ValueA, ValueB),
                () => MyMath.CanDivide(ValueB));
            
            //gdyby model nie miał statycznej klasy, tylko zwykłą
            //to tu bym musiał utworzyć obiekt modelu
        }
    }
}
