# LeeGroup AI Assistant

> To: Vulpecula  相与优游 竞畅于宇宙之间

一款基于AI的智能文本分析助手，专为法律案例分析设计，支持多种文件格式导入和OCR识别。

![Version](https://img.shields.io/badge/version-1.0.0-blue)
![.NET](https://img.shields.io/badge/.NET-10.0-purple)
![License](https://img.shields.io/badge/license-MIT-green)

## ✨ 主要特性

- 🤖 **多模型支持** - DeepSeek API 和本地 Ollama 模型
- 📝 **多格式导入** - 支持 TXT、Word、PDF、图片文件
- 📷 **OCR识别** - 集成百度OCR，支持扫描版PDF识别（无页数限制）
- 💾 **智能导出** - 支持导出为Word和文本格式
- 🎯 **便捷操作** - 支持文件拖拽、批量导入、网址导入
- 🎨 **现代界面** - Material Design风格，美观易用
- 💾 **配置自动保存** - API密钥输入后自动保存到本地

## 📦 下载安装

### 独立版本（推荐）
无需安装任何依赖，直接运行：

1. 下载 `publish-standalone.zip`
2. 解压到任意位置
3. 双击 `LegalCaseAnalyzer.exe` 启动

### 轻量版本
需要安装 .NET 10 Runtime：

1. 安装 [.NET 10 Runtime](https://dotnet.microsoft.com/download/dotnet/10.0)
2. 下载 `publish.zip`
3. 解压后运行 `LegalCaseAnalyzer.exe`

## 🚀 快速开始

### 1. 配置AI模型

#### 使用 DeepSeek（推荐）
1. 访问 [DeepSeek开放平台](https://platform.deepseek.com/) 注册账号
2. 获取 API Key
3. 在软件中选择"DeepSeek"，输入API Key
4. 点击"测试连接"验证配置

#### 使用本地模型（Ollama）
1. 安装 [Ollama](https://ollama.ai/)
2. 下载模型：`ollama pull qwen2.5`
3. 在软件中选择"本地模型"
4. 默认配置即可使用

### 2. 配置OCR（可选）

如需识别扫描版PDF或图片：

1. 访问 [百度AI开放平台](https://cloud.baidu.com/product/ocr)
2. 创建应用获取 API Key 和 Secret Key
3. 在软件OCR配置中启用并填入密钥
4. 点击"测试OCR连接"验证

### 3. 开始使用

**导入方式：**
- 📁 点击"导入文件"选择文件
- 📂 点击"导入文件夹"批量导入
- 🌐 点击"从网址导入"抓取网页内容
- 🎯 直接拖拽文件到输入框

**分析类型：**
- 📋 案情摘要
- 🔑 关键要素提取
- ⚖️ 法律问题识别
- 📊 完整分析

**导出结果：**
- 💾 导出为Word文档（.docx）
- 📄 导出为文本文件（.txt）

## 🛠️ 支持的文件格式

| 类型 | 格式 | 说明 |
|------|------|------|
| 文本 | .txt | 直接读取 |
| Word | .doc, .docx | 完整支持 |
| PDF | .pdf | 支持文本PDF和扫描PDF（需OCR） |
| 图片 | .jpg, .png, .bmp | 通过OCR识别 |
| 网页 | URL | 自动抓取正文内容 |

## 📋 系统要求

- **操作系统**: Windows 10/11 (x64)
- **独立版**: 无额外要求
- **轻量版**: 需要 .NET 10 Runtime
- **硬盘空间**: 至少 200MB
- **网络**: 使用DeepSeek或百度OCR时需要网络连接

## 🔧 从源码构建

```bash
# 克隆仓库
git clone https://github.com/your-username/LegalCaseAnalyzer.git
cd LegalCaseAnalyzer

# 还原依赖
dotnet restore

# 编译
dotnet build

# 运行
dotnet run

# 发布独立版本
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o publish-standalone
```

## 📚 技术栈

- **框架**: .NET 10.0, WPF
- **MVVM**: CommunityToolkit.Mvvm 8.4.0
- **AI模型**: DeepSeek API, Ollama
- **OCR**: 百度OCR API
- **PDF处理**: iText7 8.0.5
- **Word处理**: DocumentFormat.OpenXml 3.0.2
- **网页抓取**: HtmlAgilityPack 1.11.61

## ⚠️ 免责声明

**本软件仅供学习和辅助使用，不构成任何法律建议。**

- 软件使用AI模型进行文本分析，结果仅供参考
- 用户需对AI分析结果进行人工审核和判断
- 用户需自行申请和管理API密钥，并遵守相关服务条款
- 所有数据处理均在本地完成，软件不收集或上传用户数据
- 使用本软件产生的任何后果由用户自行承担

## 🔐 隐私和安全

- ✅ API密钥加密存储在本地 `config.json`
- ✅ 所有数据处理在本地完成
- ✅ 不收集任何用户数据
- ✅ 不向第三方传输数据（AI API除外）

## 🤝 贡献

欢迎提交 Issue 和 Pull Request！

### 开发指南

1. Fork 本仓库
2. 创建特性分支：`git checkout -b feature/AmazingFeature`
3. 提交更改：`git commit -m 'Add some AmazingFeature'`
4. 推送到分支：`git push origin feature/AmazingFeature`
5. 提交 Pull Request

## 📝 更新日志

### v1.0.0 (2025-11-15)

**首次发布**

- ✨ 支持 DeepSeek 和本地 Ollama 模型
- ✨ 多格式文件导入（TXT/Word/PDF/图片）
- ✨ 百度OCR集成，支持扫描PDF识别
- ✨ Word文档导出功能
- ✨ 拖拽导入、批量导入、网址导入
- ✨ 现代化Material Design界面
- ✨ 配置自动保存功能
- ✨ 操作进度条显示

## 📄 许可证

本项目采用 [MIT License](LICENSE) 开源许可证。

## 🙏 致谢

感谢以下开源项目：

- [.NET](https://dotnet.microsoft.com/)
- [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet)
- [iText7](https://github.com/itext/itext7-dotnet)
- [DocumentFormat.OpenXml](https://github.com/OfficeDev/Open-XML-SDK)
- [HtmlAgilityPack](https://html-agility-pack.net/)

## 📧 联系方式

- 项目主页: [GitHub Repository URL]
- 问题反馈: [Issues URL]

---

**© 2025 LeeGroup | v1.0.0**

*To: Vulpecula  相与优游 竞畅于宇宙之间*
