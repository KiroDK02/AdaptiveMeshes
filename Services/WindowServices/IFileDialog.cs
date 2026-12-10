using System.Threading.Tasks;

namespace Services.WindowServices;

public interface IFileDialog
{
    Task<string?> OpenFileAsync(string title, params FileDialogFilter[] filters);
    Task<string?> SaveFileAsync(string title, string defaultExtension, params FileDialogFilter[] filters);
}

public record FileDialogFilter(string Name, params string[] Extensions);