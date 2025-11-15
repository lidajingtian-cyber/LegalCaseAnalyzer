using LegalCaseAnalyzer.Models;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;

namespace LegalCaseAnalyzer.Services;

/// <summary>
/// DeepSeek服务
/// </summary>
public class DeepSeekService : ILLMService
{
    private readonly HttpClient _httpClient;
    private readonly ModelConfig _config;

    public DeepSeekService(ModelConfig config)
    {
        _config = config;
        _httpClient = new HttpClient();
        _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {config.DeepSeekApiKey}");
    }

    public async Task<string> AnalyzeCaseAsync(string caseText, AnalysisType analysisType)
    {
        var prompt = GeneratePrompt(caseText, analysisType);
        
        var requestBody = new
        {
            model = _config.DeepSeekModel,
            messages = new[]
            {
                new { role = "system", content = "你是一个专业的法律助手，擅长分析法律案例。请用中文回答。" },
                new { role = "user", content = prompt }
            },
            temperature = 0.7
        };

        var json = JsonConvert.SerializeObject(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync($"{_config.DeepSeekBaseUrl}/chat/completions", content);
        response.EnsureSuccessStatusCode();

        var responseJson = await response.Content.ReadAsStringAsync();
        dynamic result = JsonConvert.DeserializeObject(responseJson)!;
        
        return result.choices[0].message.content.ToString();
    }

    public async Task<bool> TestConnectionAsync()
    {
        try
        {
            var requestBody = new
            {
                model = _config.DeepSeekModel,
                messages = new[]
                {
                    new { role = "user", content = "测试连接" }
                },
                max_tokens = 10
            };

            var json = JsonConvert.SerializeObject(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{_config.DeepSeekBaseUrl}/chat/completions", content);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    private string GeneratePrompt(string caseText, AnalysisType analysisType)
    {
        return analysisType switch
        {
            AnalysisType.Summary => $"请对以下法律案例生成简明摘要，包括案件基本情况、主要事实和判决结果：\n\n{caseText}",
            
            AnalysisType.KeyElements => $"请从以下法律案例中提取关键要素，包括：\n1. 当事人信息\n2. 案由\n3. 主要诉求\n4. 关键证据\n5. 适用法律条款\n6. 判决结果\n\n案例内容：\n{caseText}",
            
            AnalysisType.LegalIssues => $"请识别以下法律案例中的法律问题和争议焦点：\n\n{caseText}",
            
            AnalysisType.FullAnalysis => $"请对以下法律案例进行完整分析，包括：\n1. 案情摘要\n2. 关键要素\n3. 争议焦点\n4. 法律适用\n5. 裁判要点\n6. 案例意义\n\n案例内容：\n{caseText}",
            
            _ => caseText
        };
    }
}
