using Behold.Services;

namespace Behold.Pages;

public partial class DailyGuidancePage : ContentPage
{
    private readonly VerseService _verseService;
    private QuranVerse _currentVerse = null!;

    public DailyGuidancePage()
    {
        InitializeComponent();
        _verseService = new VerseService();
        LoadRandomVerse();
    }

    private void LoadRandomVerse()
    {
        _currentVerse = _verseService.GetRandomVerse();
        UpdateVerseDisplay();
    }

    private void UpdateVerseDisplay()
    {
        ArabicTextLabel.Text = _currentVerse.ArabicText;
        TranslationLabel.Text = _currentVerse.Translation;
        ReferenceLabel.Text = _currentVerse.Reference;
        CategoryLabel.Text = _currentVerse.Category;
    }

    private void OnNewVerseClicked(object? sender, EventArgs e)
    {
        LoadRandomVerse();
    }

    private void OnShareClicked(object? sender, EventArgs e)
    {
        var shareText = $"\"{_currentVerse.Translation}\"\n\n{_currentVerse.Reference}\n\nShared from Behold - Your companion through the Quran's timeless wisdom";
        
        // In a real app, you would use the Share API here
        DisplayAlert("Share Verse", shareText, "OK");
    }

    private void OnBookmarkClicked(object? sender, EventArgs e)
    {
        _currentVerse.IsBookmarked = !_currentVerse.IsBookmarked;
        var message = _currentVerse.IsBookmarked ? "Verse bookmarked!" : "Bookmark removed!";
        DisplayAlert("Bookmark", message, "OK");
    }
}

