using CroftTeamsWinUITemplate.Models;
using CroftTeamsWinUITemplate.Services.HotAgency;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.UI.Xaml.Shapes;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.ApplicationModel;
using Windows.ApplicationModel.Activation;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CampPasswordManagerEnterprise
{
    public partial class App : Application
    {
        public static Model_CampMember_ProgramIdentification Model_CampMember_ProgramIdentificationx;

        public static byte[] KeyAccess;
        public static Configuration_CampMember actualConfiguration_CampMember;

        public static bool isTNCPVCNeedToSignAgain = false;
        string isoLanguage = null;
        public static string username = null;
        public static string email = null;


        public static int? scaling;



        public static Client_RedHatKeycloak_PublicClient_agency Global_RedHat_Keycloak_PublicClient_agency;


        private Window? _window;

        public static Window splash_Instance;



        public App()
        {
            InitializeComponent();

            Model_CampMember_ProgramIdentificationx = new Model_CampMember_ProgramIdentification()
            {
                CPMx = new CPM()
            };

            Global_RedHat_Keycloak_PublicClient_agency = new Client_RedHatKeycloak_PublicClient_agency();

            actualConfiguration_CampMember = new Configuration_CampMember();




            scaling = GetScalingPercentage();



            this.RequestedTheme = ApplicationTheme.Dark;

            isoLanguage = CultureInfo.CurrentUICulture.Name;

            InitApplicationAsync();
        }

        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {

        }

        public static int? GetScalingPercentage()
        {
            try
            {
                // Retrieve DPI settings from the primary screen
                using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))
                {
                    float dpiX = g.DpiX;
                    // Default DPI is 96
                    int scalingPercentage = (int)Math.Round((dpiX / 96.0) * 100);

                    Debug.WriteLine($"DPI X: {dpiX}");
                    Debug.WriteLine($"Scaling Percentage: {scalingPercentage}%");

                    return scalingPercentage;
                }
            }
            catch (Exception ex)
            {
                // Log or handle the exception
                Debug.WriteLine($"An error occurred: {ex.Message}");
                Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                return null;
            }
        }

        private async Task InitApplicationAsync()
        {
            await Init_Splash_screen();

            _window = new MainWindow();

            var hWnd = WinRT.Interop.WindowNative.GetWindowHandle(_window);
            Microsoft.UI.WindowId windowId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(hWnd);
            Microsoft.UI.Windowing.AppWindow appWindow = Microsoft.UI.Windowing.AppWindow.GetFromWindowId(windowId);

            if (appWindow is not null)
            {
                Microsoft.UI.Windowing.DisplayArea displayArea = Microsoft.UI.Windowing.DisplayArea.GetFromWindowId(windowId, Microsoft.UI.Windowing.DisplayAreaFallback.Nearest);
                if (displayArea is not null)
                {
                    var CenteredPosition = appWindow.Position;
                    CenteredPosition.X = ((displayArea.WorkArea.Width - appWindow.Size.Width) / 2);
                    CenteredPosition.Y = ((displayArea.WorkArea.Height - appWindow.Size.Height) / 2);
                    appWindow.Move(CenteredPosition);
                }
            }
        }

        private async Task Init_Splash_screen()
        {
            splash_Instance = new Splash_screen();

            var hWnd = WinRT.Interop.WindowNative.GetWindowHandle(splash_Instance);
            Microsoft.UI.WindowId windowId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(hWnd);
            Microsoft.UI.Windowing.AppWindow appWindow = Microsoft.UI.Windowing.AppWindow.GetFromWindowId(windowId);
            if (appWindow is not null)
            {
                Microsoft.UI.Windowing.DisplayArea displayArea = Microsoft.UI.Windowing.DisplayArea.GetFromWindowId(windowId, Microsoft.UI.Windowing.DisplayAreaFallback.Nearest);
                if (displayArea is not null)
                {
                    var CenteredPosition = appWindow.Position;
                    CenteredPosition.X = ((displayArea.WorkArea.Width - appWindow.Size.Width) / 2);
                    CenteredPosition.Y = ((displayArea.WorkArea.Height - appWindow.Size.Height) / 2);
                    appWindow.Move(CenteredPosition);
                }
            }

            while (!Splash_screen.isUserAuthorised)
            {
                await Task.Delay(100);
            }

            if (string.IsNullOrEmpty(actualConfiguration_CampMember.TNCPVESignedFromUser))
            {
                isTNCPVCNeedToSignAgain = true;
            }
        }







    }
}
