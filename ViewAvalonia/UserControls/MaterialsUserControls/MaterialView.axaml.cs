using Avalonia.Controls;
using ViewAvalonia.Helpers;

namespace ViewAvalonia.UserControls.MaterialsUserControls;

public partial class MaterialView : UserControl
{
    public MaterialView()
    {
        InitializeComponent();

        // Раскрытие любого Expander'а внутри материала делает его выбранным в списке
        SelectOnExpandHelper.Attach(this);
    }
}
