namespace LegalCaseAnalyzer.Models;

/// <summary>
/// 案例分析请求
/// </summary>
public class CaseAnalysisRequest
{
    /// <summary>
    /// 案例文本
    /// </summary>
    public string CaseText { get; set; } = string.Empty;

    /// <summary>
    /// 分析类型
    /// </summary>
    public AnalysisType AnalysisType { get; set; }
}

/// <summary>
/// 分析类型枚举
/// </summary>
public enum AnalysisType
{
    /// <summary>
    /// 案情摘要
    /// </summary>
    Summary,
    
    /// <summary>
    /// 关键要素提取
    /// </summary>
    KeyElements,
    
    /// <summary>
    /// 法律问题识别
    /// </summary>
    LegalIssues,
    
    /// <summary>
    /// 完整分析
    /// </summary>
    FullAnalysis
}
