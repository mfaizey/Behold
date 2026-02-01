namespace Behold.Pages;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();
        LoadSettings();
    }

    private void LoadSettings()
    {
        // In a real app, you would load these from user preferences
        DailyReminderSwitch.IsToggled = true;
        ProgramReminderSwitch.IsToggled = false;
        DarkModeSwitch.IsToggled = false;
        LargeTextSwitch.IsToggled = false;
    }

    private void OnRateAppClicked(object? sender, EventArgs e)
    {
        DisplayAlert("Rate App", "Thank you for using Behold! Please rate us on the App Store.", "OK");
    }

    private void OnContactUsClicked(object? sender, EventArgs e)
    {
        DisplayAlert("Contact Us", "We'd love to hear from you!\n\nEmail: support@beholdapp.com\nWebsite: www.beholdapp.com", "OK");
    }

    private void OnPrivacyPolicyClicked(object? sender, EventArgs e)
    {
        DisplayAlert("Privacy Policy", "Your privacy is important to us. We don't collect personal data and all verses are stored locally on your device.", "OK");
    }

    private async void OnResetOnboardingClicked(object? sender, EventArgs e)
    {
        var result = await DisplayAlert("Reset Onboarding", "This will reset the onboarding flow. You'll see the welcome screens again on next app launch. Continue?", "Yes", "Cancel");
        
        if (result)
        {
            Preferences.Remove("HasCompletedOnboarding");
            await DisplayAlert("Reset Complete", "Onboarding has been reset. Please restart the app to see the welcome screens.", "OK");
        }
    }
}
