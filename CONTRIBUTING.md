# 贡献指南

感谢您对 LeeGroup AI Assistant 项目的关注！

## 如何贡献

### 报告问题

如果您发现了bug或有功能建议：

1. 查看 [Issues](../../issues) 确认问题是否已被报告
2. 如果没有，创建新 Issue
3. 提供详细的问题描述和复现步骤
4. 如有可能，提供截图或错误日志

### 提交代码

1. **Fork 项目**
   ```bash
   # 在 GitHub 上点击 Fork 按钮
   ```

2. **克隆到本地**
   ```bash
   git clone https://github.com/your-username/LegalCaseAnalyzer.git
   cd LegalCaseAnalyzer
   ```

3. **创建特性分支**
   ```bash
   git checkout -b feature/your-feature-name
   ```

4. **开发和测试**
   - 遵循现有代码风格
   - 添加必要的注释
   - 确保代码可以编译运行
   - 测试新功能

5. **提交更改**
   ```bash
   git add .
   git commit -m "feat: 添加某某功能"
   ```

6. **推送到远程**
   ```bash
   git push origin feature/your-feature-name
   ```

7. **创建 Pull Request**
   - 在 GitHub 上创建 PR
   - 填写详细的描述
   - 等待代码审查

## 代码规范

### C# 编码规范

- 使用 C# 10+ 语法特性
- 遵循 Microsoft C# 编码约定
- 使用有意义的变量和方法名
- 添加XML文档注释

示例：
```csharp
/// <summary>
/// 分析案例文本
/// </summary>
/// <param name="text">案例文本内容</param>
/// <returns>分析结果</returns>
public async Task<string> AnalyzeCaseAsync(string text)
{
    // 实现代码
}
```

### XAML 规范

- 保持良好的缩进
- 使用有意义的控件名称
- 适当使用样式和模板

### Git 提交信息规范

使用以下前缀：

- `feat:` 新功能
- `fix:` 修复bug
- `docs:` 文档更新
- `style:` 代码格式调整
- `refactor:` 代码重构
- `test:` 测试相关
- `chore:` 构建过程或辅助工具变动

示例：
```
feat: 添加PDF导出功能
fix: 修复OCR识别时的内存泄漏
docs: 更新README安装说明
```

## 开发环境设置

### 必需工具

- Visual Studio 2022 或 VS Code
- .NET 10 SDK
- Git

### 可选工具

- Ollama（用于本地模型测试）
- PostMan（用于API测试）

### 构建项目

```bash
# 还原依赖
dotnet restore

# 编译
dotnet build

# 运行
dotnet run

# 运行测试
dotnet test
```

## 项目结构

```
LegalCaseAnalyzer/
├── Models/              # 数据模型
├── ViewModels/          # 视图模型
├── Services/            # 业务服务
├── Converters/          # 值转换器
├── MainWindow.xaml      # 主窗口
└── App.xaml            # 应用程序
```

## 添加新功能

### 1. 添加新的分析类型

1. 在 `Models/AnalysisType.cs` 添加枚举
2. 在 `Services/ILLMService.cs` 更新接口
3. 在具体服务中实现
4. 在 UI 中添加选项

### 2. 添加新的文件格式支持

1. 在 `Services/TextImportService.cs` 添加处理方法
2. 更新文件过滤器
3. 测试导入功能

### 3. 添加新的OCR服务

1. 实现 `Services/IOCRService.cs` 接口
2. 在 `Models/OCRType.cs` 添加类型
3. 更新配置UI
4. 实现服务切换逻辑

## 测试

- 测试所有主要功能
- 验证错误处理
- 检查内存泄漏
- 测试不同文件格式

## 文档

更新以下文档（如适用）：

- README.md
- CHANGELOG.md
- 代码注释
- API文档

## 行为准则

- 尊重所有贡献者
- 接受建设性批评
- 关注项目最佳利益
- 友善和包容

## 许可证

贡献的代码将采用 MIT License。

## 问题？

有任何问题欢迎在 Issues 中提问！

---

再次感谢您的贡献！ 🎉
