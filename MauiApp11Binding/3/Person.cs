using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp6
{
    public class Person : BindableObject
    {
        private string name;

        public string Name
        {
            get { return name; }
            set
            {
                name = value;
                OnPropertyChanged();
            }
        }

        //public Person()
        //{
        //    Task.Run(() =>
        //    {
        //        while (true)
        //        {
        //            Debug.WriteLine("Name: " + Name);
        //            Thread.Sleep(500);
        //        }
        //    });
        //}
    }
}
