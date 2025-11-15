using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using LegalCaseAnalyzer.ViewModels;
using System.Linq;
using DragEventArgs = System.Windows.DragEventArgs;
using DragDropEffects = System.Windows.DragDropEffects;
using DataFormats = System.Windows.DataFormats;

namespace LegalCaseAnalyzer;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        
        // 启用拖拽功能
        this.AllowDrop = true;
        
        // 监听配置变化并自动保存
        this.Loaded += (s, e) =>
        {
            if (DataContext is MainViewModel viewModel)
            {
                viewModel.ModelConfig.PropertyChanged += (sender, args) =>
                {
                    // 配置改变时自动保存
                    viewModel.SaveConfigCommand.Execute(null);
                };
            }
        };
    }

    private void CaseTextBox_PreviewDragOver(object sender, DragEventArgs e)
    {
        if (e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            e.Effects = DragDropEffects.Copy;
            e.Handled = true;
        }
        else
        {
            e.Effects = DragDropEffects.None;
        }
    }

    private async void CaseTextBox_Drop(object sender, DragEventArgs e)
    {
        if (e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            var files = (string[])e.Data.GetData(DataFormats.FileDrop);
            var supportedExtensions = new[] { ".txt", ".doc", ".docx", ".pdf", ".jpg", ".jpeg", ".png", ".bmp" };
            var validFiles = files.Where(f => supportedExtensions.Contains(System.IO.Path.GetExtension(f).ToLower())).ToArray();

            if (validFiles.Length > 0 && DataContext is MainViewModel viewModel)
            {
                await viewModel.ProcessDroppedFilesCommand.ExecuteAsync(validFiles);
            }
        }
    }
}