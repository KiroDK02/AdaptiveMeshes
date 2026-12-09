using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using Services.WindowServices;

namespace ViewAvalonia.Services;

public class AvaloniaFileDialogService(Func<TopLevel?> topLevelProvider) : IFileDialog
{
    public async Task<string?> OpenFileAsync(string title, params FileDialogFilter[] filters)
    {
        var topLevel = topLevelProvider();
        if (topLevel is null)
            return null;

        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = title,
            AllowMultiple = false,
            FileTypeFilter = MapFilters(filters)
        });

        return files.FirstOrDefault()?.TryGetLocalPath();
    }

    public async Task<string?> SaveFileAsync(string title, string defaultExtension, params FileDialogFilter[] filters)
    {
        var topLevel = topLevelProvider();
        if (topLevel is null)
            return null;

        var file = await topLevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = title,
            DefaultExtension = defaultExtension,
            FileTypeChoices = MapFilters(filters)
        });

        return file?.TryGetLocalPath();
    }

    private static List<FilePickerFileType> MapFilters(FileDialogFilter[] filters) =>
        filters.Select(f => new FilePickerFileType(f.Name)
        {
            Patterns = f.Extensions.Select(ext => ext.StartsWith("*.") ? ext : $"*.{ext}").ToList()
        }).ToList();
}