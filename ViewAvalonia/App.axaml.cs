using System.Globalization;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Services.ProblemFactories;
using Services.ScriptCompilers;
using ViewAvalonia.Services;
using ViewAvalonia.Views;
using ViewModels;

namespace ViewAvalonia;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var culture = new CultureInfo("en-US");
            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.CurrentCulture = culture;

            var windowService = new AvaloniaWindowService();
            var fileDialog = new AvaloniaFileDialogService(() => desktop.MainWindow);
            var compiler = new CSharpScriptingCompiler();
            var problemFactory = new ProblemFactory();

            var mainVm = new MainWindowViewModel(
                windowService,
                compiler,
                problemFactory,
                fileDialog);

            desktop.MainWindow = new MainWindow(mainVm);
        }

        base.OnFrameworkInitializationCompleted();
    }
}