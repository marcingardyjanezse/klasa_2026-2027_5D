namespace MauiApp12
{
    public partial class MainPage : ContentPage
    {
        public List<string> Cars { get; set; }

        //string selectedCar;
        //public string SelectedCar
        //{
        //    get => selectedCar;
        //    set
        //    {
        //        selectedCar = value;
        //        OnPropertyChanged();
        //    }
        //}

        //krótsza wersja - działa na starcie tylko przed InitializeComponent
        //jeśli chcemy np w OnClicku zmienić SelectedCar to już musi być ta dłuższa wersja
        public string SelectedCar { get; set; }

        public MainPage()
        {
            //BindingContext = this;

            Cars = new List<string>();
            Cars.Add("Mitsubishi Lancer");
            Cars.Add("Toyota Supra");
            Cars.Add("Subaru Impreza");

            SelectedCar = Cars[0];

            InitializeComponent();
        }
    }
}
