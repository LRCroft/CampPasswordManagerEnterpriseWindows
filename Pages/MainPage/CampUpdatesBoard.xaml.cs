using CroftTeamsWinUITemplate.Models;
using CroftTeamsWinUITemplate.Pages.Dialogs.AccessDialog;
using CroftTeamsWinUITemplate.Pages.Dialogs.AccountLockedDialog;
using CroftTeamsWinUITemplate.Pages.Dialogs.RestartIsRequired;
using CroftTeamsWinUITemplate.Pages.Dialogs.StoreDialog;
using CroftTeamsWinUITemplate.Services;
using CroftTeamsWinUITemplate.Services.Machines;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Navigation;
using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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

namespace CampPasswordManagerEnterprise.Pages.MainPage
{
    public sealed partial class CampUpdatesBoard : Page
    {
        private string username = null;
        public static SecureString tempPINForVerification;

        public string TileTitle { get; set; }
        public string TileDescription { get; set; }
        public string TileLink { get; set; }
        public object TileSource { get; set; }

        public CampUpdatesBoard()
        {
            InitializeComponent();

            MainWindow.isFrameAnimatingOrAboutToAnimating = true;

            DataContext = this;

            // Initialize properties for binding example

            Tile1.Title = "Buy personal key RSA2048 bit";
            Tile1.Description = "Available now";
            Tile1.Source = "RSA2048";

            Tile2.Title = "Buy personal key RSA3072 bit";
            Tile2.Description = "Available now";
            Tile2.Source = "RSA3072";

            Tile3.Title = "Buy personal key RSA4096 bit";
            Tile3.Description = "Available now";
            Tile3.Source = "RSA4096";

            InternalDelayForEntranceAnimation();
        }











        private void ChangeListViewWidth(double newWidth)
        {
            CampUpdateBoardLocation.Width = newWidth;
        }

        private async Task InternalDelayForEntranceAnimation()
        {
            Random random = new Random();
            int delayMilliseconds = random.Next(700, 1701); // Generates a random number between 700 and 1700 (inclusive)

            await Task.Delay(delayMilliseconds);
            await PlayEntranceAnimation();

        }

        private async Task PlayEntranceAnimation()
        {
            MainWindow.isContentView0BeingClosed = false;

            DoubleAnimation translateAnimation = new DoubleAnimation
            {
                From = 200,
                To = 0,
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            //if (App.firstImpressionindicator)
            //{
            //    translateAnimation.Duration = new Duration(TimeSpan.FromSeconds(2));
            //}
            //else
            //{
            //    translateAnimation.Duration = new Duration(TimeSpan.FromSeconds(1));
            //}

            var opacityAnimation = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = new Duration(TimeSpan.FromSeconds(2)),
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
            CampUpdateBoard.Visibility = Visibility.Visible;

            //App.firstImpressionindicator = false;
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
            await Task.Delay(TimeSpan.FromSeconds(1.7)); // Adjust delay according to animation durations
            MainWindow.isFrameAnimatingOrAboutToAnimating = false;
        }




        // Tapped handler for Tile1
        private async void TappedOn2048KeyPurchase(object sender, TappedRoutedEventArgs e)
        {
            Tile1.Title = "Preparing...";
            Tile1.Description = "Preparing...";
            Tile1.Source = "Preparing...";

            QuantityConfirmationDialog tempQuantityConfirmationDialog = new QuantityConfirmationDialog();
            int? quantity = await tempQuantityConfirmationDialog.ShowQuantityConfirmationDialog(MainWindow.MainWindowLocation);

            if (quantity == null)
                return;

            string sessionURL = UnicodeReaderMachine.ByteArrayToUnicodeAsync(await Client_StripeSessionMachine.MakeSessionForBuyAGoods(4.ToString(), quantity.ToString(), true));

            if (string.IsNullOrEmpty(sessionURL))
                return;


            string checkoutSessionID = Client_StripeSessionMachine.ExtractPaymentIntent(sessionURL);
            byte[] checkoutSessionIDByteString = UnicodeReaderMachine.ConvertUnicodeStringToByteArray(checkoutSessionID);

            Tile1.Title = "Payments waiting...";
            Tile1.Description = "Payments waiting...";
            Tile1.Source = "Payments waiting...";

            await OpenInBrowserAsync(sessionURL);

            await Task.Delay(2000);

            PaymentMonitoring tempPaymentMonitoring = new PaymentMonitoring(checkoutSessionIDByteString);
            Model_CampStore_StripeCheckoutSessionOTPStatus PurchaseStatus = await tempPaymentMonitoring.ShowPaymentMonitorConfirmationDialog(MainWindow.MainWindowLocation);

            if (PurchaseStatus == null || !PurchaseStatus.IsPaymentRelatedWithThisAccount || !PurchaseStatus.IsPaymentSuccesssful)
                return;

            Tile1.Title = "Finalizing...";
            Tile1.Description = "Finalizing...";
            Tile1.Source = "Finalizing...";

            List<Model_CampPasswordManagerEnterprise_PairOfPurchaseKeyNameAndIndex> listOfModel_PairOfPurchaseKeyNameAndIndex = null;
            bool isCustomerConfirm = false;

            do
            {
                KeyNameDialog tempKeyNameDialog1 = new KeyNameDialog();
                listOfModel_PairOfPurchaseKeyNameAndIndex = await tempKeyNameDialog1.ShowKeyNameConfirmationDialog(MainWindow.MainWindowLocation, quantity, listOfModel_PairOfPurchaseKeyNameAndIndex);

                NamedKeyPermanentlyCannotBeChangeWarningDialog tempNamedKeyWarningDialog = new NamedKeyPermanentlyCannotBeChangeWarningDialog();
                isCustomerConfirm = await tempNamedKeyWarningDialog.ShowKeynameWarningsDialog(MainWindow.MainWindowLocation);
            }
            while (!isCustomerConfirm);

            foreach (var keyPair in listOfModel_PairOfPurchaseKeyNameAndIndex)
            {
                if (string.IsNullOrEmpty(keyPair.KeyName))
                    keyPair.KeyName = "nonamebeingdefined";
            }

            Main_CampPasswordManagerEnterprise_Request_FromClient tempMain_CPMRequest_FromClient = new Main_CampPasswordManagerEnterprise_Request_FromClient
            {
                Main_Configurations_FromClientx = new Main_CampPasswordManagerEnterprise_Configurations_FromClient
                {
                    Main_AccountAccessRecoverySet_FromClientx = new Main_CampMember_AccountAccessRecoverySet_FromClient()
                },

                Main_DataModel_FromClientx = new Main_CampPasswordManagerEnterprise_DataModel_FromClient
                {
                    Model_KeysDistributionAfterPurchasex = new Model_CampPasswordManagerEnterprise_KeysDistributionAfterPurchase
                    {
                        CheckoutSession = checkoutSessionIDByteString,
                        List_Model_PairOfPurchaseKeyNameAndIndex = listOfModel_PairOfPurchaseKeyNameAndIndex
                    }
                },

                JobID = Guid.NewGuid()
            };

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

                PINGatewayDialog tempPINGatewayDialog = new PINGatewayDialog();
                SecureString tempPinForSendToKeyDistribution = await tempPINGatewayDialog.ShowPinConfirmationDialog(MainWindow.MainWindowLocation);

                Tile1.Title = "Distributing...";
                Tile1.Description = "Distributing...";
                Tile1.Source = "Distributing...";

                Client_EncryptAndCompressedService hotEncryptAndCompressedService = new Client_EncryptAndCompressedService(1, null, null);
                while (!hotEncryptAndCompressedService.RSAReadiness)
                {
                    await Task.Delay(50);
                }

                tempMain_CPMRequest_FromClient.Main_Configurations_FromClientx.Main_AccountAccessRecoverySet_FromClientx.Configuration_AccountRecovery_PINFromClient_Encryptedx = new Configuration_CampPasswordManagerEnterprise_AccountRecovery_PINFromClient_Encrypted
                {
                    RecievedPin = await hotEncryptAndCompressedService.OnlyEncrypt(
                        SecureStringConverterMachine.IsSecureStringNullOrEmpty(tempPinForSendToKeyDistribution)
                            ? UnicodeReaderMachine.ConvertUnicodeStringToByteArray("      ")
                            : await SecureStringConverterMachine.ConvertSecureStringToBytesAsync(tempPinForSendToKeyDistribution))
                };

                try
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
                    }
                    catch (Exception)
                    {
                        Model_CampMember_RedHat_TokenResponse authResult = await App.Global_RedHat_Keycloak_PublicClient_agency.SilentLoginAsync(null);

                        await Client_SignalIRMachine.DisconnectSignalR();
                        await Client_SignalIRMachine.InitSignalR(authResult.access_token);

                        await Client_SignalIRMachine.SignalIRClient.SendAsync("CampPasswordManagerEnterprise_Request_DataGram", pieceForAlter);
                    }

                    Configuration_CampPasswordManagerEnterprise_ClientRequestResults? deserializedData = null;

                    while (deserializedData == null)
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

                            isLoopWillNeedExistNow = true;
                        }
                        else
                        {
                            if (ByteArrayAndConversionMachine.ConvertByteArrayToBool(deserializedData.Configuration_CampMember_ServiceResultx.ServiceSuccessResult))
                            {
                                Debug.WriteLine("Successful");

                                Tile1.Title = "Successful purchase !";
                                Tile1.Description = "Successful purchase !";
                                Tile1.Source = "Successful purchase !";

                                await Task.Delay(5000);

                                isLoopWillNeedExistNow = true;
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

                                if (App.actualConfiguration_CampMember.ReadRecordsPINRequirement)
                                {
                                    var tempPINMismatchedDialog = new PINMismatchedDialog();
                                    bool needTryAgain = await tempPINMismatchedDialog.ShowPinMisMatchedDialog(this);
                                    isLoopWillNeedExistNow = !needTryAgain;
                                }
                                else
                                {
                                    isLoopWillNeedExistNow = true;
                                    Debug.WriteLine("Need some instruction here later on");
                                }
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

            Tile1.Title = "Buy personal key RSA2048 bit";
            Tile1.Description = "Available now";
            Tile1.Source = "RSA2048";
        }


        // Tapped handler for Tile2
        private async void TappedOn3072KeyPurchase(object sender, TappedRoutedEventArgs e)
        {
            Tile2.Title = "Preparing...";
            Tile2.Description = "Preparing...";
            Tile2.Source = "Preparing...";

            QuantityConfirmationDialog tempQuantityConfirmationDialog = new QuantityConfirmationDialog();
            int? quantity = await tempQuantityConfirmationDialog.ShowQuantityConfirmationDialog(MainWindow.MainWindowLocation);

            if (quantity == null)
                return;

            string sessionURL = UnicodeReaderMachine.ByteArrayToUnicodeAsync(await Client_StripeSessionMachine.MakeSessionForBuyAGoods(5.ToString(), quantity.ToString(), true));

            if (string.IsNullOrEmpty(sessionURL))
                return;

            string checkoutSessionID = Client_StripeSessionMachine.ExtractPaymentIntent(sessionURL);
            byte[] checkoutSessionIDByteString = UnicodeReaderMachine.ConvertUnicodeStringToByteArray(checkoutSessionID);

            Tile2.Title = "Payments waiting...";
            Tile2.Description = "Payments waiting...";
            Tile2.Source = "Payments waiting...";

            await OpenInBrowserAsync(sessionURL);

            await Task.Delay(2000);

            PaymentMonitoring tempPaymentMonitoring = new PaymentMonitoring(checkoutSessionIDByteString);
            Model_CampStore_StripeCheckoutSessionOTPStatus PurchaseStatus = await tempPaymentMonitoring.ShowPaymentMonitorConfirmationDialog(MainWindow.MainWindowLocation);

            if (PurchaseStatus == null || !PurchaseStatus.IsPaymentRelatedWithThisAccount || !PurchaseStatus.IsPaymentSuccesssful)
                return;

            Tile2.Title = "Finalizing...";
            Tile2.Description = "Finalizing...";
            Tile2.Source = "Finalizing...";

            List<Model_CampPasswordManagerEnterprise_PairOfPurchaseKeyNameAndIndex> listOfModel_PairOfPurchaseKeyNameAndIndex = null;
            bool isCustomerConfirm = false;

            do
            {
                KeyNameDialog tempKeyNameDialog1 = new KeyNameDialog();
                listOfModel_PairOfPurchaseKeyNameAndIndex = await tempKeyNameDialog1.ShowKeyNameConfirmationDialog(MainWindow.MainWindowLocation, quantity, listOfModel_PairOfPurchaseKeyNameAndIndex);

                NamedKeyPermanentlyCannotBeChangeWarningDialog tempNamedKeyWarningDialog = new NamedKeyPermanentlyCannotBeChangeWarningDialog();
                isCustomerConfirm = await tempNamedKeyWarningDialog.ShowKeynameWarningsDialog(MainWindow.MainWindowLocation);
            }
            while (!isCustomerConfirm);

            foreach (var keyPair in listOfModel_PairOfPurchaseKeyNameAndIndex)
            {
                if (string.IsNullOrEmpty(keyPair.KeyName))
                    keyPair.KeyName = "nonamebeingdefined";
            }

            Main_CampPasswordManagerEnterprise_Request_FromClient tempMain_CPMRequest_FromClient = new Main_CampPasswordManagerEnterprise_Request_FromClient
            {
                Main_Configurations_FromClientx = new Main_CampPasswordManagerEnterprise_Configurations_FromClient
                {
                    Main_AccountAccessRecoverySet_FromClientx = new Main_CampMember_AccountAccessRecoverySet_FromClient()
                },

                Main_DataModel_FromClientx = new Main_CampPasswordManagerEnterprise_DataModel_FromClient
                {
                    Model_KeysDistributionAfterPurchasex = new Model_CampPasswordManagerEnterprise_KeysDistributionAfterPurchase
                    {
                        CheckoutSession = checkoutSessionIDByteString,
                        List_Model_PairOfPurchaseKeyNameAndIndex = listOfModel_PairOfPurchaseKeyNameAndIndex
                    }
                },

                JobID = Guid.NewGuid()
            };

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

                PINGatewayDialog tempPINGatewayDialog = new PINGatewayDialog();
                SecureString tempPinForSendToKeyDistribution = await tempPINGatewayDialog.ShowPinConfirmationDialog(MainWindow.MainWindowLocation);

                Tile2.Title = "Distributing...";
                Tile2.Description = "Distributing...";
                Tile2.Source = "Distributing...";

                Client_EncryptAndCompressedService hotEncryptAndCompressedService = new Client_EncryptAndCompressedService(1, null, null);
                while (!hotEncryptAndCompressedService.RSAReadiness)
                    await Task.Delay(50);

                tempMain_CPMRequest_FromClient.Main_Configurations_FromClientx.Main_AccountAccessRecoverySet_FromClientx.Configuration_AccountRecovery_PINFromClient_Encryptedx = new Configuration_CampPasswordManagerEnterprise_AccountRecovery_PINFromClient_Encrypted
                {
                    RecievedPin = await hotEncryptAndCompressedService.OnlyEncrypt(
                        SecureStringConverterMachine.IsSecureStringNullOrEmpty(tempPinForSendToKeyDistribution)
                            ? UnicodeReaderMachine.ConvertUnicodeStringToByteArray("      ")
                            : await SecureStringConverterMachine.ConvertSecureStringToBytesAsync(tempPinForSendToKeyDistribution))
                };

                try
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
                    }
                    catch (Exception)
                    {
                        Model_CampMember_RedHat_TokenResponse authResult = await App.Global_RedHat_Keycloak_PublicClient_agency.SilentLoginAsync(null);

                        await Client_SignalIRMachine.DisconnectSignalR();
                        await Client_SignalIRMachine.InitSignalR(authResult.access_token);

                        await Client_SignalIRMachine.SignalIRClient.SendAsync("CampPasswordManagerEnterprise_Request_DataGram", pieceForAlter);
                    }

                    Configuration_CampPasswordManagerEnterprise_ClientRequestResults? deserializedData = null;

                    while (deserializedData == null)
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

                            var tempAccountPINLockedDialog = new AccountPINLockedDialog();
                            await tempAccountPINLockedDialog.ShowPINLockedDialog(this);

                            isLoopWillNeedExistNow = true;
                        }
                        else
                        {
                            if (ByteArrayAndConversionMachine.ConvertByteArrayToBool(deserializedData.Configuration_CampMember_ServiceResultx.ServiceSuccessResult))
                            {
                                Tile2.Title = "Successful purchase !";
                                Tile2.Description = "Successful purchase !";
                                Tile2.Source = "Successful purchase !";

                                await Task.Delay(5000);

                                isLoopWillNeedExistNow = true;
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

                                if (App.actualConfiguration_CampMember.ReadRecordsPINRequirement)
                                {
                                    var tempPINMismatchedDialog = new PINMismatchedDialog();
                                    bool needTryAgain = await tempPINMismatchedDialog.ShowPinMisMatchedDialog(this);
                                    isLoopWillNeedExistNow = !needTryAgain;
                                }
                                else
                                {
                                    isLoopWillNeedExistNow = true;
                                    Debug.WriteLine("Need some instruction here later on");
                                }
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

            Tile2.Title = "Buy personal key RSA3072 bit";
            Tile2.Description = "Available now";
            Tile2.Source = "RSA3072";
        }


        // Tapped handler for Tile3
        private async void TappedOn4096KeyPurchase(object sender, TappedRoutedEventArgs e)
        {
            Tile3.Title = "Preparing...";
            Tile3.Description = "Preparing...";
            Tile3.Source = "Preparing...";

            QuantityConfirmationDialog tempQuantityConfirmationDialog = new QuantityConfirmationDialog();
            int? quantity = await tempQuantityConfirmationDialog.ShowQuantityConfirmationDialog(MainWindow.MainWindowLocation);

            if (quantity == null)
                return;

            string sessionURL = UnicodeReaderMachine.ByteArrayToUnicodeAsync(await Client_StripeSessionMachine.MakeSessionForBuyAGoods(6.ToString(), quantity.ToString(), true));

            if (string.IsNullOrEmpty(sessionURL))
                return;

            string checkoutSessionID = Client_StripeSessionMachine.ExtractPaymentIntent(sessionURL);
            byte[] checkoutSessionIDByteString = UnicodeReaderMachine.ConvertUnicodeStringToByteArray(checkoutSessionID);

            Tile3.Title = "Payments waiting...";
            Tile3.Description = "Payments waiting...";
            Tile3.Source = "Payments waiting...";

            await OpenInBrowserAsync(sessionURL);
            await Task.Delay(2000);

            PaymentMonitoring tempPaymentMonitoring = new PaymentMonitoring(checkoutSessionIDByteString);
            Model_CampStore_StripeCheckoutSessionOTPStatus PurchaseStatus = await tempPaymentMonitoring.ShowPaymentMonitorConfirmationDialog(MainWindow.MainWindowLocation);

            if (PurchaseStatus == null || !PurchaseStatus.IsPaymentRelatedWithThisAccount || !PurchaseStatus.IsPaymentSuccesssful)
                return;

            Tile3.Title = "Finalizing...";
            Tile3.Description = "Finalizing...";
            Tile3.Source = "Finalizing...";

            List<Model_CampPasswordManagerEnterprise_PairOfPurchaseKeyNameAndIndex> listOfModel_PairOfPurchaseKeyNameAndIndex = null;
            bool isCustomerConfirm;

            do
            {
                KeyNameDialog tempKeyNameDialog1 = new KeyNameDialog();
                listOfModel_PairOfPurchaseKeyNameAndIndex = await tempKeyNameDialog1.ShowKeyNameConfirmationDialog(MainWindow.MainWindowLocation, quantity, listOfModel_PairOfPurchaseKeyNameAndIndex);

                NamedKeyPermanentlyCannotBeChangeWarningDialog tempNamedKeyWarningDialog = new NamedKeyPermanentlyCannotBeChangeWarningDialog();
                isCustomerConfirm = await tempNamedKeyWarningDialog.ShowKeynameWarningsDialog(MainWindow.MainWindowLocation);
            }
            while (!isCustomerConfirm);

            foreach (var keyPair in listOfModel_PairOfPurchaseKeyNameAndIndex)
            {
                if (string.IsNullOrEmpty(keyPair.KeyName))
                    keyPair.KeyName = "nonamebeingdefined";
            }

            Main_CampPasswordManagerEnterprise_Request_FromClient tempMain_CPMRequest_FromClient = new Main_CampPasswordManagerEnterprise_Request_FromClient
            {
                Main_Configurations_FromClientx = new Main_CampPasswordManagerEnterprise_Configurations_FromClient
                {
                    Main_AccountAccessRecoverySet_FromClientx = new Main_CampMember_AccountAccessRecoverySet_FromClient()
                },
                Main_DataModel_FromClientx = new Main_CampPasswordManagerEnterprise_DataModel_FromClient
                {
                    Model_KeysDistributionAfterPurchasex = new Model_CampPasswordManagerEnterprise_KeysDistributionAfterPurchase
                    {
                        CheckoutSession = checkoutSessionIDByteString,
                        List_Model_PairOfPurchaseKeyNameAndIndex = listOfModel_PairOfPurchaseKeyNameAndIndex
                    }
                },

                JobID = Guid.NewGuid()
            };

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

                PINGatewayDialog tempPINGatewayDialog = new PINGatewayDialog();
                SecureString tempPinForSendToKeyDistribution = await tempPINGatewayDialog.ShowPinConfirmationDialog(MainWindow.MainWindowLocation);

                Tile3.Title = "Distributing...";
                Tile3.Description = "Distributing...";
                Tile3.Source = "Distributing...";

                Client_EncryptAndCompressedService hotEncryptAndCompressedService = new Client_EncryptAndCompressedService(1, null, null);
                while (!hotEncryptAndCompressedService.RSAReadiness)
                {
                    await Task.Delay(50);
                }

                tempMain_CPMRequest_FromClient.Main_Configurations_FromClientx.Main_AccountAccessRecoverySet_FromClientx.Configuration_AccountRecovery_PINFromClient_Encryptedx = new Configuration_CampPasswordManagerEnterprise_AccountRecovery_PINFromClient_Encrypted
                {
                    RecievedPin = await hotEncryptAndCompressedService.OnlyEncrypt(
                        SecureStringConverterMachine.IsSecureStringNullOrEmpty(tempPinForSendToKeyDistribution)
                            ? UnicodeReaderMachine.ConvertUnicodeStringToByteArray("      ")
                            : await SecureStringConverterMachine.ConvertSecureStringToBytesAsync(tempPinForSendToKeyDistribution))
                };

                try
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
                    }
                    catch (Exception)
                    {
                        Model_CampMember_RedHat_TokenResponse authResult = await App.Global_RedHat_Keycloak_PublicClient_agency.SilentLoginAsync(null);

                        await Client_SignalIRMachine.DisconnectSignalR();
                        await Client_SignalIRMachine.InitSignalR(authResult.access_token);

                        await Client_SignalIRMachine.SignalIRClient.SendAsync("CampPasswordManagerEnterprise_Request_DataGram", pieceForAlter);
                    }

                    Configuration_CampPasswordManagerEnterprise_ClientRequestResults? deserializedData = null;

                    while (deserializedData == null)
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

                            var tempAccountPINLockedDialog = new AccountPINLockedDialog();
                            await tempAccountPINLockedDialog.ShowPINLockedDialog(this);

                            isLoopWillNeedExistNow = true;
                        }
                        else if (ByteArrayAndConversionMachine.ConvertByteArrayToBool(deserializedData.Configuration_CampMember_ServiceResultx.ServiceSuccessResult))
                        {
                            Tile3.Title = "Successful purchase !";
                            Tile3.Description = "Successful purchase !";
                            Tile3.Source = "Successful purchase !";

                            await Task.Delay(5000);
                            isLoopWillNeedExistNow = true;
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

                            if (App.actualConfiguration_CampMember.ReadRecordsPINRequirement)
                            {
                                var tempPINMismatchedDialog = new PINMismatchedDialog();
                                bool needTryAgain = await tempPINMismatchedDialog.ShowPinMisMatchedDialog(this);
                                isLoopWillNeedExistNow = !needTryAgain;
                            }
                            else
                            {
                                isLoopWillNeedExistNow = true;
                                Debug.WriteLine("Need some instruction here later on");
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

            Tile3.Title = "Buy personal key RSA4096 bit";
            Tile3.Description = "Available now";
            Tile3.Source = "RSA4096";
        }





        // Tapped handler for Tile4
        private void TappedOnUpgradeKeyVault(object sender, TappedRoutedEventArgs e)
        {
            e.Handled = true;  // Stop any default action
            Debug.WriteLine("Upgrade Key Vault tapped.");
            // Add your custom handling code here
        }

        private async Task OpenInBrowserAsync(string url)
        {
            var uri = new Uri(url);
            await Launcher.LaunchUriAsync(uri);
        }

        public string Title
        {
            get { return (string)GetValue(TitleProperty); }
            set { SetValue(TitleProperty, value); }
        }

        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register("Title", typeof(string), typeof(CampUpdatesBoard), new PropertyMetadata(null));

        public string Description
        {
            get { return (string)GetValue(DescriptionProperty); }
            set { SetValue(DescriptionProperty, value); }
        }

        public static readonly DependencyProperty DescriptionProperty =
            DependencyProperty.Register("Description", typeof(string), typeof(CampUpdatesBoard), new PropertyMetadata(null));

        public object Source
        {
            get { return (object)GetValue(SourceProperty); }
            set { SetValue(SourceProperty, value); }
        }

        public static readonly DependencyProperty SourceProperty =
            DependencyProperty.Register("Source", typeof(object), typeof(CampUpdatesBoard), new PropertyMetadata(null));

        public string Link
        {
            get { return (string)GetValue(LinkProperty); }
            set { SetValue(LinkProperty, value); }
        }

        public static readonly DependencyProperty LinkProperty =
            DependencyProperty.Register("Link", typeof(string), typeof(CampUpdatesBoard), new PropertyMetadata(null));












    }
}
