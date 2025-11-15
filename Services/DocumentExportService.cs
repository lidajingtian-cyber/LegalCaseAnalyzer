using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System.IO;
using Color = DocumentFormat.OpenXml.Wordprocessing.Color;

namespace LegalCaseAnalyzer.Services;

/// <summary>
/// 文档导出服务
/// </summary>
public class DocumentExportService
{
    /// <summary>
    /// 导出为Word文档
    /// </summary>
    public static void ExportToWord(string filePath, string title, string content, string modelInfo)
    {
        using var wordDocument = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document);
        
        var mainPart = wordDocument.AddMainDocumentPart();
        mainPart.Document = new Document();
        var body = mainPart.Document.AppendChild(new Body());

        // 添加标题
        var titleParagraph = body.AppendChild(new Paragraph());
        var titleRun = titleParagraph.AppendChild(new Run());
        var titleRunProperties = titleRun.AppendChild(new RunProperties());
        titleRunProperties.AppendChild(new Bold());
        titleRunProperties.AppendChild(new FontSize { Val = "32" });
        titleRun.AppendChild(new Text(title));

        // 添加元信息
        var metaParagraph = body.AppendChild(new Paragraph());
        var metaRun = metaParagraph.AppendChild(new Run());
        var metaRunProperties = metaRun.AppendChild(new RunProperties());
        metaRunProperties.AppendChild(new FontSize { Val = "20" });
        metaRunProperties.AppendChild(new Color { Val = "808080" });
        metaRun.AppendChild(new Text($"生成时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss}"));
        metaRun.AppendChild(new Break());
        metaRun.AppendChild(new Text($"使用模型：{modelInfo}"));

        // 添加空行
        body.AppendChild(new Paragraph());

        // 添加内容
        var lines = content.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
        foreach (var line in lines)
        {
            var paragraph = body.AppendChild(new Paragraph());
            var run = paragraph.AppendChild(new Run());
            run.AppendChild(new Text(line));
        }

        mainPart.Document.Save();
    }

    /// <summary>
    /// 导出为文本文件
    /// </summary>
    public static void ExportToText(string filePath, string title, string content, string modelInfo)
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine(title);
        sb.AppendLine(new string('=', 50));
        sb.AppendLine($"生成时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        sb.AppendLine($"使用模型：{modelInfo}");
        sb.AppendLine(new string('-', 50));
        sb.AppendLine();
        sb.AppendLine(content);

        File.WriteAllText(filePath, sb.ToString());
    }
}
