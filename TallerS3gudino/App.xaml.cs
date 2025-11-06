namespace TallerS3gudino;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
	    var window = new Window(new NavigationPage(new AppShell()));
	    return window;
	}
}