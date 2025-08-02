namespace Strxr.Trader.Interfaces.FileServices
{
    public interface IFileDialogService
    {
        string? InitialDirectory { get; set; }
        string? DefaultExt { get; set; }
        string? Filter { get; set; }
        string? FileName { get; set; }
        Task<string?> OpenFileAsync();
        Task<string?> SaveFileAsync();
    }
}
