using System.Windows;

namespace LegalCaseAnalyzer;

/// <summary>
/// URL输入对话框
/// </summary>
public partial class UrlInputDialog : Window
{
    public string Url { get; private set; } = string.Empty;

    public UrlInputDialog()
    {
        Title = "从网址导入";
        Width = 500;
        Height = 150;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        ResizeMode = ResizeMode.NoResize;

        var grid = new System.Windows.Controls.Grid
        {
            Margin = new Thickness(20)
        };

        grid.RowDefinitions.Add(new System.Windows.Controls.RowDefinition { Height = new GridLength(1, GridUnitType.Auto) });
        grid.RowDefinitions.Add(new System.Windows.Controls.RowDefinition { Height = new GridLength(10) });
        grid.RowDefinitions.Add(new System.Windows.Controls.RowDefinition { Height = new GridLength(1, GridUnitType.Auto) });
        grid.RowDefinitions.Add(new System.Windows.Controls.RowDefinition { Height = new GridLength(10) });
        grid.RowDefinitions.Add(new System.Windows.Controls.RowDefinition { Height = new GridLength(1, GridUnitType.Auto) });

        var label = new System.Windows.Controls.TextBlock
        {
            Text = "请输入网址（URL）："
        };
        System.Windows.Controls.Grid.SetRow(label, 0);
        grid.Children.Add(label);

        var textBox = new System.Windows.Controls.TextBox();
        System.Windows.Controls.Grid.SetRow(textBox, 2);
        grid.Children.Add(textBox);

        var buttonPanel = new System.Windows.Controls.StackPanel
        {
            Orientation = System.Windows.Controls.Orientation.Horizontal,
            HorizontalAlignment = System.Windows.HorizontalAlignment.Right
        };
        System.Windows.Controls.Grid.SetRow(buttonPanel, 4);

        var okButton = new System.Windows.Controls.Button
        {
            Content = "确定",
            Width = 80,
            Height = 30,
            Margin = new Thickness(0, 0, 10, 0)
        };
        okButton.Click += (s, e) =>
        {
            Url = textBox.Text;
            DialogResult = true;
            Close();
        };
        buttonPanel.Children.Add(okButton);

        var cancelButton = new System.Windows.Controls.Button
        {
            Content = "取消",
            Width = 80,
            Height = 30
        };
        cancelButton.Click += (s, e) =>
        {
            DialogResult = false;
            Close();
        };
        buttonPanel.Children.Add(cancelButton);

        grid.Children.Add(buttonPanel);

        Content = grid;

        textBox.Focus();
    }
}
