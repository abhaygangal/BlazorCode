using Microsoft.VisualBasic.FileIO;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Strxr.Trader.Interfaces.FileServices;
using Strxr.Trader.Common.Interfaces;
using Microsoft.Extensions.Logging;
using Strxr.Trader.Common.ExcelServices;

namespace Strxr.Trader.Platform.WPF.FileServices
{
    public class FileDialogService(IServicesHelper serviceHelper) : IFileDialogService
    {
        private readonly IServicesHelper _serviceHelper = serviceHelper;

        private readonly ILogger<FileDialogService> _logger = serviceHelper.LoggerFactory.CreateLogger<FileDialogService>();
        public const string XlsFilter = "Excel Files (*.xlsx)|*.xlsx|All files (*.*)|*.*";
        public const string XlsCsvFilter = "Excel Files (*.xlsx)|*.xlsx|CSV Files (*.csv)|*.xlsx|All files (*.*)|*.*";
        public const string AllFilesFilter = "All files (*.*)|*.*";
        public const string TxtFilter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
        public string? InitialDirectory { get; set; } = SpecialDirectories.MyDocuments;
        public string? DefaultExt { get; set; } = ".xlsx";
        public string? Filter { get; set; } = AllFilesFilter;
        public string? FileName { get; set; }

        public async Task<string?> OpenFileAsync()
        {
            string? filePath = null;
            await Task.Run(() =>
            {
                var dialog = new OpenFileDialog()
                {
                    InitialDirectory = InitialDirectory,
                    DefaultExt = DefaultExt,
                    Filter = Filter
                };
                bool? result = dialog.ShowDialog();
                if (result == true)
                {
                    filePath = dialog.FileName;
                }
            }).ConfigureAwait(false);
            return filePath;
        }

        public async Task<string?> SaveFileAsync()
        {
            string? filePath = null;
            await Task.Run(() =>
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog()
                {
                    InitialDirectory = InitialDirectory,
                    DefaultExt = DefaultExt,
                    Filter = Filter,
                    FileName = FileName
                };
                if (saveFileDialog.ShowDialog() == true)
                {
                    filePath = saveFileDialog.FileName;
                }
            }).ConfigureAwait(false);
            return filePath;
        }
    }
}
