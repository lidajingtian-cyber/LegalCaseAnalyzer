using LegalCaseAnalyzer.Models;

namespace LegalCaseAnalyzer.Services;

/// <summary>
/// OCR服务接口
/// </summary>
public interface IOCRService
{
    /// <summary>
    /// 识别PDF文件
    /// </summary>
    Task<string> RecognizePdfAsync(string filePath);

    /// <summary>
    /// 识别图片文件
    /// </summary>
    Task<string> RecognizeImageAsync(string imagePath);
}
