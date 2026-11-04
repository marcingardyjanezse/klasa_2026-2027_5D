using System.Collections.ObjectModel;

namespace UnitCalculator
{
    public partial class MainPage : ContentPage
    {
        public ObservableCollection<Unit> Units { get; set; }

        public Unit InputSelectedUnit { get; set; }
        public Unit OutputSelectedUnit { get; set; }

        public float InputValue { get; set; }

        private float outputValue;
        public float OutputValue
        {
            get
            {
                return outputValue;
            }
            set
            {
                outputValue = value;
                OnPropertyChanged();
            }
        }

        public MainPage()
        {
            Units = new ObservableCollection<Unit>();

            Units.Add(new Unit("Meter (m)", 1.0f));
            Units.Add(new Unit("Decimeter (dm)", 0.1f));
            Units.Add(new Unit("Centimeter (cm)", 0.01f));
            Units.Add(new Unit("Milimeter (mm)", 0.001f));
            Units.Add(new Unit("Foot (ft)", 0.3048f));

            InputSelectedUnit  = Units[0];
            OutputSelectedUnit = Units[1];

            InitializeComponent();
        }

        private void OnConvertButtonClicked(object sender, EventArgs e)
        {
            OutputValue = InputSelectedUnit.ConvertTo(InputValue, OutputSelectedUnit);
        }
    }

    public class Unit
    {
        public Unit(string unitName, float unitFactor)
        {
            UnitName = unitName;
            this.unitFactor = unitFactor;
        }

        public string UnitName { get; }

        private float unitFactor;

        public float ConvertTo(float inputValue, Unit outputUnit)
        {
            return (inputValue * unitFactor) / outputUnit.unitFactor;
        }

    }

}
