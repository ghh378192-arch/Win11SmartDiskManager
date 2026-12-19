namespace Win11SmartDiskManager.Models;
public sealed class FileRecord
{
    public string Path { get; set; } = "";
    public string Name { get; set; } = "";
    public string Extension { get; set; } = "";
    public long Size { get; set; }
    public DateTime Modified { get; set; }
    public string Category { get; set; } = "其他/待识别";
    public string Risk { get; set; } = "需确认";
    public string Recommendation { get; set; } = "保留，等待判断";
    public string? Sha256 { get; set; }
    public string SizeText => FormatSize(Size);
    public static string FormatSize(long bytes) { string[] u={"B","KB","MB","GB","TB"}; double n=bytes; int i=0; while(n>=1024 && i<u.Length-1){n/=1024;i++;} return $"{n:0.##} {u[i]}"; }
}
