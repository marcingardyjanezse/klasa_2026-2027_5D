using Microsoft.Extensions.DependencyInjection;

namespace UnitCalculator
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(new AppShell());

            window.Title = "Unit Calculator";
            window.Width = 500;
            window.Height = 500;

            return window;
        }
    }
}