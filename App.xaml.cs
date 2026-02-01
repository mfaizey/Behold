using Behold.Pages;

namespace Behold;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		// Check if user has completed onboarding
		var hasCompletedOnboarding = Preferences.Get("HasCompletedOnboarding", false);
		
		if (hasCompletedOnboarding)
		{
			// User has completed onboarding, show main app
			return new Window(new AppShell());
		}
		else
		{
			// First time user, show onboarding
			return new Window(new OnboardingPage());
		}
	}
}