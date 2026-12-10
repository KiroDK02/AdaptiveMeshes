using Avalonia.Controls;
using ViewModels;

namespace ViewAvalonia.Views;

public partial class MainWindow : Window
{
    // Нужен только для XAML-превьюера
    public MainWindow()
    {
        InitializeComponent();
    }

    public MainWindow(MainWindowViewModel vm) : this()
    {
        DataContext = vm;
        vm.MeshPlotViewModel.SetWpfPlot(MainMeshPlot);

        Loaded += (sender, args) =>
        {
            MainMeshPlot.UserInputProcessor.DoubleLeftClickBenchmark(false);
            MainMeshPlot.Plot.Axes.SquareUnits();
        };
    }
}
