using Behold.Services;
using Behold.Pages;

namespace Behold;

public partial class MainPage : ContentPage
{
	private readonly VerseService _verseService;
	private QuranVerse _currentVerse = null!;

	public MainPage()
	{
		InitializeComponent();
		_verseService = new VerseService();
		LoadDailyVerse();
	}

	private void LoadDailyVerse()
	{
		_currentVerse = _verseService.GetDailyVerse();
		DailyVerseText.Text = _currentVerse.ArabicText;
		DailyVerseTranslation.Text = _currentVerse.Translation;
		DailyVerseReference.Text = _currentVerse.Reference;
	}

	private async void OnProgramsClicked(object? sender, EventArgs e)
	{
		await Navigation.PushAsync(new ProgramsPage());
	}

	private void OnShareClicked(object? sender, EventArgs e)
	{
		var shareText = $"\"{_currentVerse.Translation}\"\n\n{_currentVerse.Reference}\n\nShared from Behold - Your companion through the Quran's timeless wisdom";
		
		// In a real app, you would use the Share API here
		DisplayAlert("Share Verse", shareText, "OK");
	}

	private async void OnViewAllClicked(object? sender, EventArgs e)
	{
		await Navigation.PushAsync(new AllVersesPage());
	}

	private async void OnSettingsClicked(object? sender, EventArgs e)
	{
		await Navigation.PushAsync(new SettingsPage());
	}
}
