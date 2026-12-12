using Avalonia.Controls;
using ViewAvalonia.Helpers;

namespace ViewAvalonia.UserControls.ProblemUserControls;

public partial class ProblemView : UserControl
{
    public ProblemView()
    {
        InitializeComponent();

        // Раскрытие любого Expander'а внутри проблемы делает её выбранной в списке
        SelectOnExpandHelper.Attach(this);
    }
}
