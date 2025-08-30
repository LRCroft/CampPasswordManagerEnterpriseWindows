using CroftTeamsWinUITemplate.Models;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CampPasswordManagerEnterprise.Pages
{
    public sealed partial class TitleBar1 : Page
    {
        MainWindow mainWindow0;

        public static TitleBar1 TitleBar1Location;

        public TitleBar1()
        {
            this.InitializeComponent();


            TitleBar1Location = this;



            FavoriteButtonLocation.Foreground = new SolidColorBrush(Colors.Black);







            if (App.scaling >= 115 && App.scaling <= 125)
            {

            }
            else if (App.scaling >= 126 && App.scaling <= 150)
            {

            }
            else if (App.scaling >= 151 && App.scaling <= 175)
            {

            }
            else if (App.scaling >= 176 && App.scaling <= 200)
            {

            }
            else if (App.scaling >= 201 && App.scaling <= 225)
            {
                AddButtonLocation.MinWidth = 0;
                AddButtonLocation.Width = 50;
                AddButtonLocation.Margin = new Thickness(375, 0, 0, 0);

                FavoriteButtonLocation.MinWidth = 0;
                FavoriteButtonLocation.Width = 50;
                FavoriteButtonLocation.Margin = new Thickness(430, 0, 0, 0);

                RefreshButtonLocation.MinWidth = 0;
                RefreshButtonLocation.Width = 50;
                RefreshButtonLocation.Margin = new Thickness(485, 0, 0, 0);

                DeleteButtonLocation.MinWidth = 0;
                DeleteButtonLocation.Width = 50;
            }
            else if (App.scaling >= 226 && App.scaling <= 250)
            {
                AddButtonLocation.MinWidth = 0;
                AddButtonLocation.Width = 50;
                AddButtonLocation.Margin = new Thickness(375, 0, 0, 0);

                FavoriteButtonLocation.MinWidth = 0;
                FavoriteButtonLocation.Width = 50;
                FavoriteButtonLocation.Margin = new Thickness(430, 0, 0, 0);

                RefreshButtonLocation.MinWidth = 0;
                RefreshButtonLocation.Width = 50;
                RefreshButtonLocation.Margin = new Thickness(485, 0, 0, 0);

                DeleteButtonLocation.MinWidth = 0;
                DeleteButtonLocation.Width = 50;
                DeleteButtonLocation.Margin = new Thickness(0, 0, 40, 0);
            }
            else if (App.scaling >= 251)
            {

            }

            PlayEntranceAnimation();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            if (e.Parameter is MainWindow main)
            {
                mainWindow0 = main;
            }
        }

        private async void PlayEntranceAnimation()
        {

            TitleBarLocation1.Visibility = Visibility.Visible;

            // Create a translation animation (top to bottom) with easing
            DoubleAnimation translateAnimation = new DoubleAnimation
            {
                From = -200, // Slide from above the screen (-200) to the original position (0)
                To = 0,
                Duration = new Duration(TimeSpan.FromSeconds(1.4)),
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

            await Task.Delay(1000);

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

            await Task.Delay(1000);
        }




        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainWindow.isFrameAnimatingOrAboutToAnimating == true)
            {

            }
            else
            {
                //mainWindow0.DimMainWindowBackground();

                if (MainWindow.isAllowedToStartUsingAProgram)
                {
                    AddButton_ClickAnimation();

                    mainWindow0.MakeContentViewFrame0PlayExistAnimation();
                    mainWindow0.MakeContentViewFrame1PlayExistAnimation();
                    mainWindow0.MakeContentViewFrame2PlayExistAnimation();

                    Configuration_CampPasswordManagerEnterprise_AddPasswordMode tempConfiguration_AddPasswordMode = new Configuration_CampPasswordManagerEnterprise_AddPasswordMode
                    {
                        callerFrame = mainWindow0,
                    };
                    mainWindow0.PublicContentViewFrame(tempConfiguration_AddPasswordMode);
                }
            }
        }

        public async void AddButton_ClickAnimation()
        {
            AddButtonLocation.Label = ".";
            await Task.Delay(700);
            AddButtonLocation.Label = "..";
            await Task.Delay(700);
            AddButtonLocation.Label = "...";
            await Task.Delay(700);
            AddButtonLocation.Label = "Add";
        }

        private async void Favorite_Clicked(object sender, RoutedEventArgs e)
        {
            Favorite_Click_PressedVisualManipulatin();

            if (MainWindow.isFrameAnimatingOrAboutToAnimating == true)
            {

            }
            else
            {
                //mainWindow0.DimMainWindowBackground();

                if (MainWindow.isAllowedToStartUsingAProgram)
                {
                    Favorite_ClickedAnimation();

                    mainWindow0.MakeContentViewFrame0PlayExistAnimation();
                    mainWindow0.MakeContentViewFrame1PlayExistAnimation();
                    mainWindow0.MakeContentViewFrame2PlayExistAnimation();

                    Configuration_CampPasswordManagerEnterprise_FetchingFeedMode tempConfiguration_FetchingFeedMode = new Configuration_CampPasswordManagerEnterprise_FetchingFeedMode
                    {
                        fetchingMode = 1,
                        callerFrame = mainWindow0
                    };
                    await mainWindow0.PublicListView(tempConfiguration_FetchingFeedMode);
                }
            }
        }

        public async void Favorite_ClickedAnimation()
        {
            FavoriteButtonLocation.Label = ".";
            await Task.Delay(700);
            FavoriteButtonLocation.Label = "..";
            await Task.Delay(700);
            FavoriteButtonLocation.Label = "...";
            await Task.Delay(700);
            FavoriteButtonLocation.Label = "Favorite";
        }

        public async void Favorite_Click_PressedVisualManipulatin()
        {
            FavoriteButtonLocation.Foreground = new SolidColorBrush(Colors.Black);

            RefreshButtonLocation.Foreground = new SolidColorBrush(Colors.White);
        }

        private async void Refresh_Clicked(object sender, RoutedEventArgs e)
        {
            Refresh_Click_PressedVisualManipulatin();

            if (MainWindow.isFrameAnimatingOrAboutToAnimating == true)
            {

            }
            else
            {
                //mainWindow0.DimMainWindowBackground();

                if (MainWindow.isAllowedToStartUsingAProgram)
                {
                    Refresh_ClickedAnimation();

                    mainWindow0.MakeContentViewFrame0PlayExistAnimation();
                    mainWindow0.MakeContentViewFrame1PlayExistAnimation();
                    mainWindow0.MakeContentViewFrame2PlayExistAnimation();

                    Configuration_CampPasswordManagerEnterprise_FetchingFeedMode tempConfiguration_FetchingFeedMode = new Configuration_CampPasswordManagerEnterprise_FetchingFeedMode
                    {
                        fetchingMode = 0,
                        callerFrame = mainWindow0
                    };
                    await mainWindow0.PublicListView(tempConfiguration_FetchingFeedMode);
                }
            }
        }

        public async void Refresh_ClickedAnimation()
        {
            RefreshButtonLocation.Label = ".";
            await Task.Delay(700);
            RefreshButtonLocation.Label = "..";
            await Task.Delay(700);
            RefreshButtonLocation.Label = "...";
            await Task.Delay(700);
            RefreshButtonLocation.Label = "All";
        }

        public async void Refresh_Click_PressedVisualManipulatin()
        {
            FavoriteButtonLocation.Foreground = new SolidColorBrush(Colors.White);

            RefreshButtonLocation.Foreground = new SolidColorBrush(Colors.Black);
        }

        //RecycleBin
        private async void Recycle_Bin_Clicked(object sender, RoutedEventArgs e)
        {
            if (MainWindow.isFrameAnimatingOrAboutToAnimating == true)
            {

            }
            else
            {
                //mainWindow0.DimMainWindowBackground();

                if (MainWindow.isAllowedToStartUsingAProgram)
                {
                    Recycle_Bin_ClickedAnimation();

                    mainWindow0.MakeContentViewFrame1PlayExistAnimation();
                    mainWindow0.MakeContentViewFrame0PlayExistAnimation();

                    Configuration_CampPasswordManagerEnterprise_FetchingFeedMode tempConfiguration_FetchingFeedMode = new Configuration_CampPasswordManagerEnterprise_FetchingFeedMode
                    {
                        fetchingMode = 2,
                        callerFrame = mainWindow0
                    };

                    await mainWindow0.PublicListView(tempConfiguration_FetchingFeedMode);
                }
            }
        }

        public async void Recycle_Bin_ClickedAnimation()
        {
            DeleteButtonLocation.Label = ".";
            await Task.Delay(1000);
            DeleteButtonLocation.Label = "..";
            await Task.Delay(1000);
            DeleteButtonLocation.Label = "...";
            await Task.Delay(1000);
            DeleteButtonLocation.Label = "Deleted Items";
        }


        public void CallMainWindowPublicNavigationContentViewFrame(dynamic configuration)
        {
            mainWindow0.PublicContentViewFrame(configuration);
        }



        private void SearchBox_KeyUp(object sender, KeyRoutedEventArgs e)
        {
            var textBox = (TextBox)sender;
            string searchText = textBox.Text;

            mainWindow0.PublicSearchBox(searchText);

        }
    }
}
