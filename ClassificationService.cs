using Win11SmartDiskManager.Models;
namespace Win11SmartDiskManager.Services;
public static class ClassificationService
{
    static readonly HashSet<string> Docs = new(StringComparer.OrdinalIgnoreCase){".doc",".docx",".xls",".xlsx",".ppt",".pptx",".pdf",".txt",".rtf",".csv",".md"};
    static readonly HashSet<string> Images = new(StringComparer.OrdinalIgnoreCase){".jpg",".jpeg",".png",".gif",".bmp",".webp",".tif",".tiff",".heic",".svg"};
    static readonly HashSet<string> Videos = new(StringComparer.OrdinalIgnoreCase){".mp4",".mkv",".mov",".avi",".wmv",".flv",".webm",".m4v"};
    static readonly HashSet<string> Audio = new(StringComparer.OrdinalIgnoreCase){".mp3",".wav",".flac",".aac",".m4a",".ogg",".wma"};
    static readonly HashSet<string> Packages = new(StringComparer.OrdinalIgnoreCase){".exe",".msi",".msix",".appx",".zip",".rar",".7z",".iso",".img"};
    static readonly HashSet<string> Code = new(StringComparer.OrdinalIgnoreCase){".cs",".cpp",".c",".h",".py",".js",".ts",".html",".css",".java",".sln",".csproj",".json",".xml",".yml",".yaml"};
    public static void Apply(FileRecord f)
    {
        var p=f.Path;
        if(Packages.Contains(f.Extension)) f.Category="软件安装包/压缩包";
        else if(Docs.Contains(f.Extension)) f.Category="办公文档";
        else if(Images.Contains(f.Extension)) f.Category="图片素材";
        else if(Videos.Contains(f.Extension)) f.Category="视频";
        else if(Audio.Contains(f.Extension)) f.Category="音频";
        else if(Code.Contains(f.Extension)) f.Category="项目/代码文件";
        else if(p.Contains("学习",StringComparison.OrdinalIgnoreCase)||p.Contains("课程",StringComparison.OrdinalIgnoreCase)) f.Category="学习资料（按路径推测）";
        else f.Category="其他/待识别";

        if(p.StartsWith(Environment.GetFolderPath(Environment.SpecialFolder.Windows),StringComparison.OrdinalIgnoreCase) || p.Contains("\\Program Files\\",StringComparison.OrdinalIgnoreCase) || p.Contains("\\Program Files (x86)\\",StringComparison.OrdinalIgnoreCase) || p.Contains("\\ProgramData\\",StringComparison.OrdinalIgnoreCase))
        { f.Risk="高风险保护"; f.Recommendation="禁止本工具移动或删除"; }
        else if(f.Category=="软件安装包/压缩包") { f.Risk="需确认"; f.Recommendation="检查版本、用途及备份价值；不自动删除"; }
        else if(f.Category=="其他/待识别") { f.Risk="需确认"; f.Recommendation="用途不明，建议人工确认"; }
        else { f.Risk="低风险（仅分类建议）"; f.Recommendation="可纳入分类方案；暂不自动移动"; }
    }
}
