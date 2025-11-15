using LegalCaseAnalyzer.Models;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;

namespace LegalCaseAnalyzer.Services;

/// <summary>
/// 本地模型服务 (Ollama)
/// </summary>
public class LocalModelService : ILLMService
{
    private readonly HttpClient _httpClient;
    private readonly ModelConfig _config;

    public LocalModelService(ModelConfig config)
    {
        _config = config;
        _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromMinutes(5)
        };
    }

    public async Task<string> AnalyzeCaseAsync(string caseText, AnalysisType analysisType)
    {
        var prompt = GeneratePrompt(caseText, analysisType);
        
        var requestBody = new
        {
            model = _config.LocalModelName,
            prompt = prompt,
            stream = false
        };

        var json = JsonConvert.SerializeObject(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync($"{_config.LocalModelUrl}/api/generate", content);
        response.EnsureSuccessStatusCode();

        var responseJson = await response.Content.ReadAsStringAsync();
        dynamic result = JsonConvert.DeserializeObject(responseJson)!;
        
        return result.response.ToString();
    }

    public async Task<bool> TestConnectionAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync($"{_config.LocalModelUrl}/api/tags");
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    private string GeneratePrompt(string caseText, AnalysisType analysisType)
    {
        var systemPrompt = "你是一个专业的法律助手，擅长分析法律案例。请用中文回答。\n\n";
        
        return analysisType switch
        {
            AnalysisType.Summary => systemPrompt + $"请对以下法律案例生成简明摘要，包括案件基本情况、主要事实和判决结果：\n\n{caseText}",
            
            AnalysisType.KeyElements => systemPrompt + $"请从以下法律案例中提取关键要素，包括：\n1. 当事人信息\n2. 案由\n3. 主要诉求\n4. 关键证据\n5. 适用法律条款\n6. 判决结果\n\n案例内容：\n{caseText}",
            
            AnalysisType.LegalIssues => systemPrompt + $"请识别以下法律案例中的法律问题和争议焦点：\n\n{caseText}",
            
            AnalysisType.FullAnalysis => systemPrompt + $"请对以下法律案例进行完整分析，包括：\n1. 案情摘要\n2. 关键要素\n3. 争议焦点\n4. 法律适用\n5. 裁判要点\n6. 案例意义\n\n案例内容：\n{caseText}",
            
            _ => systemPrompt + caseText
        };
    }
}
