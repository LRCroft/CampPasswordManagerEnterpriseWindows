using ABI.Windows.Foundation;
using CampPasswordManagerEnterprise.Pages;
using CampPasswordManagerEnterprise.Pages.MainPage;
using CroftTeamsWinUITemplate.Models;
using CroftTeamsWinUITemplate.Pages.Dialogs.AccessDialog;
using CroftTeamsWinUITemplate.Pages.Dialogs.AccountLockedDialog;
using CroftTeamsWinUITemplate.Pages.Dialogs.ApplicationLimit;
using CroftTeamsWinUITemplate.Pages.Dialogs.KeyDialog;
using CroftTeamsWinUITemplate.Pages.Dialogs.RestartIsRequired;
using CroftTeamsWinUITemplate.Services;
using CroftTeamsWinUITemplate.Services.HotAgency;
using CroftTeamsWinUITemplate.Services.Machines;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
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
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Security;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;
using WinRT.Interop;




namespace CampPasswordManagerEnterprise
{

    public sealed partial class MainWindow : Window
    {
        public static MainWindow MainWindowLocation;

        public static byte[] tempKeyObjectForVerification;
        public static SecureString tempPINForVerification;

        public static bool isPublicListViewBeingClosed;
        public static bool isContentView0BeingClosed;
        public static bool isContentView1BeingClosed;
        public static bool isContentView2BeingClosed;
        public static bool isAllowedToStartUsingAProgram = false;
        public static bool isFrameAnimatingOrAboutToAnimating = true;

        public double newWCSHeight = 0;
        public double newWCSWidth = 0;
        public event Action<double> WindowHeightChangedEvent;
        public event Action<double> WindowWidthChangedEvent;

        ChromiumExtensionEndpointAgency hotChromiumExtensionEndpointAgency;


        public static int WindowWidth;

        public static int WindowHeight;



        private static readonly HashSet<string> ValidPriceIDs = new()
                {
                    "price_1Q87BMEgetNpsvbVPwgdx0vo",
                    "price_1PsUAkEgetNpsvbVY3QSKyAN",
                    "price_1Q83MTEgetNpsvbVLRAIM7AD",
                    "price_1Q1jahEgetNpsvbVPg8ooqPU"
                };



        public MainWindow()
        {
            InitializeComponent();

            this.Activated += MainWindow_Activated;

            var hwnd = WindowNative.GetWindowHandle(this);
            var windowId = Win32Interop.GetWindowIdFromWindow(hwnd);
            var appWindow = AppWindow.GetFromWindowId(windowId);
            var displayArea = DisplayArea.GetFromWindowId(windowId, DisplayAreaFallback.Primary);

            appWindow.TitleBar.ExtendsContentIntoTitleBar = true;
            appWindow.TitleBar.ButtonBackgroundColor = Colors.Transparent;
            appWindow.TitleBar.ButtonInactiveBackgroundColor = Colors.Transparent;

            var screenWidth = displayArea.WorkArea.Width;
            var screenHeight = displayArea.WorkArea.Height;

            int goodscreenWidth = (int)Math.Floor(screenWidth / 1.59);
            int goodscreenHeight = (int)Math.Floor(screenHeight / 1.59);

            GetWindowRect(hwnd, out RECT rect);
            WindowWidth = rect.Right - rect.Left;
            WindowHeight = rect.Bottom - rect.Top;

            ListViewFrameLocation.Width = WindowWidth / 3.5;

            ContentViewFrame0.Width = WindowWidth * 5 / 7;
            ContentViewFrame1.Width = WindowWidth * 5 / 7;
            ContentViewFrame2.Width = WindowWidth * 5 / 7;

            this.AppWindow.MoveAndResize(new Windows.Graphics.RectInt32(100, 100, goodscreenWidth, goodscreenHeight));

            var appWindowPresenter = this.AppWindow.Presenter as OverlappedPresenter;
            appWindowPresenter.IsResizable = false;



            // Actual job here

            if (App.actualConfiguration_CampMember.Subscription?.Configuration_LifetimePurchase_ByteArrayx != null)
            {
                string PriceID = UnicodeReaderMachine.ByteArrayToUnicodeAsync(App.actualConfiguration_CampMember.Subscription.Configuration_LifetimePurchase_ByteArrayx.PriceID);

                if (ValidPriceIDs.Contains(PriceID))
                {
                    BGIMGLocation.ImageSource = new BitmapImage(new Uri("ms-appx:///Assets/Background/KickstartHonor.jpg"));
                }
            }
            else
            {
                BGIMGLocation.ImageSource = null;
            }

            _ = MakeDimIntoLightAsync();

            newWCSWidth = this.Bounds.Width - 154;
            newWCSHeight = this.Bounds.Height;

            this.SizeChanged += OnWindowSizeChanged;

            EffectiveDateLocation0.Text = DateTime.Now.ToString();
            EffectiveDateLocation1.Text = DateTime.Now.ToString();

            KeyAgreementTopicLocation.Text = $"This agreement is tied with a default key, which default key will be generated specifically for this account {App.email}. The actual key details are managed securely within Camp Password Manager for security reasons.";
            KeyAgreementDetailsLocation.Text = $"You ({App.username}) as a customer agreed to use this key for receiving a service from Camp Password Manager.";

            PrivacyStatementUserConsentLocation.Text = $"You ({App.username} with account {App.email}),";
            AgreeTermButtonLocation.Content = $"Consent as {App.username}, and send a copy through email";
            DisagreeTermButtonLocation.Content = $"Disagreed";

            AgreePrivacyButtonLocation.Content = $"Consent as {App.username}, and send a copy through email";
            DisagreePrivacyButtonLocation.Content = $"Disagreed";

            InternalDelayForEntranceAnimation();
        }

        private void MainWindow_Activated(object sender, WindowActivatedEventArgs e)
        {
            SetWindowStylesAndCorners();
        }

        private void OnWindowSizeChanged(object sender, WindowSizeChangedEventArgs e)
        {
            newWCSHeight = e.Size.Height - 154;
            newWCSWidth = e.Size.Width;

            WindowHeightChangedEvent?.Invoke(newWCSHeight);
            WindowWidthChangedEvent?.Invoke(newWCSWidth);
        }




















        private async Task MakeDimIntoLightAsync()
        {
            // Start from the initial opacity
            double currentOpacity = 0.2;

            // Increment the opacity until it reaches 1.0
            while (currentOpacity < 1.0)
            {
                // Increment opacity by 0.001
                currentOpacity += 0.007;

                // Clamp the value to a maximum of 1.0
                if (currentOpacity > 1.0)
                {
                    currentOpacity = 1.0;
                }

                // Set the new opacity
                BGIMGLocation.Opacity = currentOpacity;

                // Wait for 10 ms before the next increment
                await Task.Delay(40);
            }
        }

        private async Task LightToDim()
        {
            // Start from the initial opacity
            double currentOpacity = 1.0;

            // Decrement the opacity until it reaches 0.0
            while (currentOpacity > 0.0)
            {
                // Decrement opacity by 0.007
                currentOpacity -= 0.014;

                // Clamp the value to a minimum of 0.0
                if (currentOpacity < 0.0)
                {
                    currentOpacity = 0.0;
                }

                // Set the new opacity
                BGIMGLocation.Opacity = currentOpacity;

                // Wait for 10 ms before the next decrement
                await Task.Delay(1);
            }
        }


        private async Task InternalDelayForEntranceAnimation()
        {

            this.Activate();

            TitleBarFrame0.Navigate(typeof(TitleBar1), this);
            await Task.Delay(180);
            TitleBarFrame1.Navigate(typeof(TitleBar0), this);

            await Task.Delay(299);
            this.SetTitleBar(CustomTitleBar);
            CustomTitleBar.Visibility = Visibility.Visible;

            ScalingIsTooHighDialog tempScalingIsTooHighDialog = new ScalingIsTooHighDialog();
            // Check if scaling is too high
            if (App.scaling > 250)
            {
                await tempScalingIsTooHighDialog.ShowScalingIsTooHighDialog(this);
            }

            // Account Being Locked
            while (App.actualConfiguration_CampMember.AccountStatus == 911)
            {
                AccountPINLockedDialog tempAccountPINLockedDialog = new AccountPINLockedDialog();
                await tempAccountPINLockedDialog.ShowPINLockedDialog(this);
            }

            // LoginKey Requirement
            if (App.actualConfiguration_CampMember.LoginKeyRequirement)
            {
                // Key Dialog Prompted
                KeyGatewayDialog tempKeyGatewayDialog = new KeyGatewayDialog();
                bool passKeyVerification = await tempKeyGatewayDialog.ShowKeyVerificationDialog(this);

                if (passKeyVerification)
                {

                }
                else
                {
                    // There is not actually allow to be else, and it is being handled inside the 'KeyGatewayDialog'
                }

            }
            else
            {

                //// Not require PIN
            }

            //await Task.Delay(500);

            // LoginPIN Requirement
            if (App.actualConfiguration_CampMember.LoginPINRequirement)
            {
                bool isLoopWillNeedExistNow = false;

                while (!isLoopWillNeedExistNow)
                {
                    // PIN Dialog Prompted
                    PINGatewayDialog tempPINGatewayDialog = new PINGatewayDialog();
                    SecureString tempPINForVerification = await tempPINGatewayDialog.ShowPinConfirmationDialog(this);

                    if (tempPINForVerification == null)
                    {
                        Debug.WriteLine("Need handle here");
                    }
                    else
                    {
                        Client_EncryptAndCompressedService hotEncryptAndCompressedService = new Client_EncryptAndCompressedService(1, null, null);
                        while (!hotEncryptAndCompressedService.RSAReadiness)
                        {
                            await Task.Delay(50);
                        }

                        Main_CampPasswordManagerEnterprise_Request_FromClient tempMain_CPMRequest_FromClient = new Main_CampPasswordManagerEnterprise_Request_FromClient
                        {
                            Main_Configurations_FromClientx = new Main_CampPasswordManagerEnterprise_Configurations_FromClient
                            {
                                Main_AccountAccessRecoverySet_FromClientx = new Main_CampMember_AccountAccessRecoverySet_FromClient
                                {
                                    Configuration_AccountRecovery_PINFromClient_Encryptedx = new Configuration_CampPasswordManagerEnterprise_AccountRecovery_PINFromClient_Encrypted
                                    {
                                        RecievedPin = await hotEncryptAndCompressedService.OnlyEncrypt(
                                            SecureStringConverterMachine.IsSecureStringNullOrEmpty(tempPINForVerification)
                                                ? UnicodeReaderMachine.ConvertUnicodeStringToByteArray("      ")
                                                : await SecureStringConverterMachine.ConvertSecureStringToBytesAsync(tempPINForVerification))
                                    }
                                }
                            },

                            Main_DataModel_FromClientx = new Main_CampPasswordManagerEnterprise_DataModel_FromClient
                            {
                                Model_LoginwithPINx = new Model_CampMember_LoginwithPIN()
                            },

                            JobID = Guid.NewGuid()
                        };

                        if (App.actualConfiguration_CampMember.LoginKeyRequirement)
                        {
                            tempMain_CPMRequest_FromClient.Main_Configurations_FromClientx.Main_AccountAccessRecoverySet_FromClientx.Configuration_AccountRecovery_KeyFromClient_Encryptedx =
                                new Configuration_CampPasswordManagerEnterprise_AccountRecovery_KeyFromClient_Encrypted
                                {
                                    RecievedKeyAccessObject = App.KeyAccess
                                };
                        }

                        byte[] pieceForAlter;
                        using (var stream = new MemoryStream())
                        {
                            Serializer.Serialize(stream, tempMain_CPMRequest_FromClient);
                            pieceForAlter = stream.ToArray();
                        }

                        int retryCount = 0;
                        const int maxRetries = 4;

                        while (retryCount < maxRetries)
                        {
                            try
                            {
                                byte[]? rawdata = null;

                                try
                                {
                                    await Client_SignalIRMachine.SignalIRClient.SendAsync("CampPasswordManagerEnterprise_Request_DataGram", pieceForAlter);
                                }
                                catch (Exception)
                                {
                                    Model_CampMember_RedHat_TokenResponse tempTokenResponse = await App.Global_RedHat_Keycloak_PublicClient_agency.SilentLoginAsync(null);

                                    await Client_SignalIRMachine.DisconnectSignalR();
                                    await Client_SignalIRMachine.InitSignalR(tempTokenResponse.access_token);

                                    await Client_SignalIRMachine.SignalIRClient.SendAsync("CampPasswordManagerEnterprise_Request_DataGram", pieceForAlter);
                                }

                                Configuration_CampPasswordManagerEnterprise_ClientRequestResults? deserializedData = null;

                                // Poll for response matching JobID
                                while (true)
                                {
                                    await Task.Delay(100);

                                    deserializedData = Client_SignalIRMachine.ListConfiguration_CPME_ClientRequestResults.FirstOrDefault(x => x.JobID == tempMain_CPMRequest_FromClient.JobID);

                                    if (deserializedData != null)
                                    {
                                        Client_SignalIRMachine.ListConfiguration_CPME_ClientRequestResults.Remove(deserializedData);

                                        break;
                                    }
                                }

                                if(deserializedData.Configuration_CampMember_ServiceResultx.isCampMemberServiceConnectionDenied)
                                {
                                    await TitleBar0.TitleBar0Location.ServerProcessing("Recovering connection");

                                    Model_CampMember_RedHat_TokenResponse tempTokenResponse = await App.Global_RedHat_Keycloak_PublicClient_agency.SilentLoginAsync(null);

                                    await Client_SignalIRMachine.DisconnectSignalR();

                                    await Client_SignalIRMachine.InitSignalR(tempTokenResponse.access_token);
                                }
                                else
                                {
                                    if (deserializedData.Configuration_CampMember_ServiceResultx.KeyAccessIsExpired != null)
                                    {
                                        while (ByteArrayAndConversionMachine.ConvertByteArrayToBool(deserializedData.Configuration_CampMember_ServiceResultx.KeyAccessIsExpired))
                                        {
                                            KeyIsExpiredAndRequiredRestart tempKeyIsExpiredAndRequiredRestart = new KeyIsExpiredAndRequiredRestart();
                                            await tempKeyIsExpiredAndRequiredRestart.ShowSessionExpiredDialog(this);
                                        }
                                    }

                                    if (UnicodeReaderMachine.ByteArrayToUnicodeAsync(deserializedData.Configuration_CampMember_ServiceResultx.HotAccountStatus) == "911")
                                    {
                                        App.actualConfiguration_CampMember.AccountStatus = 911;
                                        AccountPINLockedDialog tempAccountPINLockedDialog = new AccountPINLockedDialog();
                                        await tempAccountPINLockedDialog.ShowPINLockedDialog(this);

                                        isLoopWillNeedExistNow = false;
                                    }
                                    else
                                    {
                                        if (ByteArrayAndConversionMachine.ConvertByteArrayToBool(deserializedData.Configuration_CampMember_ServiceResultx.ServiceSuccessResult))
                                        {
                                            GC.Collect();
                                            GC.WaitForPendingFinalizers();

                                            isLoopWillNeedExistNow = true;
                                        }
                                        else
                                        {
                                            PINMismatchedDialog tempPINMismatchedDialog = new PINMismatchedDialog();
                                            await tempPINMismatchedDialog.ShowPinMisMatchedDialog(this);
                                        }
                                    }

                                    break; // success, exit retry loop
                                }
                            }
                            catch (Exception ex)
                            {
                                Debug.WriteLine("An error occurred: " + ex.Message);
                                retryCount++;
                                if (retryCount >= maxRetries)
                                {
                                    await ExistApplicationAnimationandExist();
                                    break;
                                }
                            }
                        }
                    }
                }
            }


            else
            {
                //// Continue a service
            }


            if (App.isTNCPVCNeedToSignAgain)
            {
                await DisplayAndWaitSigningTncPvc();
            }

            hotChromiumExtensionEndpointAgency = new ChromiumExtensionEndpointAgency();

            hotChromiumExtensionEndpointAgency.StartServerAsync();

            Configuration_CampPasswordManagerEnterprise_FetchingFeedMode tempConfiguration_FetchingFeedMode = new Configuration_CampPasswordManagerEnterprise_FetchingFeedMode
            {
                fetchingMode = 1,
                callerFrame = this
            };

            PublicListView(tempConfiguration_FetchingFeedMode);

            isAllowedToStartUsingAProgram = true;

        }





        private string tNCPVCThatUserRead = "";
        private bool isConsentBeingProcessing = false;

        private async void ClickAgreedToTerm(object sender, RoutedEventArgs e)
        {
            if (sender == AgreeTermButtonLocation)
            {
                tNCPVCThatUserRead = $"I consent at {EffectiveDateLocation0.Text} to CPMET&C V.1";

                TermAndConditionGridLocation.Visibility = Visibility.Collapsed;
                PrivacyStatementGridLocation.Visibility = Visibility.Visible;

                // Add your logic for handling the agreed terms
                // For example, you might save the agreed terms state or proceed with further actions.

                Debug.WriteLine(tNCPVCThatUserRead);
            }
            else if (sender == AgreePrivacyButtonLocation)
            {

                var button = sender as Button;

                if (button != null)
                {
                    if (button.Content.ToString() == "Successfully Signed")
                    {
                        SigningPanel.Visibility = Visibility.Collapsed;
                        Debug.WriteLine("Button content is 'Successfully Updated'");
                    }
                    else
                    {
                        tNCPVCThatUserRead = tNCPVCThatUserRead + " and " + $"to CPMEPVS V.1";
                        await UpdateTncPvcToServer();
                        Debug.WriteLine(tNCPVCThatUserRead);
                    }
                }

            }
        }

        private async void DisAgreedContract_Clicked(object sender, RoutedEventArgs e)
        {
            await ExistApplicationAnimationandExist();
        }

        private async Task UpdateTncPvcToServer()
        {
            isConsentBeingProcessing = true;
            UpdatingButtonStatusIteration();

            while (App.actualConfiguration_CampMember.AccountStatus == 911)
            {
                AccountPINLockedDialog tempAccountPINLockedDialog = new AccountPINLockedDialog();
                await tempAccountPINLockedDialog.ShowPINLockedDialog(this);
            }

            Client_EncryptAndCompressedService hotEncryptAndCompressedService = new Client_EncryptAndCompressedService(1, null, null);


            while (!hotEncryptAndCompressedService.RSAReadiness)
            {
                await Task.Delay(100);
            }

            Main_CampPasswordManagerEnterprise_Request_FromClient tempMain_CPMRequest_FromClient = new Main_CampPasswordManagerEnterprise_Request_FromClient
            {
                Main_Configurations_FromClientx = new Main_CampPasswordManagerEnterprise_Configurations_FromClient
                {
                    Main_AccountAccessRecoverySet_FromClientx = new Main_CampMember_AccountAccessRecoverySet_FromClient()
                },

                Main_DataModel_FromClientx = new Main_CampPasswordManagerEnterprise_DataModel_FromClient
                {
                    Model_TNCPVCSignedProtectedSHAandMakeDeclarationx = new Model_CampPasswordManagerEnterprise_TNCPVCSignedProtectedSHAandMakeDeclaration
                    {
                        actualTNCPVEScrapingFromCustomerInteraction = await hotEncryptAndCompressedService.OnlyEncrypt(UnicodeReaderMachine.ConvertUnicodeStringToByteArray(tNCPVCThatUserRead))
                    }
                },

                JobID = Guid.NewGuid()
            };

            if (App.actualConfiguration_CampMember.LoginKeyRequirement)
            {
                tempMain_CPMRequest_FromClient.Main_Configurations_FromClientx.Main_AccountAccessRecoverySet_FromClientx.Configuration_AccountRecovery_KeyFromClient_Encryptedx = new Configuration_CampPasswordManagerEnterprise_AccountRecovery_KeyFromClient_Encrypted
                {
                    RecievedKeyAccessObject = App.KeyAccess
                };
            }

            byte[] pieceForAlter;
            using (var stream = new MemoryStream())
            {
                Serializer.Serialize(stream, tempMain_CPMRequest_FromClient);
                pieceForAlter = stream.ToArray();
            }

            bool isLoopWillNeedExistNow = false;
            int retryCount = 0;
            const int maxRetries = 4;

            while (!isLoopWillNeedExistNow && retryCount < maxRetries)
            {
                try
                {
                    try
                    {
                        await Client_SignalIRMachine.SignalIRClient.SendAsync("CampPasswordManagerEnterprise_Request_DataGram", pieceForAlter);
                    }
                    catch (Exception)
                    {
                        Model_CampMember_RedHat_TokenResponse tempTokenResponse = await App.Global_RedHat_Keycloak_PublicClient_agency.SilentLoginAsync(null);

                        await Client_SignalIRMachine.DisconnectSignalR();
                        await Client_SignalIRMachine.InitSignalR(tempTokenResponse.access_token);

                        await Client_SignalIRMachine.SignalIRClient.SendAsync("CampPasswordManagerEnterprise_Request_DataGram", pieceForAlter);
                    }

                    Configuration_CampPasswordManagerEnterprise_ClientRequestResults? deserializedData = null;

                    while (true)
                    {
                        await Task.Delay(100);

                        deserializedData = Client_SignalIRMachine.ListConfiguration_CPME_ClientRequestResults.FirstOrDefault(x => x.JobID == tempMain_CPMRequest_FromClient.JobID);

                        if (deserializedData != null)
                        {
                            Client_SignalIRMachine.ListConfiguration_CPME_ClientRequestResults.Remove(deserializedData);

                            break;
                        }
                    }

                    if(deserializedData.Configuration_CampMember_ServiceResultx.isCampMemberServiceConnectionDenied)
                    {
                        await TitleBar0.TitleBar0Location.ServerProcessing("Recovering connection");

                        Model_CampMember_RedHat_TokenResponse tempTokenResponse = await App.Global_RedHat_Keycloak_PublicClient_agency.SilentLoginAsync(null);

                        await Client_SignalIRMachine.DisconnectSignalR();

                        await Client_SignalIRMachine.InitSignalR(tempTokenResponse.access_token);
                    }
                    else
                    {
                        string errorMessage = deserializedData.Configuration_CampMember_ServiceResultx.ErrorMessages;
                        Debug.WriteLine($"{errorMessage}");
                        Debug.WriteLine(deserializedData.Configuration_CampMember_ServiceResultx.HotAccountStatus);

                        if (UnicodeReaderMachine.ByteArrayToUnicodeAsync(deserializedData.Configuration_CampMember_ServiceResultx.HotAccountStatus) == "911")
                        {
                            App.actualConfiguration_CampMember.AccountStatus = 911;

                            AccountPINLockedDialog tempAccountPINLockedDialog = new AccountPINLockedDialog();
                            await tempAccountPINLockedDialog.ShowPINLockedDialog(this);

                            tNCPVCThatUserRead = "";
                            isConsentBeingProcessing = false;
                            AgreePrivacyButtonLocation.Content = "Retry";
                            AgreePrivacyButtonLocation.IsEnabled = true;

                            isLoopWillNeedExistNow = true;
                        }
                        else
                        {
                            if (ByteArrayAndConversionMachine.ConvertByteArrayToBool(deserializedData.Configuration_CampMember_ServiceResultx.ServiceSuccessResult))
                            {
                                Debug.WriteLine("Successful");
                                tNCPVCThatUserRead = "";
                                isConsentBeingProcessing = false;

                                DisagreePrivacyButtonLocation.Visibility = Visibility.Collapsed;
                                AgreePrivacyButtonLocation.Content = "Successfully Signed";
                                AgreePrivacyButtonLocation.IsEnabled = true;

                                isLoopWillNeedExistNow = true;
                            }
                            else
                            {
                                if (App.actualConfiguration_CampMember.ReadRecordsPINRequirement)
                                {
                                    // Handle Disagree
                                    isLoopWillNeedExistNow = true;
                                }
                                else
                                {
                                    isLoopWillNeedExistNow = true;
                                    Debug.WriteLine("Need some instruction here later on");
                                }

                                tNCPVCThatUserRead = "";
                                isConsentBeingProcessing = false;

                                AgreePrivacyButtonLocation.Content = "Retry";
                                AgreePrivacyButtonLocation.IsEnabled = true;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("An error occurred: " + ex.Message);

                    tNCPVCThatUserRead = "";
                    isConsentBeingProcessing = false;

                    DisagreePrivacyButtonLocation.Visibility = Visibility.Collapsed;
                    AgreePrivacyButtonLocation.Content = "Error";
                    AgreePrivacyButtonLocation.IsEnabled = true;

                    isLoopWillNeedExistNow = true;
                }

                retryCount++;
                if (retryCount >= maxRetries && !isLoopWillNeedExistNow)
                {
                    // Optional: handle max retry failure case here if needed
                    break;
                }
            }
        }

        private async Task UpdatingButtonStatusIteration()
        {
            AgreePrivacyButtonLocation.IsEnabled = false;
            DisagreePrivacyButtonLocation.IsEnabled = false;
            while (isConsentBeingProcessing)
            {
                AgreePrivacyButtonLocation.Content = "Signing";
                await Task.Delay(1000);
                if (!isConsentBeingProcessing)
                {
                    break;
                }
                AgreePrivacyButtonLocation.Content = "Signing.";
                await Task.Delay(1000);
                if (!isConsentBeingProcessing)
                {
                    break;
                }
                AgreePrivacyButtonLocation.Content = "Signing..";
                await Task.Delay(1000);
                if (!isConsentBeingProcessing)
                {
                    break;
                }
                AgreePrivacyButtonLocation.Content = "Signing...";
                await Task.Delay(1900);
                if (!isConsentBeingProcessing)
                {
                    break;
                }
                AgreePrivacyButtonLocation.Content = "Signing....";
                await Task.Delay(1900);
                if (!isConsentBeingProcessing)
                {
                    break;
                }
            }
        }

        private async Task DisplayAndWaitSigningTncPvc()
        {
            if (App.scaling >= 115 && App.scaling <= 125)
            {
                // Nothing to do here
            }
            else if (App.scaling >= 126 && App.scaling <= 150)
            {
                SigningPanel.Height = 559;
            }
            else if (App.scaling >= 151 && App.scaling <= 175)
            {
                SigningPanel.Height = 465;
            }
            else if (App.scaling >= 176 && App.scaling <= 200)
            {
                SigningPanel.Height = 397;
                SigningPanel.Width = 775;
            }
            else if (App.scaling >= 201 && App.scaling <= 225)
            {
                SigningPanel.Height = 347;
                SigningPanel.Width = 680;
            }
            else if (App.scaling >= 226 && App.scaling <= 250)
            {
                SigningPanel.Height = 304;
                SigningPanel.Width = 610;
            }
            else if (App.scaling >= 251)
            {
                // Nothing need to do here
            }
            else
            {
                // Nothing need to do here
            }

            SigningPanel.Visibility = Visibility.Visible;
            TermAndConditionGridLocation.Visibility = Visibility.Visible;





            while (SigningPanel.Visibility == Visibility.Visible)
            {
                await Task.Delay(1000);
            }


        }

        public async Task ExistApplicationAnimationandExist()
        {
            MakePublicListViewPlayExistAnimation();
            MakeContentViewFrame0PlayExistAnimation();
            MakeContentViewFrame1PlayExistAnimation();
            MakeContentViewFrame2PlayExistAnimation();
            MakeTitleBarPlayExistAnimation();

            await LightToDim();

            Microsoft.UI.Xaml.Application.Current.Exit();
        }

        public void PublicSearchBox(string tempSearchString)
        {
            // Get the current content of ContentViewFrame0
            if (ListViewFrameLocation.Content is Page currentPage)
            {
                // Check if the current page has a method named ListFilterRuntimeMachine
                var listFilterMethod = currentPage.GetType().GetMethod("ListFilterRuntimeMachine");
                if (listFilterMethod != null)
                {
                    // Invoke ListFilterRuntimeMachine asynchronously
                    _ = listFilterMethod.Invoke(currentPage, new object[] { tempSearchString });
                }
            }
        }

        public async Task PublicListView(Configuration_CampPasswordManagerEnterprise_FetchingFeedMode mode)
        {
            await MakePublicListViewPlayExistAnimation();

            await Task.Delay(2000);

            ListViewFrameLocation.Navigate(typeof(CPMListView), mode, new SuppressNavigationTransitionInfo());
        }

        public async Task PublicContentViewFrame(dynamic configuration)
        {
            await MakeContentViewFrame0PlayExistAnimation();
            await MakeContentViewFrame1PlayExistAnimation();

            await Task.Delay(700);

            //// Read specific records
            if (configuration is Model_CampPasswordManagerEnterprise_ReadSpecificRecords)
            {
                ContentViewFrame0.Navigate(typeof(PasswordManagementBoard), configuration, new SuppressNavigationTransitionInfo());
            }
            if (configuration is Configuration_CampPasswordManagerEnterprise_HomePage)
            {
                //ContentViewFrame0.Navigate(typeof(WelcomewithCustomerName), configuration, new SuppressNavigationTransitionInfo());
                //ContentViewFrame1.Navigate(typeof(HotLink), configuration, new SuppressNavigationTransitionInfo());
            }
            if (configuration is Configuration_CampDashboardUpdate)
            {
                ContentViewFrame0.Navigate(typeof(CampUpdatesBoard), configuration, new SuppressNavigationTransitionInfo());
            }
            if (configuration is Configuration_CampPasswordManagerEnterprise_AddPasswordMode)
            {
                ContentViewFrame0.Navigate(typeof(PasswordManagementBoard), configuration, new SuppressNavigationTransitionInfo());
            }

        }

        public async Task RestoreMainWindowBackgroundOpacity()
        {
            if (BGIMGLocation != null)
            {
                double startOpacity = BGIMGLocation.Opacity;
                double targetOpacity = 0.1; // Restore to 20% opacity
                double duration = 2000; // 2 seconds
                double steps = 50;
                double interval = duration / steps;
                double opacityStep = (targetOpacity - startOpacity) / steps;

                for (int i = 0; i < steps; i++)
                {
                    BGIMGLocation.Opacity += opacityStep;
                    await Task.Delay((int)interval);
                }

                BGIMGLocation.Opacity = targetOpacity; // Ensure exact final value
            }
        }

        public async Task MakePublicListViewPlayExistAnimation()
        {
            isFrameAnimatingOrAboutToAnimating = true;

            if (!isPublicListViewBeingClosed)
            {
                // Get the current content of ContentViewFrame0
                if (ListViewFrameLocation.Content is Page currentPage)
                {
                    // Check if the current page has a method named PlayExitAnimationAsync
                    var playExitMethod = currentPage.GetType().GetMethod("PlayExitAnimationAsync");
                    if (playExitMethod != null)
                    {
                        // Invoke PlayExitAnimationAsync asynchronously
                        _ = playExitMethod.Invoke(currentPage, null);
                    }
                }
            }
            else
            {

            }

            isFrameAnimatingOrAboutToAnimating = false;
        }

        public async Task MakeContentViewFrame0PlayExistAnimation()
        {
            isFrameAnimatingOrAboutToAnimating = true;

            if (!isContentView0BeingClosed)
            {
                // Get the current content of ContentViewFrame0
                if (ContentViewFrame0.Content is Page currentPage)
                {
                    // Check if the current page has a method named PlayExitAnimationAsync
                    var playExitMethod = currentPage.GetType().GetMethod("PlayExitAnimationAsync");
                    if (playExitMethod != null)
                    {
                        // Invoke PlayExitAnimationAsync asynchronously
                        _ = playExitMethod.Invoke(currentPage, null);
                    }
                }
            }
            else
            {

            }

            isFrameAnimatingOrAboutToAnimating = false;
        }

        public async Task MakeContentViewFrame1PlayExistAnimation()
        {
            isFrameAnimatingOrAboutToAnimating = true;
            if (!isContentView1BeingClosed)
            {
                Debug.WriteLine(isContentView1BeingClosed);
                // Get the current content of ContentViewFrame0
                if (ContentViewFrame1.Content is Page currentPage)
                {
                    // Check if the current page has a method named PlayExitAnimationAsync
                    var playExitMethod = currentPage.GetType().GetMethod("PlayExitAnimationAsync");
                    if (playExitMethod != null)
                    {
                        // Invoke PlayExitAnimationAsync asynchronously
                        _ = playExitMethod.Invoke(currentPage, null);
                    }
                }
            }
            else
            {

            }

            isFrameAnimatingOrAboutToAnimating = false;
        }

        public async Task MakeContentViewFrame2PlayExistAnimation()
        {
            isFrameAnimatingOrAboutToAnimating = true;

            if (!isContentView2BeingClosed)
            {
                Debug.WriteLine(isContentView2BeingClosed);
                // Get the current content of ContentViewFrame0
                if (ContentViewFrame2.Content is Page currentPage)
                {
                    // Check if the current page has a method named PlayExitAnimationAsync
                    var playExitMethod = currentPage.GetType().GetMethod("PlayExitAnimationAsync");
                    if (playExitMethod != null)
                    {
                        // Invoke PlayExitAnimationAsync asynchronously
                        _ = playExitMethod.Invoke(currentPage, null);
                    }
                }
            }
            else
            {

            }

            isFrameAnimatingOrAboutToAnimating = false;
        }



        private async Task MakeTitleBarPlayExistAnimation()
        {
            // Get the current content of ContentViewFrame0
            if (TitleBarFrame0.Content is Page currentPage0)
            {
                // Check if the current page has a method named PlayExitAnimationAsync
                var playExitMethod = currentPage0.GetType().GetMethod("PlayExitAnimationAsync");
                if (playExitMethod != null)
                {
                    // Invoke PlayExitAnimationAsync asynchronously
                    _ = playExitMethod.Invoke(currentPage0, null);
                }
            }

            await Task.Delay(500);

            // Get the current content of ContentViewFrame0
            if (TitleBarFrame1.Content is Page currentPage1)
            {
                // Check if the current page has a method named PlayExitAnimationAsync
                var playExitMethod = currentPage1.GetType().GetMethod("PlayExitAnimationAsync");
                if (playExitMethod != null)
                {
                    // Invoke PlayExitAnimationAsync asynchronously
                    _ = playExitMethod.Invoke(currentPage1, null);
                }
            }
        }





























        private void SetWindowStylesAndCorners()
        {
            var hwnd = WindowNative.GetWindowHandle(this);

            const int GWL_STYLE = -16;
            const int GWL_EXSTYLE = -20;

            const int WS_SYSMENU = 0x00080000;
            const int WS_MINIMIZEBOX = 0x20000;
            const int WS_MAXIMIZEBOX = 0x10000;
            const int WS_CAPTION = 0x00C00000;
            const int WS_THICKFRAME = 0x00040000;

            int style = GetWindowLong(hwnd, GWL_STYLE);
            style &= ~(WS_SYSMENU | WS_MINIMIZEBOX | WS_MAXIMIZEBOX | WS_CAPTION | WS_THICKFRAME);
            SetWindowLong(hwnd, GWL_STYLE, style);

            int exStyle = GetWindowLong(hwnd, GWL_EXSTYLE);
            SetWindowLong(hwnd, GWL_EXSTYLE, exStyle);

            const uint SWP_NOMOVE = 0x0002;
            const uint SWP_NOSIZE = 0x0001;
            const uint SWP_NOZORDER = 0x0004;
            const uint SWP_FRAMECHANGED = 0x0020;

            SetWindowPos(hwnd, IntPtr.Zero, 0, 0, 0, 0,
                SWP_NOMOVE | SWP_NOSIZE | SWP_NOZORDER | SWP_FRAMECHANGED);

            // Disable corner rounding
            uint preference = (uint)DwmWindowCornerPreference.Round;
            DwmSetWindowAttribute(hwnd, DWMWA_WINDOW_CORNER_PREFERENCE, ref preference, sizeof(uint));

            // Block double-click to maximize
            SetWindowSubclass(hwnd, SubclassProc, IntPtr.Zero, IntPtr.Zero);
        }



        private const int WM_NCLBUTTONDBLCLK = 0x00A3;

        private delegate IntPtr SubclassProcDelegate(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, IntPtr uIdSubclass, IntPtr dwRefData);

        private static IntPtr SubclassProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, IntPtr uIdSubclass, IntPtr dwRefData)
        {
            if (msg == WM_NCLBUTTONDBLCLK)
                return IntPtr.Zero; // Block maximize on double-click

            return DefSubclassProc(hwnd, msg, wParam, lParam);
        }

        [DllImport("user32.dll")]
        static extern bool GetWindowRect(IntPtr hwnd, out RECT lpRect);

        struct RECT
        {
            public int Left, Top, Right, Bottom;
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter,
            int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        private static extern bool UpdateWindow(IntPtr hWnd);

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int dwAttribute, ref uint pvAttribute, uint cbAttribute);

        [DllImport("comctl32.dll", SetLastError = true)]
        private static extern bool SetWindowSubclass(IntPtr hWnd, SubclassProcDelegate pfnSubclass, IntPtr uIdSubclass, IntPtr dwRefData);

        [DllImport("comctl32.dll", SetLastError = true)]
        private static extern IntPtr DefSubclassProc(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;

        private enum DwmWindowCornerPreference : uint
        {
            Default = 0,
            DoNotRound = 1,
            Round = 2,
            RoundSmall = 3
        }

















    }

}
