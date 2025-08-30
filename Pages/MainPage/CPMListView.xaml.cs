using CroftTeamsWinUITemplate.Models;
using CroftTeamsWinUITemplate.Pages.Dialogs.AccessDialog;
using CroftTeamsWinUITemplate.Pages.Dialogs.AccountLockedDialog;
using CroftTeamsWinUITemplate.Pages.Dialogs.RestartIsRequired;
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
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CampPasswordManagerEnterprise.Pages.MainPage
{
    public sealed partial class CPMListView : Page
    {
        Configuration_CampPasswordManagerEnterprise_FetchingFeedMode configuration_FetchingFeedMode;

        MainWindow mainWindow0;
        public static CPMListView CPMListViewLocation;
        SecureString tempNewPin;

        public static List<Model_CampPasswordManagerEnterprise_LandingPage>? dashboardListFavorite = null;
        public static List<Model_CampPasswordManagerEnterprise_LandingPage>? dashboardListAll = null;
        public static List<Model_CampPasswordManagerEnterprise_LandingPage>? dashboardListRecycleBin = null;



        public List<Model_CampPasswordManagerEnterprise_LandingPage> filteredList;





        public static bool isChangesWereMadeOnAliveAllRecords = false;

        public static bool isChangesWereMadeOnAliveFavoriteRecords = false;

        public static bool isChangesWereMadeOnRecycledRecords = false;



        private int currentView;

        public static bool isUserHasNoRecords = false;
        private bool toggleButtonClickHandled = false;
        public static bool isFetchingFeedsFinished = false;




        public static int CPMListviewWidth100 = 570 + 20;
        public static int CPMListviewWidth125 = 490 + 20;
        public static int CPMListviewWidth150 = 459 + 25;
        public static int CPMListviewWidth175 = 370 + 35;

        public static PasswordManagementBoard? currentPasswordManagementBoard = null;

        public CPMListView()
        {
            MainWindow.isFrameAnimatingOrAboutToAnimating = true;

            mainWindow0 = MainWindow.MainWindowLocation;
            this.InitializeComponent();


            CPMListViewLocation = this;


            if (App.actualConfiguration_CampMember.Subscription?.Configuration_LifetimePurchase_ByteArrayx != null)
            {
                CPMListviewBackgroundLocation0.Opacity = 0.2;

                ListViewPaggingCalledDeletionPoppulation.Opacity = 0.59;
            }
            else
            {
                CPMListviewBackgroundLocation0.Fill = new SolidColorBrush(Colors.Gray);

                CPMListviewBackgroundLocation0.Opacity = 0.3;


                ListViewPaggingCalledDeletionPoppulation.Background = new SolidColorBrush(Colors.Gray);
            }

            if (App.scaling >= 115 && App.scaling <= 125)
            {
                ColumnDefinitionLocation.Width = new GridLength(490, GridUnitType.Pixel);
                Row0Location.Height = new GridLength(mainWindow0.newWCSHeight, GridUnitType.Pixel);
            }
            else if (App.scaling >= 126 && App.scaling <= 150)
            {
                ColumnDefinitionLocation.Width = new GridLength(459, GridUnitType.Pixel);
                Row0Location.Height = new GridLength(mainWindow0.newWCSHeight, GridUnitType.Pixel);
            }
            else if (App.scaling >= 151 && App.scaling <= 175)
            {
                ColumnDefinitionLocation.Width = new GridLength(400, GridUnitType.Pixel);
                Row0Location.Height = new GridLength(mainWindow0.newWCSHeight, GridUnitType.Pixel);
            }
            else if (App.scaling >= 176 && App.scaling <= 200)
            {
                ColumnDefinitionLocation.Width = new GridLength(370, GridUnitType.Pixel);
                Row0Location.Height = new GridLength(mainWindow0.newWCSHeight, GridUnitType.Pixel);
            }
            else if (App.scaling >= 201 && App.scaling <= 225)
            {
                ColumnDefinitionLocation.Width = new GridLength(355, GridUnitType.Pixel);
                Row0Location.Height = new GridLength(mainWindow0.newWCSHeight, GridUnitType.Pixel);
            }
            else if (App.scaling >= 226 && App.scaling <= 250)
            {
                ColumnDefinitionLocation.Width = new GridLength(350, GridUnitType.Pixel);
                Row0Location.Height = new GridLength(mainWindow0.newWCSHeight, GridUnitType.Pixel);
            }
            else if (App.scaling >= 251)
            {

            }
            else
            {
                ColumnDefinitionLocation.Width = new GridLength(570, GridUnitType.Pixel);
                Row0Location.Height = new GridLength(mainWindow0.newWCSHeight, GridUnitType.Pixel);
            }


            ListViewBorderLocation.Width = MainWindow.WindowWidth / 3.8;

            mainWindow0.WindowHeightChangedEvent += ChangeListViewHeight;



            PlayEntranceAnimationAsync();
        }

        protected async override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            try
            {
                if (e.Parameter is Configuration_CampPasswordManagerEnterprise_FetchingFeedMode tempConfiguration_FetchingFeedMode)
                {
                    configuration_FetchingFeedMode = tempConfiguration_FetchingFeedMode;
                    mainWindow0 = tempConfiguration_FetchingFeedMode.callerFrame;
                }
            }
            catch (Exception ex)
            {
                // Handle the exception
                Debug.WriteLine($"An error occurred while processing the parameter: {ex.Message}");
                // Optionally log the stack trace or handle the error as needed
                Debug.WriteLine(ex.StackTrace);
            }


            try
            {
                await fetchFeeds(configuration_FetchingFeedMode.fetchingMode);
            }
            catch (Exception ex)
            {
                // Handle the exception
                Debug.WriteLine($"An error occurred while fetching feeds: {ex.Message}");
                // Optionally log the stack trace or handle the error as needed
                Debug.WriteLine(ex.StackTrace);
            }

            isFetchingFeedsFinished = true;

        }

        private void ChangeListViewHeight(double newHeight)
        {
            Row0Location.Height = new GridLength(newHeight);
        }

        private void ChangeListViewWidth(double newHeight)
        {
            ColumnDefinitionLocation.Width = new GridLength(newHeight);
        }

        private async void TappedOnListItem(object sender, TappedRoutedEventArgs e)
        {
            var listView = sender as ListView;

            if (PasswordManagementBoard.isStillIntroducingAnimation == false)
            {
                await OpenSpecificRecords(listView);
            }
            else
            {
                await OpenSpecificRecords(listView);
            }

        }

        private async Task OpenSpecificRecords(ListView listView)
        {
            try
            {
                var clickedItem = listView.SelectedItem;

                if (clickedItem != null)
                {
                    Model_CampPasswordManagerEnterprise_ReadSpecificRecords tempModel_ReadSpecificRecords = new Model_CampPasswordManagerEnterprise_ReadSpecificRecords
                    {
                        callerFrame = mainWindow0
                    };

                    if ((clickedItem as Model_CampPasswordManagerEnterprise_LandingPage).SpecialKeyIndicator == true)
                    {
                        PersonalKeyGatewayDialog tempIndividualsKeyGatewayDialog = new PersonalKeyGatewayDialog();
                        tempModel_ReadSpecificRecords.PersonalKeyTaken = await tempIndividualsKeyGatewayDialog.ShowPersonalConfirmationDialog(MainWindow.MainWindowLocation);

                        if (tempModel_ReadSpecificRecords.PersonalKeyTaken != null)
                        {

                            var UniqueIdentifier = (clickedItem as Model_CampPasswordManagerEnterprise_LandingPage).UniqueIdentifier;
                            tempModel_ReadSpecificRecords.EncryptedUniqueIdentifier = UniqueIdentifier;

                            await MainWindow.MainWindowLocation.PublicContentViewFrame(tempModel_ReadSpecificRecords);

                        }
                        else
                        {

                        }
                    }
                    else
                    {
                        var UniqueIdentifier = (clickedItem as Model_CampPasswordManagerEnterprise_LandingPage).UniqueIdentifier;
                        tempModel_ReadSpecificRecords.EncryptedUniqueIdentifier = UniqueIdentifier;

                        var tempWindow = configuration_FetchingFeedMode.callerFrame;

                        if (tempWindow is TitleBar1)
                        {
                            await tempWindow.PublicContentViewFrame(tempModel_ReadSpecificRecords);
                        }
                        else if (tempWindow is MainWindow)
                        {
                            await tempWindow.PublicContentViewFrame(tempModel_ReadSpecificRecords);
                        }
                        else
                        {
                            Debug.WriteLine("Test");
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                // Handle the exception as per your application's requirements
                Debug.WriteLine($"An error occurred: {ex.Message}");
                // Optionally, show an error message to the user or log the exception
            }
        }





        public async Task FreezeListview()
        {
            if (ListViewPaggingFavoriteandAllPoppulation != null)
            {
                ListViewPaggingFavoriteandAllPoppulation.IsEnabled = false;
            }


            if (ListViewPaggingCalledDeletionPoppulation != null)
            {
                ListViewPaggingFavoriteandAllPoppulation.IsEnabled = false;
            }
        }

        public async Task UnFreezeListview()
        {
            if (ListViewPaggingFavoriteandAllPoppulation != null)
            {
                ListViewPaggingFavoriteandAllPoppulation.IsEnabled = true;
            }


            if (ListViewPaggingCalledDeletionPoppulation != null)
            {
                ListViewPaggingFavoriteandAllPoppulation.IsEnabled = true;
            }
        }







        private static readonly Random _rand = new Random();

        private async Task PlayEntranceAnimationAsync()
        {
            isFetchingFeedsFinished = false;

            while (!isFetchingFeedsFinished)
                await Task.Delay(50);

            var transform = this.RenderTransform as CompositeTransform ?? new CompositeTransform();
            this.RenderTransform = transform;

            var duration = new Duration(TimeSpan.FromSeconds(1.0)); // slower, solid

            var translateAnimation = new DoubleAnimation
            {
                From = -400,   // farther left for clarity
                To = 0,
                Duration = duration,
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            var opacityAnimation = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = duration,
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            Storyboard.SetTarget(translateAnimation, transform);
            Storyboard.SetTargetProperty(translateAnimation, "TranslateX");

            Storyboard.SetTarget(opacityAnimation, this);
            Storyboard.SetTargetProperty(opacityAnimation, "Opacity");

            var storyboard = new Storyboard();
            storyboard.Children.Add(translateAnimation);
            storyboard.Children.Add(opacityAnimation);

            var tcs = new TaskCompletionSource<object?>();
            storyboard.Completed += (_, __) => tcs.TrySetResult(null);

            CPMListViewUILocation.Visibility = Visibility.Visible;
            storyboard.Begin();

            MainWindow.isPublicListViewBeingClosed = false;
            await tcs.Task;
            MainWindow.isFrameAnimatingOrAboutToAnimating = false;
        }

        public async Task PlayExitAnimationAsync()
        {
            MainWindow.isFrameAnimatingOrAboutToAnimating = true;

            double durationSeconds = _rand.NextDouble() * (1.2 - 0.9) + 0.9; // 0.9..1.2s
            var duration = new Duration(TimeSpan.FromSeconds(durationSeconds));

            var transform = this.RenderTransform as CompositeTransform ?? new CompositeTransform();
            this.RenderTransform = transform;

            var translateAnimation = new DoubleAnimation
            {
                From = 0,
                To = -400,  // slide out left
                Duration = duration,
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
            };

            var opacityAnimation = new DoubleAnimation
            {
                From = 1,
                To = 0,
                Duration = duration,
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
            };

            Storyboard.SetTarget(translateAnimation, transform);
            Storyboard.SetTargetProperty(translateAnimation, "TranslateX");
            Storyboard.SetTarget(opacityAnimation, this);
            Storyboard.SetTargetProperty(opacityAnimation, "Opacity");

            var storyboard = new Storyboard();
            storyboard.Children.Add(translateAnimation);
            storyboard.Children.Add(opacityAnimation);

            var tcs = new TaskCompletionSource<object?>();
            storyboard.Completed += (_, __) => tcs.TrySetResult(null);

            storyboard.Begin();
            MainWindow.isPublicListViewBeingClosed = true;

            await tcs.Task;
            MainWindow.isFrameAnimatingOrAboutToAnimating = false;
        }











        public static async Task fetchFeeds(int fetchingMode)
        {
            if (CPMListViewLocation != null)
            {
                CPMListViewLocation.ListViewPaggingFavoriteandAllPoppulation.ItemsSource = null;
                CPMListViewLocation.ListViewPaggingCalledDeletionPoppulation.ItemsSource = null;
                CPMListViewLocation.ListViewPaggingFavoriteandAllPoppulation.Visibility = Visibility.Collapsed;
                CPMListViewLocation.ListViewPaggingCalledDeletionPoppulation.Visibility = Visibility.Collapsed;
            }

            bool IsFetchingFeedsNeed = false;









            if(fetchingMode == 0)
            {
                if(dashboardListAll != null)
                {
                    if(CPMListView.isChangesWereMadeOnAliveAllRecords)
                    {
                        IsFetchingFeedsNeed = true;
                    }
                    else
                    {
                        isFetchingFeedsFinished = true;

                        IsFetchingFeedsNeed = false;

                        if (CPMListView.CPMListViewLocation != null)
                        {
                            CPMListView.CPMListViewLocation.ListViewPaggingFavoriteandAllPoppulation.Visibility = Visibility.Visible;

                            CPMListView.CPMListViewLocation.ListViewPaggingFavoriteandAllPoppulation.ItemsSource = dashboardListAll;
                        }
                    }
                }
                else
                {
                    IsFetchingFeedsNeed = true;
                }
            }
            else if(fetchingMode == 1)
            {
                if (dashboardListFavorite != null)
                {
                    if (CPMListView.isChangesWereMadeOnAliveFavoriteRecords)
                    {
                        IsFetchingFeedsNeed = true;
                    }
                    else
                    {
                        isFetchingFeedsFinished = true;

                        IsFetchingFeedsNeed = false;

                        if (CPMListView.CPMListViewLocation != null)
                        {
                            CPMListView.CPMListViewLocation.ListViewPaggingFavoriteandAllPoppulation.Visibility = Visibility.Visible;

                            CPMListView.CPMListViewLocation.ListViewPaggingFavoriteandAllPoppulation.ItemsSource = dashboardListFavorite;
                        }
                    }
                }
                else
                {
                    IsFetchingFeedsNeed = true;
                }
            }
            else if(fetchingMode == 2)
            {
                if (dashboardListRecycleBin != null)
                {
                    if (CPMListView.isChangesWereMadeOnRecycledRecords)
                    {
                        IsFetchingFeedsNeed = true;
                    }
                    else
                    {
                        isFetchingFeedsFinished = true;

                        IsFetchingFeedsNeed = false;

                        if (CPMListView.CPMListViewLocation != null)
                        {
                            CPMListView.CPMListViewLocation.ListViewPaggingCalledDeletionPoppulation.Visibility = Visibility.Visible;

                            CPMListView.CPMListViewLocation.ListViewPaggingCalledDeletionPoppulation.ItemsSource = dashboardListRecycleBin;
                        }
                    }
                }
                else
                {
                    IsFetchingFeedsNeed = true;
                }
            }




            if(IsFetchingFeedsNeed)
            {
                bool isLoopWillNeedExistNow = false;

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
                        Model_FetchingFeedsx = new Model_CampPasswordManagerEnterprise_FetchingFeeds
                        {
                            fetchingMode = fetchingMode,

                            isCallOnlyForCaching = false
                        }
                    },

                    JobID = Guid.NewGuid(),

                    PublicKey = Convert.FromBase64String(publicKey)
                };

                if (fetchingMode == 0 || fetchingMode == 1)
                {
                    if (CPMListViewLocation != null)
                    {
                        CPMListViewLocation.ListViewPaggingFavoriteandAllPoppulation.Visibility = Visibility.Visible;
                    }
                }
                else if (fetchingMode == 2)
                {
                    if (App.actualConfiguration_CampMember.RecycleBinPINRequirement)
                    {
                        PINGatewayDialog tempPINGatewayDialog = new PINGatewayDialog();
                        SecureString tempPINForVerification = await tempPINGatewayDialog.ShowPinConfirmationDialog(MainWindow.MainWindowLocation);

                        if (tempPINForVerification == null)
                        {
                            isLoopWillNeedExistNow = true;
                        }
                        else
                        {
                            Client_EncryptAndCompressedService hotEncryptAndCompressedService44 = new Client_EncryptAndCompressedService(1, null, null);

                            while (!hotEncryptAndCompressedService44.RSAReadiness)
                            {
                                await Task.Delay(50);
                            }

                            tempMain_CPMRequest_FromClient.Main_Configurations_FromClientx.Main_AccountAccessRecoverySet_FromClientx.Configuration_AccountRecovery_PINFromClient_Encryptedx = new Configuration_CampPasswordManagerEnterprise_AccountRecovery_PINFromClient_Encrypted
                            {
                                RecievedPin = await hotEncryptAndCompressedService44.OnlyEncrypt(
                                    SecureStringConverterMachine.IsSecureStringNullOrEmpty(tempPINForVerification)
                                        ? UnicodeReaderMachine.ConvertUnicodeStringToByteArray("      ")
                                        : await SecureStringConverterMachine.ConvertSecureStringToBytesAsync(tempPINForVerification))
                            };
                        }
                    }

                    if (CPMListViewLocation != null)
                    {
                        CPMListViewLocation.ListViewPaggingCalledDeletionPoppulation.Visibility = Visibility.Visible;
                    }
                }

                if (App.actualConfiguration_CampMember.AccountStatus == 911)
                {
                    AccountPINLockedDialog tempAccountPINLockedDialog = new AccountPINLockedDialog();
                    await tempAccountPINLockedDialog.ShowPINLockedDialog(MainWindow.MainWindowLocation);
                    return;
                }









                int retryCount = 0;

                while (!isLoopWillNeedExistNow && retryCount < 5)
                {
                    retryCount++;

                    try
                    {
                        if (App.actualConfiguration_CampMember.LoginKeyRequirement)
                        {
                            tempMain_CPMRequest_FromClient.Main_Configurations_FromClientx.Main_AccountAccessRecoverySet_FromClientx.Configuration_AccountRecovery_KeyFromClient_Encryptedx
                                = new Configuration_CampPasswordManagerEnterprise_AccountRecovery_KeyFromClient_Encrypted
                                {
                                    RecievedKeyAccessObject = App.KeyAccess
                                };
                        }


                        if(retryCount > 4)
                        {
                            tempMain_CPMRequest_FromClient.Main_DataModel_FromClientx.Model_FetchingFeedsx.isEnforcementFallbackRequired = true;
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
                        }
                        catch (Exception)
                        {
                            var authResult = await App.Global_RedHat_Keycloak_PublicClient_agency.SilentLoginAsync(null);
                            await Client_SignalIRMachine.DisconnectSignalR();
                            await Client_SignalIRMachine.InitSignalR(authResult.access_token);
                            await Client_SignalIRMachine.SignalIRClient.SendAsync("CampPasswordManagerEnterprise_Request_DataGram", pieceForAlter);
                        }

                        Configuration_CampPasswordManagerEnterprise_ClientRequestResults? deserializedData = null;
                        while (deserializedData == null)
                        {
                            await Task.Delay(100);
                            deserializedData = Client_SignalIRMachine.ListConfiguration_CPME_ClientRequestResults
                                .FirstOrDefault(x => x.JobID == tempMain_CPMRequest_FromClient.JobID);

                            if (deserializedData != null)
                            {
                                Client_SignalIRMachine.ListConfiguration_CPME_ClientRequestResults.Remove(deserializedData);
                                break;
                            }
                        }

                        if (deserializedData.Configuration_CampMember_ServiceResultx.isCampMemberServiceConnectionDenied)
                        {
                            var authResult = await App.Global_RedHat_Keycloak_PublicClient_agency.SilentLoginAsync(null);
                            await Client_SignalIRMachine.DisconnectSignalR();
                            await Client_SignalIRMachine.InitSignalR(authResult.access_token);
                        }
                        else
                        {
                            if (deserializedData.Configuration_CampMember_ServiceResultx.Object_ServiceStillUnderPreparingx != null)
                            {
                                await Task.Delay(2000);

                                retryCount += 1;

                                if(tempMain_CPMRequest_FromClient.Main_DataModel_FromClientx.Model_FetchingFeedsx.isEnforcementFallbackRequired = false)
                                {
                                    isLoopWillNeedExistNow = true;
                                }
                            }
                            else
                            {
                                if (UnicodeReaderMachine.ByteArrayToUnicodeAsync(deserializedData.Configuration_CampMember_ServiceResultx.HotAccountStatus) == "911")
                                {
                                    App.actualConfiguration_CampMember.AccountStatus = 911;
                                    var dlg = new AccountPINLockedDialog();
                                    await dlg.ShowPINLockedDialog(MainWindow.MainWindowLocation);
                                    isFetchingFeedsFinished = true;
                                    isLoopWillNeedExistNow = true;
                                }
                                else if (ByteArrayAndConversionMachine.ConvertByteArrayToBool(deserializedData.Configuration_CampMember_ServiceResultx.ServiceSuccessResult))
                                {
                                    if (deserializedData.Main_DataModel_FromServerx.ListModel_CampPasswordManagerEnterprise_LandingPage_Encryptedx == null)
                                    {
                                        isUserHasNoRecords = true;
                                    }
                                    else
                                    {
                                        if (fetchingMode == 0)
                                        {
                                            dashboardListAll = await Client_FeedsmanipulationService.CPME_ManipulateAccountNameAndUpdateLogoImage(
                                                deserializedData.Main_DataModel_FromServerx.ListModel_CampPasswordManagerEnterprise_LandingPage_Encryptedx,
                                                Convert.FromBase64String(privateKey));
                                            dashboardListAll = dashboardListAll.OrderBy(item => item.ProviderName, new CustomProviderNameComparer()).ToList();
                                        }
                                        else if (fetchingMode == 1)
                                        {
                                            dashboardListFavorite = await Client_FeedsmanipulationService.CPME_ManipulateAccountNameAndUpdateLogoImage(
                                                deserializedData.Main_DataModel_FromServerx.ListModel_CampPasswordManagerEnterprise_LandingPage_Encryptedx,
                                                Convert.FromBase64String(privateKey));
                                            dashboardListFavorite = dashboardListFavorite.OrderBy(item => item.ProviderName, new CustomProviderNameComparer()).ToList();
                                        }
                                        else if (fetchingMode == 2)
                                        {
                                            dashboardListRecycleBin = await Client_FeedsmanipulationService.CPME_ManipulateAccountNameAndUpdateLogoImage(
                                                deserializedData.Main_DataModel_FromServerx.ListModel_CampPasswordManagerEnterprise_LandingPage_Encryptedx,
                                                Convert.FromBase64String(privateKey));
                                            dashboardListRecycleBin = dashboardListRecycleBin.OrderBy(item => item.ProviderName, new CustomProviderNameComparer()).ToList();
                                        }
                                    }

                                    // Update UI ListViews
                                    if (fetchingMode == 0 && CPMListViewLocation != null)
                                    {
                                        CPMListView.CPMListViewLocation.currentView = 0;

                                        CPMListView.isChangesWereMadeOnAliveAllRecords = false;

                                        CPMListView.CPMListViewLocation.ListViewPaggingFavoriteandAllPoppulation.ItemsSource = dashboardListAll;
                                    }
                                    else if (fetchingMode == 1 && CPMListViewLocation != null)
                                    {
                                        CPMListView.CPMListViewLocation.currentView = 1;

                                        CPMListView.isChangesWereMadeOnAliveFavoriteRecords = false;

                                        CPMListView.CPMListViewLocation.ListViewPaggingFavoriteandAllPoppulation.ItemsSource = dashboardListFavorite;
                                    }
                                    else if (fetchingMode == 2 && CPMListViewLocation != null)
                                    {
                                        CPMListView.CPMListViewLocation.currentView = 2;

                                        CPMListView.isChangesWereMadeOnRecycledRecords = false;

                                        CPMListView.CPMListViewLocation.ListViewPaggingCalledDeletionPoppulation.ItemsSource = dashboardListRecycleBin;
                                    }

                                    Debug.WriteLine("Successful");
                                    isFetchingFeedsFinished = true;
                                    isLoopWillNeedExistNow = true;
                                }
                                else
                                {
                                    isFetchingFeedsFinished = true;
                                    if (App.actualConfiguration_CampMember.ReadRecordsPINRequirement)
                                    {
                                        var dlg = new PINMismatchedDialog();
                                        bool needTryAgain = await dlg.ShowPinMisMatchedDialog(MainWindow.MainWindowLocation);
                                        isLoopWillNeedExistNow = !needTryAgain;
                                    }
                                    else
                                    {
                                        isLoopWillNeedExistNow = true;
                                    }
                                }

                            }

                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine("Error: " + ex.Message);
                        isFetchingFeedsFinished = true;
                        isLoopWillNeedExistNow = true;
                    }
                }




            }
        }








        public void ListFilterRuntimeMachine(string tempSearchString)
        {
            if (currentView == 0)
            {
                if (tempSearchString == "")
                {
                    dashboardListAll = dashboardListAll.OrderBy(item => item.ProviderName, new CustomProviderNameComparer()).ToList();
                    ListViewPaggingFavoriteandAllPoppulation.ItemsSource = dashboardListAll;
                }
                else
                {
                    filteredList = dashboardListAll.Where(account => account.ProviderName.Contains(tempSearchString, StringComparison.OrdinalIgnoreCase) || account.AccountName.Contains(tempSearchString, StringComparison.OrdinalIgnoreCase)).ToList();

                    filteredList = filteredList.OrderBy(item => item.ProviderName, new CustomProviderNameComparer()).ToList();

                    ListViewPaggingFavoriteandAllPoppulation.ItemsSource = filteredList;
                }
            }
            else if(currentView == 1)
            {
                if (tempSearchString == "")
                {
                    dashboardListFavorite = dashboardListFavorite.OrderBy(item => item.ProviderName, new CustomProviderNameComparer()).ToList();
                    ListViewPaggingFavoriteandAllPoppulation.ItemsSource = dashboardListFavorite;
                }
                else
                {
                    filteredList = dashboardListFavorite.Where(account => account.ProviderName.Contains(tempSearchString, StringComparison.OrdinalIgnoreCase) || account.AccountName.Contains(tempSearchString, StringComparison.OrdinalIgnoreCase)).ToList();

                    filteredList = filteredList.OrderBy(item => item.ProviderName, new CustomProviderNameComparer()).ToList();

                    ListViewPaggingFavoriteandAllPoppulation.ItemsSource = filteredList;
                }
            }
            else if(currentView == 2)
            {
                if (tempSearchString == "")
                {
                    dashboardListRecycleBin = dashboardListRecycleBin.OrderBy(item => item.ProviderName, new CustomProviderNameComparer()).ToList();
                    ListViewPaggingCalledDeletionPoppulation.ItemsSource = dashboardListRecycleBin;
                }
                else
                {
                    filteredList = dashboardListRecycleBin.Where(account => account.ProviderName.Contains(tempSearchString, StringComparison.OrdinalIgnoreCase) || account.AccountName.Contains(tempSearchString, StringComparison.OrdinalIgnoreCase)).ToList();
                    filteredList = filteredList.OrderBy(item => item.ProviderName, new CustomProviderNameComparer()).ToList();
                    ListViewPaggingCalledDeletionPoppulation.ItemsSource = filteredList;
                }
            }


        }

        private void ListViewRightClick(object sender, RightTappedRoutedEventArgs e)
        {
            //var listView = sender as ListView;
            //var item = (e.OriginalSource as FrameworkElement)?.DataContext;

            //if (item != null)
            //{
            //    // Find the container of the clicked item
            //    var container = listView.ContainerFromItem(item) as ListViewItem;

            //    if (container != null)
            //    {
            //        // Create the MenuFlyout
            //        MenuFlyout menuFlyout = new MenuFlyout();

            //        // Add menu items to the MenuFlyout
            //        MenuFlyoutItem item1 = new MenuFlyoutItem { Text = "Refresh with 'Favorite' List" };
            //        item1.Click += MenuFlyoutItem_Click;

            //        MenuFlyoutItem item2 = new MenuFlyoutItem { Text = "Refresh with 'All' List" };
            //        item2.Click += MenuFlyoutItem_Click;

            //        menuFlyout.Items.Add(item1);
            //        menuFlyout.Items.Add(item2);

            //        // Show the MenuFlyout at the pointer position
            //        var point = e.GetPosition(container);
            //        menuFlyout.ShowAt(container, new FlyoutShowOptions { Position = point });
            //    }
            //}
        }

        private async void Click_Recover_Records(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            byte[] uniqueIdentifierFromButton = null;
            if (button?.DataContext is Model_CampPasswordManagerEnterprise_LandingPage dataContext)
            {
                uniqueIdentifierFromButton = dataContext.UniqueIdentifier;
            }

            Client_EncryptAndCompressedService hotEncryptAndCompressedService = new Client_EncryptAndCompressedService(2, null, null);

            Main_CampPasswordManagerEnterprise_Request_FromClient tempMain_CPMRequest_FromClient = new Main_CampPasswordManagerEnterprise_Request_FromClient
            {
                Main_Configurations_FromClientx = new Main_CampPasswordManagerEnterprise_Configurations_FromClient
                {
                    Main_AccountAccessRecoverySet_FromClientx = new Main_CampMember_AccountAccessRecoverySet_FromClient()
                },

                Main_DataModel_FromClientx = new Main_CampPasswordManagerEnterprise_DataModel_FromClient
                {
                    Model_RecoverRecordsx = new Model_CampPasswordManagerEnterprise_RecoverRecords
                    {
                        UniqueIdentifier = uniqueIdentifierFromButton
                    }
                },

                JobID = Guid.NewGuid()
            };

            if (App.actualConfiguration_CampMember.AccountStatus == 911)
            {
                AccountPINLockedDialog tempAccountPINLockedDialog = new AccountPINLockedDialog();
                await tempAccountPINLockedDialog.ShowPINLockedDialog(this);
            }
            else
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

                    if (App.actualConfiguration_CampMember.RecoverRecordPINRequirement)
                    {
                        PINGatewayDialog tempPINGatewayDialog = new PINGatewayDialog();
                        SecureString tempPINForVerification = await tempPINGatewayDialog.ShowPinConfirmationDialog(this);

                        if (tempPINForVerification == null)
                        {
                            GC.Collect();
                            GC.WaitForPendingFinalizers();
                            break;
                        }
                        else
                        {
                            Client_EncryptAndCompressedService hotEncryptAndCompressedService55 = new Client_EncryptAndCompressedService(1, null, null);

                            while (!hotEncryptAndCompressedService55.RSAReadiness)
                            {
                                await Task.Delay(50);
                            }

                            tempMain_CPMRequest_FromClient.Main_Configurations_FromClientx.Main_AccountAccessRecoverySet_FromClientx.Configuration_AccountRecovery_PINFromClient_Encryptedx = new Configuration_CampPasswordManagerEnterprise_AccountRecovery_PINFromClient_Encrypted
                            {
                                RecievedPin = await hotEncryptAndCompressedService55.OnlyEncrypt(
                                    SecureStringConverterMachine.IsSecureStringNullOrEmpty(tempPINForVerification)
                                        ? UnicodeReaderMachine.ConvertUnicodeStringToByteArray("      ")
                                        : await SecureStringConverterMachine.ConvertSecureStringToBytesAsync(tempPINForVerification))
                            };
                        }
                    }

                    byte[] pieceForAlter;
                    using (var stream = new MemoryStream())
                    {
                        Serializer.Serialize(stream, tempMain_CPMRequest_FromClient);
                        pieceForAlter = stream.ToArray();
                    }

                    try
                    {
                        byte[]? rawdata = null;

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
                            if (deserializedData == null || deserializedData.Configuration_CampMember_ServiceResultx == null)
                            {
                                Debug.WriteLine("SignalR response is empty");
                                GC.Collect();
                                GC.WaitForPendingFinalizers();
                                break;
                            }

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
                            else if (ByteArrayAndConversionMachine.ConvertByteArrayToBool(deserializedData.Configuration_CampMember_ServiceResultx.ServiceSuccessResult))
                            {
                                CPMListView.isChangesWereMadeOnAliveAllRecords = true;

                                CPMListView.isChangesWereMadeOnAliveFavoriteRecords = true;

                                CPMListView.isChangesWereMadeOnRecycledRecords = true;

                                dashboardListRecycleBin.RemoveAll(item => item.UniqueIdentifier.SequenceEqual(uniqueIdentifierFromButton));

                                ListViewPaggingCalledDeletionPoppulation.ItemsSource = null;
                                ListViewPaggingCalledDeletionPoppulation.ItemsSource = dashboardListRecycleBin;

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

                                if (App.actualConfiguration_CampMember.ReadRecordsPINRequirement)
                                {
                                    var tempPINMismatchedDialog = new PINMismatchedDialog();
                                    bool needTryAgain = await tempPINMismatchedDialog.ShowPinMisMatchedDialog(this);
                                    if (needTryAgain)
                                        isLoopWillNeedExistNow = false;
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
                        GC.Collect();
                        GC.WaitForPendingFinalizers();
                        break;
                    }
                }

            }
        }


        private async void Click_Permanently_delete_Records(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            byte[] uniqueIdentifierFromButton = null;
            if (button?.DataContext is Model_CampPasswordManagerEnterprise_LandingPage dataContext)
            {
                uniqueIdentifierFromButton = dataContext.UniqueIdentifier;
            }

            Client_EncryptAndCompressedService hotEncryptAndCompressedService = new Client_EncryptAndCompressedService(2, null, null);

            Main_CampPasswordManagerEnterprise_Request_FromClient tempMain_CPMRequest_FromClient = new Main_CampPasswordManagerEnterprise_Request_FromClient
            {
                Main_Configurations_FromClientx = new Main_CampPasswordManagerEnterprise_Configurations_FromClient
                {
                    Main_AccountAccessRecoverySet_FromClientx = new Main_CampMember_AccountAccessRecoverySet_FromClient()
                },

                Main_DataModel_FromClientx = new Main_CampPasswordManagerEnterprise_DataModel_FromClient
                {
                    Model_PermanentDeleteRecordsx = new Model_CampPasswordManagerEnterprise_PermanentDeleteRecords
                    {
                        UniqueIdentifier = uniqueIdentifierFromButton
                    }
                },

                JobID = Guid.NewGuid()
            };

            if (App.actualConfiguration_CampMember.AccountStatus == 911)
            {
                AccountPINLockedDialog tempAccountPINLockedDialog = new AccountPINLockedDialog();
                await tempAccountPINLockedDialog.ShowPINLockedDialog(this);
            }
            else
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

                    if (App.actualConfiguration_CampMember.PermanentDeleteRecordsPINRequirement)
                    {
                        PINGatewayDialog tempPINGatewayDialog = new PINGatewayDialog();
                        SecureString tempPINForVerification = await tempPINGatewayDialog.ShowPinConfirmationDialog(this);

                        if (tempPINForVerification == null)
                        {
                            GC.Collect();
                            GC.WaitForPendingFinalizers();
                            break;
                        }
                        else
                        {
                            Client_EncryptAndCompressedService hotEncryptAndCompressedService66 = new Client_EncryptAndCompressedService(1, null, null);

                            while (!hotEncryptAndCompressedService66.RSAReadiness)
                            {
                                await Task.Delay(50);
                            }

                            tempMain_CPMRequest_FromClient.Main_Configurations_FromClientx.Main_AccountAccessRecoverySet_FromClientx.Configuration_AccountRecovery_PINFromClient_Encryptedx = new Configuration_CampPasswordManagerEnterprise_AccountRecovery_PINFromClient_Encrypted
                            {
                                RecievedPin = await hotEncryptAndCompressedService66.OnlyEncrypt(
                                    SecureStringConverterMachine.IsSecureStringNullOrEmpty(tempPINForVerification)
                                    ? UnicodeReaderMachine.ConvertUnicodeStringToByteArray("      ")
                                    : await SecureStringConverterMachine.ConvertSecureStringToBytesAsync(tempPINForVerification))
                            };
                        }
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
                            if (deserializedData == null || deserializedData.Configuration_CampMember_ServiceResultx == null)
                            {
                                Debug.WriteLine("SignalR response is empty");
                                GC.Collect();
                                GC.WaitForPendingFinalizers();
                                break;
                            }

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
                            else if (ByteArrayAndConversionMachine.ConvertByteArrayToBool(deserializedData.Configuration_CampMember_ServiceResultx.ServiceSuccessResult))
                            {
                                CPMListView.isChangesWereMadeOnRecycledRecords = true;

                                dashboardListRecycleBin.RemoveAll(item => item.UniqueIdentifier.SequenceEqual(uniqueIdentifierFromButton));

                                ListViewPaggingCalledDeletionPoppulation.ItemsSource = null;
                                ListViewPaggingCalledDeletionPoppulation.ItemsSource = dashboardListRecycleBin;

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

                                if (App.actualConfiguration_CampMember.ReadRecordsPINRequirement)
                                {
                                    var tempPINMismatchedDialog = new PINMismatchedDialog();
                                    bool needTryAgain = await tempPINMismatchedDialog.ShowPinMisMatchedDialog(this);
                                    if (needTryAgain)
                                        isLoopWillNeedExistNow = false;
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
                        GC.Collect();
                        GC.WaitForPendingFinalizers();
                        break;
                    }
                }

            }
        }


        private async void FavoriteToggledButtonClicked(object sender, RoutedEventArgs e)
        {
            toggleButtonClickHandled = true;

            ToggleButton toggleButton = sender as ToggleButton;
            if (toggleButton == null)
            {
                toggleButtonClickHandled = false;
                return;
            }

            Model_CampPasswordManagerEnterprise_LandingPage item = toggleButton.DataContext as Model_CampPasswordManagerEnterprise_LandingPage;
            if (item == null)
            {
                toggleButtonClickHandled = false;
                return;
            }

            Client_EncryptAndCompressedService hotEncryptAndCompressedService = new Client_EncryptAndCompressedService(2, null, null);

            while (!hotEncryptAndCompressedService.RSAReadiness)
            {
                await Task.Delay(50);
            }

            Main_CampPasswordManagerEnterprise_Request_FromClient tempMain_CPMRequest_FromClient = new Main_CampPasswordManagerEnterprise_Request_FromClient
            {
                Main_Configurations_FromClientx = new Main_CampPasswordManagerEnterprise_Configurations_FromClient
                {
                    Main_AccountAccessRecoverySet_FromClientx = new Main_CampMember_AccountAccessRecoverySet_FromClient()
                },
                Main_DataModel_FromClientx = new Main_CampPasswordManagerEnterprise_DataModel_FromClient
                {
                    Model_MakeHotFavoritex = new Model_CampPasswordManagerEnterprise_MakeHotFavorite()
                },

                JobID = Guid.NewGuid()
            };

            tempMain_CPMRequest_FromClient.Main_DataModel_FromClientx.Model_MakeHotFavoritex.UniqueIdentifier = item.UniqueIdentifier;

            tempMain_CPMRequest_FromClient.Main_DataModel_FromClientx.Model_MakeHotFavoritex.FavoriteIndicator = await hotEncryptAndCompressedService.OnlyEncrypt(item.FavoriteIndicator ? UnicodeReaderMachine.ConvertUnicodeStringToByteArray("1") : UnicodeReaderMachine.ConvertUnicodeStringToByteArray("0"));



            if (App.actualConfiguration_CampMember.AccountStatus == 911)
            {
                var tempAccountPINLockedDialog = new AccountPINLockedDialog();
                await tempAccountPINLockedDialog.ShowPINLockedDialog(this);
                toggleButtonClickHandled = false;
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

                if (App.actualConfiguration_CampMember.MakeHotFavoritePINRequirement)
                {
                    PINGatewayDialog tempPINGatewayDialog = new PINGatewayDialog();
                    SecureString tempPINForVerification = await tempPINGatewayDialog.ShowPinConfirmationDialog(this);

                    if (tempPINForVerification == null)
                    {
                        GC.Collect();
                        GC.WaitForPendingFinalizers();
                        break;
                    }

                    Client_EncryptAndCompressedService hotEncryptAndCompressedService7 = new Client_EncryptAndCompressedService(1, null, null);
                    while (!hotEncryptAndCompressedService7.RSAReadiness)
                    {
                        await Task.Delay(50);
                    }

                    tempMain_CPMRequest_FromClient.Main_Configurations_FromClientx.Main_AccountAccessRecoverySet_FromClientx.Configuration_AccountRecovery_PINFromClient_Encryptedx = new Configuration_CampPasswordManagerEnterprise_AccountRecovery_PINFromClient_Encrypted
                    {
                        RecievedPin = await hotEncryptAndCompressedService7.OnlyEncrypt(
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
                            isLoopWillNeedExistNow = true;
                            Debug.WriteLine("Successful");
                        }
                        else
                        {
                            if (deserializedData.Configuration_CampMember_ServiceResultx.KeyAccessIsExpired != null &&
                                ByteArrayAndConversionMachine.ConvertByteArrayToBool(deserializedData.Configuration_CampMember_ServiceResultx.KeyAccessIsExpired))
                            {
                                var tempKeyIsExpiredAndRequiredRestart = new KeyIsExpiredAndRequiredRestart();
                                await tempKeyIsExpiredAndRequiredRestart.ShowSessionExpiredDialog(this);
                            }

                            if (App.actualConfiguration_CampMember.MakeHotFavoritePINRequirement)
                            {
                                var tempPINMismatchedDialog = new PINMismatchedDialog();
                                bool needTryAgain = await tempPINMismatchedDialog.ShowPinMisMatchedDialog(this);
                                if (!needTryAgain)
                                {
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
                    toggleButtonClickHandled = false;

                    Debug.WriteLine("An error occurred: " + ex.Message);
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    break;
                }
            }


            toggleButtonClickHandled = false;
        }


    }

    // Custom comparer to ensure numbers come first, then A-Z
    public class CustomProviderNameComparer : System.Collections.Generic.IComparer<string>
    {
        public int Compare(string x, string y)
        {
            bool xIsNumber = char.IsDigit(x.FirstOrDefault());
            bool yIsNumber = char.IsDigit(y.FirstOrDefault());

            if (xIsNumber && !yIsNumber) return -1;
            if (!xIsNumber && yIsNumber) return 1;

            return string.Compare(x, y, System.StringComparison.OrdinalIgnoreCase);
        }
    }
}
