using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LegalCaseAnalyzer.Models;
using LegalCaseAnalyzer.Services;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using MessageBox = System.Windows.MessageBox;
using MessageBoxButton = System.Windows.MessageBoxButton;
using MessageBoxImage = System.Windows.MessageBoxImage;

namespace LegalCaseAnalyzer.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private ILLMService? _currentService;

    [ObservableProperty]
    private ModelConfig _modelConfig = new();

    [ObservableProperty]
    private string _caseText = string.Empty;

    [ObservableProperty]
    private string _analysisResult = string.Empty;

    [ObservableProperty]
    private AnalysisType _selectedAnalysisType = AnalysisType.Summary;

    [ObservableProperty]
    private bool _isAnalyzing = false;

    [ObservableProperty]
    private string _statusMessage = "就绪";

    [ObservableProperty]
    private ObservableCollection<CaseAnalysisResult> _analysisHistory = new();

    public MainViewModel()
    {
        // 加载配置
        LoadConfig();
        UpdateService();
        
        // 设置TextImportService的配置
        TextImportService.SetConfig(ModelConfig);
    }

    [RelayCommand]
    private async Task AnalyzeCase()
    {
        if (string.IsNullOrWhiteSpace(CaseText))
        {
            MessageBox.Show("请输入案例文本", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        // 检查是否是扫描版PDF的提示信息
        if (CaseText.Contains("检测到这") && CaseText.Contains("扫描版PDF"))
        {
            MessageBox.Show("无法分析扫描版PDF文档。\n\n请参考输入框中的提示，配置OCR或使用其他方式导入文字内容。", 
                "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (_currentService == null)
        {
            MessageBox.Show("请先配置模型", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        IsAnalyzing = true;
        StatusMessage = "正在分析...";

        try
        {
            var result = await _currentService.AnalyzeCaseAsync(CaseText, SelectedAnalysisType);
            AnalysisResult = result;

            // 添加到历史记录
            var historyItem = new CaseAnalysisResult
            {
                AnalysisType = SelectedAnalysisType,
                ResultText = result,
                AnalysisTime = DateTime.Now,
                ModelUsed = ModelConfig.ModelType == ModelType.DeepSeek 
                    ? $"DeepSeek ({ModelConfig.DeepSeekModel})" 
                    : $"本地模型 ({ModelConfig.LocalModelName})"
            };
            AnalysisHistory.Insert(0, historyItem);

            StatusMessage = "分析完成";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"分析失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            StatusMessage = "分析失败";
        }
        finally
        {
            IsAnalyzing = false;
        }
    }

    [RelayCommand]
    private async Task TestConnection()
    {
        if (_currentService == null)
        {
            MessageBox.Show("请先配置模型", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        StatusMessage = "测试连接...";
        try
        {
            var success = await _currentService.TestConnectionAsync();
            if (success)
            {
                MessageBox.Show("连接成功！", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                StatusMessage = "连接正常";
            }
            else
            {
                MessageBox.Show("连接失败，请检查配置", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                StatusMessage = "连接失败";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"测试失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            StatusMessage = "连接失败";
        }
    }

    [RelayCommand]
    private async Task TestOCR()
    {
        if (!ModelConfig.EnableOCR)
        {
            MessageBox.Show("请先启用OCR功能", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(ModelConfig.BaiduOCRApiKey) || 
            string.IsNullOrWhiteSpace(ModelConfig.BaiduOCRSecretKey))
        {
            MessageBox.Show("请先配置百度OCR的API Key和Secret Key", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        StatusMessage = "测试OCR连接...";
        try
        {
            var ocrService = new BaiduOCRService(ModelConfig.BaiduOCRApiKey, ModelConfig.BaiduOCRSecretKey);
            
            // 创建一个简单的测试图片文本
            var testResult = await Task.Run(() => 
            {
                // 简单测试：尝试获取访问令牌
                var tokenField = ocrService.GetType().GetMethod("GetAccessTokenAsync", 
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (tokenField != null)
                {
                    var task = (Task<string>)tokenField.Invoke(ocrService, null)!;
                    task.Wait();
                    return !string.IsNullOrEmpty(task.Result);
                }
                return false;
            });

            if (testResult)
            {
                MessageBox.Show("OCR配置正确，连接成功！\n\n可以正常识别扫描版PDF了。", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                StatusMessage = "OCR连接正常";
            }
            else
            {
                MessageBox.Show("OCR连接失败，请检查API配置", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                StatusMessage = "OCR连接失败";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"OCR测试失败: {ex.Message}\n\n请检查API Key和Secret Key是否正确。", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            StatusMessage = "OCR测试失败";
        }
    }

    [RelayCommand]
    private void ClearCaseText()
    {
        CaseText = string.Empty;
    }

    [RelayCommand]
    private void ClearResult()
    {
        AnalysisResult = string.Empty;
    }

    [RelayCommand]
    private void SaveConfig()
    {
        UpdateService();
        SaveConfigToFile();
        
        // 更新TextImportService的配置
        TextImportService.SetConfig(ModelConfig);
        
        StatusMessage = "配置已保存";
    }

    [RelayCommand]
    private async Task ImportFromFile()
    {
        var openDialog = new Microsoft.Win32.OpenFileDialog
        {
            Filter = "所有支持的文件|*.txt;*.doc;*.docx;*.pdf;*.jpg;*.jpeg;*.png;*.bmp|文本文件|*.txt|Word文档|*.doc;*.docx|PDF文档|*.pdf|图片文件|*.jpg;*.jpeg;*.png;*.bmp|所有文件|*.*",
            Title = "选择案例文件"
        };

        if (openDialog.ShowDialog() == true)
        {
            try
            {
                IsAnalyzing = true;
                StatusMessage = "正在导入...";
                var content = await TextImportService.ImportFromFileAsync(openDialog.FileName);
                CaseText = content;
                StatusMessage = "导入成功";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"导入失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                StatusMessage = "导入失败";
            }
            finally
            {
                IsAnalyzing = false;
            }
        }
    }

    [RelayCommand]
    private async Task ProcessDroppedFiles(string[] files)
    {
        if (files == null || files.Length == 0)
            return;

        try
        {
            IsAnalyzing = true;
            StatusMessage = "正在处理拖拽的文件...";

            if (files.Length == 1)
            {
                // 单个文件
                var content = await TextImportService.ImportFromFileAsync(files[0]);
                CaseText = content;
                StatusMessage = "导入成功";
            }
            else
            {
                // 多个文件，合并内容
                var allContent = new System.Text.StringBuilder();
                foreach (var file in files)
                {
                    try
                    {
                        var content = await TextImportService.ImportFromFileAsync(file);
                        allContent.AppendLine($"文件: {Path.GetFileName(file)}");
                        allContent.AppendLine(new string('=', 50));
                        allContent.AppendLine(content);
                        allContent.AppendLine();
                    }
                    catch
                    {
                        // 跳过无法读取的文件
                    }
                }
                CaseText = allContent.ToString();
                StatusMessage = $"成功导入 {files.Length} 个文件";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"处理文件失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            StatusMessage = "处理失败";
        }
        finally
        {
            IsAnalyzing = false;
        }
    }

    [RelayCommand]
    private async Task ImportFromFolder()
    {
        var folderDialog = new System.Windows.Forms.FolderBrowserDialog
        {
            Description = "选择包含案例文件的文件夹"
        };

        if (folderDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
        {
            try
            {
                IsAnalyzing = true;
                StatusMessage = "正在批量导入...";
                var files = await TextImportService.ImportFromFolderAsync(folderDialog.SelectedPath);
                
                if (files.Count == 0)
                {
                    MessageBox.Show("未找到可导入的文件", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // 合并所有文件内容
                var combined = string.Join("\n\n" + new string('=', 50) + "\n\n", 
                    files.Select(f => $"文件: {f.FileName}\n\n{f.Content}"));
                CaseText = combined;
                StatusMessage = $"成功导入 {files.Count} 个文件";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"批量导入失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                StatusMessage = "导入失败";
            }
            finally
            {
                IsAnalyzing = false;
            }
        }
    }

    [RelayCommand]
    private async Task ImportFromUrl()
    {
        var urlDialog = new UrlInputDialog();
        if (urlDialog.ShowDialog() == true)
        {
            var url = urlDialog.Url;
            if (string.IsNullOrWhiteSpace(url))
                return;

            try
            {
                IsAnalyzing = true;
                StatusMessage = "正在从网址导入...";
                var content = await TextImportService.ImportFromUrlAsync(url);
                CaseText = content;
                StatusMessage = "导入成功";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"导入失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                StatusMessage = "导入失败";
            }
            finally
            {
                IsAnalyzing = false;
            }
        }
    }

    [RelayCommand]
    private void ExportResult()
    {
        if (string.IsNullOrWhiteSpace(AnalysisResult))
        {
            MessageBox.Show("没有可导出的结果", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var saveDialog = new Microsoft.Win32.SaveFileDialog
        {
            Filter = "Word文档|*.docx|文本文件|*.txt|所有文件|*.*",
            FileName = $"案例分析_{DateTime.Now:yyyyMMdd_HHmmss}.docx"
        };

        if (saveDialog.ShowDialog() == true)
        {
            try
            {
                var extension = Path.GetExtension(saveDialog.FileName).ToLower();
                var title = $"案例分析报告 - {SelectedAnalysisType}";
                var modelInfo = ModelConfig.ModelType == ModelType.DeepSeek 
                    ? $"DeepSeek ({ModelConfig.DeepSeekModel})" 
                    : $"本地模型 ({ModelConfig.LocalModelName})";

                if (extension == ".docx")
                {
                    DocumentExportService.ExportToWord(saveDialog.FileName, title, AnalysisResult, modelInfo);
                }
                else
                {
                    DocumentExportService.ExportToText(saveDialog.FileName, title, AnalysisResult, modelInfo);
                }
                
                MessageBox.Show("导出成功！", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"导出失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    partial void OnModelConfigChanged(ModelConfig value)
    {
        UpdateService();
    }

    private void UpdateService()
    {
        _currentService = ModelConfig.ModelType switch
        {
            ModelType.DeepSeek => new DeepSeekService(ModelConfig),
            ModelType.Local => new LocalModelService(ModelConfig),
            _ => null
        };
    }

    private void LoadConfig()
    {
        try
        {
            var configFile = "config.json";
            if (File.Exists(configFile))
            {
                var json = File.ReadAllText(configFile);
                var config = Newtonsoft.Json.JsonConvert.DeserializeObject<ModelConfig>(json);
                if (config != null)
                {
                    ModelConfig = config;
                }
            }
        }
        catch
        {
            // 使用默认配置
        }
    }

    private void SaveConfigToFile()
    {
        try
        {
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(ModelConfig, Newtonsoft.Json.Formatting.Indented);
            File.WriteAllText("config.json", json);
        }
        catch
        {
            // 忽略保存错误
        }
    }
}
