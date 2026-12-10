using Services.WindowServices;
using ViewAvalonia.Views;
using ViewModels.PlotViewModels;

namespace ViewAvalonia.Services;

public class AvaloniaWindowService : IWindowService
{
    public void ShowSolutionWindow(object vm)
    {
        if (vm is not SolutionPlotViewModel solutionPlotViewModel)
            return;

        var win = new SolutionWindow
        {
            DataContext = solutionPlotViewModel
        };

        solutionPlotViewModel.SetPlot(win.SolutionPlot);
        win.Show();
    }
}
