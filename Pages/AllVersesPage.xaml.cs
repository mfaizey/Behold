using Behold.Services;
using System.Collections.ObjectModel;
using System.Linq;

namespace Behold.Pages;

public partial class AllVersesPage : ContentPage
{
    private readonly VerseService _verseService;
    private ObservableCollection<QuranVerse> _allVerses;
    private ObservableCollection<string> _categories;

    public AllVersesPage()
    {
        InitializeComponent();
        _verseService = new VerseService();
        _allVerses = new ObservableCollection<QuranVerse>(_verseService.GetAllVerses());
        _categories = new ObservableCollection<string>(_verseService.GetCategories());
        
        BindingContext = this;
        VersesCollection.ItemsSource = _allVerses;
        CategoryCollection.ItemsSource = _categories;
    }

    public ObservableCollection<QuranVerse> Verses => _allVerses;
    public ObservableCollection<string> Categories => _categories;

    private void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        var searchText = e.NewTextValue?.ToLower() ?? string.Empty;
        
        if (string.IsNullOrWhiteSpace(searchText))
        {
            VersesCollection.ItemsSource = _allVerses;
        }
        else
        {
            var filteredVerses = _allVerses.Where(v => 
                v.ArabicText.ToLower().Contains(searchText) ||
                v.Translation.ToLower().Contains(searchText) ||
                v.Reference.ToLower().Contains(searchText) ||
                v.Category.ToLower().Contains(searchText)
            ).ToList();
            
            VersesCollection.ItemsSource = new ObservableCollection<QuranVerse>(filteredVerses);
        }
    }

    private void OnShareVerseClicked(object? sender, EventArgs e)
    {
        if (sender is Button button && button.BindingContext is QuranVerse verse)
        {
            var shareText = $"\"{verse.Translation}\"\n\n{verse.Reference}\n\nShared from Behold - Your companion through the Quran's timeless wisdom";
            DisplayAlert("Share Verse", shareText, "OK");
        }
    }

    private void OnBookmarkVerseClicked(object? sender, EventArgs e)
    {
        if (sender is Button button && button.BindingContext is QuranVerse verse)
        {
            verse.IsBookmarked = !verse.IsBookmarked;
            var message = verse.IsBookmarked ? "Verse bookmarked!" : "Bookmark removed!";
            DisplayAlert("Bookmark", message, "OK");
        }
    }
}
