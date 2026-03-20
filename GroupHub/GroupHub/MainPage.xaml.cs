using AppProject.DTOs;
using AppProject.Services;
using Microsoft.Maui.Controls.Platform;

namespace GroupHub
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
            Shell.SetNavBarIsVisible(this, false);
            Shell.Current.FlyoutIsPresented = false;
            Shell.SetFlyoutBehavior(this, FlyoutBehavior.Disabled);
        }

        private readonly AuthService _auth = new AuthService(); // initialize auth service

        private async void OnLoginTapped(object sender, EventArgs e)
        {
            try
            {
                await Navigation.PushAsync(new LoginPage());
            } 
            catch (Exception ex)
            {
                await DisplayAlertAsync("Navigation Error", $"An error occurred while navigating to the Login Page: {ex.Message}", "OK");
            }
        }

        private async void OnRegisterClicked(object sender, EventArgs e)
        {
            if (UsernameEntry.Text == null || EmailEntry.Text == null || PasswordEntry.Text == null || VerifyPasswordEntry.Text == null)
            {
                RegisterButton.IsEnabled = false;
            }
            else
            {
                RegisterButton.IsEnabled = true;
                try
                {
                    if (PasswordEntry.Text != VerifyPasswordEntry.Text)
                    {
                        await DisplayAlertAsync("Registration Error", "Passwords do not match.", "OK");
                        return;
                    }
                    if (PasswordEntry.Text.Length < 8)
                    {
                        await DisplayAlertAsync("Registration Error", "Password must be at least 8 characters long.", "OK");
                        return;
                    }
                    if (PasswordEntry.Text.All(char.IsDigit))
                    {
                        await DisplayAlertAsync("Registration Error", "Password must contain a letter.", "OK");
                        return;
                    }
                    if (PasswordEntry.Text.All(char.IsLetter))
                    {
                        await DisplayAlertAsync("Registration Error", "Password must contain a number.", "OK");
                        return;
                    }
                    var dto = new RegisterDto // creates register dto object
                    {
                        userName = UsernameEntry.Text,
                        email = EmailEntry.Text,
                        password = PasswordEntry.Text
                    };

                    var (user, error) = await _auth.RegisterAsync(dto); // calls register service

                    if (error != null)
                    {
                        await DisplayAlertAsync("Registration Error", error, "OK");
                        return;
                    }

                    await DisplayAlertAsync("Success", $"Welcome, {user.userName}! Your account has been created.", "OK");


                }
                catch (Exception ex)
                {
                    await DisplayAlertAsync("Registration Error", $"An unexpected error occurred: {ex.Message}", "OK");
                }
            } 
        }
    }
}
