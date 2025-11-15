using System.ComponentModel;

namespace LegalCaseAnalyzer.Models;

/// <summary>
/// 模型配置
/// </summary>
public class ModelConfig : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private ModelType _modelType;
    private string _deepSeekApiKey = string.Empty;
    private string _deepSeekModel = "deepseek-chat";
    private string _deepSeekBaseUrl = "https://api.deepseek.com/v1";
    private string _localModelUrl = "http://localhost:11434";
    private string _localModelName = "qwen2.5:latest";
    private bool _enableOCR = false;
    private OCRType _ocrType = OCRType.BaiduOCR;
    private string _baiduOCRApiKey = string.Empty;
    private string _baiduOCRSecretKey = string.Empty;

    /// <summary>
    /// 模型类型
    /// </summary>
    public ModelType ModelType
    {
        get => _modelType;
        set
        {
            if (_modelType != value)
            {
                _modelType = value;
                OnPropertyChanged(nameof(ModelType));
            }
        }
    }

    /// <summary>
    /// DeepSeek API Key
    /// </summary>
    public string DeepSeekApiKey
    {
        get => _deepSeekApiKey;
        set
        {
            if (_deepSeekApiKey != value)
            {
                _deepSeekApiKey = value;
                OnPropertyChanged(nameof(DeepSeekApiKey));
            }
        }
    }

    /// <summary>
    /// DeepSeek 模型名称
    /// </summary>
    public string DeepSeekModel
    {
        get => _deepSeekModel;
        set
        {
            if (_deepSeekModel != value)
            {
                _deepSeekModel = value;
                OnPropertyChanged(nameof(DeepSeekModel));
            }
        }
    }

    /// <summary>
    /// DeepSeek API Base URL
    /// </summary>
    public string DeepSeekBaseUrl
    {
        get => _deepSeekBaseUrl;
        set
        {
            if (_deepSeekBaseUrl != value)
            {
                _deepSeekBaseUrl = value;
                OnPropertyChanged(nameof(DeepSeekBaseUrl));
            }
        }
    }

    /// <summary>
    /// 本地模型地址
    /// </summary>
    public string LocalModelUrl
    {
        get => _localModelUrl;
        set
        {
            if (_localModelUrl != value)
            {
                _localModelUrl = value;
                OnPropertyChanged(nameof(LocalModelUrl));
            }
        }
    }

    /// <summary>
    /// 本地模型名称
    /// </summary>
    public string LocalModelName
    {
        get => _localModelName;
        set
        {
            if (_localModelName != value)
            {
                _localModelName = value;
                OnPropertyChanged(nameof(LocalModelName));
            }
        }
    }

    /// <summary>
    /// 是否启用OCR
    /// </summary>
    public bool EnableOCR
    {
        get => _enableOCR;
        set
        {
            if (_enableOCR != value)
            {
                _enableOCR = value;
                OnPropertyChanged(nameof(EnableOCR));
            }
        }
    }

    /// <summary>
    /// OCR API类型
    /// </summary>
    public OCRType OCRType
    {
        get => _ocrType;
        set
        {
            if (_ocrType != value)
            {
                _ocrType = value;
                OnPropertyChanged(nameof(OCRType));
            }
        }
    }

    /// <summary>
    /// 百度OCR API Key
    /// </summary>
    public string BaiduOCRApiKey
    {
        get => _baiduOCRApiKey;
        set
        {
            if (_baiduOCRApiKey != value)
            {
                _baiduOCRApiKey = value;
                OnPropertyChanged(nameof(BaiduOCRApiKey));
            }
        }
    }

    /// <summary>
    /// 百度OCR Secret Key
    /// </summary>
    public string BaiduOCRSecretKey
    {
        get => _baiduOCRSecretKey;
        set
        {
            if (_baiduOCRSecretKey != value)
            {
                _baiduOCRSecretKey = value;
                OnPropertyChanged(nameof(BaiduOCRSecretKey));
            }
        }
    }

    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

/// <summary>
/// 模型类型
/// </summary>
public enum ModelType
{
    /// <summary>
    /// DeepSeek
    /// </summary>
    DeepSeek,

    /// <summary>
    /// 本地模型 (Ollama)
    /// </summary>
    Local
}

/// <summary>
/// OCR类型
/// </summary>
public enum OCRType
{
    /// <summary>
    /// 百度OCR
    /// </summary>
    BaiduOCR,

    /// <summary>
    /// 腾讯云OCR
    /// </summary>
    TencentOCR
}
