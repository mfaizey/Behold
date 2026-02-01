using System.Collections.ObjectModel;
using System.ComponentModel;

namespace Behold.Pages;

public partial class OnboardingPage : ContentPage
{
    private readonly ObservableCollection<FloatingFragment> _fragments;
    private bool _isAnimating = false;

    public OnboardingPage()
    {
        InitializeComponent();
        _fragments = new ObservableCollection<FloatingFragment>();
        CreateFloatingFragments();
        StartAnimationSequence();
    }

    private void CreateFloatingFragments()
    {
        // Create floating fragments like in your animation
        for (int i = 0; i < 15; i++)
        {
            var fragment = new FloatingFragment
            {
                X = new Random().Next(0, 400),
                Y = new Random().Next(0, 800),
                Rotation = new Random().Next(0, 360),
                Scale = (float)(0.3 + new Random().NextDouble() * 0.7),
                Opacity = (float)(0.1 + new Random().NextDouble() * 0.3)
            };
            _fragments.Add(fragment);
        }
    }

    private async void StartAnimationSequence()
    {
        if (_isAnimating) return;
        _isAnimating = true;

        try
        {
            // Phase 1: Opening with floating fragments
            await AnimateOpening();
            
            // Phase 2: Fragments come together, show daily verse
            await AnimateDailyVerse();
            
            // Phase 3: Show programs section
            await AnimatePrograms();
            
            // Phase 4: Final message
            await AnimateFinalMessage();
            
            // Phase 5: Closing message
            await AnimateClosing();
        }
        finally
        {
            _isAnimating = false;
        }
    }

    private async Task AnimateOpening()
    {
        // Show opening text with fade in
        await OpeningText.FadeTo(1, 2000);
        await Task.Delay(2000);
        
        // Animate floating fragments
        await AnimateFragments();
    }

    private async Task AnimateDailyVerse()
    {
        // Fade out opening text
        await OpeningText.FadeTo(0, 1000);
        
        // Bring fragments together (simulate with opacity changes)
        await AnimateFragmentsComingTogether();
        
        // Show daily verse section
        await DailyVerseFrame.FadeTo(1, 1500);
        await DailyVerseFrame.ScaleTo(1, 1500);
    }

    private async Task AnimatePrograms()
    {
        // Fade out daily verse
        await DailyVerseFrame.FadeTo(0, 1000);
        
        // Show programs section
        await ProgramsFrame.FadeTo(1, 1500);
        await ProgramsFrame.ScaleTo(1, 1500);
        await Task.Delay(2000);
    }

    private async Task AnimateFinalMessage()
    {
        // Fade out programs
        await ProgramsFrame.FadeTo(0, 1000);
        
        // Show final message
        await FinalMessage.FadeTo(1, 1500);
        await Task.Delay(2000);
    }

    private async Task AnimateClosing()
    {
        // Fade out final message
        await FinalMessage.FadeTo(0, 1000);
        
        // Show closing message
        await ClosingMessage.FadeTo(1, 1500);
        await Task.Delay(2000);
        
        // Show get started button
        await GetStartedButton.FadeTo(1, 1000);
    }

    private async Task AnimateFragments()
    {
        // Animate floating fragments
        var tasks = new List<Task>();
        foreach (var fragment in _fragments)
        {
            tasks.Add(AnimateFragment(fragment));
        }
        await Task.WhenAll(tasks);
    }

    private async Task AnimateFragment(FloatingFragment fragment)
    {
        // Create floating animation for each fragment
        var random = new Random();
        var duration = random.Next(2000, 4000);
        
        // Random movement
        var newX = random.Next(0, 400);
        var newY = random.Next(0, 800);
        var newRotation = random.Next(0, 360);
        
        // This would animate the fragment's position, rotation, and opacity
        // For now, we'll simulate with delays
        await Task.Delay(duration);
    }

    private async Task AnimateFragmentsComingTogether()
    {
        // Simulate fragments coming together by fading them out
        // In a real implementation, you'd animate their positions to converge
        await Task.Delay(1500);
    }

    private async void OnGetStartedClicked(object? sender, EventArgs e)
    {
        // Mark onboarding as completed
        Preferences.Set("HasCompletedOnboarding", true);
        
        // Navigate to main app
        await Navigation.PushModalAsync(new AppShell());
    }
}

public class FloatingFragment : INotifyPropertyChanged
{
    private double _x;
    private double _y;
    private double _rotation;
    private double _scale = 1.0;
    private double _opacity = 1.0;

    public double X
    {
        get => _x;
        set
        {
            _x = value;
            OnPropertyChanged();
        }
    }

    public double Y
    {
        get => _y;
        set
        {
            _y = value;
            OnPropertyChanged();
        }
    }

    public double Rotation
    {
        get => _rotation;
        set
        {
            _rotation = value;
            OnPropertyChanged();
        }
    }

    public double Scale
    {
        get => _scale;
        set
        {
            _scale = value;
            OnPropertyChanged();
        }
    }

    public double Opacity
    {
        get => _opacity;
        set
        {
            _opacity = value;
            OnPropertyChanged();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}