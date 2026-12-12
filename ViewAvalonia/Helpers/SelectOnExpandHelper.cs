using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace ViewAvalonia.Helpers;

/// <summary>
/// Делает элемент ListBox выбранным, когда пользователь РАСКРЫВАЕТ любой Expander внутри него.
/// Скрытие Expander'а выбор не меняет, как и клики по полям ввода, кнопкам и прочему содержимому.
/// </summary>
public static class SelectOnExpandHelper
{
    /// <param name="view">Контрол, лежащий в шаблоне элемента ListBox (например, ProblemView).</param>
    public static void Attach(Control view)
    {
        // Tunnel: обработчик срабатывает раньше, чем заголовок Expander'а переключится.
        // handledEventsToo: ToggleButton заголовка помечает событие как обработанное, нам оно всё равно нужно.
        view.AddHandler(InputElement.PointerPressedEvent, OnPointerPressed, RoutingStrategies.Tunnel,
            handledEventsToo: true);
        view.AddHandler(InputElement.KeyDownEvent, OnKeyDown, RoutingStrategies.Tunnel, handledEventsToo: true);
    }

    private static void OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (sender is Control view
            && e.GetCurrentPoint(view).Properties.IsLeftButtonPressed
            && IsHeaderOfCollapsedExpander(e.Source, view))
            SelectInList(view);
    }

    private static void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (sender is Control view
            && (e.Key == Key.Space || e.Key == Key.Enter)
            && IsHeaderOfCollapsedExpander(e.Source, view))
            SelectInList(view);
    }

    /// <summary>
    /// true, если источник события - заголовок свёрнутого Expander'а (то есть нажатие его раскроет).
    /// </summary>
    private static bool IsHeaderOfCollapsedExpander(object? source, Control view)
    {
        for (var visual = source as Visual; visual is not null && !ReferenceEquals(visual, view);
             visual = visual.GetVisualParent())
        {
            // Заголовок Expander'а в теме - это ToggleButton из шаблона Expander'а.
            // Проверяем его первым: ToggleButton является Button'ом.
            if (visual is ToggleButton toggle)
                return toggle.TemplatedParent is Expander { IsExpanded: false };

            // Клик по полю или кнопке внутри заголовка (например, имя шкалы) раскрытием не является.
            if (visual is TextBox or Button)
                return false;
        }

        return false;
    }

    private static void SelectInList(Control view)
    {
        // Контрол лежит в шаблоне элемента ListBox, поэтому ListBoxItem - его предок в визуальном дереве
        if (view.FindAncestorOfType<ListBoxItem>() is { IsSelected: false } item)
            item.IsSelected = true;
    }
}