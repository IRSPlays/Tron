using Microsoft.UI.Xaml;
using System;

namespace Tron.App
{
    public partial class App : Application
    {
        private MainWindow _mainWindow;

        public App()
        {
            this.InitializeComponent();
        }

        protected override void OnLaunched(LaunchActivatedEventArgs args)
        {
            _mainWindow = new MainWindow();
            // Don't activate window immediately; tray icon will control visibility
            // _mainWindow.Activate();
        }
    }
}
