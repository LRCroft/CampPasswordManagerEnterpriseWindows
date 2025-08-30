using CroftTeamsWinUITemplate.Models;
using CroftTeamsWinUITemplate.Pages.Dialogs.AccessDialog;
using CroftTeamsWinUITemplate.Pages.Dialogs.AccountLockedDialog;
using CroftTeamsWinUITemplate.Pages.Dialogs.RestartIsRequired;
using CroftTeamsWinUITemplate.Pages.Dialogs.TrialEndDialog;
using CroftTeamsWinUITemplate.Pages.SubPages;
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
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Security;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Windows.ApplicationModel.DataTransfer;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Storage;
using Windows.Storage.Pickers;
using WinRT.Interop;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CampPasswordManagerEnterprise.Pages.MainPage
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class PasswordManagementBoard : Page
    {
        MainWindow mainWindow0;

        BitmapImage bitmapImage = new BitmapImage();


        public static SecureString _TempolaryPasswordfromGeneratorAgency;
        Model_CampPasswordManagerEnterprise_AlterRecords_Send_SecureString SecureContentForAlter;
        Model_CampPasswordManagerEnterprise_SpecificRecord Specific_Actual_Record;

        Model_CampPasswordManagerEnterprise_ReadSpecificRecords tempModel_ReadSpecificRecords;

        byte[] fileBytes;

        public static bool isStillIntroducingAnimation = false;
        public bool isNeedToBeDisplay = true;

        public PasswordManagementBoard()
        {
            CPMListView.CPMListViewLocation.FreezeListview();



            MainWindow.isFrameAnimatingOrAboutToAnimating = true;

            isStillIntroducingAnimation = true;

            CPMListView.currentPasswordManagementBoard = this;

            this.InitializeComponent();



            if (App.actualConfiguration_CampMember.Subscription?.Configuration_LifetimePurchase_ByteArrayx != null)
            {
                PasswordDashboardBackgroundLocation.Opacity = 0.1;
            }
            else
            {
                PasswordDashboardBackgroundLocation.Background = new SolidColorBrush(Colors.Gray);
            }



            PasswordDashboardLocation.Width = MainWindow.WindowWidth / 4;

            if (App.scaling >= 115 && App.scaling <= 125)
            {
                ScrollLocation.HorizontalScrollBarVisibility = ScrollBarVisibility.Visible;


            }
            else if (App.scaling >= 126 && App.scaling <= 150)
            {
                ScrollLocation.VerticalScrollBarVisibility = ScrollBarVisibility.Visible;
                ScrollLocation.HorizontalScrollBarVisibility = ScrollBarVisibility.Visible;


            }
            else if (App.scaling >= 151 && App.scaling <= 175)
            {
                ScrollLocation.VerticalScrollBarVisibility = ScrollBarVisibility.Visible;
                ScrollLocation.HorizontalScrollBarVisibility = ScrollBarVisibility.Visible;

                ScrollLocation.Height = 310;
            }
            else if (App.scaling >= 176 && App.scaling <= 200)
            {
                ScrollLocation.VerticalScrollBarVisibility = ScrollBarVisibility.Visible;
                ScrollLocation.HorizontalScrollBarVisibility = ScrollBarVisibility.Visible;

                ScrollLocation.Height = 250;
            }
            else if (App.scaling >= 201 && App.scaling <= 225)
            {
                ScrollLocation.VerticalScrollBarVisibility = ScrollBarVisibility.Visible;
                ScrollLocation.HorizontalScrollBarVisibility = ScrollBarVisibility.Visible;

                ScrollLocation.Height = 190;
            }
            else if (App.scaling >= 226 && App.scaling <= 250)
            {
                ScrollLocation.VerticalScrollBarVisibility = ScrollBarVisibility.Visible;
                ScrollLocation.HorizontalScrollBarVisibility = ScrollBarVisibility.Visible;

                ScrollLocation.Height = 185;
            }
            else if (App.scaling >= 251)
            {

            }
            else
            {
                ScrollLocation.Height = 510;
            }


            PasswordDashboardLocation.Width = MainWindow.WindowWidth * 3.8 / 7;

            PasswordDashboardLocation.Height = MainWindow.WindowHeight * 0.53;


        }






        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {


            if (e.Parameter != null)
            {
                // Use pattern matching to handle different types of parameters
                if (e.Parameter is Configuration_CampPasswordManagerEnterprise_AddPasswordMode tempmode_0)
                {
                    SetDisplayInformation("Add Password Mode");
                    FavoriteButtonwithinRecordsActual.IsEnabled = true;
                    Specific_Actual_Record = new Model_CampPasswordManagerEnterprise_SpecificRecord();
                    Specific_Actual_Record.FavoriteIndicator = false;

                    mainWindow0 = tempmode_0.callerFrame;

                    await PlayEntranceAnimation();
                }

                //// Read specific records
                else if (e.Parameter is Model_CampPasswordManagerEnterprise_ReadSpecificRecords tempmode_1)
                {
                    SetDisplayInformation("Display Password Mode");
                    Specific_Actual_Record = new Model_CampPasswordManagerEnterprise_SpecificRecord();
                    tempModel_ReadSpecificRecords = new Model_CampPasswordManagerEnterprise_ReadSpecificRecords();
                    tempModel_ReadSpecificRecords = tempmode_1;

                    mainWindow0 = tempmode_1.callerFrame;



                    bool isSuccessfulRetrieve = await GetSpecificRecord(false, null);
                    if (isSuccessfulRetrieve)
                    {
                        if (isNeedToBeDisplay == true)
                        {
                            await PlayEntranceAnimation();
                        }

                        isStillIntroducingAnimation = false;
                        MainWindow.isFrameAnimatingOrAboutToAnimating = false;
                    }
                    else
                    {

                    }

                }

            }

        }

        Model_CampPasswordManagerEnterprise_AlterRecords_Send_SecureString ContentForAlter = new Model_CampPasswordManagerEnterprise_AlterRecords_Send_SecureString();

        private void SetDisplayInformation(string PasswordDashboardMode)
        {
            //This is create mode
            if (PasswordDashboardMode == "Add Password Mode")
            {
                EditButton.Visibility = Visibility.Collapsed;
                PostUpdateButton.Visibility = Visibility.Collapsed;
                AlterRecordsButton.Visibility = Visibility.Visible;
                PasswordBox.Visibility = Visibility.Visible;
                SolidPasswordbox.Visibility = Visibility.Collapsed;
                SolidPasswordbox1.Visibility = Visibility.Collapsed;
                CopyButtonXName.Visibility = Visibility.Collapsed;

                PasswordOptionsDropDown.Visibility = Visibility.Visible;
            }

            //This is display mode
            else if (PasswordDashboardMode == "Display Password Mode")
            {
                PasswordBox.Visibility = Visibility.Collapsed;
                SolidPasswordbox.Visibility = Visibility.Visible;
                SolidPasswordbox1.Visibility = Visibility.Collapsed;
                PostUpdateButton.Visibility = Visibility.Collapsed;
                AlterRecordsButton.Visibility = Visibility.Collapsed;
                EditButton.Visibility = Visibility.Visible;
                CopyButtonXName.Visibility = Visibility.Visible;

                ProviderNameBox.IsReadOnly = true;
                ProviderNameBox.Opacity = 0.5;
                ProviderURLBox.IsReadOnly = true;
                ProviderURLBox.Opacity = 0.5;
                AccountNameBox.IsReadOnly = true;
                AccountNameBox.Opacity = 0.5;
                RevealerAccountCount.IsReadOnly = true;
                RevealerAccountCount.Opacity = 0.5;

                PasswordOptionsDropDown.Visibility = Visibility.Collapsed;
            }

            //This is edit mode
            else if (PasswordDashboardMode == "Edit Password Mode")
            {
                EditButton.Visibility = Visibility.Collapsed;
                PostUpdateButton.Visibility = Visibility.Visible;
                SolidPasswordbox.Visibility = Visibility.Collapsed;
                PasswordBox.Visibility = Visibility.Visible;
                CopyButtonXName.Visibility = Visibility.Collapsed;

                FavoriteButtonwithinRecordsActual.IsEnabled = true;
                ProviderNameBox.IsReadOnly = false;
                ProviderNameBox.Opacity = 1;
                ProviderURLBox.IsReadOnly = false;
                ProviderURLBox.Opacity = 1;
                AccountNameBox.IsReadOnly = false;
                AccountNameBox.Opacity = 1;
                RevealerAccountCount.IsReadOnly = false;
                RevealerAccountCount.Opacity = 1;



                LastpasswordCallTextObject.Visibility = Visibility.Collapsed;
                LastpasswordNoCallTextObject.Visibility = Visibility.Collapsed;

                PasswordOptionsDropDown.Visibility = Visibility.Visible;
            }

        }






        public static string ConvertBytesToString(byte[] byteArray)
        {
            return System.Text.Encoding.Unicode.GetString(byteArray);
        }

        public static string ByteArrayToHexString(byte[] byteArray)
        {
            StringBuilder hex = new StringBuilder(byteArray.Length * 2 + 2); // Additional 2 for "0x"
            hex.Append("0x");
            foreach (byte b in byteArray)
            {
                hex.AppendFormat("{0:X2}", b);
            }
            return hex.ToString();
        }

        private async Task PlayEntranceAnimation()
        {
            //await Task.Delay(200);

            DoubleAnimation translateAnimation = new DoubleAnimation
            {
                From = 200,
                To = 0,
                Duration = new Duration(TimeSpan.FromSeconds(1)),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            var opacityAnimation = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = new Duration(TimeSpan.FromSeconds(0.4)),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            var transform = new CompositeTransform();
            this.RenderTransform = transform;

            Storyboard.SetTarget(translateAnimation, transform);
            Storyboard.SetTargetProperty(translateAnimation, "TranslateY");

            Storyboard.SetTarget(opacityAnimation, this);
            Storyboard.SetTargetProperty(opacityAnimation, "Opacity");

            var storyboard = new Storyboard();
            storyboard.Children.Add(translateAnimation);
            storyboard.Children.Add(opacityAnimation);

            storyboard.Begin();
            PasswordManagementBoardLocation.Visibility = Visibility.Visible;

            MainWindow.isContentView0BeingClosed = false;
            MainWindow.isFrameAnimatingOrAboutToAnimating = false;
        }

        public async Task PlayExitAnimationAsync()
        {
            MainWindow.isFrameAnimatingOrAboutToAnimating = true;
            // Create a Random object
            Random random = new Random();

            // Generate a random duration between 0.5 and 1.5 seconds
            double randomDurationSeconds = random.NextDouble() * (1.5 - 0.5) + 0.5;

            DoubleAnimation translateAnimation = new DoubleAnimation
            {
                From = 0,
                To = 200,
                Duration = new Duration(TimeSpan.FromSeconds(randomDurationSeconds)),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseIn }
            };

            // Create opacity animation (fade out) for exit
            DoubleAnimation opacityAnimation = new DoubleAnimation
            {
                From = 1,
                To = 0,
                Duration = new Duration(TimeSpan.FromSeconds(0.7)),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseIn }
            };

            // Apply animations to the page
            var storyboard = new Storyboard();
            storyboard.Children.Add(translateAnimation);
            storyboard.Children.Add(opacityAnimation);

            var transform = new CompositeTransform();
            this.RenderTransform = transform;

            Storyboard.SetTarget(translateAnimation, transform);
            Storyboard.SetTargetProperty(translateAnimation, "TranslateY");
            Storyboard.SetTarget(opacityAnimation, this);
            Storyboard.SetTargetProperty(opacityAnimation, "Opacity");

            storyboard.Begin();

            MainWindow.isContentView0BeingClosed = true;

            // Wait for the exit animation to complete
            await Task.Delay(TimeSpan.FromSeconds(1.5)); // Adjust delay according to animation durations

            MainWindow.isFrameAnimatingOrAboutToAnimating = false;
        }





        private async void AlterRecordsButton_Click(object sender, RoutedEventArgs e)
        {
            AlterRecordsButton.Visibility = Visibility.Collapsed;
            LoadingButton.Visibility = Visibility.Visible;
            LoadingButton.Label = "Creating...";
            LoadingButton.IsEnabled = false;












            Client_EncryptAndCompressedService hotEncryptAndCompressedService0 = new Client_EncryptAndCompressedService(2, null, null);
            Client_EncryptAndCompressedService hotEncryptAndCompressedService1 = null;

            if (fileBytes != null)
                hotEncryptAndCompressedService1 = new Client_EncryptAndCompressedService(null, fileBytes, null);

            Main_CampPasswordManagerEnterprise_Request_FromClient tempMain_CPMRequest_FromClient = new Main_CampPasswordManagerEnterprise_Request_FromClient
            {
                Main_Configurations_FromClientx = new Main_CampPasswordManagerEnterprise_Configurations_FromClient
                {
                    Main_AccountAccessRecoverySet_FromClientx = new Main_CampMember_AccountAccessRecoverySet_FromClient()
                },
                Main_DataModel_FromClientx = new Main_CampPasswordManagerEnterprise_DataModel_FromClient
                {
                    Model_CreateNewRecordsx = new Model_CampPasswordManagerEnterprise_CreateNewRecords()
                },
                JobID = Guid.NewGuid()
            };

            if (fileBytes != null)
            {
                while (!hotEncryptAndCompressedService1.RSAReadiness)
                {
                    await Task.Delay(100);
                    if (hotEncryptAndCompressedService1.IsSemmUnableToRead)
                    {
                        await Task.Delay(30000);
                        AlterRecordsButton.Visibility = Visibility.Visible;
                        LoadingButton.Visibility = Visibility.Collapsed;

                        PersonalKeyMismatchedDialog dlg = new PersonalKeyMismatchedDialog();
                        await dlg.ShowPersonalKeyMisMatchedDialog(MainWindow.MainWindowLocation);
                        return;
                    }
                }
            }

            Model_CampPasswordManagerEnterprise_AlterRecords_Send_SecureString SecureContentForAlter = new Model_CampPasswordManagerEnterprise_AlterRecords_Send_SecureString
            {
                ProviderName = AppendSecureStringMachine.ToSecureString(ProviderNameBox.Text),
                ProviderURL = AppendSecureStringMachine.ToSecureString(ProviderURLBox.Text),
                AccountName = AppendSecureStringMachine.ToSecureString(AccountNameBox.Text),
                RevealingCounterForAccountName = AppendSecureStringMachine.ToSecureString(RevealerAccountCount.Text)
            };

            if (_TempolaryPasswordfromGeneratorAgency == null || _TempolaryPasswordfromGeneratorAgency.Length == 0)
                SecureContentForAlter.Password = AppendSecureStringMachine.ToSecureString(PasswordBox.Password);
            else
                SecureContentForAlter.Password = _TempolaryPasswordfromGeneratorAgency;

            SecureContentForAlter.FavoriteIndicator = AppendSecureStringMachine.ToSecureString(
                CPMListView.isUserHasNoRecords ? "1" : (Specific_Actual_Record.FavoriteIndicator ? "1" : "0"));

            SecureContentForAlter.SpecialKeyIndicator = AppendSecureStringMachine.ToSecureString(fileBytes != null ? "1" : "0");

            var model = tempMain_CPMRequest_FromClient.Main_DataModel_FromClientx.Model_CreateNewRecordsx;
            var encryptionTasks = new List<Task>();

            // These value will be encrypted with common key for use with CMPListview.
            if (SecureContentForAlter.ProviderName != null)
                encryptionTasks.Add(Task.Run(async () =>
                    model.ProviderName = await hotEncryptAndCompressedService0.OnlyEncrypt(
                        UnicodeReaderMachine.ConvertUnicodeStringToByteArray(
                            SecureStringConverterMachine.SecureStringToString(SecureContentForAlter.ProviderName)))));

            if (SecureContentForAlter.AccountName != null)
                encryptionTasks.Add(Task.Run(async () =>
                    model.AccountName = await hotEncryptAndCompressedService0.OnlyEncrypt(
                        UnicodeReaderMachine.ConvertUnicodeStringToByteArray(
                            SecureStringConverterMachine.SecureStringToString(SecureContentForAlter.AccountName)))));

            if (SecureContentForAlter.RevealingCounterForAccountName != null)
                encryptionTasks.Add(Task.Run(async () =>
                    model.RevealingCounterForAccountName = await hotEncryptAndCompressedService0.OnlyEncrypt(
                        UnicodeReaderMachine.ConvertUnicodeStringToByteArray(
                            SecureStringConverterMachine.SecureStringToString(SecureContentForAlter.RevealingCounterForAccountName)))));

            if (SecureContentForAlter.FavoriteIndicator != null)
                encryptionTasks.Add(Task.Run(async () =>
                    model.FavoriteIndicator = await hotEncryptAndCompressedService0.OnlyEncrypt(
                        UnicodeReaderMachine.ConvertUnicodeStringToByteArray(
                            SecureStringConverterMachine.SecureStringToString(SecureContentForAlter.FavoriteIndicator)))));

            if (SecureContentForAlter.SpecialKeyIndicator != null)
                encryptionTasks.Add(Task.Run(async () =>
                    model.SpecialKeyIndicator = await hotEncryptAndCompressedService0.OnlyEncrypt(
                        UnicodeReaderMachine.ConvertUnicodeStringToByteArray(
                            SecureStringConverterMachine.SecureStringToString(SecureContentForAlter.SpecialKeyIndicator)))));



            // Only these block will use Special key if provided.
            if (fileBytes != null)
            {
                if (SecureContentForAlter.ProviderURL != null)
                    encryptionTasks.Add(Task.Run(async () =>
                        model.ProviderURL = await hotEncryptAndCompressedService1.OnlyEncrypt(
                            UnicodeReaderMachine.ConvertUnicodeStringToByteArray(
                                SecureStringConverterMachine.SecureStringToString(SecureContentForAlter.ProviderURL)))));

                if (SecureContentForAlter.Password != null)
                    encryptionTasks.Add(Task.Run(async () =>
                        model.Password = await hotEncryptAndCompressedService1.OnlyEncrypt(
                            UnicodeReaderMachine.ConvertUnicodeStringToByteArray(
                                SecureStringConverterMachine.SecureStringToString(SecureContentForAlter.Password)))));

                model.PersonalKeyThatWishToUse = fileBytes;
            }
            else
            {
                if (SecureContentForAlter.ProviderURL != null)
                    encryptionTasks.Add(Task.Run(async () =>
                        model.ProviderURL = await hotEncryptAndCompressedService0.OnlyEncrypt(
                            UnicodeReaderMachine.ConvertUnicodeStringToByteArray(
                                SecureStringConverterMachine.SecureStringToString(SecureContentForAlter.ProviderURL)))));

                if (SecureContentForAlter.Password != null)
                    encryptionTasks.Add(Task.Run(async () =>
                        model.Password = await hotEncryptAndCompressedService0.OnlyEncrypt(
                            UnicodeReaderMachine.ConvertUnicodeStringToByteArray(
                                SecureStringConverterMachine.SecureStringToString(SecureContentForAlter.Password)))));
            }

            // Wait for all encryptions
            await Task.WhenAll(encryptionTasks);











            if (App.actualConfiguration_CampMember.AccountStatus == 911)
            {
                AccountPINLockedDialog tempAccountPINLockedDialog = new AccountPINLockedDialog();
                await tempAccountPINLockedDialog.ShowPINLockedDialog(this);
                return;
            }

            bool isLoopWillNeedExitNow = false;

            while (!isLoopWillNeedExitNow)
            {
                if (App.actualConfiguration_CampMember.LoginKeyRequirement)
                {
                    tempMain_CPMRequest_FromClient.Main_Configurations_FromClientx.Main_AccountAccessRecoverySet_FromClientx.Configuration_AccountRecovery_KeyFromClient_Encryptedx = new Configuration_CampPasswordManagerEnterprise_AccountRecovery_KeyFromClient_Encrypted
                    {
                        RecievedKeyAccessObject = App.KeyAccess
                    };
                }

                if (App.actualConfiguration_CampMember.CreateNewRecordsPINRequirement)
                {
                    PINGatewayDialog tempPINGatewayDialog = new PINGatewayDialog();
                    SecureString tempPINForVerification = await tempPINGatewayDialog.ShowPinConfirmationDialog(this);

                    if (tempPINForVerification == null)
                    {
                        AlterRecordsButton.Visibility = Visibility.Visible;
                        LoadingButton.Visibility = Visibility.Collapsed;
                        GC.Collect();
                        GC.WaitForPendingFinalizers();
                        break;
                    }
                    else
                    {
                        Client_EncryptAndCompressedService hotEncryptAndCompressedService2 = new Client_EncryptAndCompressedService(1, null, null);

                        while (!hotEncryptAndCompressedService2.RSAReadiness)
                        {
                            await Task.Delay(50);
                        }

                        tempMain_CPMRequest_FromClient.Main_Configurations_FromClientx.Main_AccountAccessRecoverySet_FromClientx.Configuration_AccountRecovery_PINFromClient_Encryptedx = new Configuration_CampPasswordManagerEnterprise_AccountRecovery_PINFromClient_Encrypted
                        {
                            RecievedPin = await hotEncryptAndCompressedService2.OnlyEncrypt(
                                SecureStringConverterMachine.IsSecureStringNullOrEmpty(tempPINForVerification)
                                ? UnicodeReaderMachine.ConvertUnicodeStringToByteArray("      ")
                                : await SecureStringConverterMachine.ConvertSecureStringToBytesAsync(tempPINForVerification))
                        };
                    }
                }

                // Serialize request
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
                    catch
                    {
                        Model_CampMember_RedHat_TokenResponse authResult = await App.Global_RedHat_Keycloak_PublicClient_agency.SilentLoginAsync(null);

                        await Client_SignalIRMachine.DisconnectSignalR();
                        await Client_SignalIRMachine.InitSignalR(authResult.access_token);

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

                            AccountPINLockedDialog tempAccountPINLockedDialog = new AccountPINLockedDialog();
                            await tempAccountPINLockedDialog.ShowPINLockedDialog(this);

                            GC.Collect();
                            GC.WaitForPendingFinalizers();
                            break;
                        }

                        if (ByteArrayAndConversionMachine.ConvertByteArrayToBool(deserializedData.Configuration_CampMember_ServiceResultx.ServiceSuccessResult))
                        {
                            CPMListView.isUserHasNoRecords = false;



                            CPMListView.isChangesWereMadeOnAliveAllRecords = true;

                            if (Specific_Actual_Record.FavoriteIndicator)
                            {
                                CPMListView.isChangesWereMadeOnAliveFavoriteRecords = true;
                            }


                            _TempolaryPasswordfromGeneratorAgency = null;

                            Configuration_CampPasswordManagerEnterprise_FetchingFeedMode tempConfiguration_FetchingFeedMode = new Configuration_CampPasswordManagerEnterprise_FetchingFeedMode
                            {
                                fetchingMode = 0,
                                callerFrame = mainWindow0,
                            };

                            mainWindow0.MakeContentViewFrame0PlayExistAnimation();

                            TitleBar1.TitleBar1Location.Refresh_Click_PressedVisualManipulatin();

                            mainWindow0.PublicListView(tempConfiguration_FetchingFeedMode);

                            Debug.WriteLine("Successful");

                            GC.Collect();
                            GC.WaitForPendingFinalizers();
                            break;
                        }
                        else
                        {
                            if (deserializedData.Configuration_CampMember_ServiceResultx.RecordsReachedLimit == 1)
                            {
                                FreeTrialEndedDialog tempFreeTrialEndedDialog = new FreeTrialEndedDialog();
                                await tempFreeTrialEndedDialog.ShowFreeTrialEndedDialog(this);

                                isLoopWillNeedExitNow = true;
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

                                if (App.actualConfiguration_CampMember.CreateNewRecordsPINRequirement)
                                {
                                    PINMismatchedDialog tempPINMismatchedDialog = new PINMismatchedDialog();
                                    bool needTryAgain = await tempPINMismatchedDialog.ShowPinMisMatchedDialog(this);
                                    if (needTryAgain)
                                    {
                                        isLoopWillNeedExitNow = false;
                                    }
                                    else
                                    {
                                        AlterRecordsButton.Visibility = Visibility.Visible;
                                        LoadingButton.Visibility = Visibility.Collapsed;

                                        GC.Collect();
                                        GC.WaitForPendingFinalizers();
                                        break;
                                    }
                                }
                                else
                                {
                                    Debug.WriteLine("Need some instruction here later on");
                                    GC.Collect();
                                    GC.WaitForPendingFinalizers();
                                    break;
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("SignalR invoke failed: " + ex.Message);

                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    break;
                }
            }
        }






        public async Task<bool> GetSpecificRecord(bool isRequestForExtension, byte[]? extensionRequestUniqueIdentifier)
        {
            if (isRequestForExtension)
            {
                MainWindow.isFrameAnimatingOrAboutToAnimating = false;
            }

            if (tempModel_ReadSpecificRecords?.PersonalKeyTaken != null)
            {
                HyperLinkKeysLocation.Visibility = Visibility.Visible;
            }

            UploadPersonalKey.Visibility = Visibility.Collapsed;




            Client_EncryptAndCompressedService hotEncryptAndCompressedService = new Client_EncryptAndCompressedService(2, null, null);

            using RSA rsa = RSA.Create(4096); // or 4096 for stronger

            // Export public/private keys
            string publicKey = Convert.ToBase64String(rsa.ExportRSAPublicKey());
            string privateKey = Convert.ToBase64String(rsa.ExportRSAPrivateKey());

            Main_CampPasswordManagerEnterprise_Request_FromClient tempMain_CPMRequest_FromClient;

            if (isRequestForExtension)
            {
                tempMain_CPMRequest_FromClient = new Main_CampPasswordManagerEnterprise_Request_FromClient
                {
                    Main_Configurations_FromClientx = new Main_CampPasswordManagerEnterprise_Configurations_FromClient
                    {
                        Main_AccountAccessRecoverySet_FromClientx = new Main_CampMember_AccountAccessRecoverySet_FromClient()
                    },
                    Main_DataModel_FromClientx = new Main_CampPasswordManagerEnterprise_DataModel_FromClient
                    {
                        Model_ReadSpecificRecordsx = new Model_CampPasswordManagerEnterprise_ReadSpecificRecords
                        {
                            EncryptedUniqueIdentifier = extensionRequestUniqueIdentifier
                        }
                    },

                    JobID = Guid.NewGuid(),

                    PublicKey = Convert.FromBase64String(publicKey)
                };
            }
            else
            {
                tempMain_CPMRequest_FromClient = new Main_CampPasswordManagerEnterprise_Request_FromClient
                {
                    Main_Configurations_FromClientx = new Main_CampPasswordManagerEnterprise_Configurations_FromClient
                    {
                        Main_AccountAccessRecoverySet_FromClientx = new Main_CampMember_AccountAccessRecoverySet_FromClient()
                    },
                    Main_DataModel_FromClientx = new Main_CampPasswordManagerEnterprise_DataModel_FromClient
                    {
                        Model_ReadSpecificRecordsx = tempModel_ReadSpecificRecords
                    },

                    JobID = Guid.NewGuid(),

                    PublicKey = Convert.FromBase64String(publicKey)
                };
            }

            if (App.actualConfiguration_CampMember.AccountStatus == 911)
            {
                AccountPINLockedDialog tempAccountPINLockedDialog = new AccountPINLockedDialog();
                await tempAccountPINLockedDialog.ShowPINLockedDialog(this);
                return false;
            }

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

                if (App.actualConfiguration_CampMember.ReadRecordsPINRequirement)
                {
                    PINGatewayDialog tempPINGatewayDialog = new PINGatewayDialog();
                    SecureString tempPINForVerification = await tempPINGatewayDialog.ShowPinConfirmationDialog(MainWindow.MainWindowLocation);

                    if (tempPINForVerification == null)
                    {
                        isLoopWillNeedExistNow = true;
                        break;
                    }

                    Client_EncryptAndCompressedService hotEncryptAndCompressedService88 = new Client_EncryptAndCompressedService(1, null, null);
                    while (!hotEncryptAndCompressedService88.RSAReadiness)
                    {
                        await Task.Delay(50);
                    }

                    tempMain_CPMRequest_FromClient.Main_Configurations_FromClientx.Main_AccountAccessRecoverySet_FromClientx.Configuration_AccountRecovery_PINFromClient_Encryptedx = new Configuration_CampPasswordManagerEnterprise_AccountRecovery_PINFromClient_Encrypted
                    {
                        RecievedPin = await hotEncryptAndCompressedService88.OnlyEncrypt(
                            SecureStringConverterMachine.IsSecureStringNullOrEmpty(tempPINForVerification)
                                ? UnicodeReaderMachine.ConvertUnicodeStringToByteArray("      ")
                                : await SecureStringConverterMachine.ConvertSecureStringToBytesAsync(tempPINForVerification))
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
                    // Send request via SignalR (retry on HubException)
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

                    // Wait for the response matching JobID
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
                        Debug.WriteLine(deserializedData.Configuration_CampMember_ServiceResultx.HotAccountStatus);

                        if (UnicodeReaderMachine.ByteArrayToUnicodeAsync(deserializedData.Configuration_CampMember_ServiceResultx.HotAccountStatus) == "911")
                        {
                            App.actualConfiguration_CampMember.AccountStatus = 911;

                            AccountPINLockedDialog tempAccountPINLockedDialog = new AccountPINLockedDialog();
                            await tempAccountPINLockedDialog.ShowPINLockedDialog(this);

                            isLoopWillNeedExistNow = true;
                            return false;
                        }
                        else
                        {
                            if (ByteArrayAndConversionMachine.ConvertByteArrayToBool(deserializedData.Configuration_CampMember_ServiceResultx.ServiceSuccessResult))
                            {
                                Model_CampPasswordManagerEnterprise_SpecificRecord_ByteArray tempModel_SpecificRecord_ByteArray = await Client_FeedsmanipulationService.CPME_DecryptSpecificRecords(deserializedData.Main_DataModel_FromServerx.Model_SpecificRecord_ByteArrayx, Convert.FromBase64String(privateKey));

                                if (isRequestForExtension)
                                {
                                    ExtensionOTPDialog.Username = AppendSecureStringMachine.ToSecureString(
                                        ByteArrayAndConversionMachine.ByteArrayToBase64String(deserializedData.Main_DataModel_FromServerx.Model_SpecificRecord_ByteArrayx.AccountName));
                                    isLoopWillNeedExistNow = true;
                                    return true;
                                }
                                else
                                {
                                    Specific_Actual_Record.UniqueIdentifier = tempModel_SpecificRecord_ByteArray.UniqueIdentifier;
                                    Specific_Actual_Record.ProviderName = UnicodeReaderMachine.ByteArrayToUnicodeAsync(tempModel_SpecificRecord_ByteArray.ProviderName);

                                    if (Specific_Actual_Record.ProviderName != null)
                                        PasswordBoardLogoLocation.Source = new BitmapImage(new Uri(LogoProviderMachine.GetLogoUrl(Specific_Actual_Record.ProviderName)));
                                    else
                                        PasswordBoardLogoLocation.Source = new BitmapImage(new Uri("ms-appx:///Assets/3rdPartyLogos/Key.png"));

                                    Specific_Actual_Record.ProviderURL = UnicodeReaderMachine.ByteArrayToUnicodeAsync(tempModel_SpecificRecord_ByteArray.ProviderURL);
                                    Specific_Actual_Record.AccountName = UnicodeReaderMachine.ByteArrayToUnicodeAsync(tempModel_SpecificRecord_ByteArray.AccountName);

                                    string revealingCounterString = UnicodeReaderMachine.ByteArrayToUnicodeAsync(tempModel_SpecificRecord_ByteArray.RevealingCounterForAccountName);
                                    if (string.IsNullOrEmpty(revealingCounterString))
                                    {
                                        Specific_Actual_Record.RevealingCounterForAccountName = null;
                                        Default8digit.Visibility = Visibility.Visible;
                                    }
                                    else
                                    {
                                        Specific_Actual_Record.RevealingCounterForAccountName = int.Parse(revealingCounterString);
                                    }

                                    Specific_Actual_Record.SpecialKeyIndicator = UnicodeReaderMachine.ByteArrayToUnicodeAsync(tempModel_SpecificRecord_ByteArray.SpecialKeyIndicator) == "1";
                                    Specific_Actual_Record.FavoriteIndicator = UnicodeReaderMachine.ByteArrayToUnicodeAsync(tempModel_SpecificRecord_ByteArray.FavoriteIndicator) == "1";

                                    Specific_Actual_Record.CreatedDate = TimeZoneInfo.ConvertTimeFromUtc(
                                        DateTimeConversionMachine.BytesToDateTime(tempModel_SpecificRecord_ByteArray.CreatedDate),
                                        TimeZoneInfo.Local);

                                    if (string.IsNullOrEmpty(UnicodeReaderMachine.ByteArrayToUnicodeAsync(tempModel_SpecificRecord_ByteArray.UpdatedDate)))
                                    {
                                        Specific_Actual_Record.UpdatedDate = null;
                                        RecordNeverChangesTextBlock.Visibility = Visibility.Visible;
                                    }
                                    else
                                    {
                                        Specific_Actual_Record.UpdatedDate = TimeZoneInfo.ConvertTimeFromUtc(
                                            DateTimeConversionMachine.BytesToDateTime(tempModel_SpecificRecord_ByteArray.UpdatedDate),
                                            TimeZoneInfo.Local);
                                    }

                                    if (string.IsNullOrEmpty(UnicodeReaderMachine.ByteArrayToUnicodeAsync(tempModel_SpecificRecord_ByteArray.LastPasswordCall)))
                                    {
                                        Specific_Actual_Record.LastPasswordCall = null;
                                        LastpasswordCallTextObject.Visibility = Visibility.Collapsed;
                                        LastpasswordNoCallTextObject.Visibility = Visibility.Visible;
                                    }
                                    else
                                    {
                                        Specific_Actual_Record.LastPasswordCall = TimeZoneInfo.ConvertTimeFromUtc(
                                            DateTimeConversionMachine.BytesToDateTime(tempModel_SpecificRecord_ByteArray.LastPasswordCall),
                                            TimeZoneInfo.Local);
                                        LastpasswordNoCallTextObject.Visibility = Visibility.Collapsed;
                                        LastpasswordCallTextObject.Visibility = Visibility.Visible;
                                    }

                                    Debug.WriteLine(Specific_Actual_Record.RevealingCounterForAccountName);
                                    Debug.WriteLine(Specific_Actual_Record.CreatedDate);
                                    Debug.WriteLine(Specific_Actual_Record.UpdatedDate);
                                    Debug.WriteLine(Specific_Actual_Record.LastPasswordCall);

                                    Debug.WriteLine("Successful");

                                    CPMListView.CPMListViewLocation.UnFreezeListview();

                                    isLoopWillNeedExistNow = true;
                                    return true;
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
                                else if (deserializedData.Configuration_CampMember_ServiceResultx.NotAKeyAccess != null)
                                {
                                    PersonalKeyMismatchedDialog tempPersonalKeyMismatchedDialog = new PersonalKeyMismatchedDialog();
                                    await tempPersonalKeyMismatchedDialog.ShowPersonalKeyMisMatchedDialog(MainWindow.MainWindowLocation);
                                }
                                else if (deserializedData.Configuration_CampMember_ServiceResultx.KeyAccessIsMismatched != null)
                                {
                                    PersonalKeyMismatchedDialog tempPersonalKeyMismatchedDialog = new PersonalKeyMismatchedDialog();
                                    await tempPersonalKeyMismatchedDialog.ShowPersonalKeyMisMatchedDialog(MainWindow.MainWindowLocation);
                                }
                                else if (App.actualConfiguration_CampMember.ReadRecordsPINRequirement)
                                {
                                    PINMismatchedDialog tempPINMismatchedDialog = new PINMismatchedDialog();
                                    bool needTryAgain = await tempPINMismatchedDialog.ShowPinMisMatchedDialog(this);
                                    isLoopWillNeedExistNow = !needTryAgain;
                                }
                                else
                                {
                                    isLoopWillNeedExistNow = true;
                                    Debug.WriteLine("Need some instruction here later on");
                                }

                                CPMListView.CPMListViewLocation.UnFreezeListview();

                                isLoopWillNeedExistNow = true;
                                return false;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    CPMListView.CPMListViewLocation.UnFreezeListview();

                    Debug.WriteLine("An error occurred: " + ex.Message);
                    isLoopWillNeedExistNow = true;
                    return false;
                }

            }

            return false;
        }


        private void RevealerAccountCount_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                // Try parsing the entered text as an integer
                if (int.TryParse(textBox.Text, out int count))
                {
                    // Limit the value to a maximum of 20
                    if (count > 20)
                    {
                        // Set the text to 20
                        textBox.Text = "20";
                    }
                }
                else
                {
                    // Handle invalid input if necessary
                    // For example, reset to a default value or show an error message
                    textBox.Text = ""; // Reset to empty or handle as appropriate
                }
            }
        }

        private async void GetSpecificPasswordClicked(object sender, RoutedEventArgs e)
        {
            await GetSpecificPassword(false, null);
        }

        public async Task GetSpecificPassword(bool isRequestForExtension, byte[]? extensionRequestUniqueIdentifier)
        {
            if (isRequestForExtension)
                MainWindow.isFrameAnimatingOrAboutToAnimating = false;

            Client_EncryptAndCompressedService hotEncryptAndCompressedService = new Client_EncryptAndCompressedService(2, null, null);

            using RSA rsa = RSA.Create(4096); // or 4096 for stronger

            // Export public/private keys
            string publicKey = Convert.ToBase64String(rsa.ExportRSAPublicKey());
            string privateKey = Convert.ToBase64String(rsa.ExportRSAPrivateKey());

            Main_CampPasswordManagerEnterprise_Request_FromClient tempMain_CPMRequest_FromClient = new Main_CampPasswordManagerEnterprise_Request_FromClient
            {
                Main_Configurations_FromClientx = new Main_CampPasswordManagerEnterprise_Configurations_FromClient
                {
                    Main_AccountAccessRecoverySet_FromClientx = new Main_CampMember_AccountAccessRecoverySet_FromClient()
                },
                Main_DataModel_FromClientx = new Main_CampPasswordManagerEnterprise_DataModel_FromClient
                {
                    Model_CopyPasswordx = new Model_CampPasswordManagerEnterprise_CopyPassword
                    {
                        UniqueIdentifier = isRequestForExtension ? extensionRequestUniqueIdentifier : tempModel_ReadSpecificRecords.EncryptedUniqueIdentifier,

                        PersonalKeyTaken = isRequestForExtension ? null : tempModel_ReadSpecificRecords.PersonalKeyTaken,

                        isCallOnlyForCaching = false
                    }
                },

                JobID = Guid.NewGuid(),

                PublicKey = Convert.FromBase64String(publicKey)
            };

            if (App.actualConfiguration_CampMember.AccountStatus == 911)
            {
                var dialog = new AccountPINLockedDialog();
                await dialog.ShowPINLockedDialog(this);
                return;
            }

            bool isLoopWillNeedExistNow = false;

            while (!isLoopWillNeedExistNow)
            {
                if (App.actualConfiguration_CampMember.LoginKeyRequirement)
                {
                    tempMain_CPMRequest_FromClient.Main_Configurations_FromClientx.Main_AccountAccessRecoverySet_FromClientx.Configuration_AccountRecovery_KeyFromClient_Encryptedx =
                        new Configuration_CampPasswordManagerEnterprise_AccountRecovery_KeyFromClient_Encrypted { RecievedKeyAccessObject = App.KeyAccess };
                }

                if (App.actualConfiguration_CampMember.CopyPasswordRecordsPINRequirement)
                {
                    var pinDialog = new PINGatewayDialog();
                    SecureString tempPIN = await pinDialog.ShowPinConfirmationDialog(this);
                    if (tempPIN == null)
                    {
                        GC.Collect();
                        GC.WaitForPendingFinalizers();
                        break;
                    }

                    var encryptPIN = new Client_EncryptAndCompressedService(1, null, null);
                    while (!encryptPIN.RSAReadiness) await Task.Delay(50);

                    tempMain_CPMRequest_FromClient.Main_Configurations_FromClientx.Main_AccountAccessRecoverySet_FromClientx.Configuration_AccountRecovery_PINFromClient_Encryptedx =
                        new Configuration_CampPasswordManagerEnterprise_AccountRecovery_PINFromClient_Encrypted
                        {
                            RecievedPin = await encryptPIN.OnlyEncrypt(
                                SecureStringConverterMachine.IsSecureStringNullOrEmpty(tempPIN)
                                    ? UnicodeReaderMachine.ConvertUnicodeStringToByteArray("      ")
                                    : await SecureStringConverterMachine.ConvertSecureStringToBytesAsync(tempPIN))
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
                    // Send request via SignalR (retry on HubException)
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

                    // Wait for the response matching JobID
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
                        var status = UnicodeReaderMachine.ByteArrayToUnicodeAsync(deserializedData.Configuration_CampMember_ServiceResultx.HotAccountStatus);
                        if (status == "911")
                        {
                            App.actualConfiguration_CampMember.AccountStatus = 911;

                            var dialog = new AccountPINLockedDialog();
                            await dialog.ShowPINLockedDialog(this);
                            break;
                        }


                        Model_CampPasswordManagerEnterprise_JustPassword_ByteArray tempModel_JustPassword_ByteArray = await Client_FeedsmanipulationService.CPME_DecryptSpecificPassword(deserializedData.Main_DataModel_FromServerx.Model_JustPassword_ByteArrayx, Convert.FromBase64String(privateKey));

                        if (isRequestForExtension)
                        {
                            ExtensionOTPDialog.Password = AppendSecureStringMachine.ToSecureString(ByteArrayAndConversionMachine.ByteArrayToBase64String(tempModel_JustPassword_ByteArray.Password));

                            isLoopWillNeedExistNow = true;
                        }
                        else
                        {
                            if (ByteArrayAndConversionMachine.ConvertByteArrayToBool(deserializedData.Configuration_CampMember_ServiceResultx.ServiceSuccessResult))
                            {
                                var dataPackage = new DataPackage();
                                dataPackage.SetText(UnicodeReaderMachine.ByteArrayToUnicodeAsync(tempModel_JustPassword_ByteArray.Password));

                                Clipboard.SetContent(dataPackage);

                                isLoopWillNeedExistNow = true;

                                Debug.WriteLine("Successful");
                                break;
                            }
                            else
                            {
                                if (ByteArrayAndConversionMachine.ConvertByteArrayToBool(deserializedData.Configuration_CampMember_ServiceResultx.KeyAccessIsExpired))
                                {
                                    var restartDialog = new KeyIsExpiredAndRequiredRestart();
                                    await restartDialog.ShowSessionExpiredDialog(this);
                                    break;
                                }

                                if (App.actualConfiguration_CampMember.ReadRecordsPINRequirement)
                                {
                                    var pinMismatchDialog = new PINMismatchedDialog();
                                    bool tryAgain = await pinMismatchDialog.ShowPinMisMatchedDialog(this);
                                    if (!tryAgain)
                                    {
                                        break;
                                    }
                                }
                                else
                                {
                                    Debug.WriteLine("Need some instruction here later on");
                                    break;
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Error: " + ex.Message);
                    break;
                }

            }



            GC.Collect();
            GC.WaitForPendingFinalizers();
        }


        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            SetDisplayInformation("Edit Password Mode");

        }


        private async void PostUpdateButton_Click(object sender, RoutedEventArgs e)
        {
            SetDisplayInformation("Display Password Mode");

            EditButton.Visibility = Visibility.Collapsed;
            LoadingButton.Visibility = Visibility.Visible;
            LoadingButton.Label = "Updating...";
            LoadingButton.IsEnabled = false;








            Client_EncryptAndCompressedService hotEncryptAndCompressedService0 = new Client_EncryptAndCompressedService(2, null, null);
            Client_EncryptAndCompressedService hotEncryptAndCompressedService1 = null;

            if (tempModel_ReadSpecificRecords.PersonalKeyTaken != null)
                hotEncryptAndCompressedService1 = new Client_EncryptAndCompressedService(null, tempModel_ReadSpecificRecords.PersonalKeyTaken, null);

            Main_CampPasswordManagerEnterprise_Request_FromClient tempMain_CPMRequest_FromClient = new Main_CampPasswordManagerEnterprise_Request_FromClient
            {
                Main_Configurations_FromClientx = new Main_CampPasswordManagerEnterprise_Configurations_FromClient
                {
                    Main_AccountAccessRecoverySet_FromClientx = new Main_CampMember_AccountAccessRecoverySet_FromClient()
                },
                Main_DataModel_FromClientx = new Main_CampPasswordManagerEnterprise_DataModel_FromClient
                {
                    Model_UpdateRecordsx = new Model_CampPasswordManagerEnterprise_UpdateRecords
                    {
                        PersonalKeyThatBeingUsed = tempModel_ReadSpecificRecords.PersonalKeyTaken
                    }
                },
                JobID = Guid.NewGuid()
            };

            Model_CampPasswordManagerEnterprise_UpdateRecord_SecureString SecureContentForAlter = new Model_CampPasswordManagerEnterprise_UpdateRecord_SecureString
            {
                ProviderName = AppendSecureStringMachine.ToSecureString(ProviderNameBox.Text),
                ProviderURL = AppendSecureStringMachine.ToSecureString(ProviderURLBox.Text),
                AccountName = AppendSecureStringMachine.ToSecureString(AccountNameBox.Text),
                RevealingCounterForAccountName = AppendSecureStringMachine.ToSecureString(RevealerAccountCount.Text),
                SpecialKeyIndicator = AppendSecureStringMachine.ToSecureString(""),
                FavoriteIndicator = FavoriteButtonwithinRecordsActual.IsChecked == true
                    ? AppendSecureStringMachine.ToSecureString("1")
                    : AppendSecureStringMachine.ToSecureString("0"),
                Password = (_TempolaryPasswordfromGeneratorAgency == null || _TempolaryPasswordfromGeneratorAgency.Length == 0)
                    ? AppendSecureStringMachine.ToSecureString(PasswordBox.Password)
                    : _TempolaryPasswordfromGeneratorAgency
            };

            var model = tempMain_CPMRequest_FromClient.Main_DataModel_FromClientx.Model_UpdateRecordsx;
            model.UniqueIdentifier = Specific_Actual_Record.UniqueIdentifier;

            var encryptionTasks = new List<Task>();

            // Encrypt with service0
            if (SecureContentForAlter.ProviderName != null)
                encryptionTasks.Add(Task.Run(async () =>
                    model.ProviderName = await hotEncryptAndCompressedService0.OnlyEncrypt(
                        UnicodeReaderMachine.ConvertUnicodeStringToByteArray(
                            SecureStringConverterMachine.SecureStringToString(SecureContentForAlter.ProviderName)))));

            if (SecureContentForAlter.AccountName != null)
                encryptionTasks.Add(Task.Run(async () =>
                    model.AccountName = await hotEncryptAndCompressedService0.OnlyEncrypt(
                        UnicodeReaderMachine.ConvertUnicodeStringToByteArray(
                            SecureStringConverterMachine.SecureStringToString(SecureContentForAlter.AccountName)))));

            if (SecureContentForAlter.RevealingCounterForAccountName != null)
                encryptionTasks.Add(Task.Run(async () =>
                    model.RevealingCounterForAccountName = await hotEncryptAndCompressedService0.OnlyEncrypt(
                        UnicodeReaderMachine.ConvertUnicodeStringToByteArray(
                            SecureStringConverterMachine.SecureStringToString(SecureContentForAlter.RevealingCounterForAccountName)))));

            if (SecureContentForAlter.SpecialKeyIndicator != null)
                encryptionTasks.Add(Task.Run(async () =>
                    model.SpecialKeyIndicator = await hotEncryptAndCompressedService0.OnlyEncrypt(
                        UnicodeReaderMachine.ConvertUnicodeStringToByteArray(
                            SecureStringConverterMachine.SecureStringToString(SecureContentForAlter.SpecialKeyIndicator)))));

            if (SecureContentForAlter.FavoriteIndicator != null)
                encryptionTasks.Add(Task.Run(async () =>
                    model.FavoriteIndicator = await hotEncryptAndCompressedService0.OnlyEncrypt(
                        UnicodeReaderMachine.ConvertUnicodeStringToByteArray(
                            SecureStringConverterMachine.SecureStringToString(SecureContentForAlter.FavoriteIndicator)))));

            // ProviderURL and Password — with service1 or service0
            if (tempModel_ReadSpecificRecords.PersonalKeyTaken != null)
            {
                while (!hotEncryptAndCompressedService1.RSAReadiness)
                    await Task.Delay(100);

                if (SecureContentForAlter.ProviderURL != null)
                    encryptionTasks.Add(Task.Run(async () =>
                        model.ProviderURL = await hotEncryptAndCompressedService1.OnlyEncrypt(
                            UnicodeReaderMachine.ConvertUnicodeStringToByteArray(
                                SecureStringConverterMachine.SecureStringToString(SecureContentForAlter.ProviderURL)))));

                if (SecureContentForAlter.Password != null)
                    encryptionTasks.Add(Task.Run(async () =>
                        model.Password = await hotEncryptAndCompressedService1.OnlyEncrypt(
                            UnicodeReaderMachine.ConvertUnicodeStringToByteArray(
                                SecureStringConverterMachine.SecureStringToString(SecureContentForAlter.Password)))));
            }
            else
            {
                if (SecureContentForAlter.ProviderURL != null)
                    encryptionTasks.Add(Task.Run(async () =>
                        model.ProviderURL = await hotEncryptAndCompressedService0.OnlyEncrypt(
                            UnicodeReaderMachine.ConvertUnicodeStringToByteArray(
                                SecureStringConverterMachine.SecureStringToString(SecureContentForAlter.ProviderURL)))));

                if (SecureContentForAlter.Password != null)
                    encryptionTasks.Add(Task.Run(async () =>
                        model.Password = await hotEncryptAndCompressedService0.OnlyEncrypt(
                            UnicodeReaderMachine.ConvertUnicodeStringToByteArray(
                                SecureStringConverterMachine.SecureStringToString(SecureContentForAlter.Password)))));
            }

            // Wait for all to complete
            await Task.WhenAll(encryptionTasks);









            if (App.actualConfiguration_CampMember.AccountStatus == 911)
            {
                AccountPINLockedDialog tempAccountPINLockedDialog = new AccountPINLockedDialog();
                await tempAccountPINLockedDialog.ShowPINLockedDialog(this);
                return;
            }

            bool isLoopWillNeedExistNow = false;

            while (!isLoopWillNeedExistNow)
            {
                if (App.actualConfiguration_CampMember.LoginKeyRequirement)
                {
                    tempMain_CPMRequest_FromClient.Main_Configurations_FromClientx.Main_AccountAccessRecoverySet_FromClientx.Configuration_AccountRecovery_KeyFromClient_Encryptedx =
                        new Configuration_CampPasswordManagerEnterprise_AccountRecovery_KeyFromClient_Encrypted { RecievedKeyAccessObject = App.KeyAccess };
                }

                if (App.actualConfiguration_CampMember.UpdateRecordsPINRequirement)
                {
                    PINGatewayDialog tempPINGatewayDialog = new PINGatewayDialog();
                    SecureString tempPINForVerification = await tempPINGatewayDialog.ShowPinConfirmationDialog(this);

                    if (tempPINForVerification == null)
                    {
                        GC.Collect();
                        GC.WaitForPendingFinalizers();
                        break;
                    }

                    Client_EncryptAndCompressedService hotEncryptAndCompressedService100 = new Client_EncryptAndCompressedService(1, null, null);
                    while (!hotEncryptAndCompressedService100.RSAReadiness)
                    {
                        await Task.Delay(50);
                    }

                    tempMain_CPMRequest_FromClient.Main_Configurations_FromClientx.Main_AccountAccessRecoverySet_FromClientx.Configuration_AccountRecovery_PINFromClient_Encryptedx = new Configuration_CampPasswordManagerEnterprise_AccountRecovery_PINFromClient_Encrypted
                    {
                        RecievedPin = await hotEncryptAndCompressedService100.OnlyEncrypt(
                            SecureStringConverterMachine.IsSecureStringNullOrEmpty(tempPINForVerification)
                            ? UnicodeReaderMachine.ConvertUnicodeStringToByteArray("      ")
                            : await SecureStringConverterMachine.ConvertSecureStringToBytesAsync(tempPINForVerification))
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

                    // Wait for the response matching JobID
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

                            isLoopWillNeedExistNow = true;
                            break;
                        }

                        if (ByteArrayAndConversionMachine.ConvertByteArrayToBool(deserializedData.Configuration_CampMember_ServiceResultx.ServiceSuccessResult))
                        {
                            CPMListView.isChangesWereMadeOnAliveAllRecords = true;

                            if (Specific_Actual_Record.FavoriteIndicator)
                            {
                                CPMListView.isChangesWereMadeOnAliveFavoriteRecords = true;
                            }

                            LoadingButton.Visibility = Visibility.Collapsed;
                            EditButton.Visibility = Visibility.Visible;
                            FavoriteButtonwithinRecordsActual.IsEnabled = false;

                            GC.Collect();
                            GC.WaitForPendingFinalizers();

                            isLoopWillNeedExistNow = true;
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

                            if (App.actualConfiguration_CampMember.CreateNewRecordsPINRequirement)
                            {
                                PINMismatchedDialog tempPINMismatchedDialog = new PINMismatchedDialog();
                                bool needTryAgain = await tempPINMismatchedDialog.ShowPinMisMatchedDialog(this);
                                if (!needTryAgain)
                                {
                                    LoadingButton.Visibility = Visibility.Collapsed;
                                    EditButton.Visibility = Visibility.Visible;

                                    GC.Collect();
                                    GC.WaitForPendingFinalizers();
                                    break;
                                }
                            }
                            else
                            {
                                LoadingButton.Visibility = Visibility.Collapsed;
                                EditButton.Visibility = Visibility.Visible;

                                Debug.WriteLine("Need some instruction here later on");
                                GC.Collect();
                                GC.WaitForPendingFinalizers();
                                break;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    LoadingButton.Visibility = Visibility.Collapsed;
                    EditButton.Visibility = Visibility.Visible;

                    Debug.WriteLine("An error occurred: " + ex.Message);
                    isLoopWillNeedExistNow = true;
                }
            }


        }





        public async void ClickedGeneratePassword(object sender, RoutedEventArgs e)
        {
            _TempolaryPasswordfromGeneratorAgency = new SecureString();
            ContentDialog dialog = new ContentDialog
            {
                XamlRoot = this.XamlRoot,
                Title = "Password Configuration",
                PrimaryButtonText = "Apply this password",
                CloseButtonText = "Cancel",
                DefaultButton = ContentDialogButton.Primary,
                Content = new Generate_Password_Configuration_Dialog()
            };

            ContentDialogResult result = await dialog.ShowAsync();
            if (result == ContentDialogResult.Primary)
            {
                PasswordBox.Password = string.Empty;
                PasswordBox.Visibility = Visibility.Collapsed;
                SolidPasswordbox.Visibility = Visibility.Collapsed;
                SolidPasswordbox1.Visibility = Visibility.Visible;
            }
            else
            {
                // The user closed the dialog or clicked the "Cancel" button
            }
        }


        private async void UploadPersonalKey_Clicked(SplitButton sender, SplitButtonClickEventArgs args)
        {
            var filePicker = new FileOpenPicker();
            filePicker.FileTypeFilter.Add("*"); // Add file type filters as needed

            filePicker.FileTypeFilter.Add(".txt");

            // Initialize file picker with the retrieved HWND
            var hwnd = WindowNative.GetWindowHandle(mainWindow0);
            WinRT.Interop.InitializeWithWindow.Initialize(filePicker, hwnd);

            // Show file picker dialog
            StorageFile fileTaken = await filePicker.PickSingleFileAsync();

            if (fileTaken != null)
            {
                UploadBox.Text = "Uploaded";

                // Read the file into a byte array
                fileBytes = await FileIO.ReadBufferAsync(fileTaken).AsTask().ContinueWith(t => t.Result.ToArray());
            }
            else
            {

            }
        }

        private void RemoveKey_Click(object sender, RoutedEventArgs e)
        {
            // Add your code here to handle removing the key
        }

        private void UploadAnotherKey_Click(object sender, RoutedEventArgs e)
        {
            // Add your code here to handle uploading another key
        }


        private async void Clicked_MovedToBin_Button(object sender, RoutedEventArgs e)
        {
            Client_EncryptAndCompressedService hotEncryptAndCompressedService = new Client_EncryptAndCompressedService(2, null, null);

            Main_CampPasswordManagerEnterprise_Request_FromClient tempMain_CPMRequest_FromClient = new Main_CampPasswordManagerEnterprise_Request_FromClient
            {
                Main_Configurations_FromClientx = new Main_CampPasswordManagerEnterprise_Configurations_FromClient
                {
                    Main_AccountAccessRecoverySet_FromClientx = new Main_CampMember_AccountAccessRecoverySet_FromClient()
                },

                Main_DataModel_FromClientx = new Main_CampPasswordManagerEnterprise_DataModel_FromClient
                {
                    Model_MoveRecordsToBINx = new Model_CampPasswordManagerEnterprise_MoveRecordsToBIN
                    {
                        UniqueIdentifier = tempModel_ReadSpecificRecords.EncryptedUniqueIdentifier
                    }
                },

                JobID = Guid.NewGuid()
            };

            if (tempModel_ReadSpecificRecords.PersonalKeyTaken != null)
            {
                tempMain_CPMRequest_FromClient.Main_DataModel_FromClientx.Model_MoveRecordsToBINx.PersonalKey = tempModel_ReadSpecificRecords.PersonalKeyTaken;
            }

            if (App.actualConfiguration_CampMember.AccountStatus == 911)
            {
                AccountPINLockedDialog tempAccountPINLockedDialog = new AccountPINLockedDialog();
                await tempAccountPINLockedDialog.ShowPINLockedDialog(this);
                return;
            }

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

                if (App.actualConfiguration_CampMember.MoveRecordsToBinPINRequirement)
                {
                    PINGatewayDialog tempPINGatewayDialog = new PINGatewayDialog();
                    SecureString tempPINForVerification = await tempPINGatewayDialog.ShowPinConfirmationDialog(this);

                    if (tempPINForVerification == null)
                    {
                        GC.Collect();
                        GC.WaitForPendingFinalizers();
                        break;
                    }

                    Client_EncryptAndCompressedService hotEncryptAndCompressedService111 = new Client_EncryptAndCompressedService(1, null, null);
                    while (!hotEncryptAndCompressedService111.RSAReadiness)
                    {
                        await Task.Delay(50);
                    }

                    tempMain_CPMRequest_FromClient.Main_Configurations_FromClientx.Main_AccountAccessRecoverySet_FromClientx.Configuration_AccountRecovery_PINFromClient_Encryptedx = new Configuration_CampPasswordManagerEnterprise_AccountRecovery_PINFromClient_Encrypted
                    {
                        RecievedPin = await hotEncryptAndCompressedService111.OnlyEncrypt(
                            SecureStringConverterMachine.IsSecureStringNullOrEmpty(tempPINForVerification)
                                ? UnicodeReaderMachine.ConvertUnicodeStringToByteArray("      ")
                                : await SecureStringConverterMachine.ConvertSecureStringToBytesAsync(tempPINForVerification))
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
                            CPMListView.isChangesWereMadeOnAliveAllRecords = true;

                            if (Specific_Actual_Record.FavoriteIndicator)
                            {
                                CPMListView.isChangesWereMadeOnAliveFavoriteRecords = true;
                            }

                            CPMListView.isChangesWereMadeOnRecycledRecords = true;

                            PlayExitAnimationAsync();

                            Configuration_CampPasswordManagerEnterprise_FetchingFeedMode tempConfiguration_FetchingFeedMode = new Configuration_CampPasswordManagerEnterprise_FetchingFeedMode
                            {
                                fetchingMode = 0,
                                callerFrame = mainWindow0
                            };


                            TitleBar1.TitleBar1Location.Refresh_Click_PressedVisualManipulatin();

                            mainWindow0.PublicListView(tempConfiguration_FetchingFeedMode);

                            Debug.WriteLine("Successful");

                            GC.Collect();
                            GC.WaitForPendingFinalizers();
                            isLoopWillNeedExistNow = true;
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

                            if (App.actualConfiguration_CampMember.ReadRecordsPINRequirement)
                            {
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
                            else
                            {
                                Debug.WriteLine("Need some instruction here later on");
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


        }








        private int hoverCount = 0;

        private void AccountNameBox_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (AccountNameBox.IsReadOnly == false)
            {
                // Get the length of the selected text
                var selectedText = AccountNameBox.SelectedText;
                int selectedTextLength = selectedText.Length;

                // Only update the TextBlock if the selected text length is greater than 0
                if (selectedTextLength > 0)
                {
                    RevealerAccountCount.Text = selectedTextLength.ToString();
                }
            }
        }

        private void AccountNameBox_Tapped(object sender, TappedRoutedEventArgs e)
        {
            DataPackage dataPackage = new DataPackage();

            // Access the text in the AccountNameBox
            string textToCopy = AccountNameBox.Text;
            dataPackage.SetText(textToCopy);

            Clipboard.SetContent(dataPackage);
        }







        private void GetAccountNameCopied(object sender, RoutedEventArgs e)
        {
            DataPackage dataPackage = new DataPackage();

            // Access the text in the AccountNameBox
            string textToCopy = AccountNameBox.Text;
            dataPackage.SetText(textToCopy);

            Clipboard.SetContent(dataPackage);
        }




















    }
}
