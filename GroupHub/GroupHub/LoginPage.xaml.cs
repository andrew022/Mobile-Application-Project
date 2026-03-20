using AppProject.DTOs;
using AppProject.Services;
using System.Diagnostics;
using System.Text.Json;

namespace GroupHub;

public partial class LoginPage : ContentPage
{
	public LoginPage()
	{
		InitializeComponent();
        Shell.SetNavBarIsVisible(this, false);
        Shell.Current.FlyoutIsPresented = false;
        Shell.SetFlyoutBehavior(this, FlyoutBehavior.Disabled);
    }

    private readonly AuthService _authService = new AuthService();
    private async void OnRegisterTapped(object sender, EventArgs e)
    {
        try
        {
            await Navigation.PushAsync(new MainPage());
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Navigation Error", $"An error occurred while navigating to the Register Page: {ex.Message}", "OK");
        }
    }

    private async void OnLoginButtonClicked(object sender, EventArgs e)
    {
            try
            {
                var dto = new LoginDto // creates login dto object
                {
                    userNameOrEmail = UsernameEmailEntry.Text,
                    password = PasswordEntry.Text
                };

                var (auth, error) = await _authService.LoginAsync(dto); // calls login service

            if (error != null)
                {
                    await DisplayAlertAsync("Login Failed", error, "OK");
                    return;
                }
                Debug.WriteLine($"Token: {auth!.token}");
                Debug.WriteLine(JsonSerializer.Serialize(auth.user));
                await DisplayAlertAsync("Login Successful", "You have been logged in successfully.", "OK");
                await Shell.Current.GoToAsync($"//{nameof(HomePage)}");
        }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Login Error", $"An error occurred during login: {ex.Message}", "OK");
            }
    }
}