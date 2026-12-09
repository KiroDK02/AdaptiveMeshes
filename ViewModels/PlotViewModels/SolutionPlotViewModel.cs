using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using Core.Solution.Interfaces;
using Core.Vectors;
using ScottPlot;
using ScottPlot.Panels;
using ScottPlot.Plottables;

namespace ViewModels.PlotViewModels;

// TODO: Добавить квадро дерево, без него отрисовка долгая
public partial class SolutionPlotViewModel : ObservableObject
{
    private IPlotControl? _plotControl;
    private ISolution? _solution;
    private ColorBar? _colorBar;
    private Heatmap? _heatmap;
    private List<LinePlot>? _isolineLines;
    private List<IsolinesAlgorithms.IsolineSegment>? _isolineSegments;
    private double _isolineMin;
    private double _isolineMax;

    [ObservableProperty] private int _gridSize = 500;
    [ObservableProperty] private int _isolineLevelCount = 10;
    [ObservableProperty] private bool _showColorMap = true;
    [ObservableProperty] private bool _showIsolines = false;

    public void SetPlot(IPlotControl plotControl) => _plotControl = plotControl;

    public void SetSolution(ISolution solution) => _solution = solution;

    public void DrawSolution()
    {
        if (_plotControl is null || _solution is null)
            return;

        _plotControl.Plot.Clear();

        _heatmap = null;
        _colorBar = null;
        _isolineLines = null;
        _isolineSegments = null;

        DrawColorMap();
        ComputeIsolines();
        DrawIsolines();

        // Убедитесь, что метод расширения DrawElements также принимает IPlotControl или Plot
        _plotControl.DrawElements(_solution.Mesh, null);

        _plotControl.Plot.Axes.AutoScale();
        _plotControl.Refresh();
    }

    partial void OnShowColorMapChanged(bool value)
    {
        if (_plotControl is null || _heatmap is null)
            return;

        _heatmap.IsVisible = value;
        if (_colorBar is not null)
            _colorBar.IsVisible = value;

        _plotControl.Refresh();
    }

    partial void OnShowIsolinesChanged(bool value)
    {
        if (_plotControl is null || _isolineLines is null)
            return;

        foreach (var line in _isolineLines)
            line.IsVisible = value;

        _plotControl.Refresh();
    }

    partial void OnIsolineLevelCountChanged(int value)
    {
        if (_plotControl is null || _solution is null || _isolineLines is null)
            return;

        foreach (var line in _isolineLines)
            _plotControl.Plot.Remove(line);

        _isolineLines = null;
        _isolineSegments = null;

        ComputeIsolines();
        DrawIsolines();

        _plotControl.Refresh();
    }

    private void DrawColorMap()
    {
        if (_plotControl is null || _solution is null)
            return;

        if (_colorBar is not null)
        {
            _plotControl.Plot.Axes.Remove(_colorBar);
            _colorBar = null;
        }

        if (_heatmap is not null)
        {
            _plotControl.Plot.Remove(_heatmap);
            _heatmap = null;
        }

        var heatMapData = CreateHeatMap(GridSize);
        _heatmap = _plotControl.Plot.Add.Heatmap(heatMapData.HeatMap);
        _heatmap.Extent = new CoordinateRect(
            heatMapData.Min.X,
            heatMapData.Max.X,
            heatMapData.Min.Y,
            heatMapData.Max.Y);
        _heatmap.Colormap = new ScottPlot.Colormaps.Turbo();
        _colorBar = _plotControl.Plot.Add.ColorBar(_heatmap);

        _heatmap.IsVisible = ShowColorMap;
        _colorBar.IsVisible = ShowColorMap;
    }

    private void DrawIsolines()
    {
        if (_plotControl is null || _solution is null || _isolineSegments is null)
            return;

        _isolineLines = new(_isolineSegments.Count);

        foreach (var segment in _isolineSegments)
        {
            var line = _plotControl.Plot.Add.Line(
                segment.From.X, segment.From.Y,
                segment.To.X, segment.To.Y);

            line.Color = Colors.Red;
            line.LineWidth = 4.5f;
            line.IsVisible = ShowIsolines;

            _isolineLines.Add(line);
        }
    }

    private void ComputeIsolines()
    {
        if (_solution is null)
            return;

        _isolineSegments = IsolinesAlgorithms.ComputeIsolines(_solution, IsolineLevelCount);

        _isolineMin = _isolineSegments.Count > 0
            ? _isolineSegments.Min(s => s.Level)
            : 0;

        _isolineMax = _isolineSegments.Count > 0
            ? _isolineSegments.Max(s => s.Level)
            : 1;
    }

    private HeatMapData CreateHeatMap(int gridSize = 500)
    {
        if (_solution is null)
            return new HeatMapData(Vector2D.Zero, Vector2D.Zero, new Coordinates3d[0, 0]);

        var vertices = _solution.Mesh.Vertex;

        var heatMap = new Coordinates3d[gridSize, gridSize];

        var verticesX = vertices
            .Select(vertex => vertex.X)
            .ToArray();

        var verticesY = vertices
            .Select(vertex => vertex.Y)
            .ToArray();

        var min = new Vector2D(verticesX.Min(), verticesY.Min());
        var max = new Vector2D(verticesX.Max(), verticesY.Max());

        for (int i = 0; i < gridSize; i++)
        for (int j = 0; j < gridSize; j++)
        {
            var x = min.X + (max.X - min.X) * j / (gridSize - 1.0);
            var y = min.Y + (max.Y - min.Y) * (gridSize - 1 - i) / (gridSize - 1.0);
            var point = new Vector2D(x, y);

            if (_solution.Mesh.TryFindElementWithPoint(point, out var element)
                && element is not null)
                heatMap[i, j] = new Coordinates3d(x, y,
                    element.GetValueAtPoint(vertices, _solution.SolutionVector, point));
            else
                heatMap[i, j] = new Coordinates3d(x, y, double.NaN);
        }

        return new(min, max, heatMap);
    }
}

public class HeatMapData(Vector2D min, Vector2D max, Coordinates3d[,] heatMap)
{
    public Vector2D Min { get; } = min;
    public Vector2D Max { get; } = max;
    public Coordinates3d[,] HeatMap { get; } = heatMap;
}
