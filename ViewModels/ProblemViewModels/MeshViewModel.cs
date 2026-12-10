using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.FEM;
using Services.MeshLoaders;
using System;
using System.IO;
using System.Threading.Tasks;
using DataTransferObjects;
using Services.WindowServices;
using ViewModels.MaterialViewModels;
using ViewModels.PlotViewModels;

namespace ViewModels.ProblemViewModels;

public partial class MeshViewModel : ObservableObject
{
    [ObservableProperty] private string _meshFilePath = string.Empty;
    [ObservableProperty] private Services.MeshLoaders.MeshLoaderType _loaderType = MeshLoaderType.Kiro2D;
    
    public int? NumberDofs => Mesh?.NumberOfDOFs;
    
    public MeshPlotViewModel MeshPlot { get; }
    public IFiniteElementMesh? Mesh { get; set; }
    public bool MeshChanged { get; set; } = false;

    private string _pathLoadedMesh = string.Empty;

    private readonly MeshLoaderFactory _meshLoaderFactory = MeshLoaderFactory.Instance;

    private readonly MaterialsViewModel _materials;

    private readonly IFileDialog _fileDialog;

    public MeshViewModel(MeshPlotViewModel meshPlot, MaterialsViewModel materials, IFileDialog fileDialog)
    {
        MeshPlot = meshPlot;
        _materials = materials;
        _fileDialog = fileDialog;
    }

    public MeshDto ToMeshDto() => new()
    {
        MeshFilePath = this.MeshFilePath,
        LoaderType = this.LoaderType
    };
    
    public void NotifyNumberDofsChanged() => OnPropertyChanged(nameof(NumberDofs));
    
    [RelayCommand]
    private async Task LoadMeshAsync()
    {
        if (!File.Exists(MeshFilePath))
            throw new InvalidOperationException("Mesh file path is required.");

        if (Mesh is not null 
            && MeshFilePath == _pathLoadedMesh 
            && !MeshChanged)
            return;

        var meshLoader = _meshLoaderFactory.CreateMeshLoader(LoaderType);
        Mesh = await meshLoader.LoadMeshAsync(MeshFilePath);
        _pathLoadedMesh = MeshFilePath;

        MeshChanged = false;
    }

    public void LoadFromDto(MeshDto meshDto)
    {
        MeshFilePath = meshDto.MeshFilePath;
        LoaderType = meshDto.LoaderType;
    }

    [RelayCommand]
    private async Task DrawMeshAsync()
    {
        if (Mesh is null)
            return;

        await MeshPlot.DrawMeshAsync(Mesh, _materials.Materials);
    }

    [RelayCommand]
    private async Task SelectMeshFile()
    {
        var filePath = await _fileDialog.OpenFileAsync(
            title: "Выберите файл сетки",
            new FileDialogFilter("Текстовый файл сетки", "txt"));

        if (filePath is null)
            return;

        MeshFilePath = filePath;
        MeshChanged = true;
    }

    [RelayCommand]
    private async Task SaveMeshAsync()
    {
        if (Mesh is null || string.IsNullOrEmpty(MeshFilePath))
            return;

        var meshLoader = _meshLoaderFactory.MeshLoaderKiro2D;
        await meshLoader.SaveMeshToFileAsync(Mesh, MeshFilePath);
    }

    [RelayCommand]
    private async Task SelectMeshFileToSave()
    {
        if (Mesh is null)
            return;

        var fileName = await _fileDialog.SaveFileAsync(
            title: "Выберите файл для сохранения сетки",
            defaultExtension: "txt",
            new FileDialogFilter("Текстовый файл", "txt"));

        if (fileName is null)
            return;

        var meshLoader = _meshLoaderFactory.MeshLoaderKiro2D;

        MeshFilePath = fileName;

        await meshLoader.SaveMeshToFileAsync(Mesh, fileName);
    }
}

public static class MeshLoaderTypeHelper
{
    public static MeshLoaderType[] Values { get; } = Enum.GetValues<MeshLoaderType>();
}