using Bloomreach.View;
using Bloomreach;

namespace ExampleApp;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();

		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			})
            .ConfigureMauiHandlers(handlers =>
            {
				handlers.AddHandler(typeof(InAppContentBlockPlaceholder), typeof(InAppContentBlockPlaceholderHandler));
            }); 
        return builder.Build();
	}
}
