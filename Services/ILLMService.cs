using LegalCaseAnalyzer.Models;

namespace LegalCaseAnalyzer.Services;

/// <summary>
/// LLM服务接口
/// </summary>
public interface ILLMService
{
    /// <summary>
    /// 分析案例
    /// </summary>
    Task<string> AnalyzeCaseAsync(string caseText, AnalysisType analysisType);

    /// <summary>
    /// 测试连接
    /// </summary>
    Task<bool> TestConnectionAsync();
}
