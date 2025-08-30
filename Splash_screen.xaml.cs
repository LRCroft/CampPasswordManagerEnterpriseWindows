using CampPasswordManagerEnterprise.Pages;
using CampPasswordManagerEnterprise.Pages.SubPages;
using CroftTeamsWinUITemplate.Models;
using CroftTeamsWinUITemplate.Pages.SubPages;
using CroftTeamsWinUITemplate.Services;
using CroftTeamsWinUITemplate.Services.Machines;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Security.Authentication.OAuth;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Navigation;
using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI;
using WinRT.Interop;


// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CampPasswordManagerEnterprise
{
    public sealed partial class Splash_screen : Window
    {
        public static Splash_screen Splash_screen_location;
        public static List<Model_CampMember_CacheAccount_OnPasswordVault>? tempListModel_CacheAccount_OnPasswordVault;


        public static double ServicePanelWidth;
        public static double ServicePanelHeight;


        public static bool isUserAuthorised;

        public Splash_screen()
        {
            InitializeComponent();

            Splash_screen_location = this;

            this.ExtendsContentIntoTitleBar = true;

            isUserAuthorised = false;


            var hWnd = WindowNative.GetWindowHandle(this);
            var windowId = Win32Interop.GetWindowIdFromWindow(hWnd);
            var displayArea = DisplayArea.GetFromWindowId(windowId, DisplayAreaFallback.Primary);

            var screenWidth = displayArea.WorkArea.Width;
            var screenHeight = displayArea.WorkArea.Height;

            int goodscreenWidth = (int)Math.Floor(screenWidth / 2.00);
            int goodscreenHeight = (int)Math.Floor(screenHeight / 1.59);

            ServicePanelWidth = goodscreenWidth * 0.59;
            ServicePanelHeight = goodscreenHeight * 1;

            PaneLocation.Width = ServicePanelWidth;
            PaneLocation.Height = ServicePanelHeight;

            this.AppWindow.MoveAndResize(new Windows.Graphics.RectInt32(100, 100, goodscreenWidth, goodscreenHeight));

            tempListModel_CacheAccount_OnPasswordVault = new List<Model_CampMember_CacheAccount_OnPasswordVault>();






            LeftMarkeingSplashScreen.Source = new BitmapImage(
                new Uri("ms-appx:///Assets/Background/CampingBG0.png"));
            LeftMarkeingSplashScreen.Stretch = Stretch.UniformToFill;








            this.Activate();


            //Navigate_To_Subscription_Purchase_Right();




            KeepDisplayingLoginWhileUnauthorized();


            PreparingLogin();
        }

        private async Task KeepDisplayingLoginWhileUnauthorized()
        {
            while(!isUserAuthorised)
            {
                await Task.Delay(2000);
            }

            await Task.Delay(7000);

            this.Close();
        }




        public async Task PreparingLogin()
        {
            tempListModel_CacheAccount_OnPasswordVault = App.Global_RedHat_Keycloak_PublicClient_agency.GetAllRefreshTokensFromVault();

            if (tempListModel_CacheAccount_OnPasswordVault == null || tempListModel_CacheAccount_OnPasswordVault.Count == 0)
            {
                this.Activate();

                await Task.Delay(1000);

                Navigate_To_Login_Actual_page_Drilling_In();
            }
            else
            {
                this.Activate();

                await Task.Delay(1000);

                Navigate_To_Login_Account_Selection_page_Drilling_In();
            }
        }





        public async Task Navigate_To_Login_Actual_page_Drilling_In()
        {
            PaneLocation.Navigate(
                typeof(CampMember_Login_Actual_page),
                null,
                new DrillInNavigationTransitionInfo()
            );
        }

        public async Task Navigate_To_Login_Account_Selection_page_Drilling_In()
        {
            PaneLocation.Navigate(
                typeof(CampMember_Login_Account_Selection_page),
                null,
                new DrillInNavigationTransitionInfo()
            );
        }


        public async Task Navigate_To_Login_Actual_page_Slide_From_Left()
        {
            PaneLocation.Navigate(
                typeof(CampMember_Login_Actual_page),
                null,
                new SlideNavigationTransitionInfo() { Effect = SlideNavigationTransitionEffect.FromLeft }
            );
        }

        public async Task Navigate_To_Password_Reset_page()
        {
            PaneLocation.Navigate(typeof(CampMember_Password_Reset_page));
        }

        public async Task Navigate_To_User_Registeration_page_Slide_From_Left()
        {
            PaneLocation.Navigate(
                typeof(CampMember_Registration_User_Info_page),
                null,
                new SlideNavigationTransitionInfo() { Effect = SlideNavigationTransitionEffect.FromLeft }
            );
        }

        public async Task Navigate_To_User_Registeration_page_Slide_From_Right()
        {
            PaneLocation.Navigate(
                typeof(CampMember_Registration_User_Info_page),
                null,
                new SlideNavigationTransitionInfo() { Effect = SlideNavigationTransitionEffect.FromRight }
            );
        }

        public async Task Navigate_To_Email_Verification_page_Slide_From_Right()
        {
            PaneLocation.Navigate(
                typeof(CampMember_Registeration_Email_Verification_page),
                null,
                new SlideNavigationTransitionInfo() { Effect = SlideNavigationTransitionEffect.FromRight }
            );
        }

        public async Task Navigate_To_Subscription_Purchase_Right()
        {
            PaneLocation.Navigate(
                typeof(CampMember_Purchase_Subscription),
                null,
                new SlideNavigationTransitionInfo() { Effect = SlideNavigationTransitionEffect.FromRight }
            );
        }



        public async Task Navigate_Forward()
        {
            PaneLocation.GoForward();
        }

        public async Task Navigate_Back()
        {
            PaneLocation.GoBack();
        }















        public async Task ReadUserConfigurationAndUpdateToApp()
        {
            using RSA rsa = RSA.Create(4096); // or 4096 for stronger

            // Export public/private keys
            string publicKey = Convert.ToBase64String(rsa.ExportRSAPublicKey());
            string privateKey = Convert.ToBase64String(rsa.ExportRSAPrivateKey());

            // Read user config
            Model_CampMember_ProgramIdentification tempModel_CPMIdentification = new Model_CampMember_ProgramIdentification
            {
                CPMx = new CPM(),
                JobID = Guid.NewGuid(),

                PublicKey = Convert.FromBase64String(publicKey)
            };

            byte[] pieceForAlter;
            using (var stream = new MemoryStream())
            {
                Serializer.Serialize(stream, tempModel_CPMIdentification);
                pieceForAlter = stream.ToArray();
            }

            try
            {
                await Client_SignalIRMachine.SignalIRClient.SendAsync("AutomaticCampMemberAccountRecovery_DataGram", pieceForAlter);
            }
            catch (HubException)
            {
                Model_CampMember_RedHat_TokenResponse tempTokenResponse1 = await App.Global_RedHat_Keycloak_PublicClient_agency.SilentLoginAsync(null);

                await Client_SignalIRMachine.DisconnectSignalR();
                await Client_SignalIRMachine.InitSignalR(tempTokenResponse1.access_token);

                await Client_SignalIRMachine.SignalIRClient.SendAsync("AutomaticCampMemberAccountRecovery_DataGram", pieceForAlter);
            }

            Configuration_Global_CampMember_ClientRequestResults? tempConfiguration_CPME_ClientRequestResults = null;

            while (true)
            {
                await Task.Delay(100);

                tempConfiguration_CPME_ClientRequestResults = Client_SignalIRMachine.ListConfiguration_Global_CampMember_ClientRequestResults.FirstOrDefault(x => x.JobID == tempModel_CPMIdentification.JobID);

                if (tempConfiguration_CPME_ClientRequestResults != null)
                {
                    Client_SignalIRMachine.ListConfiguration_Global_CampMember_ClientRequestResults.Remove(tempConfiguration_CPME_ClientRequestResults);

                    break;
                }
            }

            if(tempConfiguration_CPME_ClientRequestResults == null)
            {
                Model_CampMember_RedHat_TokenResponse tempTokenResponse1 = await App.Global_RedHat_Keycloak_PublicClient_agency.SilentLoginAsync(null);

                await Client_SignalIRMachine.DisconnectSignalR();

                await Client_SignalIRMachine.InitSignalR(tempTokenResponse1.access_token);
            }
            else
            {
                try
                {
                    App.actualConfiguration_CampMember = await Client_FeedsmanipulationService.CPME_ManipulateConfigurations(tempConfiguration_CPME_ClientRequestResults.Main_Global_CampMember_DataModel_FromServerx.CampMember_Configuration_Filtered_Encryptedx, Convert.FromBase64String(privateKey));

                    Debug.WriteLine("sdfdsf");
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"An error occurred: {ex.Message}");
                    Debug.WriteLine(ex.StackTrace);
                    App.actualConfiguration_CampMember = null;
                }
            }
        }











        [DllImport("user32.dll")]
        static extern bool GetWindowRect(IntPtr hwnd, out RECT lpRect);

        struct RECT
        {
            public int Left, Top, Right, Bottom;
        }

    }
}
