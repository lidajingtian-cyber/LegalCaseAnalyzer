namespace LegalCaseAnalyzer.Models;

/// <summary>
/// 案例分析结果
/// </summary>
public class CaseAnalysisResult
{
    /// <summary>
    /// 分析类型
    /// </summary>
    public AnalysisType AnalysisType { get; set; }

    /// <summary>
    /// 分析结果文本
    /// </summary>
    public string ResultText { get; set; } = string.Empty;

    /// <summary>
    /// 分析时间
    /// </summary>
    public DateTime AnalysisTime { get; set; } = DateTime.Now;

    /// <summary>
    /// 使用的模型
    /// </summary>
    public string ModelUsed { get; set; } = string.Empty;
}
