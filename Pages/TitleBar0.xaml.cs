using CroftTeamsWinUITemplate.Models;
using CroftTeamsWinUITemplate.Pages.Dialogs.AccessDialog;
using CroftTeamsWinUITemplate.Pages.Dialogs.AccountLockedDialog;
using CroftTeamsWinUITemplate.Pages.Dialogs.LogoutDialog;
using CroftTeamsWinUITemplate.Pages.Dialogs.RestartIsRequired;
using CroftTeamsWinUITemplate.Pages.Dialogs.UserAccountDialog;
using CroftTeamsWinUITemplate.Services;
using CroftTeamsWinUITemplate.Services.Machines;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.UI;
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
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Security;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.System;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CampPasswordManagerEnterprise.Pages
{

    public sealed partial class TitleBar0 : Page
    {
        private ScaleTransform scaleTransform;

        bool isBeingProcessing = false;
        bool isUpdateFinished = false;

        private string username = null;
        string PriceID = "";

        public static SecureString internaltempPIN = null;
        SecureString tempNewPin;

        int sessionhours = 0;
        int sessionminutes = 0;

        private bool isServerBlinking = false;
        private bool isExtensionBlinking = false;

        public static TitleBar0 TitleBar0Location;

        public TitleBar0()
        {
            InitializeComponent();

            TitleBar0Location = this;

            username = App.username;


            DataContext = App.actualConfiguration_CampMember;

            this.Loaded += TitleBar0_Loaded;
            PasswordBox.Loaded += PasswordBox_Loaded;

            CampDashboardButtonReadyLocation.Visibility = Visibility.Visible;
            CampDashboardButtonPressedLocation.Visibility = Visibility.Collapsed;
        }


        private async void TitleBar0_Loaded(object sender, RoutedEventArgs e)
        {
            if (App.actualConfiguration_CampMember.Subscription?.Configuration_LifetimePurchase_ByteArrayx != null)
            {
                PriceID = UnicodeReaderMachine.ByteArrayToUnicodeAsync(App.actualConfiguration_CampMember.Subscription.Configuration_LifetimePurchase_ByteArrayx.PriceID);

                if (PriceID == "price_1Q87BMEgetNpsvbVPwgdx0vo" || PriceID == "price_1Q1jahEgetNpsvbVPg8ooqPU" || PriceID == "price_1Q83MTEgetNpsvbVLRAIM7AD")
                {
                    ImageBrush imageBrush = new ImageBrush
                    {
                        ImageSource = new BitmapImage(new Uri("ms-appx:///Assets/Background/KickstartHonor.jpg")),
                        Stretch = Stretch.UniformToFill // Change the stretch behavior as needed
                    };

                    // Set the Fill property of the Rectangle
                    LifeTimeBadgeLocation.Fill = imageBrush; // Assuming LifeTimeBadgeLocation is accessible here
                    LifeTimeTextLocation0.Text = $"Lifetime Honor for Kickstart";
                }




                LifetimeCardsHolderLocation.Visibility = Visibility.Visible;

            }
            else if (App.actualConfiguration_CampMember.Subscription?.Subscriptions_ByteArray != null)
            {




                if (ByteArrayAndConversionMachine.ConvertByteArrayToBool(App.actualConfiguration_CampMember.Subscription.Subscriptions_ByteArray.isCancelAtEnd).ToString() == "True")
                {
                    string endDateString = UnicodeReaderMachine.ByteArrayToUnicodeAsync(App.actualConfiguration_CampMember.Subscription.Subscriptions_ByteArray.End);

                    // Parse the end date string to DateTime
                    DateTime endDate = DateTime.ParseExact(endDateString, "yyyy-MM-dd", CultureInfo.InvariantCulture);

                    // Get the current date
                    DateTime currentDate = DateTime.Today;

                    // Calculate the difference
                    TimeSpan difference = endDate - currentDate;


                    HyperLinkTextLocation.Content = $"Cancelling, remaining {difference.Days}days to cancel";


                }
                else
                {
                    HyperLinkTextLocation.Content = "Active";

                }




            }
            else
            {
                HyperLinkTextLocation.Content = "Free Trial";
            }

            await PlayEntranceAnimation();
        }


        public async Task ServerReady(string status)
        {
            ServerStatusLocation.Foreground = new SolidColorBrush(Colors.Green);

            ServerStatusLocation.Text = status;
        }

        public async Task ServerProcessing(string status)
        {
            ServerStatusLocation.Foreground = new SolidColorBrush(Colors.LightBlue);

            ServerStatusLocation.Text = status;
        }

        public async Task ServerError(string status)
        {
            ServerStatusLocation.Foreground = new SolidColorBrush(Colors.Red);

            ServerStatusLocation.Text = status;
        }






        public async Task ExtensionLoading()
        {
            isExtensionBlinking = true;
            await BlinkExtensionIndicator();
        }

        public async Task ExtensionReady()
        {
            //isExtensionBlinking = false;
            //await WaitForBlinkingToStop(isExtensionBlinking);
            //ExtensionStatusIndicatorLocation.Fill = new SolidColorBrush(Colors.Green);
        }

        public async Task ExtensionError()
        {
            //isExtensionBlinking = false;
            //await WaitForBlinkingToStop(isExtensionBlinking);
            //ExtensionStatusIndicatorLocation.Fill = new SolidColorBrush(Colors.Red);
        }

        // Separate blinking function for Server
        private async Task BlinkServerIndicator()
        {
            //while (isServerBlinking)
            //{
            //    ServerStatusIndicatorLocation.Fill = new SolidColorBrush(Colors.Green);
            //    await Task.Delay(70);
            //    if (!isServerBlinking) break;
            //    ServerStatusIndicatorLocation.Fill = new SolidColorBrush(Colors.Yellow);
            //    await Task.Delay(70);
            //}
        }

        // Separate blinking function for Extension
        private async Task BlinkExtensionIndicator()
        {
            //while (isExtensionBlinking)
            //{
            //    ExtensionStatusIndicatorLocation.Fill = new SolidColorBrush(Colors.Gray);
            //    await Task.Delay(70);
            //    if (!isExtensionBlinking) break;
            //    ExtensionStatusIndicatorLocation.Fill = new SolidColorBrush(Colors.Yellow);
            //    await Task.Delay(70);
            //}
        }

        // Helper function to wait until blinking stops
        private async Task WaitForBlinkingToStop(bool isBlinking)
        {
            while (isBlinking)
            {
                await Task.Delay(10);
            }
        }



        private async void CommandBar_Opening(object sender, object e)
        {
            CommandBarLocation.Opening -= CommandBar_Opening;

            MyAppBarElementContainer.Height = 0;

            bool isLoopWillNeedExistNow = false;

            if (App.actualConfiguration_CampMember.AccountStatus == 911)
            {
                AccountPINLockedDialog tempAccountPINLockedDialog = new AccountPINLockedDialog();
                await tempAccountPINLockedDialog.ShowPINLockedDialog(this);
                CommandBarLocation.Opening += CommandBar_Opening;
                return;
            }

            while (!isLoopWillNeedExistNow)
            {
                PINGatewayDialog tempPINGatewayDialog = new PINGatewayDialog();
                SecureString tempPINForVerification = await tempPINGatewayDialog.ShowPinConfirmationDialog(this);

                internaltempPIN = tempPINForVerification;

                if (tempPINForVerification == null)
                {
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    break;
                }

                Client_EncryptAndCompressedService hotEncryptAndCompressedService = new Client_EncryptAndCompressedService(1, null, null);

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
                        Model_OpenSettingsPanelx = new Model_CampPasswordManagerEnterprise_OpenSettingsPanel()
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

                try
                {
                    try
                    {
                        await Client_SignalIRMachine.SignalIRClient.SendAsync("CampPasswordManagerEnterprise_Request_DataGram", pieceForAlter);
                    }
                    catch (HubException)
                    {
                        Model_CampMember_RedHat_TokenResponse authResult = await App.Global_RedHat_Keycloak_PublicClient_agency.SilentLoginAsync(null);

                        await Client_SignalIRMachine.DisconnectSignalR();
                        await Client_SignalIRMachine.InitSignalR(authResult.access_token);

                        authResult = null;

                        await Client_SignalIRMachine.SignalIRClient.SendAsync("CampPasswordManagerEnterprise_Request_DataGram", pieceForAlter);
                    }

                    Configuration_CampPasswordManagerEnterprise_ClientRequestResults deserializedData = null;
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

                        Model_CampMember_RedHat_TokenResponse authResult = await App.Global_RedHat_Keycloak_PublicClient_agency.SilentLoginAsync(null);
                        await Client_SignalIRMachine.DisconnectSignalR();
                        await Client_SignalIRMachine.InitSignalR(authResult.access_token);
                    }
                    else
                    {
                        string hotAccountStatus = UnicodeReaderMachine.ByteArrayToUnicodeAsync(deserializedData.Configuration_CampMember_ServiceResultx.HotAccountStatus);

                        if (hotAccountStatus == "911")
                        {
                            App.actualConfiguration_CampMember.AccountStatus = 911;

                            AccountPINLockedDialog tempAccountPINLockedDialog = new AccountPINLockedDialog();
                            await tempAccountPINLockedDialog.ShowPINLockedDialog(this);

                            GC.Collect();
                            GC.WaitForPendingFinalizers();
                            break;
                        }

                        if (ByteArrayAndConversionMachine.ConvertByteArrayToBool(deserializedData.Configuration_CampMember_ServiceResultx.ServiceSuccessResult))
                        {
                            GC.Collect();
                            GC.WaitForPendingFinalizers();

                            if (sender is CommandBar commandBar0)
                            {
                                isBeingProcessing = true;

                                MyAppBarElementContainer.Height = double.NaN;

                                ForceReAuthToggle.IsOn = App.actualConfiguration_CampMember.ForceLoginRequirement;

                                KeyAcessRequirementToggle.IsOn = App.actualConfiguration_CampMember.LoginKeyRequirement;

                                if (KeyAcessRequirementToggle.IsOn)
                                {
                                    SliderHourLocation.Visibility = Visibility.Visible;
                                    SliderMinuteLocation.Visibility = Visibility.Visible;
                                    ButtonUpdateSessionTimeLocation.Visibility = Visibility.Visible;

                                    int totalMinutes = App.actualConfiguration_CampMember.SessionMinuteForHotLoginObject;

                                    sessionhours = totalMinutes / 60;
                                    sessionminutes = totalMinutes % 60;

                                    SliderHourLocation.Value = sessionhours;
                                    SliderMinuteLocation.Value = sessionminutes;

                                    CurrentSessionTimeInMinuteLocation.Text = $"Key Session {sessionhours}H {sessionminutes}M";
                                }

                                ApplicationAccessPINToggle.IsOn = App.actualConfiguration_CampMember.LoginPINRequirement;
                                MakeFavoriteToggle.IsOn = App.actualConfiguration_CampMember.MakeHotFavoritePINRequirement;
                                CreateRecordsToggle.IsOn = App.actualConfiguration_CampMember.CreateNewRecordsPINRequirement;
                                ReadRecordsToggle.IsOn = App.actualConfiguration_CampMember.ReadRecordsPINRequirement;
                                UpdateRecordsToggle.IsOn = App.actualConfiguration_CampMember.UpdateRecordsPINRequirement;
                                CopyPasswordToggle.IsOn = App.actualConfiguration_CampMember.CopyPasswordRecordsPINRequirement;
                                MoveToBinToggle.IsOn = App.actualConfiguration_CampMember.MoveRecordsToBinPINRequirement;
                                AccessRecycleBinToggle.IsOn = App.actualConfiguration_CampMember.RecycleBinPINRequirement;
                                RecoverRecordsToggle.IsOn = App.actualConfiguration_CampMember.RecoverRecordPINRequirement;
                                PermanentDeleteToggle.IsOn = App.actualConfiguration_CampMember.PermanentDeleteRecordsPINRequirement;

                                CreateDateTextBlock.Text = App.actualConfiguration_CampMember.CreatedDate.ToString();
                                UpdateDateTextBlock.Text = App.actualConfiguration_CampMember.UpdateDate.ToString();

                                await Task.Delay(1000);
                                isBeingProcessing = false;

                                break;
                            }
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

                            PINMismatchedDialog tempPINMismatchedDialog = new PINMismatchedDialog();
                            bool needTryAgain = await tempPINMismatchedDialog.ShowPinMisMatchedDialog(this);

                            if (needTryAgain)
                            {
                                isLoopWillNeedExistNow = false;
                            }
                            else
                            {
                                GC.Collect();
                                GC.WaitForPendingFinalizers();
                                break;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("An error occurred: " + ex.Message);
                    isLoopWillNeedExistNow = true;
                }

            }


            CommandBarLocation.Opening += CommandBar_Opening;
        }





        private async void UpdatePinClicked(object sender, RoutedEventArgs e)
        {
            isUpdateFinished = false;

            SecureString tempNewPin = AppendSecureStringMachine.ToSecureString(PasswordBox.Password);

            if (App.actualConfiguration_CampMember.AccountStatus == 911)
            {
                AccountPINLockedDialog tempAccountPINLockedDialog = new AccountPINLockedDialog();
                await tempAccountPINLockedDialog.ShowPINLockedDialog(this);
                return;
            }

            Client_EncryptAndCompressedService hotEncryptAndCompressedService = new Client_EncryptAndCompressedService(1, null, null);

            PINGatewayDialog tempPINGatewayDialog = new PINGatewayDialog();
            SecureString tempPINForVerification = await tempPINGatewayDialog.ShowPinConfirmationDialog(this);

            LoopRequestingAnUpdateForPINUpdateButton();

            Main_CampPasswordManagerEnterprise_Request_FromClient tempMain_CPMRequest_FromClient = new Main_CampPasswordManagerEnterprise_Request_FromClient
            {
                Main_Configurations_FromClientx = new Main_CampPasswordManagerEnterprise_Configurations_FromClient
                {
                    Main_AccountAccessRecoverySet_FromClientx = new Main_CampMember_AccountAccessRecoverySet_FromClient
                    {
                        Configuration_AccountRecovery_PINFromClient_Encryptedx = new Configuration_CampPasswordManagerEnterprise_AccountRecovery_PINFromClient_Encrypted
                        {
                            RecievedPin = await hotEncryptAndCompressedService.OnlyEncrypt(SecureStringConverterMachine.IsSecureStringNullOrEmpty(tempPINForVerification)
                                ? UnicodeReaderMachine.ConvertUnicodeStringToByteArray("      ")
                                : await SecureStringConverterMachine.ConvertSecureStringToBytesAsync(tempPINForVerification))
                        }
                    }
                },

                Main_DataModel_FromClientx = new Main_CampPasswordManagerEnterprise_DataModel_FromClient
                {
                    Model_Update_CPMUserConfigurationsx = new Model_CampMember_Update_UserConfigurations()
                },

                JobID = Guid.NewGuid()
            };

            tempMain_CPMRequest_FromClient.Main_DataModel_FromClientx.Model_Update_CPMUserConfigurationsx.NewPIN = await hotEncryptAndCompressedService.OnlyEncrypt(
                SecureStringConverterMachine.IsSecureStringNullOrEmpty(tempNewPin)
                ? UnicodeReaderMachine.ConvertUnicodeStringToByteArray("      ")
                : await SecureStringConverterMachine.ConvertSecureStringToBytesAsync(tempNewPin)
            );

            try
            {
                bool isLoopWillNeedExistNow = false;

                while (!isLoopWillNeedExistNow)
                {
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

                    try
                    {
                        await Client_SignalIRMachine.SignalIRClient.SendAsync("CampPasswordManagerEnterprise_Request_DataGram", pieceForAlter);

                        Configuration_CampPasswordManagerEnterprise_ClientRequestResults deserializedData = null;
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

                            Model_CampMember_RedHat_TokenResponse authResult = await App.Global_RedHat_Keycloak_PublicClient_agency.SilentLoginAsync(null);
                            await Client_SignalIRMachine.DisconnectSignalR();
                            await Client_SignalIRMachine.InitSignalR(authResult.access_token);
                        }
                        else
                        {
                            string hotAccountStatus = UnicodeReaderMachine.ByteArrayToUnicodeAsync(deserializedData.Configuration_CampMember_ServiceResultx.HotAccountStatus);

                            if (hotAccountStatus == "911")
                            {
                                App.actualConfiguration_CampMember.AccountStatus = 911;

                                var tempAccountPINLockedDialog = new AccountPINLockedDialog();
                                await tempAccountPINLockedDialog.ShowPINLockedDialog(this);

                                GC.Collect();
                                GC.WaitForPendingFinalizers();
                                break;
                            }

                            if (ByteArrayAndConversionMachine.ConvertByteArrayToBool(deserializedData.Configuration_CampMember_ServiceResultx.ServiceSuccessResult))
                            {
                                Debug.WriteLine("Successful");

                                UpdatePinButton.Content = "Updated";
                                UpdatePinButton.Background = new SolidColorBrush(Colors.Green);

                                GC.Collect();
                                GC.WaitForPendingFinalizers();
                                break;
                            }
                            else
                            {
                                if (deserializedData.Configuration_CampMember_ServiceResultx.KeyAccessIsExpired != null)
                                {
                                    while (ByteArrayAndConversionMachine.ConvertByteArrayToBool(deserializedData.Configuration_CampMember_ServiceResultx.KeyAccessIsExpired))
                                    {
                                        var tempKeyIsExpiredAndRequiredRestart = new KeyIsExpiredAndRequiredRestart();
                                        await tempKeyIsExpiredAndRequiredRestart.ShowSessionExpiredDialog(this);
                                    }
                                }

                                var tempPINMismatchedDialog = new PINMismatchedDialog();
                                bool needTryAgain = await tempPINMismatchedDialog.ShowPinMisMatchedDialog(this);

                                if (needTryAgain)
                                {
                                    isLoopWillNeedExistNow = false;
                                }
                                else
                                {
                                    UpdatePinButton.Content = "Failed";
                                    UpdatePinButton.Background = new SolidColorBrush(Colors.DarkRed);

                                    GC.Collect();
                                    GC.WaitForPendingFinalizers();
                                    break;
                                }
                            }
                        }
                    }
                    catch (HubException)
                    {
                        Model_CampMember_RedHat_TokenResponse authResult = await App.Global_RedHat_Keycloak_PublicClient_agency.SilentLoginAsync(null);

                        await Client_SignalIRMachine.DisconnectSignalR();
                        await Client_SignalIRMachine.InitSignalR(authResult.access_token);

                        authResult = null;
                    }
                }



            }
            catch (Exception ex)
            {
                Debug.WriteLine("An error occurred: " + ex.Message);

                UpdatePinButton.Content = "Failed";
                UpdatePinButton.Background = new SolidColorBrush(Colors.DarkRed);

                GC.Collect();
                GC.WaitForPendingFinalizers();
            }

            isUpdateFinished = true;

            await Task.Delay(4000);
            UpdatePinButton.Visibility = Visibility.Collapsed;
            UpdatePinButton.Background = new SolidColorBrush(Colors.DarkOrange);
        }


        private async void ButtonUpdateSessionTime_Click(object sender, RoutedEventArgs e)
        {
            isUpdateFinished = false;

            int selectedHours = (int)SliderHourLocation.Value;
            int selectedMinutes = (int)SliderMinuteLocation.Value;
            int totalMinutes = selectedHours * 60 + selectedMinutes;

            App.actualConfiguration_CampMember.SessionMinuteForHotLoginObject = totalMinutes;

            CurrentSessionTimeInMinuteLocation.Text = $"Key Session ...H ...M";
            await Task.Delay(175);
            CurrentSessionTimeInMinuteLocation.Text = $"Key Session";
            await Task.Delay(175);
            CurrentSessionTimeInMinuteLocation.Text = $"";
            await Task.Delay(175);
            CurrentSessionTimeInMinuteLocation.Text = $"Key Session";
            await Task.Delay(175);
            CurrentSessionTimeInMinuteLocation.Text = $"Key Session ...H ...M";

            if (App.actualConfiguration_CampMember.AccountStatus == 911)
            {
                var tempAccountPINLockedDialog = new AccountPINLockedDialog();
                await tempAccountPINLockedDialog.ShowPINLockedDialog(this);
            }

            var hotEncryptAndCompressedService = new Client_EncryptAndCompressedService(1, null, null);
            var tempPINGatewayDialog = new PINGatewayDialog();
            var tempPINForVerification = await tempPINGatewayDialog.ShowPinConfirmationDialog(this);

            LoopRequestingAnUpdateForSessionUpdateButton();

            if (tempPINForVerification == null)
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
                return;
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
                    Model_Update_CPMUserConfigurationsx = new Model_CampMember_Update_UserConfigurations
                    {
                        NewSessionTime = await hotEncryptAndCompressedService.OnlyEncrypt(
                            UnicodeReaderMachine.ConvertUnicodeStringToByteArray(totalMinutes.ToString()))
                    }
                },

                JobID = Guid.NewGuid()
            };

            if (App.actualConfiguration_CampMember.LoginKeyRequirement)
            {
                tempMain_CPMRequest_FromClient.Main_Configurations_FromClientx.Main_AccountAccessRecoverySet_FromClientx
                    .Configuration_AccountRecovery_KeyFromClient_Encryptedx = new Configuration_CampPasswordManagerEnterprise_AccountRecovery_KeyFromClient_Encrypted
                    {
                        RecievedKeyAccessObject = App.KeyAccess
                    };
            }

            try
            {
                bool isLoopWillNeedExistNow = false;
                while (!isLoopWillNeedExistNow)
                {
                    byte[] pieceForAlter;
                    using (var stream = new MemoryStream())
                    {
                        Serializer.Serialize(stream, tempMain_CPMRequest_FromClient);
                        pieceForAlter = stream.ToArray();
                    }

                    try
                    {
                        await Client_SignalIRMachine.SignalIRClient.SendAsync("CampPasswordManagerEnterprise_Request_DataGram", pieceForAlter);

                        Configuration_CampPasswordManagerEnterprise_ClientRequestResults deserializedData = null;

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

                        if (deserializedData.Configuration_CampMember_ServiceResultx.isCampMemberServiceConnectionDenied)
                        {
                            await TitleBar0.TitleBar0Location.ServerProcessing("Recovering connection");

                            Model_CampMember_RedHat_TokenResponse authResult = await App.Global_RedHat_Keycloak_PublicClient_agency.SilentLoginAsync(null);
                            await Client_SignalIRMachine.DisconnectSignalR();
                            await Client_SignalIRMachine.InitSignalR(authResult.access_token);
                        }
                        else
                        {
                            if (UnicodeReaderMachine.ByteArrayToUnicodeAsync(deserializedData.Configuration_CampMember_ServiceResultx.HotAccountStatus) == "911")
                            {
                                App.actualConfiguration_CampMember.AccountStatus = 911;

                                var tempAccountPINLockedDialog = new AccountPINLockedDialog();
                                await tempAccountPINLockedDialog.ShowPINLockedDialog(this);

                                GC.Collect();
                                GC.WaitForPendingFinalizers();
                                return;
                            }

                            if (ByteArrayAndConversionMachine.ConvertByteArrayToBool(deserializedData.Configuration_CampMember_ServiceResultx.ServiceSuccessResult))
                            {
                                isUpdateFinished = true;

                                CurrentSessionTimeInMinuteLocation.Text = $"Key Session {selectedHours}H {selectedMinutes}M";
                                ButtonUpdateSessionTimeLocation.Content = "Updated";
                                ButtonUpdateSessionTimeLocation.Background = new SolidColorBrush(Colors.Green);

                                GC.Collect();
                                GC.WaitForPendingFinalizers();
                                return;
                            }
                            else
                            {
                                if (deserializedData.Configuration_CampMember_ServiceResultx.KeyAccessIsExpired != null &&
                                    ByteArrayAndConversionMachine.ConvertByteArrayToBool(deserializedData.Configuration_CampMember_ServiceResultx.KeyAccessIsExpired))
                                {
                                    var tempKeyIsExpiredAndRequiredRestart = new KeyIsExpiredAndRequiredRestart();
                                    await tempKeyIsExpiredAndRequiredRestart.ShowSessionExpiredDialog(this);
                                }

                                var tempPINMismatchedDialog = new PINMismatchedDialog();
                                bool needTryAgain = await tempPINMismatchedDialog.ShowPinMisMatchedDialog(this);

                                if (needTryAgain)
                                {
                                    isLoopWillNeedExistNow = false;
                                }
                                else
                                {
                                    ButtonUpdateSessionTimeLocation.Content = "Failed";
                                    ButtonUpdateSessionTimeLocation.Background = new SolidColorBrush(Colors.DarkRed);

                                    GC.Collect();
                                    GC.WaitForPendingFinalizers();
                                    return;
                                }
                            }
                        }
                    }
                    catch (HubException)
                    {
                        Model_CampMember_RedHat_TokenResponse authResult = await App.Global_RedHat_Keycloak_PublicClient_agency.SilentLoginAsync(null);

                        await Client_SignalIRMachine.DisconnectSignalR();
                        await Client_SignalIRMachine.InitSignalR(authResult.access_token);

                        authResult = null;
                    }
                }
            }
            catch (Exception ex)
            {
                ButtonUpdateSessionTimeLocation.Content = "Failed";
                Debug.WriteLine($"Error: {ex.Message}");
            }


            await Task.Delay(4000);
            ButtonUpdateSessionTimeLocation.Background = new SolidColorBrush(Colors.DarkOrange);
            ButtonUpdateSessionTimeLocation.Content = "Update";

            GC.Collect();
            GC.WaitForPendingFinalizers();
        }



        private async void ClickedOnHyperText(object sender, RoutedEventArgs e)
        {
            if (HyperLinkTextLocation != null && (HyperLinkTextLocation.Content.ToString() == "Active" || HyperLinkTextLocation.Content.ToString().Contains("Cancel")))
            {
                bool isLoopWillNeedExistNow = false;

                if (App.actualConfiguration_CampMember.AccountStatus == 911)
                {
                    AccountPINLockedDialog tempAccountPINLockedDialog = new AccountPINLockedDialog();
                    await tempAccountPINLockedDialog.ShowPINLockedDialog(this);
                    return;
                }

                while (!isLoopWillNeedExistNow)
                {
                    PINGatewayDialog tempPINGatewayDialog = new PINGatewayDialog();
                    SecureString tempPINForVerification = await tempPINGatewayDialog.ShowPinConfirmationDialog(this);

                    if (tempPINForVerification == null)
                    {
                        GC.Collect();
                        GC.WaitForPendingFinalizers();
                        break;
                    }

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
                            Model_OpenSettingsPanelx = new Model_CampPasswordManagerEnterprise_OpenSettingsPanel()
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

                    try
                    {
                        await Client_SignalIRMachine.SignalIRClient.SendAsync("CampPasswordManagerEnterprise_Request_DataGram", pieceForAlter);

                        Configuration_CampPasswordManagerEnterprise_ClientRequestResults deserializedData = null;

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

                            Model_CampMember_RedHat_TokenResponse authResult = await App.Global_RedHat_Keycloak_PublicClient_agency.SilentLoginAsync(null);

                            await Client_SignalIRMachine.DisconnectSignalR();

                            await Client_SignalIRMachine.InitSignalR(authResult.access_token);
                        }
                        else
                        {
                            string hotAccountStatus = UnicodeReaderMachine.ByteArrayToUnicodeAsync(deserializedData.Configuration_CampMember_ServiceResultx.HotAccountStatus);

                            if (hotAccountStatus == "911")
                            {
                                App.actualConfiguration_CampMember.AccountStatus = 911;

                                AccountPINLockedDialog tempAccountPINLockedDialog = new AccountPINLockedDialog();
                                await tempAccountPINLockedDialog.ShowPINLockedDialog(this);

                                GC.Collect();
                                GC.WaitForPendingFinalizers();
                                break;
                            }

                            if (ByteArrayAndConversionMachine.ConvertByteArrayToBool(deserializedData.Configuration_CampMember_ServiceResultx.ServiceSuccessResult))
                            {
                                GC.Collect();
                                GC.WaitForPendingFinalizers();

                                UserAccountInformationDialog tempUserAccountInformationDialog = new UserAccountInformationDialog();
                                await tempUserAccountInformationDialog.ShowUserAccountDialog(MainWindow.MainWindowLocation, tempPINForVerification);

                                break;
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

                                PINMismatchedDialog tempPINMismatchedDialog = new PINMismatchedDialog();
                                bool needTryAgain = await tempPINMismatchedDialog.ShowPinMisMatchedDialog(this);

                                if (needTryAgain)
                                {
                                    isLoopWillNeedExistNow = false;
                                }
                                else
                                {
                                    GC.Collect();
                                    GC.WaitForPendingFinalizers();
                                    break;
                                }
                            }
                        }
                    }
                    catch (HubException)
                    {
                        Model_CampMember_RedHat_TokenResponse authResult = await App.Global_RedHat_Keycloak_PublicClient_agency.SilentLoginAsync(null);

                        await Client_SignalIRMachine.DisconnectSignalR();
                        await Client_SignalIRMachine.InitSignalR(authResult.access_token);

                        authResult = null;
                    }
                }


            }
            else
            {
                await OpenInBrowserAsync("https://www.camppasswordmanager.com/Features");
            }
        }




        private async void LifetimeCardsHolderLocation_Tapped(object sender, TappedRoutedEventArgs e)
        {
            bool isLoopWillNeedExistNow = false;

            if (App.actualConfiguration_CampMember.AccountStatus == 911)
            {
                AccountPINLockedDialog tempAccountPINLockedDialog = new AccountPINLockedDialog();
                await tempAccountPINLockedDialog.ShowPINLockedDialog(this);
                return;
            }

            while (!isLoopWillNeedExistNow)
            {
                PINGatewayDialog tempPINGatewayDialog = new PINGatewayDialog();
                SecureString tempPINForVerification = await tempPINGatewayDialog.ShowPinConfirmationDialog(this);

                internaltempPIN = tempPINForVerification;

                if (tempPINForVerification == null)
                {
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    break;
                }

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
                        Model_OpenSettingsPanelx = new Model_CampPasswordManagerEnterprise_OpenSettingsPanel()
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

                try
                {
                    await Client_SignalIRMachine.SignalIRClient.SendAsync("CampPasswordManagerEnterprise_Request_DataGram", pieceForAlter);

                    Configuration_CampPasswordManagerEnterprise_ClientRequestResults deserializedData = null;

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

                    if (deserializedData.Configuration_CampMember_ServiceResultx.isCampMemberServiceConnectionDenied)
                    {
                        await TitleBar0.TitleBar0Location.ServerProcessing("Recovering connection");

                        Model_CampMember_RedHat_TokenResponse authResult = await App.Global_RedHat_Keycloak_PublicClient_agency.SilentLoginAsync(null);

                        await Client_SignalIRMachine.DisconnectSignalR();

                        await Client_SignalIRMachine.InitSignalR(authResult.access_token);
                    }
                    else
                    {
                        string hotAccountStatus = UnicodeReaderMachine.ByteArrayToUnicodeAsync(deserializedData.Configuration_CampMember_ServiceResultx.HotAccountStatus);

                        if (hotAccountStatus == "911")
                        {
                            App.actualConfiguration_CampMember.AccountStatus = 911;

                            AccountPINLockedDialog tempAccountPINLockedDialog = new AccountPINLockedDialog();
                            await tempAccountPINLockedDialog.ShowPINLockedDialog(this);

                            GC.Collect();
                            GC.WaitForPendingFinalizers();
                            break;
                        }

                        if (ByteArrayAndConversionMachine.ConvertByteArrayToBool(deserializedData.Configuration_CampMember_ServiceResultx.ServiceSuccessResult))
                        {
                            GC.Collect();
                            GC.WaitForPendingFinalizers();

                            LifetimeAccountInformationDialog tempLifetimeAccountInformationDialog = new LifetimeAccountInformationDialog();
                            await tempLifetimeAccountInformationDialog.ShowUserAccountDialog(MainWindow.MainWindowLocation, tempPINForVerification);

                            break;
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

                            PINMismatchedDialog tempPINMismatchedDialog = new PINMismatchedDialog();
                            bool needTryAgain = await tempPINMismatchedDialog.ShowPinMisMatchedDialog(this);

                            if (needTryAgain)
                            {
                                isLoopWillNeedExistNow = false;
                            }
                            else
                            {
                                GC.Collect();
                                GC.WaitForPendingFinalizers();
                                break;
                            }
                        }
                    }
                }
                catch (HubException)
                {
                    Model_CampMember_RedHat_TokenResponse authResult = await App.Global_RedHat_Keycloak_PublicClient_agency.SilentLoginAsync(null);

                    await Client_SignalIRMachine.DisconnectSignalR();
                    await Client_SignalIRMachine.InitSignalR(authResult.access_token);

                    authResult = null;
                }
            }


        }








        private async Task OpenInBrowserAsync(string url)
        {
            var uri = new Uri(url);
            await Launcher.LaunchUriAsync(uri);
        }



        private void PasswordBox_Loaded(object sender, RoutedEventArgs e)
        {
            PasswordBox.Focus(FocusState.Programmatic);
        }


        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            if (e.Parameter is MainWindow main)
            {
                MainWindow.MainWindowLocation = main;
            }
        }

        private async Task PlayEntranceAnimation()
        {
            TitleBarLocation.Visibility = Visibility.Visible;

            // Create a translation animation (top to bottom) with easing
            DoubleAnimation translateAnimation = new DoubleAnimation
            {
                From = -200, // Slide from above the screen (-200) to the original position (0)
                To = 0,
                Duration = new Duration(TimeSpan.FromSeconds(1.2)),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            };

            // Create an opacity animation (fade in) with easing
            DoubleAnimation opacityAnimation = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = new Duration(TimeSpan.FromSeconds(0.7)),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            };

            // Create a CompositeTransform to apply the translation
            var transform = new CompositeTransform();
            this.RenderTransform = transform;

            // Set the target property for the translation animation to affect TranslateY
            Storyboard.SetTarget(translateAnimation, transform);
            Storyboard.SetTargetProperty(translateAnimation, "TranslateY");

            // Set the target property for the opacity animation to affect Opacity
            Storyboard.SetTarget(opacityAnimation, this);
            Storyboard.SetTargetProperty(opacityAnimation, "Opacity");

            // Add both animations to the storyboard
            var storyboard = new Storyboard();
            storyboard.Children.Add(translateAnimation);
            storyboard.Children.Add(opacityAnimation);

            // Begin the storyboard to start the animations
            storyboard.Begin();

        }

        public async Task PlayExitAnimationAsync()
        {
            // Create a translation animation (top to bottom) with easing
            DoubleAnimation translateAnimation = new DoubleAnimation
            {
                From = 0, // Slide from above the screen (-200) to the original position (0)
                To = -200,
                Duration = new Duration(TimeSpan.FromSeconds(2.2)),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            };

            // Create an opacity animation (fade in) with easing
            DoubleAnimation opacityAnimation = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = new Duration(TimeSpan.FromSeconds(0.7)),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            };

            // Create a CompositeTransform to apply the translation
            var transform = new CompositeTransform();
            this.RenderTransform = transform;

            // Set the target property for the translation animation to affect TranslateY
            Storyboard.SetTarget(translateAnimation, transform);
            Storyboard.SetTargetProperty(translateAnimation, "TranslateY");

            // Set the target property for the opacity animation to affect Opacity
            Storyboard.SetTarget(opacityAnimation, this);
            Storyboard.SetTargetProperty(opacityAnimation, "Opacity");

            // Add both animations to the storyboard
            var storyboard = new Storyboard();
            storyboard.Children.Add(translateAnimation);
            storyboard.Children.Add(opacityAnimation);

            // Begin the storyboard to start the animations
            storyboard.Begin();

            // Set the flag to indicate first impression is complete
            //App.firstImpressionindicator = true;
        }

        private async void HomeButton_Clicked(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            if (MainWindow.isFrameAnimatingOrAboutToAnimating == true)
            {

            }
            else
            {
                //HomeButtonReadyLocation.Visibility = Visibility.Collapsed;
                //HomeButtonPressedLocation.Visibility = Visibility.Visible;

                CampDashboardButtonReadyLocation.Visibility = Visibility.Visible;
                CampDashboardButtonPressedLocation.Visibility = Visibility.Collapsed;

                Configuration_CampPasswordManagerEnterprise_HomePage tempConfiguration_HomePage = new Configuration_CampPasswordManagerEnterprise_HomePage();
                MainWindow.MainWindowLocation.PublicContentViewFrame(tempConfiguration_HomePage);
                MainWindow.MainWindowLocation.MakePublicListViewPlayExistAnimation();
            }
        }

        private async void KeyChecker_Clicked(object sender, RoutedEventArgs e)
        {
            KeynameCheckerDialog tempDistributedKeynameCheckerDialog = new KeynameCheckerDialog();
            await tempDistributedKeynameCheckerDialog.ShowDistributeKeyNameCheckerDialog(MainWindow.MainWindowLocation);
        }


        private async void BrowserExtension_Clicked(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            if (MainWindow.isFrameAnimatingOrAboutToAnimating == true)
            {

            }
            else
            {

            }
        }



        private async void CampDashboard_Clicked(object sender, RoutedEventArgs e)
        {
            if (MainWindow.isFrameAnimatingOrAboutToAnimating == true)
            {

            }
            else
            {
                //HomeButtonReadyLocation.Visibility = Visibility.Visible;
                //HomeButtonPressedLocation.Visibility = Visibility.Collapsed;

                CampDashboardButtonReadyLocation.Visibility = Visibility.Collapsed;
                CampDashboardButtonPressedLocation.Visibility = Visibility.Visible;

                Configuration_CampDashboardUpdate tempConfiguration_CampDashboardUpdate = new Configuration_CampDashboardUpdate();

                try
                {
                    MainWindow.MainWindowLocation.MakeContentViewFrame1PlayExistAnimation();
                    MainWindow.MainWindowLocation.MakeContentViewFrame0PlayExistAnimation();
                    MainWindow.MainWindowLocation.MakePublicListViewPlayExistAnimation();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("");
                }

                MainWindow.MainWindowLocation.PublicContentViewFrame(tempConfiguration_CampDashboardUpdate);
            }

        }


        public async Task ResetButtonToavailable()
        {
            CampDashboardButtonReadyLocation.Visibility = Visibility.Visible;
            CampDashboardButtonPressedLocation.Visibility = Visibility.Collapsed;
        }



        private void PinBoxConfirmationLocation_KeyUp(object sender, KeyRoutedEventArgs e)
        {
            // Handle the KeyUp event
            PasswordBox passwordBox = sender as PasswordBox;
            if (passwordBox != null)
            {
                // Check if the length of the entered password exceeds 6 characters
                if (passwordBox.Password.Length == 0)
                {
                    SuggestionMessageTextBlock.Visibility = Visibility.Visible;
                    PINSuggestToConfirmMessageTextBlock.Visibility = Visibility.Collapsed;

                    PINExceedLengthMessageTextBlock.Visibility = Visibility.Collapsed;
                    MessageTextBlock.Visibility = Visibility.Collapsed;
                    UpdatePinButton.Visibility = Visibility.Collapsed;

                }
                if (passwordBox.Password.Length == 6)
                {
                    PINExceedLengthMessageTextBlock.Visibility = Visibility.Collapsed;
                    PINSuggestToConfirmMessageTextBlock.Visibility = Visibility.Visible;
                    MessageTextBlock.Visibility = Visibility.Collapsed;
                    UpdatePinButton.Visibility = Visibility.Visible;
                }
                if (passwordBox.Password.Length > 6)
                {
                    // Trim the password to the first 6 characters
                    passwordBox.Password = passwordBox.Password.Substring(0, 6);

                    PINSuggestToConfirmMessageTextBlock.Visibility = Visibility.Collapsed;
                    PINExceedLengthMessageTextBlock.Visibility = Visibility.Visible;
                    MessageTextBlock.Visibility = Visibility.Visible;

                    UpdatePinButton.Visibility = Visibility.Collapsed;
                }
                else
                {

                }

                // Convert to SecureString
                tempNewPin = null;
                tempNewPin = AppendSecureStringMachine.ToSecureString(passwordBox.Password);

                // Debug output or breakpoint here to check values
                System.Diagnostics.Debug.WriteLine("Password: " + passwordBox.Password);
                System.Diagnostics.Debug.WriteLine("SecureString: " + tempNewPin.Length);
            }
        }




        private async void LoopRequestingAnUpdateForPINUpdateButton()
        {
            while (!isUpdateFinished)
            {
                UpdatePinButton.Content = "Updating";
                await Task.Delay(1000);

                if (isUpdateFinished)
                {
                    break;
                }

                UpdatePinButton.Content = "Updating.";
                await Task.Delay(1000);

                if (isUpdateFinished)
                {
                    break;
                }

                UpdatePinButton.Content = "Updating..";
                await Task.Delay(1000);

                if (isUpdateFinished)
                {
                    break;
                }

                UpdatePinButton.Content = "Updating...";
                await Task.Delay(1000);

                if (isUpdateFinished)
                {
                    break;
                }
            }

        }

        private async void LoopRequestingAnUpdateForSessionUpdateButton()
        {
            while (!isUpdateFinished)
            {
                ButtonUpdateSessionTimeLocation.Content = "Updating";
                await Task.Delay(1000);

                if (isUpdateFinished)
                {
                    break;
                }

                ButtonUpdateSessionTimeLocation.Content = "Updating.";
                await Task.Delay(1000);

                if (isUpdateFinished)
                {
                    break;
                }

                ButtonUpdateSessionTimeLocation.Content = "Updating..";
                await Task.Delay(1000);

                if (isUpdateFinished)
                {
                    break;
                }

                ButtonUpdateSessionTimeLocation.Content = "Updating...";
                await Task.Delay(1000);

                if (isUpdateFinished)
                {
                    break;
                }
            }

        }





        private async void CPWExistApplication(object sender, RoutedEventArgs e)
        {
            await MainWindow.MainWindowLocation.ExistApplicationAnimationandExist();
        }

        private async void ClickedLogOut(object sender, RoutedEventArgs e)
        {
            CloseSecondaryPanel();

            LogoutDialog tempLogoutDialog = new LogoutDialog();

            await tempLogoutDialog.ShowLogoutDialog(MainWindow.MainWindowLocation, internaltempPIN);
        }






        private async void ToggleSwitchinSettings_Toggled(object sender, RoutedEventArgs e)
        {
            if (isBeingProcessing)
            {

            }
            else
            {
                ToggleSwitch toggleSwitch = sender as ToggleSwitch;
                if (toggleSwitch != null)
                {
                    bool isEnabling = toggleSwitch.IsOn;
                    string newName = GetNewName(toggleSwitch.Name, isEnabling);
                    bool shouldProceed = await ShowConfirmationDialog(toggleSwitch.Name, isEnabling, newName);
                    if (shouldProceed)
                    {
                        switch (toggleSwitch.Name)
                        {
                            case "ForceReAuthToggle":
                                HandleForceReAuthToggle(toggleSwitch);
                                break;
                            case "ApplicationAccessPINToggle":
                                HandleApplicationAccessPINToggle(toggleSwitch);
                                break;
                            case "MakeFavoriteToggle":
                                HandleMakeFavoriteToggle(toggleSwitch);
                                break;
                            case "CreateRecordsToggle":
                                HandleCreateRecordsToggle(toggleSwitch);
                                break;
                            case "ReadRecordsToggle":
                                HandleReadRecordsToggle(toggleSwitch);
                                break;
                            case "UpdateRecordsToggle":
                                HandleUpdateRecordsToggle(toggleSwitch);
                                break;
                            case "CopyPasswordToggle":
                                HandleCopyPasswordToggle(toggleSwitch);
                                break;
                            case "MoveToBinToggle":
                                HandleMoveToBinToggle(toggleSwitch);
                                break;
                            case "AccessRecycleBinToggle":
                                HandleAccessRecycleBinToggle(toggleSwitch);
                                break;
                            case "RecoverRecordsToggle":
                                HandleRecoverRecordsToggle(toggleSwitch);
                                break;
                            case "PermanentDeleteToggle":
                                HandlePermanentDeleteToggle(toggleSwitch);
                                break;
                            case "KeyAcessRequirementToggle":
                                HandleKeyObjectToggle(toggleSwitch);
                                break;
                            default:
                                // Handle default case if necessary
                                break;
                        }
                    }


                    else
                    {
                        // Revert the toggle state if the user cancels
                        toggleSwitch.Toggled -= ToggleSwitchinSettings_Toggled;
                        toggleSwitch.IsOn = !toggleSwitch.IsOn;
                        toggleSwitch.Toggled += ToggleSwitchinSettings_Toggled;
                    }
                }
            }

        }

        private string GetNewName(string toggleName, bool isEnabling)
        {
            switch (toggleName)
            {
                case "ForceReAuthToggle":
                    return isEnabling ? "Force Re-authentication on login" : "Force Re-authentication on login";
                case "ApplicationAccessPINToggle":
                    return isEnabling ? "Application login PIN" : "Application login PIN";
                case "MakeFavoriteToggle":
                    return isEnabling ? "Make Hot Favorite" : "Make Hot Favorite";
                case "CreateRecordsToggle":
                    return isEnabling ? "Create New Records" : "Create New Records";
                case "ReadRecordsToggle":
                    return isEnabling ? "Read Records" : "Read Records";
                case "UpdateRecordsToggle":
                    return isEnabling ? "Update Records" : "Update Records";
                case "CopyPasswordToggle":
                    return isEnabling ? "Copy Password" : "Copy Password";
                case "MoveToBinToggle":
                    return isEnabling ? "Move Records to Recycle Bin" : "Move Records to Recycle Bin";
                case "AccessRecycleBinToggle":
                    return isEnabling ? "Access Recycle Bin" : "Access Recycle Bin";
                case "RecoverRecordsToggle":
                    return isEnabling ? "Recover Records" : "Recover Records";
                case "PermanentDeleteToggle":
                    return isEnabling ? "Permanent Delete Records" : "Permanent Delete Records";
                case "KeyAcessRequirementToggle":
                    return isEnabling ? "Access application" : "Access application";
                default:
                    return string.Empty;
            }
        }


        private async Task<bool> ShowConfirmationDialog(string toggleName, bool isEnabling, string newName)
        {
            string action = isEnabling ? "Enable" : "Disable";
            string dialogTitle = "";
            if (newName == "Access application")
            {
                dialogTitle = $"{action} Key-object for '{newName}'";
            }
            else
            {
                dialogTitle = $"{action} PIN for '{newName}'";
            }

            ContentDialog dialog = new ContentDialog
            {
                XamlRoot = this.XamlRoot,
                Title = dialogTitle,
                PrimaryButtonText = action,
                CloseButtonText = "Cancel",
                DefaultButton = ContentDialogButton.Primary,
                Content = new TextBlock { Text = $"Are you sure you want to {action.ToLower()}?", TextWrapping = TextWrapping.Wrap }
            };

            ContentDialogResult result = await dialog.ShowAsync();
            return result == ContentDialogResult.Primary;
        }

        private async void HandleForceReAuthToggle(ToggleSwitch toggleSwitch)
        {
            if (toggleSwitch.IsOn)
            {
                // Logic for when CampApplicationToggle is turned on
                await UpdateConfigurations(toggleSwitch, true);
            }
            else
            {
                // Logic for when CampApplicationToggle is turned off
                await UpdateConfigurations(toggleSwitch, false);
            }
        }

        private async void HandleApplicationAccessPINToggle(ToggleSwitch toggleSwitch)
        {
            if (toggleSwitch.IsOn)
            {
                // Logic for when CampApplicationToggle is turned on
                await UpdateConfigurations(toggleSwitch, true);
            }
            else
            {
                // Logic for when CampApplicationToggle is turned off
                await UpdateConfigurations(toggleSwitch, false);
            }
        }

        private async void HandleMakeFavoriteToggle(ToggleSwitch toggleSwitch)
        {
            if (toggleSwitch.IsOn)
            {
                // Logic for when CampApplicationToggle is turned on
                await UpdateConfigurations(toggleSwitch, true);
            }
            else
            {
                // Logic for when CampApplicationToggle is turned off
                await UpdateConfigurations(toggleSwitch, false);
            }
        }

        private async void HandleCreateRecordsToggle(ToggleSwitch toggleSwitch)
        {
            if (toggleSwitch.IsOn)
            {
                // Logic for when CampApplicationToggle is turned on
                await UpdateConfigurations(toggleSwitch, true);
            }
            else
            {
                // Logic for when CampApplicationToggle is turned off
                await UpdateConfigurations(toggleSwitch, false);
            }
        }

        private async void HandleReadRecordsToggle(ToggleSwitch toggleSwitch)
        {
            if (toggleSwitch.IsOn)
            {
                // Logic for when CampApplicationToggle is turned on
                await UpdateConfigurations(toggleSwitch, true);
            }
            else
            {
                // Logic for when CampApplicationToggle is turned off
                await UpdateConfigurations(toggleSwitch, false);
            }
        }

        private async void HandleUpdateRecordsToggle(ToggleSwitch toggleSwitch)
        {
            if (toggleSwitch.IsOn)
            {
                // Logic for when CampApplicationToggle is turned on
                await UpdateConfigurations(toggleSwitch, true);
            }
            else
            {
                // Logic for when CampApplicationToggle is turned off
                await UpdateConfigurations(toggleSwitch, false);
            }
        }

        private async void HandleCopyPasswordToggle(ToggleSwitch toggleSwitch)
        {
            if (toggleSwitch.IsOn)
            {
                // Logic for when CampApplicationToggle is turned on
                await UpdateConfigurations(toggleSwitch, true);
            }
            else
            {
                // Logic for when CampApplicationToggle is turned off
                await UpdateConfigurations(toggleSwitch, false);
            }
        }

        private async void HandleMoveToBinToggle(ToggleSwitch toggleSwitch)
        {
            if (toggleSwitch.IsOn)
            {
                // Logic for when CampApplicationToggle is turned on
                await UpdateConfigurations(toggleSwitch, true);
            }
            else
            {
                // Logic for when CampApplicationToggle is turned off
                await UpdateConfigurations(toggleSwitch, false);
            }
        }

        private async void HandleAccessRecycleBinToggle(ToggleSwitch toggleSwitch)
        {
            if (toggleSwitch.IsOn)
            {
                // Logic for when CampApplicationToggle is turned on
                await UpdateConfigurations(toggleSwitch, true);
            }
            else
            {
                // Logic for when CampApplicationToggle is turned off
                await UpdateConfigurations(toggleSwitch, false);
            }
        }

        private async void HandleRecoverRecordsToggle(ToggleSwitch toggleSwitch)
        {
            if (toggleSwitch.IsOn)
            {
                // Logic for when CampApplicationToggle is turned on
                await UpdateConfigurations(toggleSwitch, true);
            }
            else
            {
                // Logic for when CampApplicationToggle is turned off
                await UpdateConfigurations(toggleSwitch, false);
            }
        }

        private async void HandlePermanentDeleteToggle(ToggleSwitch toggleSwitch)
        {
            if (toggleSwitch.IsOn)
            {
                // Logic for when CampApplicationToggle is turned on
                await UpdateConfigurations(toggleSwitch, true);
            }
            else
            {
                // Logic for when CampApplicationToggle is turned off
                await UpdateConfigurations(toggleSwitch, false);
            }
        }

        private async void HandleKeyObjectToggle(ToggleSwitch toggleSwitch)
        {
            if (toggleSwitch.IsOn)
            {
                // Logic for when CampApplicationToggle is turned on
                await UpdateConfigurations(toggleSwitch, true);
            }
            else
            {
                // Logic for when CampApplicationToggle is turned off
                await UpdateConfigurations(toggleSwitch, false);
            }
        }

        private async Task UpdateConfigurations(ToggleSwitch toggleSwitch, bool Config)
        {
            if (App.actualConfiguration_CampMember.AccountStatus == 911)
            {
                var tempAccountPINLockedDialog = new AccountPINLockedDialog();
                await tempAccountPINLockedDialog.ShowPINLockedDialog(this);
                return;
            }

            try
            {
                bool isLoopWillNeedExistNow = false;

                while (!isLoopWillNeedExistNow)
                {
                    var hotEncryptAndCompressedService = new Client_EncryptAndCompressedService(1, null, null);

                    var tempPINGatewayDialog = new PINGatewayDialog();
                    SecureString tempPINForVerification = await tempPINGatewayDialog.ShowPinConfirmationDialog(this);

                    if (tempPINForVerification == null)
                    {
                        GC.Collect();
                        GC.WaitForPendingFinalizers();
                        break;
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
                            Model_Update_CPMUserConfigurationsx = new Model_CampMember_Update_UserConfigurations()
                        },

                        JobID = Guid.NewGuid()
                    };

                    switch (toggleSwitch.Name)
                    {
                        case "ForceReAuthToggle":
                            tempMain_CPMRequest_FromClient.Main_DataModel_FromClientx.Model_Update_CPMUserConfigurationsx.ForceCPMLoginRequirement =
                                await hotEncryptAndCompressedService.OnlyEncrypt(UnicodeReaderMachine.ConvertUnicodeStringToByteArray(Config ? "1" : "0"));
                            break;
                        case "KeyAcessRequirementToggle":
                            tempMain_CPMRequest_FromClient.Main_DataModel_FromClientx.Model_Update_CPMUserConfigurationsx.LoginCPMKeyRequirement =
                                await hotEncryptAndCompressedService.OnlyEncrypt(UnicodeReaderMachine.ConvertUnicodeStringToByteArray(Config ? "1" : "0"));
                            break;
                        case "ApplicationAccessPINToggle":
                            tempMain_CPMRequest_FromClient.Main_DataModel_FromClientx.Model_Update_CPMUserConfigurationsx.LoginPINRequirement =
                                await hotEncryptAndCompressedService.OnlyEncrypt(UnicodeReaderMachine.ConvertUnicodeStringToByteArray(Config ? "1" : "0"));
                            break;
                        case "MakeFavoriteToggle":
                            tempMain_CPMRequest_FromClient.Main_DataModel_FromClientx.Model_Update_CPMUserConfigurationsx.MakeHotFavoritePINRequirement =
                                await hotEncryptAndCompressedService.OnlyEncrypt(UnicodeReaderMachine.ConvertUnicodeStringToByteArray(Config ? "1" : "0"));
                            break;
                        case "CreateRecordsToggle":
                            tempMain_CPMRequest_FromClient.Main_DataModel_FromClientx.Model_Update_CPMUserConfigurationsx.CreateNewRecordsPINRequirement =
                                await hotEncryptAndCompressedService.OnlyEncrypt(UnicodeReaderMachine.ConvertUnicodeStringToByteArray(Config ? "1" : "0"));
                            break;
                        case "ReadRecordsToggle":
                            tempMain_CPMRequest_FromClient.Main_DataModel_FromClientx.Model_Update_CPMUserConfigurationsx.ReadRecordsPINRequirement =
                                await hotEncryptAndCompressedService.OnlyEncrypt(UnicodeReaderMachine.ConvertUnicodeStringToByteArray(Config ? "1" : "0"));
                            break;
                        case "UpdateRecordsToggle":
                            tempMain_CPMRequest_FromClient.Main_DataModel_FromClientx.Model_Update_CPMUserConfigurationsx.UpdateRecordsPINRequirement =
                                await hotEncryptAndCompressedService.OnlyEncrypt(UnicodeReaderMachine.ConvertUnicodeStringToByteArray(Config ? "1" : "0"));
                            break;
                        case "CopyPasswordToggle":
                            tempMain_CPMRequest_FromClient.Main_DataModel_FromClientx.Model_Update_CPMUserConfigurationsx.CopyPasswordRecordsPINRequirement =
                                await hotEncryptAndCompressedService.OnlyEncrypt(UnicodeReaderMachine.ConvertUnicodeStringToByteArray(Config ? "1" : "0"));
                            break;
                        case "MoveToBinToggle":
                            tempMain_CPMRequest_FromClient.Main_DataModel_FromClientx.Model_Update_CPMUserConfigurationsx.MoveRecordsToBinPINRequirement =
                                await hotEncryptAndCompressedService.OnlyEncrypt(UnicodeReaderMachine.ConvertUnicodeStringToByteArray(Config ? "1" : "0"));
                            break;
                        case "AccessRecycleBinToggle":
                            tempMain_CPMRequest_FromClient.Main_DataModel_FromClientx.Model_Update_CPMUserConfigurationsx.RecycleBinPINRequirement =
                                await hotEncryptAndCompressedService.OnlyEncrypt(UnicodeReaderMachine.ConvertUnicodeStringToByteArray(Config ? "1" : "0"));
                            break;
                        case "RecoverRecordsToggle":
                            tempMain_CPMRequest_FromClient.Main_DataModel_FromClientx.Model_Update_CPMUserConfigurationsx.RecoverRecordPINRequirement =
                                await hotEncryptAndCompressedService.OnlyEncrypt(UnicodeReaderMachine.ConvertUnicodeStringToByteArray(Config ? "1" : "0"));
                            break;
                        case "PermanentDeleteToggle":
                            tempMain_CPMRequest_FromClient.Main_DataModel_FromClientx.Model_Update_CPMUserConfigurationsx.PermanentDeleteRecordsPINRequirement =
                                await hotEncryptAndCompressedService.OnlyEncrypt(UnicodeReaderMachine.ConvertUnicodeStringToByteArray(Config ? "1" : "0"));
                            break;
                    }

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

                    try
                    {
                        await Client_SignalIRMachine.SignalIRClient.SendAsync("CampPasswordManagerEnterprise_Request_DataGram", pieceForAlter);

                        Configuration_CampPasswordManagerEnterprise_ClientRequestResults deserializedData = null;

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

                        if (deserializedData.Configuration_CampMember_ServiceResultx.isCampMemberServiceConnectionDenied)
                        {
                            await TitleBar0.TitleBar0Location.ServerProcessing("Recovering connection");

                            Model_CampMember_RedHat_TokenResponse authResult = await App.Global_RedHat_Keycloak_PublicClient_agency.SilentLoginAsync(null);

                            await Client_SignalIRMachine.DisconnectSignalR();

                            await Client_SignalIRMachine.InitSignalR(authResult.access_token);
                        }
                        else
                        {
                            Debug.WriteLine(deserializedData.Configuration_CampMember_ServiceResultx.HotAccountStatus);

                            if (UnicodeReaderMachine.ByteArrayToUnicodeAsync(deserializedData.Configuration_CampMember_ServiceResultx.HotAccountStatus) == "911")
                            {
                                App.actualConfiguration_CampMember.AccountStatus = 911;

                                var tempAccountPINLockedDialog = new AccountPINLockedDialog();
                                await tempAccountPINLockedDialog.ShowPINLockedDialog(this);

                                GC.Collect();
                                GC.WaitForPendingFinalizers();
                                break;
                            }

                            if (ByteArrayAndConversionMachine.ConvertByteArrayToBool(deserializedData.Configuration_CampMember_ServiceResultx.ServiceSuccessResult))
                            {
                                switch (toggleSwitch.Name)
                                {
                                    case "ForceReAuthToggle":
                                        App.actualConfiguration_CampMember.ForceLoginRequirement = Config;
                                        break;
                                    case "KeyAcessRequirementToggle":
                                        App.actualConfiguration_CampMember.LoginKeyRequirement = Config;
                                        if (Config)
                                        {
                                            SliderHourLocation.Visibility = Visibility.Visible;
                                            SliderMinuteLocation.Visibility = Visibility.Visible;
                                            ButtonUpdateSessionTimeLocation.Visibility = Visibility.Visible;

                                            int totalMinutes = App.actualConfiguration_CampMember.SessionMinuteForHotLoginObject;
                                            int hours = totalMinutes / 60;
                                            int minutes = totalMinutes % 60;

                                            SliderHourLocation.Value = hours;
                                            SliderMinuteLocation.Value = minutes;
                                            CurrentSessionTimeInMinuteLocation.Text = $"Key Session {hours}H {minutes}M";

                                            MyAppBarElementContainer.Height = 0;
                                            MyAppBarElementContainer.Visibility = Visibility.Visible;

                                            var tempRestartIsRequiredDialog = new RestartIsRequiredDialog();
                                            await tempRestartIsRequiredDialog.ShowRestartIsRequiredDialog(this);
                                        }
                                        else
                                        {
                                            SliderHourLocation.Visibility = Visibility.Collapsed;
                                            SliderMinuteLocation.Visibility = Visibility.Collapsed;
                                            ButtonUpdateSessionTimeLocation.Visibility = Visibility.Collapsed;
                                            CurrentSessionTimeInMinuteLocation.Visibility = Visibility.Collapsed;
                                        }
                                        break;
                                    case "ApplicationAccessPINToggle":
                                        App.actualConfiguration_CampMember.LoginPINRequirement = Config;
                                        break;
                                    case "MakeFavoriteToggle":
                                        App.actualConfiguration_CampMember.MakeHotFavoritePINRequirement = Config;
                                        break;
                                    case "CreateRecordsToggle":
                                        App.actualConfiguration_CampMember.CreateNewRecordsPINRequirement = Config;
                                        break;
                                    case "ReadRecordsToggle":
                                        App.actualConfiguration_CampMember.ReadRecordsPINRequirement = Config;
                                        break;
                                    case "UpdateRecordsToggle":
                                        App.actualConfiguration_CampMember.UpdateRecordsPINRequirement = Config;
                                        break;
                                    case "CopyPasswordToggle":
                                        App.actualConfiguration_CampMember.CopyPasswordRecordsPINRequirement = Config;
                                        break;
                                    case "MoveToBinToggle":
                                        App.actualConfiguration_CampMember.MoveRecordsToBinPINRequirement = Config;
                                        break;
                                    case "AccessRecycleBinToggle":
                                        App.actualConfiguration_CampMember.RecycleBinPINRequirement = Config;
                                        break;
                                    case "RecoverRecordsToggle":
                                        App.actualConfiguration_CampMember.RecoverRecordPINRequirement = Config;
                                        break;
                                    case "PermanentDeleteToggle":
                                        App.actualConfiguration_CampMember.PermanentDeleteRecordsPINRequirement = Config;
                                        break;
                                }

                                Debug.WriteLine("Successful");

                                GC.Collect();
                                GC.WaitForPendingFinalizers();
                                break;
                            }
                            else
                            {
                                if (deserializedData.Configuration_CampMember_ServiceResultx.KeyAccessIsExpired != null)
                                {
                                    while (ByteArrayAndConversionMachine.ConvertByteArrayToBool(deserializedData.Configuration_CampMember_ServiceResultx.KeyAccessIsExpired))
                                    {
                                        var tempKeyIsExpiredAndRequiredRestart = new KeyIsExpiredAndRequiredRestart();
                                        await tempKeyIsExpiredAndRequiredRestart.ShowSessionExpiredDialog(this);
                                    }
                                }

                                var tempPINMismatchedDialog = new PINMismatchedDialog();
                                bool needTryAgain = await tempPINMismatchedDialog.ShowPinMisMatchedDialog(this);
                                if (needTryAgain)
                                {
                                    isLoopWillNeedExistNow = false;
                                }
                                else
                                {
                                    GC.Collect();
                                    GC.WaitForPendingFinalizers();
                                    break;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine("An error occurred: " + ex.Message);
                        GC.Collect();
                        GC.WaitForPendingFinalizers();
                        break;
                    }

                }


            }
            catch (Exception ex)
            {
                Debug.WriteLine("Outer error: " + ex.Message);
            }
        }

        // Method to check if a value is null or default for its type
        public static bool IsNullOrDefault(object value)
        {
            if (value == null) return true;
            if (value.GetType().IsValueType && Equals(value, Activator.CreateInstance(value.GetType()))) return true;
            return false;
        }

        public void CloseSecondaryPanel()
        {
            CommandBarLocation.IsOpen = false;
        }













    }
}
