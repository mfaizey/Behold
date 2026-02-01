namespace Behold.Pages;

public partial class ProgramsPage : ContentPage
{
    public ProgramsPage()
    {
        InitializeComponent();
    }

    private void OnPurposeJourneyClicked(object? sender, EventArgs e)
    {
        DisplayAlert("Purpose Journey", "This 7-day program will help you discover your life's purpose through Quranic wisdom. Each day includes:\n\n• A meaningful verse\n• Reflection questions\n• Action steps\n• Progress tracking\n\nComing soon!", "OK");
    }

    private void OnPeaceProgramClicked(object? sender, EventArgs e)
    {
        DisplayAlert("Peace Program", "Find inner peace through this guided program featuring:\n\n• Verses of comfort and guidance\n• Daily meditation practices\n• Stress-relief techniques\n• Spiritual reflection\n\nComing soon!", "OK");
    }

    private void OnGratitudeProgramClicked(object? sender, EventArgs e)
    {
        DisplayAlert("Gratitude Program", "Develop a grateful heart with this program that includes:\n\n• Daily gratitude verses\n• Reflection exercises\n• Thankfulness practices\n• Contentment building\n\nComing soon!", "OK");
    }
}
