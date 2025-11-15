using LegalCaseAnalyzer.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Net.Http;
using System.Text;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Listener;
using System.IO;


namespace LegalCaseAnalyzer.Services;

/// <summary>
/// 百度OCR服务
/// </summary>
public class BaiduOCRService : IOCRService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _secretKey;
    private string? _accessToken;

    public BaiduOCRService(string apiKey, string secretKey)
    {
        _httpClient = new HttpClient();
        _apiKey = apiKey;
        _secretKey = secretKey;
    }

    /// <summary>
    /// 获取访问令牌
    /// </summary>
    private async Task<string> GetAccessTokenAsync()
    {
        if (!string.IsNullOrEmpty(_accessToken))
            return _accessToken;

        var url = $"https://aip.baidubce.com/oauth/2.0/token?grant_type=client_credentials&client_id={_apiKey}&client_secret={_secretKey}";
        
        var response = await _httpClient.GetAsync(url);
        var responseJson = await response.Content.ReadAsStringAsync();
        var result = JObject.Parse(responseJson);
        
        _accessToken = result["access_token"]?.ToString() ?? throw new Exception("获取访问令牌失败");
        return _accessToken;
    }

    /// <summary>
    /// 识别PDF文件（百度OCR支持直接识别PDF）
    /// </summary>
    public async Task<string> RecognizePdfAsync(string filePath)
    {
        try
        {
            // 读取PDF文件
            var fileBytes = await File.ReadAllBytesAsync(filePath);
            
            // 检查文件大小（百度OCR对PDF文件限制10MB）
            if (fileBytes.Length > 10 * 1024 * 1024)
            {
                return "PDF文件过大（超过10MB），百度OCR API限制PDF文件不超过10MB。\n\n" +
                       "建议：\n" +
                       "1. 使用PDF分割工具将文档拆分为多个小文件\n" +
                       "2. 或使用PDF压缩工具减小文件大小\n" +
                       "3. 或将部分页面导出为图片后分批识别";
            }
            
            var base64 = Convert.ToBase64String(fileBytes);
            
            // 先获取PDF总页数
            using var reader = new PdfReader(filePath);
            using var pdfDoc = new PdfDocument(reader);
            var totalPages = pdfDoc.GetNumberOfPages();
            
            var resultText = new StringBuilder();
            resultText.AppendLine($"【PDF OCR识别】共 {totalPages} 页\n");
            
            // 逐页识别（处理所有页面，但给出进度提示）
            for (int pageNum = 1; pageNum <= totalPages; pageNum++)
            {
                try
                {
                    resultText.AppendLine($"--- 第 {pageNum}/{totalPages} 页 ---");
                    
                    var pageContent = await RecognizePdfPageAsync(base64, pageNum);
                    
                    if (!string.IsNullOrWhiteSpace(pageContent))
                    {
                        resultText.AppendLine(pageContent);
                    }
                    else
                    {
                        resultText.AppendLine("(此页未识别到文字)");
                    }
                    
                    resultText.AppendLine();
                    
                    // 每识别5页给出进度提示
                    if (pageNum % 5 == 0 && pageNum < totalPages)
                    {
                        resultText.AppendLine($"[已完成 {pageNum}/{totalPages} 页，继续识别中...]\n");
                    }
                }
                catch (Exception ex)
                {
                    resultText.AppendLine($"识别失败: {ex.Message}");
                    resultText.AppendLine();
                }
            }
            
            resultText.AppendLine($"\n✓ 识别完成！共处理 {totalPages} 页。");

            return resultText.ToString();
        }
        catch (Exception ex)
        {
            throw new Exception($"PDF OCR识别失败: {ex.Message}");
        }
    }
    
    /// <summary>
    /// 识别PDF指定页
    /// </summary>
    private async Task<string> RecognizePdfPageAsync(string pdfBase64, int pageNum)
    {
        try
        {
            var accessToken = await GetAccessTokenAsync();
            var url = $"https://aip.baidubce.com/rest/2.0/ocr/v1/accurate_basic?access_token={accessToken}";

            var parameters = new Dictionary<string, string>
            {
                { "pdf_file", pdfBase64 },
                { "pdf_file_num", pageNum.ToString() },
                { "language_type", "CHN_ENG" },
                { "detect_direction", "true" },
                { "paragraph", "true" },
                { "probability", "false" }
            };

            var content = new FormUrlEncodedContent(parameters);
            var response = await _httpClient.PostAsync(url, content);
            var responseJson = await response.Content.ReadAsStringAsync();

            var result = JObject.Parse(responseJson);
            
            if (result["error_code"] != null)
            {
                var errorCode = result["error_code"]?.ToString();
                var errorMsg = result["error_msg"]?.ToString();
                throw new Exception($"错误码 {errorCode}: {errorMsg}");
            }

            var resultText = new StringBuilder();
            var wordsResult = result["words_result"];
            
            if (wordsResult != null && wordsResult.HasValues)
            {
                foreach (var item in wordsResult)
                {
                    var words = item["words"]?.ToString();
                    if (!string.IsNullOrWhiteSpace(words))
                    {
                        resultText.AppendLine(words);
                    }
                }
            }

            return resultText.ToString();
        }
        catch (Exception ex)
        {
            throw new Exception($"第{pageNum}页识别失败: {ex.Message}");
        }
    }

    
    /// <summary>
    /// 识别图片字节数组
    /// </summary>
    private async Task<string> RecognizeImageBytesAsync(byte[] imageBytes)
    {
        try
        {
            var accessToken = await GetAccessTokenAsync();
            var url = $"https://aip.baidubce.com/rest/2.0/ocr/v1/accurate_basic?access_token={accessToken}";

            var base64 = Convert.ToBase64String(imageBytes);

            var parameters = new Dictionary<string, string>
            {
                { "image", base64 },
                { "language_type", "CHN_ENG" },
                { "detect_direction", "true" }
            };

            var content = new FormUrlEncodedContent(parameters);
            var response = await _httpClient.PostAsync(url, content);
            var responseJson = await response.Content.ReadAsStringAsync();

            var result = JObject.Parse(responseJson);
            
            if (result["error_code"] != null)
            {
                var errorCode = result["error_code"]?.ToString();
                var errorMsg = result["error_msg"]?.ToString();
                throw new Exception($"OCR识别失败 (错误码: {errorCode}): {errorMsg}");
            }

            var resultText = new StringBuilder();
            var wordsResult = result["words_result"];
            
            if (wordsResult != null && wordsResult.HasValues)
            {
                foreach (var item in wordsResult)
                {
                    var words = item["words"]?.ToString();
                    if (!string.IsNullOrWhiteSpace(words))
                    {
                        resultText.AppendLine(words);
                    }
                }
            }

            return resultText.ToString();
        }
        catch (Exception ex)
        {
            throw new Exception($"图片识别失败: {ex.Message}");
        }
    }


    /// <summary>
    /// 识别图片文件
    /// </summary>
    public async Task<string> RecognizeImageAsync(string imagePath)
    {
        try
        {
            var imageBytes = await File.ReadAllBytesAsync(imagePath);
            return await RecognizeImageBytesAsync(imageBytes);
        }
        catch (Exception ex)
        {
            throw new Exception($"图片文件识别失败: {ex.Message}");
        }
    }
}
