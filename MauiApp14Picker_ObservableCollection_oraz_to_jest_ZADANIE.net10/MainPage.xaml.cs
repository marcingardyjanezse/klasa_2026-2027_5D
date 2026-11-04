using System.Collections.ObjectModel;
using System.Globalization;
using System.Reflection;

namespace MauiApp14Picker
{
    public partial class MainPage : ContentPage
    {
        public ObservableCollection<Samochod> Items { get; set; }

        public MainPage()
        {
            BindingContext = this;

            Items = new ObservableCollection<Samochod>();
            Items.Add(new Samochod("Mitsubishi", "Lancer", 1.6f));
            Items.Add(new Samochod("Toyota", "Supra", 2.0f));
            Items.Add(new Samochod("Subaru", "Impreza", 2.5f));

            InitializeComponent();
        }

        private void OnAddButtonClicked(object sender, EventArgs e)
        {
            string marka = Marka.Text;
            string model = Model.Text;
            float pojemnosc = 0.0f;
            if (float.TryParse(
                Pojemnosc.Text,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out pojemnosc))
            {
                Items.Add(new Samochod(marka, model, pojemnosc));
            }
        }
    }

    public class Samochod
    {
        public string Marka { get; set; }
        public string Model { get; set; }
        public float Pojemnosc { get; set; }

        public string FullName
        {
            //get
            //{
            //    return Marka + " " + Model + " " +
            //        Pojemnosc.ToString("F1", CultureInfo.CreateSpecificCulture("en-US"));
            //}
            get
            {
                //TryParse też trzeba tak samo poprawić
                return Marka + " " + Model + " " +
                       Pojemnosc.ToString("F1", CultureInfo.InvariantCulture);
            }
        }

        public Samochod(string marka, string model, float pojemnosc)
        {
            Marka = marka;
            Model = model;
            Pojemnosc = pojemnosc;
        }
    }
}
