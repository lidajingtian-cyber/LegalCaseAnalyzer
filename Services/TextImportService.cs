using HtmlAgilityPack;
using System.IO;
using System.Net.Http;
using HtmlDocument = HtmlAgilityPack.HtmlDocument;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Listener;
using LegalCaseAnalyzer.Models;

namespace LegalCaseAnalyzer.Services;

/// <summary>
/// 文本导入服务
/// </summary>
public class TextImportService
{
    private static readonly HttpClient _httpClient = new();
    private static ModelConfig? _currentConfig;

    /// <summary>
    /// 设置配置
    /// </summary>
    public static void SetConfig(ModelConfig config)
    {
        _currentConfig = config;
    }

    /// <summary>
    /// 从文件导入
    /// </summary>
    public static async Task<string> ImportFromFileAsync(string filePath)
    {
        var extension = Path.GetExtension(filePath).ToLower();
        
        return extension switch
        {
            ".txt" => await File.ReadAllTextAsync(filePath),
            ".doc" or ".docx" => ImportFromWord(filePath),
            ".pdf" => await ImportFromPdfAsync(filePath),
            ".jpg" or ".jpeg" or ".png" or ".bmp" => await ImportFromImageAsync(filePath),
            _ => await File.ReadAllTextAsync(filePath)
        };
    }

    /// <summary>
    /// 从图片导入（使用OCR）
    /// </summary>
    private static async Task<string> ImportFromImageAsync(string imagePath)
    {
        // 检查是否配置了OCR
        if (_currentConfig?.EnableOCR == true && 
            !string.IsNullOrWhiteSpace(_currentConfig.BaiduOCRApiKey) &&
            !string.IsNullOrWhiteSpace(_currentConfig.BaiduOCRSecretKey))
        {
            try
            {
                var ocrService = new BaiduOCRService(_currentConfig.BaiduOCRApiKey, _currentConfig.BaiduOCRSecretKey);
                var ocrResult = await ocrService.RecognizeImageAsync(imagePath);
                
                if (!string.IsNullOrWhiteSpace(ocrResult))
                {
                    return $"【图片OCR识别】\n\n{ocrResult}";
                }
                else
                {
                    return "图片OCR识别完成，但未识别到文字内容。\n\n" +
                           "可能原因：图片质量太低、文字模糊或图片为空白。";
                }
            }
            catch (Exception ex)
            {
                return $"图片OCR识别失败: {ex.Message}\n\n" +
                       "建议：\n" +
                       "1. 检查图片文件是否完整\n" +
                       "2. 确认OCR API配置正确\n" +
                       "3. 尝试使用更清晰的图片";
            }
        }
        
        return "检测到图片文件。\n\n" +
               "图片文件需要使用OCR识别文字。\n\n" +
               "请在'OCR配置'中启用并配置百度OCR功能。";
    }

    /// <summary>
    /// 从Word文档导入
    /// </summary>
    private static string ImportFromWord(string filePath)
    {
        try
        {
            using var wordDocument = DocumentFormat.OpenXml.Packaging.WordprocessingDocument.Open(filePath, false);
            var body = wordDocument.MainDocumentPart?.Document.Body;
            return body?.InnerText ?? string.Empty;
        }
        catch
        {
            return File.ReadAllText(filePath);
        }
    }

    /// <summary>
    /// 从PDF文档导入
    /// </summary>
    private static async Task<string> ImportFromPdfAsync(string filePath)
    {
        try
        {
            using var reader = new PdfReader(filePath);
            using var pdfDoc = new PdfDocument(reader);
            var text = new System.Text.StringBuilder();
            var hasContent = false;

            // 先尝试提取文字层
            for (int i = 1; i <= pdfDoc.GetNumberOfPages(); i++)
            {
                var page = pdfDoc.GetPage(i);
                var strategy = new LocationTextExtractionStrategy();
                var pageText = PdfTextExtractor.GetTextFromPage(page, strategy);
                
                if (!string.IsNullOrWhiteSpace(pageText) && pageText.Trim().Length > 50)
                {
                    hasContent = true;
                }
                
                text.AppendLine(pageText);
            }

            var result = text.ToString().Trim();
            
            // 如果提取的内容很少或为空，尝试OCR识别
            if (!hasContent || result.Length < 100)
            {
                // 检查是否配置了OCR
                if (_currentConfig?.EnableOCR == true && 
                    !string.IsNullOrWhiteSpace(_currentConfig.BaiduOCRApiKey) &&
                    !string.IsNullOrWhiteSpace(_currentConfig.BaiduOCRSecretKey))
                {
                    try
                    {
                        // 使用OCR识别
                        var ocrService = new BaiduOCRService(_currentConfig.BaiduOCRApiKey, _currentConfig.BaiduOCRSecretKey);
                        var ocrResult = await ocrService.RecognizePdfAsync(filePath);
                        
                        // 检查OCR结果是否有效
                        if (!string.IsNullOrWhiteSpace(ocrResult) && 
                            !ocrResult.Contains("OCR识别完成，但未识别到文字内容"))
                        {
                            return $"【使用OCR识别】\n\n{ocrResult}";
                        }
                        else
                        {
                            return "检测到这是扫描版PDF文档。\n\n" +
                                   "OCR识别完成，但未识别到有效文字内容。\n\n" +
                                   "可能原因：\n" +
                                   "1. PDF页面为空白或图片质量太低\n" +
                                   "2. 文字过于模糊或字体特殊\n" +
                                   "3. PDF文件损坏\n\n" +
                                   "建议：\n" +
                                   "1. 尝试使用更清晰的扫描件\n" +
                                   "2. 或使用专业OCR软件处理\n" +
                                   "3. 或直接复制粘贴文字内容";
                        }
                    }
                    catch (Exception ex)
                    {
                        return $"检测到这可能是扫描版PDF文档。\n\n" +
                               $"OCR识别失败: {ex.Message}\n\n" +
                               "建议：\n" +
                               "1. 检查百度OCR API配置是否正确（点击'测试OCR连接'验证）\n" +
                               "2. 确认PDF文件大小不超过4MB\n" +
                               "3. 检查网络连接是否正常\n" +
                               "4. 如文件过大，可使用PDF分割工具处理后再导入\n\n" +
                               $"文字层提取结果：\n{(string.IsNullOrWhiteSpace(result) ? "（无）" : result)}";
                    }
                }
                
                // 未启用OCR时的提示
                return "检测到这可能是扫描版PDF文档。\n\n" +
                       "扫描版PDF只包含图片，没有可提取的文字层。\n\n" +
                       "建议：\n" +
                       "1. 在'OCR配置'中启用并配置百度OCR功能\n" +
                       "2. 或使用OCR软件（如Adobe Acrobat、ABBYY FineReader）转换\n" +
                       "3. 或直接复制粘贴PDF中的文字到输入框\n" +
                       "4. 或使用原始的Word/文本格式文档\n\n" +
                       $"文字层提取结果：\n{(string.IsNullOrWhiteSpace(result) ? "（无）" : result)}";
            }

            // 成功提取到足够内容
            return result;
        }
        catch (Exception ex)
        {
            throw new Exception($"PDF读取失败: {ex.Message}");
        }
    }

    /// <summary>
    /// 从文件夹批量导入
    /// </summary>
    public static async Task<List<(string FileName, string Content)>> ImportFromFolderAsync(string folderPath)
    {
        var results = new List<(string, string)>();
        var files = Directory.GetFiles(folderPath, "*.*", SearchOption.TopDirectoryOnly)
            .Where(f => new[] { ".txt", ".doc", ".docx", ".pdf", ".jpg", ".jpeg", ".png", ".bmp" }.Contains(Path.GetExtension(f).ToLower()));

        foreach (var file in files)
        {
            try
            {
                var content = await ImportFromFileAsync(file);
                results.Add((Path.GetFileName(file), content));
            }
            catch
            {
                // 跳过无法读取的文件
            }
        }

        return results;
    }

    /// <summary>
    /// 从网址导入
    /// </summary>
    public static async Task<string> ImportFromUrlAsync(string url)
    {
        try
        {
            var html = await _httpClient.GetStringAsync(url);
            var htmlDoc = new HtmlDocument();
            htmlDoc.LoadHtml(html);

            // 移除脚本和样式标签
            htmlDoc.DocumentNode.Descendants()
                .Where(n => n.Name == "script" || n.Name == "style")
                .ToList()
                .ForEach(n => n.Remove());

            // 提取纯文本
            var text = htmlDoc.DocumentNode.InnerText;
            
            // 清理多余空白
            text = System.Text.RegularExpressions.Regex.Replace(text, @"\s+", " ");
            text = System.Text.RegularExpressions.Regex.Replace(text, @"^\s+|\s+$", "", System.Text.RegularExpressions.RegexOptions.Multiline);
            
            return text.Trim();
        }
        catch (Exception ex)
        {
            throw new Exception($"从网址导入失败: {ex.Message}");
        }
    }
}
