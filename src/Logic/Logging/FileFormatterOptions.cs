using Microsoft.Extensions.Logging.Console;

namespace Logic.Logging;

/// <summary>
/// ファイルフォーマットオプション
/// </summary>
public sealed class FileFormatterOptions : SimpleConsoleFormatterOptions
{
    /// <summary>
    /// コンストラクタ
    /// </summary>
    public FileFormatterOptions()
    {
        // タイムスタンプフォーマットのデフォルトを設定
        TimestampFormat = "yyyy-MM-dd HH:mm:ss ";
    }
}