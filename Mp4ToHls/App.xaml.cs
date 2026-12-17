using Microsoft.Extensions.DependencyInjection;
using Mp4ToHls.Services;

namespace Mp4ToHls
{
    public partial class App : Application
    {
        public App()
        {
            LocalizationManager.Initialize();
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}